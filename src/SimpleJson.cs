using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace LegoMosaicCreator
{
    public static class SimpleJson
    {
        public static string Serialize(object obj)
        {
            if (obj == null) return "null";
            var sb = new StringBuilder();
            sb.Append("{");
            var props = obj.GetType().GetProperties();
            bool first = true;
            foreach (var prop in props)
            {
                if (!first) sb.Append(",");
                first = false;
                sb.Append($"\"{prop.Name}\":");
                var val = prop.GetValue(obj, null);
                if (val is string s) sb.Append($"\"{Escape(s)}\"");
                else if (val is bool b) sb.Append(b.ToString().ToLower());
                else sb.Append(Convert.ToString(val, CultureInfo.InvariantCulture));
            }
            sb.Append("}");
            return sb.ToString();
        }

        public static T Deserialize<T>(string json) where T : new()
        {
            var obj = new T();
            if (string.IsNullOrWhiteSpace(json)) return obj;
            
            // Gestione specifica per Dictionary<string, string> (File di lingua)
            if (typeof(T) == typeof(Dictionary<string, string>))
            {
                var dict = new Dictionary<string, string>();
                // Regex migliorata per supportare quote escapate e caratteri speciali
                var matches = Regex.Matches(json, "\"((?:[^\"\\\\]|\\\\.)+)\"\\s*:\\s*\"((?:[^\"\\\\]|\\\\.)+)\"");
                foreach (Match m in matches)
                {
                    dict[Unescape(m.Groups[1].Value)] = Unescape(m.Groups[2].Value);
                }
                return (T)(object)dict;
            }

            // Gestione generica per oggetti (ProjectState)
            var props = typeof(T).GetProperties();
            foreach (var prop in props)
            {
                string pattern;
                if (prop.PropertyType == typeof(string))
                    pattern = $"\"{prop.Name}\"\\s*:\\s*\"((?:[^\"\\\\]|\\\\.)*)\""; 
                else if (prop.PropertyType == typeof(bool))
                    pattern = $"\"{prop.Name}\"\\s*:\\s*(true|false)";
                else 
                    pattern = $"\"{prop.Name}\"\\s*:\\s*([-0-9.]+)";

                var match = Regex.Match(json, pattern, RegexOptions.Singleline);
                if (match.Success)
                {
                    string val = match.Groups[1].Value;
                    try {
                        if (prop.PropertyType == typeof(string)) prop.SetValue(obj, Unescape(val), null);
                        else if (prop.PropertyType == typeof(bool)) prop.SetValue(obj, bool.Parse(val), null);
                        else if (prop.PropertyType == typeof(int)) prop.SetValue(obj, int.Parse(val, CultureInfo.InvariantCulture), null);
                        else if (prop.PropertyType == typeof(float)) prop.SetValue(obj, float.Parse(val, CultureInfo.InvariantCulture), null);
                    } catch { }
                }
            }
            return obj;
        }

        private static string Escape(string s)
        {
            if (s == null) return "";
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", "").Replace("\n", "");
        }

        private static string Unescape(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("\\\"", "\"").Replace("\\\\", "\\");
        }
    }
}
