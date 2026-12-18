using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using GameSwitcher.Native;
using static GameSwitcher.Strings;

namespace GameSwitcher.Gui
{
    // When a scene starts by itself (time window, power source, audio device, away from the PC) and its own
    // hotkey. Returns the edited copy, or null when cancelled.
    static class TriggerDialog
    {
        public static SceneTrigger Edit(MainForm owner, string sceneName, SceneTrigger current, List<AudioDevice> devices, string globalHotkey)
        {
            SceneTrigger t = (current ?? new SceneTrigger()).Clone();
            int Px(int v) => owner.LogicalToDeviceUnits(v);
            int width = Px(440);

            using (var dlg = new Form
            {
                Text = T("trig.title", sceneName), Font = owner.Font, StartPosition = FormStartPosition.CenterParent, Icon = owner.Icon,
                FormBorderStyle = FormBorderStyle.FixedDialog, MinimizeBox = false, MaximizeBox = false, ShowInTaskbar = false,
                AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Padding = new Padding(10)
            })
            {
                var layout = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true, WrapContents = false, Dock = DockStyle.Fill };
                Label Text(string text, int left = 3, int top = 3, bool hint = false) => new Label
                {
                    Text = text, AutoSize = true, MaximumSize = new Size(width - left, 0), Margin = new Padding(left, top, 3, 3),
                    Tag = hint ? "hint" : null
                };
                CheckBox Check(string text, bool value, int top = 12) => new CheckBox { Text = text, Checked = value, AutoSize = true, Margin = new Padding(3, Px(top), 3, 3) };
                FlowLayoutPanel Row(int left, params Control[] controls)
                {
                    var row = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(Px(left), 0, 0, 0) };
                    row.Controls.AddRange(controls);
                    return row;
                }
                ComboBox Combo(int w) => new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = Px(w), Margin = new Padding(3, 4, 3, 3) };

                var intro = Text(T("trig.intro"));

                // time window: quarter hours, the days it starts on (Monday first)
                var chkTime = Check(T("trig.time"), t.TimeOn);
                var cmbFrom = Combo(80); var cmbTo = Combo(80);
                for (int m = 0; m < 24 * 60; m += 15) { cmbFrom.Items.Add(SceneTrigger.Clock(m)); cmbTo.Items.Add(SceneTrigger.Clock(m)); }
                cmbFrom.SelectedIndex = Math.Min(95, t.From / 15); cmbTo.SelectedIndex = Math.Min(95, t.To / 15);
                var lblTo = Text(T("trig.to"), 3, Px(8));
                string[] dayNames = SceneTrigger.DayNames();
                var dayChecks = new[] { 1, 2, 3, 4, 5, 6, 0 }.Select(d => new CheckBox
                {
                    Text = dayNames[d], Name = d.ToString(), Checked = t.Days.Contains(d), AutoSize = true, Margin = new Padding(3, 2, 0, 3)
                }).ToArray();
                var timeRow = Row(20, cmbFrom, lblTo, cmbTo);
                var daysRow = Row(20, dayChecks);

                var chkPower = Check(T("trig.power"), t.PowerOn);
                var cmbPower = Combo(200);
                cmbPower.Items.AddRange(new object[] { T("trig.battery"), T("trig.ac") });
                cmbPower.SelectedIndex = t.Power == "ac" ? 1 : 0;
                var powerRow = Row(20, cmbPower);

                // audio device: output or input, shown as "not connected" when it is missing right now
                var chkAudio = Check(T("trig.audio"), t.AudioOn);
                var cmbAudio = Combo(380);
                var items = devices.Select(d => new KeyValuePair<string, string>(d.Id, d.Name)).ToList();
                if (t.AudioId.Length > 0 && !items.Any(i => i.Key == t.AudioId))
                    items.Add(new KeyValuePair<string, string>(t.AudioId, T("audio.disconnected", t.AudioName)));
                cmbAudio.DisplayMember = "Value";
                foreach (var i in items) cmbAudio.Items.Add(i);
                int at = items.FindIndex(i => i.Key == t.AudioId);
                if (at >= 0) cmbAudio.SelectedIndex = at; else if (items.Count > 0) cmbAudio.SelectedIndex = 0;
                var audioRow = Row(20, cmbAudio);
                var audioHint = Text(T("trig.audioHint"), Px(23), 0, hint: true);

