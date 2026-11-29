// 模板：Mods 选项汉化的字典。复制到 <PLUGIN>/Localization.cs，改命名空间与 logger。
// 要点：Language.main 在 Awake 时未就绪 → 懒加载；key = 英文原句；查不到回退原文。
using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

namespace <ROOTNS>
{
    internal static class Localization
    {
        private static Dictionary<string, string> _entries = new Dictionary<string, string>();
        private static bool _loaded;

        private static string LanguageDir =>
            Path.Combine(Path.GetDirectoryName(typeof(Localization).Assembly.Location), "language");

        public static string Translate(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }

            EnsureLoaded();
            return _entries.TryGetValue(text, out string value) ? value : text;
        }

        private static void EnsureLoaded()
        {
            if (_loaded)
            {
                return;
            }

            _loaded = true;
            try
            {
                string language = Language.main != null ? Language.main.GetCurrentLanguage() : "English";
                string file = Path.Combine(LanguageDir, language + ".json");
                if (!File.Exists(file))
                {
                    return;
                }

                _entries = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file))
                           ?? new Dictionary<string, string>();
                <LOGGER>.LogInfo($"Loaded {language} options text ({_entries.Count} entries)");
            }
            catch (Exception ex)
            {
                <LOGGER>.LogWarning($"Could not read options language file: {ex.Message}");
            }
        }
    }
}
