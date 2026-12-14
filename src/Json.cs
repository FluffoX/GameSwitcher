using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;

namespace GameSwitcher
{
    // JSON via the serializer built into .NET Framework; objects become dictionaries, arrays object[]
    static class Json
    {
        static JavaScriptSerializer NewSerializer() => new JavaScriptSerializer { MaxJsonLength = int.MaxValue, RecursionLimit = 64 };

        public static Dictionary<string, object> ReadFile(string path)
        {
            try
            {
                if (!File.Exists(path)) return null;
                return NewSerializer().DeserializeObject(File.ReadAllText(path, Encoding.UTF8)) as Dictionary<string, object>;
            }
            catch { return null; }
        }

        public static T ReadFile<T>(string path) where T : class
        {
            try { return File.Exists(path) ? NewSerializer().Deserialize<T>(File.ReadAllText(path, Encoding.UTF8)) : null; }
            catch { return null; }
        }

        // Writes a temporary file and swaps it in, so that the other process (window or service) never reads
        // a half-written file and a crash or power cut never leaves a damaged one. The swap is retried for a
        // moment while the other process happens to be reading the file.
        public static void WriteFile(string path, object value)
        {
            string tmp = $"{path}.{System.Diagnostics.Process.GetCurrentProcess().Id}.tmp";
            File.WriteAllText(tmp, NewSerializer().Serialize(value), new UTF8Encoding(false));
            for (int attempt = 1; ; attempt++)
            {
                try
                {
                    if (File.Exists(path)) File.Replace(tmp, path, null, ignoreMetadataErrors: true);
                    else File.Move(tmp, path);
                    return;
                }
                catch (Exception ex) when ((ex is IOException || ex is UnauthorizedAccessException) && attempt < 20)
                {
                    System.Threading.Thread.Sleep(25);
                }
                catch
                {
                    try { File.Delete(tmp); } catch { }
                    throw;
                }
            }
        }

        public static Dictionary<string, object> Parse(string json) =>
            NewSerializer().DeserializeObject(json) as Dictionary<string, object>;

        // Deep copy through JSON
        public static Dictionary<string, object> Clone(object value) => Parse(NewSerializer().Serialize(value));

        // Typed access with defaults
        public static object Get(this IDictionary<string, object> d, string key) =>
            d != null && d.TryGetValue(key, out object v) ? v : null;

        public static bool Bool(this IDictionary<string, object> d, string key, bool fallback = false) =>
            d.Get(key) is bool b ? b : fallback;

        public static int Int(this IDictionary<string, object> d, string key, int fallback = 0)
        {
            object v = d.Get(key);
            if (v == null || v is bool) return fallback;
            try { return Convert.ToInt32(v, CultureInfo.InvariantCulture); } catch { return fallback; }
        }

        public static double Double(this IDictionary<string, object> d, string key)
        {
            object v = d.Get(key);
            if (v == null || v is bool) return 0;
            try { return Convert.ToDouble(v, CultureInfo.InvariantCulture); } catch { return 0; }
        }

        public static string Str(this IDictionary<string, object> d, string key) => d.Get(key) as string ?? "";

        public static Dictionary<string, object> Dict(this IDictionary<string, object> d, string key) =>
            d.Get(key) as Dictionary<string, object>;

        // A JSON array (or a single value, as PowerShell sometimes writes one-element arrays) as a list
        public static List<object> List(this IDictionary<string, object> d, string key)
        {
            object v = d.Get(key);
            if (v == null) return new List<object>();
            if (v is string || v is IDictionary) return new List<object> { v };
            if (v is IEnumerable e) return e.Cast<object>().ToList();
            return new List<object> { v };
        }

        public static string[] Strings(this IDictionary<string, object> d, string key) =>
            d.List(key).OfType<string>().Where(s => s.Length > 0).ToArray();
    }
}