                var chkIdle = Check(T("trig.idle"), t.IdleOn);
                var numIdle = new NumericUpDown { Minimum = 1, Maximum = 240, Value = t.IdleMinutes, Width = Px(60), Margin = new Padding(3, 4, 3, 3) };
                var idleRow = Row(20, numIdle, Text(T("trig.minutes"), 3, Px(7)));
                var idleHint = Text(T("trig.idleHint"), Px(23), 0, hint: true);

                // hotkey: works with or without conditions
                var chkHotkey = Check(T("trig.hotkey"), t.Hotkey.Length > 0, 18);
                var txtHotkey = new TextBox { ReadOnly = true, Width = Px(140), Text = t.Hotkey.Length > 0 ? t.Hotkey : "Ctrl+Alt+1", Margin = new Padding(3, 4, 3, 3) };
                var hotkeyRow = Row(20, txtHotkey);
                var hotkeyHint = Text(T("trig.hotkeyHint"), Px(23), 0, hint: true);
                var lblError = Text("", 3, Px(8));
                lblError.ForeColor = Color.IndianRed; lblError.Tag = "keepColor";

                txtHotkey.KeyDown += (s, e) =>
                {
                    e.SuppressKeyPress = true;
                    string text = SettingsDialog.FormatHotkey(e);
                    if (text == null) return;
                    txtHotkey.Text = text;
                    chkHotkey.Checked = true;
                };

                void UpdateEnabled()
                {
                    cmbFrom.Enabled = cmbTo.Enabled = chkTime.Checked;
                    foreach (var c in dayChecks) c.Enabled = chkTime.Checked;
                    cmbPower.Enabled = chkPower.Checked;
                    cmbAudio.Enabled = chkAudio.Checked;
                    numIdle.Enabled = chkIdle.Checked;
                }
                foreach (var c in new[] { chkTime, chkPower, chkAudio, chkIdle }) c.CheckedChanged += (s, e) => UpdateEnabled();
                UpdateEnabled();

                var buttons = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, AutoSize = false, Margin = new Padding(0, Px(14), 0, 0), Width = width, Height = Px(34) };
                var cancel = new Button { Text = T("btn.cancel"), AutoSize = true, DialogResult = DialogResult.Cancel, MinimumSize = new Size(Px(80), 0) };
                var ok = new Button { Text = "OK", AutoSize = true, MinimumSize = new Size(Px(80), 0) };
                buttons.Controls.AddRange(new Control[] { cancel, ok });

                layout.Controls.AddRange(new Control[]
                {
                    intro, chkTime, timeRow, daysRow, chkPower, powerRow, chkAudio, audioRow, audioHint,
                    chkIdle, idleRow, idleHint, chkHotkey, hotkeyRow, hotkeyHint, lblError, buttons
                });
                dlg.Controls.Add(layout);
                dlg.CancelButton = cancel;

                ok.Click += (s, e) =>
                {
                    string error = null;
                    int[] days = dayChecks.Where(c => c.Checked).Select(c => int.Parse(c.Name)).OrderBy(d => d).ToArray();
                    if (chkTime.Checked && days.Length == 0) error = T("trig.noDays");
                    else if (chkAudio.Checked && cmbAudio.SelectedItem == null) error = T("trig.noDevice");
                    else if (chkHotkey.Checked && globalHotkey.Length > 0 && txtHotkey.Text == globalHotkey) error = T("trig.hotkeyTaken");
                    if (error != null) { lblError.Text = error; return; }

                    t.TimeOn = chkTime.Checked;
                    t.From = cmbFrom.SelectedIndex * 15; t.To = cmbTo.SelectedIndex * 15;
                    t.Days = days;
                    t.PowerOn = chkPower.Checked; t.Power = cmbPower.SelectedIndex == 1 ? "ac" : "battery";
                    t.AudioOn = chkAudio.Checked;
                    if (cmbAudio.SelectedItem is KeyValuePair<string, string> dev)
                    {
                        if (dev.Key != t.AudioId) t.AudioName = dev.Value;   // a missing device keeps its stored name
                        t.AudioId = dev.Key;
                    }
                    t.IdleOn = chkIdle.Checked; t.IdleMinutes = (int)numIdle.Value;
                    t.Hotkey = chkHotkey.Checked ? txtHotkey.Text : "";
                    dlg.DialogResult = DialogResult.OK;
                };
                dlg.Shown += (s, e) =>
                {
                    Theme.Apply(dlg, Theme.IsDark(owner.ThemeSetting), new ContextMenuStrip[0]);
                    lblError.ForeColor = Color.IndianRed; lblError.Tag = "keepColor";
                };

                return dlg.ShowDialog(owner) == DialogResult.OK ? t : null;
            }
        }
    }
}
