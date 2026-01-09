using System;
using System.Collections.Generic;
using System.IO;

namespace LegoMosaicCreator
{
    public static class LocalizationManager
    {
        private static Dictionary<string, string> _strings = new Dictionary<string, string>();

        public static void LoadLanguage(string filePath)
        {
            // Fallback per sviluppo: cerca in ../../src/ se non trova il file nella cartella bin
            if (!File.Exists(filePath))
            {
                string fileName = Path.GetFileName(filePath);
                string devPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "../../src/", fileName);
                if (File.Exists(devPath)) filePath = devPath;
            }

            if (File.Exists(filePath))
            {
                try
                {
                    string json = File.ReadAllText(filePath);
                    _strings = SimpleJson.Deserialize<Dictionary<string, string>>(json);
                }
                catch (Exception) { /* Fallback o log */ }
            }
        }

        public static string GetString(string key)
        {
            return _strings.ContainsKey(key) ? _strings[key] : key;
        }
    }
}
