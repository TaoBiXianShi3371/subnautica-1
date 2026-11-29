namespace CyclopsNuclearReactor
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Reflection;
    using Common;
    using Nautilus.Handlers;
    using Newtonsoft.Json;

    /// <summary>
    /// All user-facing text lives in &lt;mod folder&gt;/language/*.json.
    /// "Chinese (Simplified)" is the default; the game's own language is honoured
    /// when a matching file exists, otherwise Simplified Chinese is used.
    /// </summary>
    internal static class Localization
    {
        internal const string DefaultLanguage = "Chinese (Simplified)";
        private const string FallbackLanguage = "English";
        private const string FolderName = "language";

        // FCS mods own a large shared dictionary and register it themselves;
        // our own folder is loaded above. Every other plugin folder is treated
        // as a sibling mod with its own independent language files.
        private static readonly string[] ExcludedFolders =
        {
            "FCS_AlterraHub", "FCS_HomeSolutions", "FCS_EnergySolutions",
            "CyclopsNuclearReactor"
        };

        private static readonly Dictionary<string, Dictionary<string, string>> AllLanguages =
            new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);

        private static Dictionary<string, string> _current;
        private static Dictionary<string, string> _default;
        private static readonly HashSet<string> MissingKeys = new HashSet<string>();
        private static bool _languageLocked = false;

        internal static string CurrentLanguageName { get; private set; } = DefaultLanguage;

        internal static string Folder =>
            Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), FolderName);

        internal static void Initialize()
        {
            AllLanguages.Clear();
            MissingKeys.Clear();

            if (Directory.Exists(Folder))
            {
                foreach (string file in Directory.GetFiles(Folder, "*.json"))
                {
                    string language = Path.GetFileNameWithoutExtension(file);
                    try
                    {
                        var lines = JsonConvert.DeserializeObject<Dictionary<string, string>>(
                            File.ReadAllText(file, System.Text.Encoding.UTF8));
                        if (lines == null || lines.Count == 0)
                        {
                            CnrLogger.Warning("Language file is empty: " + file);
                            continue;
                        }

                        AllLanguages[language] = lines;
                        LanguageHandler.RegisterLocalization(language, lines);
                        CnrLogger.Debug($"Registered {lines.Count} language lines for '{language}'");
                    }
                    catch (Exception ex)
                    {
                        CnrLogger.Error("Failed to load language file " + file, ex);
                    }
                }
            }
            else
            {
                CnrLogger.Error("Language folder not found: " + Folder);
            }

            // Sibling mods keep their own language folders. Merge them before
            // _current / _default are resolved so Localization.Get() can also
            // resolve their assembly captions for the tooltip patch.
            LoadSiblingFolders();

            if (!AllLanguages.TryGetValue(DefaultLanguage, out _default))
            {
                _default = new Dictionary<string, string>();
            }

            string gameLanguage = DetectGameLanguage();
            if (!string.IsNullOrEmpty(gameLanguage) && AllLanguages.TryGetValue(gameLanguage, out var match))
            {
                CurrentLanguageName = gameLanguage;
                _current = match;
            }
            else
            {
                CurrentLanguageName = DefaultLanguage;
                _current = _default;
            }

            CnrLogger.Info($"Localization ready: {AllLanguages.Count} file(s), active language '{CurrentLanguageName}'");
        }

        /// <summary>
        /// Loads the language files of sibling mods. Each mod owns its own
        /// language folder; this plugin is only the loader for the mods whose
        /// DLLs do not read one (MoreCyclopsUpgrades, CyclopsNuclearUpgrades).
        ///
        /// English.json is deliberately skipped: an identity key list must never
        /// be written into Nautilus' English line, otherwise it would overwrite
        /// localized TechType names registered by other plugins. Translated
        /// lines are written one by one and merged into our in-memory tables so
        /// Get() can resolve assembly names for the tooltip caption patch.
        /// </summary>
        private static void LoadSiblingFolders()
        {
            int folders = 0;
            int linesTotal = 0;
            try
            {
                string pluginDir = Path.GetDirectoryName(Folder);
                string pluginsRoot = pluginDir == null ? null : Path.GetDirectoryName(pluginDir);
                if (string.IsNullOrEmpty(pluginsRoot) || !Directory.Exists(pluginsRoot))
                {
                    return;
                }

                foreach (string dir in Directory.GetDirectories(pluginsRoot))
                {
                    string modName = Path.GetFileName(dir);
                    if (Array.IndexOf(ExcludedFolders, modName) >= 0)
                    {
                        continue;
                    }

                    string langFolder = Path.Combine(dir, FolderName);
                    if (!Directory.Exists(langFolder))
                    {
                        continue;
                    }

                    bool used = false;
                    foreach (string file in Directory.GetFiles(langFolder, "*.json"))
                    {
                        string language = Path.GetFileNameWithoutExtension(file);
                        if (string.Equals(language, FallbackLanguage, StringComparison.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        try
                        {
                            var lines = JsonConvert.DeserializeObject<Dictionary<string, string>>(
                                File.ReadAllText(file, System.Text.Encoding.UTF8));
                            if (lines == null || lines.Count == 0)
                            {
                                continue;
                            }

                            if (!AllLanguages.TryGetValue(language, out var target))
                            {
                                target = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                                AllLanguages[language] = target;
                            }

                            foreach (var pair in lines)
                            {
                                target[pair.Key] = pair.Value;
                                LanguageHandler.SetLanguageLine(pair.Key, pair.Value, language);
                            }

                            linesTotal += lines.Count;
                            used = true;
                            CnrLogger.Debug($"Loaded {lines.Count} '{language}' lines from {modName}");
                        }
                        catch (Exception ex)
                        {
                            CnrLogger.Warning("Failed to load sibling language file " + file + ": " + ex.Message);
                        }
                    }

                    if (used)
                    {
                        folders++;
                    }
                }
            }
            catch (Exception ex)
            {
                CnrLogger.Warning("Sibling language scan failed: " + ex.Message);
            }

            CnrLogger.Info($"Sibling language folders loaded: {folders} folder(s), {linesTotal} line(s)");
        }

        /// <summary>
        /// Reads the existing Language singleton without ever triggering its getter
        /// (whose getter creates the singleton and can misbehave during BepInEx Awake).
        /// </summary>
        private static string DetectGameLanguage()
        {
            try
            {
                var field = typeof(Language).GetField("_main", BindingFlags.Static | BindingFlags.NonPublic);
                var instance = field?.GetValue(null) as Language;
                return instance?.GetCurrentLanguage();
            }
            catch
            {
                return null;
            }
        }

        private static void EnsureGameLanguage()
        {
            if (_languageLocked)
            {
                return;
            }

            string language = DetectGameLanguage();
            if (string.IsNullOrEmpty(language))
            {
                // Still in patch time. Try again on the first in-game lookup.
                return;
            }

            _languageLocked = true;
            if (!string.Equals(language, CurrentLanguageName, StringComparison.OrdinalIgnoreCase) &&
                AllLanguages.TryGetValue(language, out var match))
            {
                CurrentLanguageName = language;
                _current = match;
                CnrLogger.Info("Localization switched to game language '" + language + "'");
            }
        }

        internal static string Get(string key, params object[] args)
        {
            EnsureGameLanguage();

            string template = null;
            if (_current != null)
            {
                _current.TryGetValue(key, out template);
            }
            if (string.IsNullOrEmpty(template) && _default != null)
            {
                _default.TryGetValue(key, out template);
            }
            if (string.IsNullOrEmpty(template) && AllLanguages.TryGetValue(FallbackLanguage, out var english))
            {
                english.TryGetValue(key, out template);
            }
            if (string.IsNullOrEmpty(template))
            {
                if (MissingKeys.Add(key))
                {
                    CnrLogger.Warning("Missing language line: " + key);
                }
                return key;
            }

            if (args == null || args.Length == 0)
            {
                return template;
            }

            try
            {
                return string.Format(template, args);
            }
            catch (FormatException)
            {
                CnrLogger.Warning("Malformed placeholder in language line: " + key);
                return template;
            }
        }
    }
}
