using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using GameSwitcher.Native;
using static GameSwitcher.Strings;

namespace GameSwitcher
{
    // Automatic start of a scene: it runs while all chosen conditions hold (time window, power source,
    // a connected audio device, the user being away) and ends as soon as one of them no longer holds.
    // The hotkey switches the scene on and off by hand, with or without conditions.
    class SceneTrigger
    {
        public bool TimeOn, PowerOn, AudioOn, IdleOn;
        public int From = 18 * 60, To = 23 * 60;                       // minutes after midnight; From > To spans midnight
        public int[] Days = { 0, 1, 2, 3, 4, 5, 6 };                   // DayOfWeek values the window starts on
        public string Power = "battery";                               // battery or ac
        public string AudioId = "", AudioName = "";
        public int IdleMinutes = 10;
        public string Hotkey = "";

        public bool Automatic => TimeOn || PowerOn || AudioOn || IdleOn;

        public static SceneTrigger Parse(Dictionary<string, object> d)
        {
            var t = new SceneTrigger();
            if (d == null) return t;
            t.TimeOn = d.Bool("TimeOn"); t.PowerOn = d.Bool("PowerOn"); t.AudioOn = d.Bool("AudioOn"); t.IdleOn = d.Bool("IdleOn");
            t.From = Clamp(d.Int("From", t.From), 0, 24 * 60 - 1);
            t.To = Clamp(d.Int("To", t.To), 0, 24 * 60 - 1);
            if (d.ContainsKey("Days"))
                t.Days = d.List("Days").Select(x => Convert.ToInt32(x, CultureInfo.InvariantCulture)).Where(x => x >= 0 && x <= 6).Distinct().OrderBy(x => x).ToArray();
            t.Power = d.Str("Power") == "ac" ? "ac" : "battery";
            t.AudioId = d.Str("AudioId"); t.AudioName = d.Str("AudioName");
            t.IdleMinutes = Clamp(d.Int("IdleMinutes", t.IdleMinutes), 1, 240);
            t.Hotkey = d.Str("Hotkey");
            return t;
        }

        public Dictionary<string, object> ToDict() => new Dictionary<string, object>
        {
            ["TimeOn"] = TimeOn, ["From"] = From, ["To"] = To, ["Days"] = Days,
            ["PowerOn"] = PowerOn, ["Power"] = Power,
            ["AudioOn"] = AudioOn, ["AudioId"] = AudioId, ["AudioName"] = AudioName,
            ["IdleOn"] = IdleOn, ["IdleMinutes"] = IdleMinutes,
            ["Hotkey"] = Hotkey,
        };

        public SceneTrigger Clone() => Parse(ToDict());

        static int Clamp(int v, int min, int max) => Math.Max(min, Math.Min(max, v));

        // Whether all chosen conditions hold right now
        public bool Holds(Surroundings s)
        {
            if (!Automatic) return false;
            if (TimeOn && !InTimeWindow(s.Now)) return false;
            if (PowerOn && (s.OnBattery == null || s.OnBattery.Value != (Power == "battery"))) return false;
            if (AudioOn && (AudioId.Length == 0 || !s.AudioIds.Contains(AudioId))) return false;
            if (IdleOn && s.IdleSeconds < IdleMinutes * 60) return false;
            return true;
        }

        public bool InTimeWindow(DateTime now)
        {
            int m = now.Hour * 60 + now.Minute;
            DayOfWeek day = now.DayOfWeek;
            bool inside;
            if (From == To) inside = true;                       // the whole day
            else if (From < To) inside = m >= From && m < To;
            else
            {
                inside = m >= From || m < To;                    // spans midnight: the part after midnight belongs to the day before
                if (m < To) day = now.AddDays(-1).DayOfWeek;
            }
            return inside && Days.Contains((int)day);
        }

        // Short description for the window, the tray menu and the log, e.g. "Mo–Fr 18:00–23:00 · on battery"
        public string Describe()
        {
            var parts = new List<string>();
            if (TimeOn) parts.Add(From == To ? DaysText() : (DaysText() + " " + Clock(From) + "–" + Clock(To)).Trim());
            if (PowerOn) parts.Add(T(Power == "ac" ? "trig.ac" : "trig.battery"));
            if (AudioOn) parts.Add(AudioName.Length > 0 ? AudioName : T("trig.audio").TrimEnd(':'));
            if (IdleOn) parts.Add(T("trig.idleShort", IdleMinutes));
            return string.Join(" · ", parts);
        }

        public static string Clock(int minutes) => $"{minutes / 60:00}:{minutes % 60:00}";

        string DaysText()
        {
            if (Days.Length == 7) return T("trig.everyDay");
            if (Days.Length == 0) return "–";
            string[] names = DayNames();
            // Monday first; runs of three or more days become "Mo–Fr"
            int[] order = { 1, 2, 3, 4, 5, 6, 0 };
            var chosen = order.Where(d => Days.Contains(d)).ToList();
            var groups = new List<string>();
            for (int i = 0; i < chosen.Count;)
            {
                int j = i;
                while (j + 1 < chosen.Count && Array.IndexOf(order, chosen[j + 1]) == Array.IndexOf(order, chosen[j]) + 1) j++;
                groups.Add(j - i >= 2 ? names[chosen[i]] + "–" + names[chosen[j]] : string.Join(", ", chosen.Skip(i).Take(j - i + 1).Select(d => names[d])));
                i = j + 1;
            }
            return string.Join(", ", groups);
        }

        // Short day names in the app's language (index = DayOfWeek)
        public static string[] DayNames()
        {
            try { return new CultureInfo(Strings.Code ?? "en").DateTimeFormat.AbbreviatedDayNames; }
            catch { return CultureInfo.InvariantCulture.DateTimeFormat.AbbreviatedDayNames; }
        }
    }

    // What the conditions are checked against; only the parts some scene needs are read
    class Surroundings
    {
        public DateTime Now = DateTime.Now;
        public bool? OnBattery;
        public HashSet<string> AudioIds = new HashSet<string>();
        public int IdleSeconds;

        [StructLayout(LayoutKind.Sequential)] struct LASTINPUTINFO { public uint cbSize, dwTime; }
        [DllImport("user32.dll")] static extern bool GetLastInputInfo(ref LASTINPUTINFO info);

        public static Surroundings Read(IEnumerable<SceneTrigger> triggers, bool readAudio = true)
        {
            var s = new Surroundings();
            var list = triggers.Where(t => t.Automatic).ToList();
            if (list.Any(t => t.PowerOn))
            {
                var line = SystemInformation.PowerStatus.PowerLineStatus;
                s.OnBattery = line == PowerLineStatus.Offline ? true : line == PowerLineStatus.Online ? false : (bool?)null;
            }
            if (readAudio && list.Any(t => t.AudioOn))
            {
                try
                {
                    foreach (var d in Audio.GetDevices(Audio.Output)) s.AudioIds.Add(d.Id);
                    foreach (var d in Audio.GetDevices(Audio.Input)) s.AudioIds.Add(d.Id);
                }
                catch { }
            }
            if (list.Any(t => t.IdleOn)) s.IdleSeconds = IdleSecondsNow();
            return s;
        }

        public static int IdleSecondsNow()
        {
            var info = new LASTINPUTINFO { cbSize = (uint)Marshal.SizeOf(typeof(LASTINPUTINFO)) };
            if (!GetLastInputInfo(ref info)) return 0;
            return (int)(unchecked((uint)Environment.TickCount - info.dwTime) / 1000);
        }
    }

    // Debounces the conditions: a scene counts as wanted (or no longer wanted) once the result held for a few
    // seconds, so a short flicker (power plug, a device reconnecting) does not switch anything
    class TriggerState
    {
        const int StableSeconds = 3;
        readonly Dictionary<string, (bool Value, int Seconds)> raw = new Dictionary<string, (bool, int)>();
        public readonly HashSet<string> Wanted = new HashSet<string>();
        // switched off by hand while the condition held: stays off until the condition ends once
        public readonly HashSet<string> Dismissed = new HashSet<string>();

        // Returns the scenes whose state changed (key, now wanted)
        public List<(string Key, bool On)> Update(Config config, Surroundings s)
        {
            var changes = new List<(string, bool)>();
            var keys = new HashSet<string>(config.Scenes.Select(sc => sc.Key));
            foreach (string gone in raw.Keys.Where(k => !keys.Contains(k)).ToList()) { raw.Remove(gone); Wanted.Remove(gone); Dismissed.Remove(gone); }
            foreach (GameRef scene in config.Scenes)
            {
                bool holds = config.Triggers.TryGetValue(scene.Key, out SceneTrigger t) && t.Holds(s);
                var (value, seconds) = raw.TryGetValue(scene.Key, out var r) ? r : (false, 0);
                seconds = holds == value ? seconds + 1 : 1;
                raw[scene.Key] = (holds, seconds);
                // switching off (and turning a trigger off in the window) needs no waiting when it is certain
                bool stable = seconds >= StableSeconds || (!holds && !(t?.Automatic ?? false));
                if (!stable || Wanted.Contains(scene.Key) == holds) continue;
                if (holds) Wanted.Add(scene.Key); else { Wanted.Remove(scene.Key); Dismissed.Remove(scene.Key); }
                changes.Add((scene.Key, holds));
            }
            return changes;
        }
    }
}
