using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Newtonsoft.Json;
using UnityEngine;

/// <summary>
/// External bilingual text, mirroring the CyclopsNuclearReactor port.
/// Language files live in &lt;plugin folder&gt;/language/*.json. Keys are the
/// original English strings, so the huge amount of hard-coded FCS UI text can be
/// translated without editing the upstream sources.
/// </summary>
public static class FcsLocalization
{
    public const string DefaultLanguage = "Chinese (Simplified)";
    public const string FallbackLanguage = "English";

    private static readonly Dictionary<string, Dictionary<string, string>> AllLanguages =
        new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);

    public static string CurrentLanguageName { get; private set; } = DefaultLanguage;
    public static int RegisteredFiles { get; private set; }

    public static void RegisterFolder(string folder)
    {
        if (!Directory.Exists(folder))
        {
            Debug.LogWarning("[FCS] Language folder missing: " + folder);
            return;
        }

        foreach (string file in Directory.GetFiles(folder, "*.json"))
        {
            string language = Path.GetFileNameWithoutExtension(file);
            try
            {
                var lines = JsonConvert.DeserializeObject<Dictionary<string, string>>(
                    File.ReadAllText(file, System.Text.Encoding.UTF8));
                if (lines == null) continue;

                if (!AllLanguages.TryGetValue(language, out var target))
                {
                    target = new Dictionary<string, string>(StringComparer.Ordinal);
                    AllLanguages[language] = target;
                }
                foreach (var pair in lines) target[pair.Key] = pair.Value;
                RegisteredFiles++;
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[FCS] Failed reading " + file + ": " + ex.Message);
            }
        }

        string gameLanguage = DetectGameLanguage();
        CurrentLanguageName = !string.IsNullOrEmpty(gameLanguage) && AllLanguages.ContainsKey(gameLanguage)
            ? gameLanguage
            : (AllLanguages.ContainsKey(DefaultLanguage) ? DefaultLanguage : FallbackLanguage);

        // Only translated languages go into Nautilus.  English.json is an
        // identity key list for our own lookup; registering 2000+ identity
        // entries into Nautilus' English line would overwrite the Chinese
        // TechType names registered by QPatch (and the second plugin's
        // RegisterFolder call would do it again after Hub finished patching).
        foreach (var pair in AllLanguages)
        {
            if (string.Equals(pair.Key, FallbackLanguage, StringComparison.OrdinalIgnoreCase))
                continue;
            try { Nautilus.Handlers.LanguageHandler.RegisterLocalization(pair.Key, pair.Value); }
            catch (Exception ex) { Debug.LogWarning("[FCS] RegisterLocalization failed: " + ex.Message); }
        }

        // The second plugin registers the same folder later; invalidate any
        // phrase cache built before that happens.
        _embeddedPhrases = null;
        _embeddedCache.Clear();
        Debug.Log("[FCS] Localization ready: " + AllLanguages.Count + " language(s), active '" +
                  CurrentLanguageName + "'");
    }

    public static string Localize(string english)
    {
        if (string.IsNullOrEmpty(english)) return english;
        return Translate(CurrentLanguageName, english);
    }

    public static string Translate(string language, string english)
    {
        if (string.IsNullOrEmpty(english)) return english;
        if (!string.IsNullOrEmpty(language) && AllLanguages.TryGetValue(language, out var lines)
            && lines.TryGetValue(english, out string value) && !string.IsNullOrEmpty(value))
        {
            return value;
        }
        return english;
    }

    /// <summary>
    /// Reads the existing Language singleton without ever invoking its getter,
    /// which would create the singleton too early during BepInEx Awake.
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

    /// <summary>
    /// Translates static text baked into AssetBundle prefabs (uGUI Text),
    /// which never goes through the game language system.
    /// Only exact dictionary keys are replaced, so dynamic labels are safe.
    /// </summary>
    public static int LocalizeChildText(GameObject root)
    {
        if (root == null) return 0;
        int changed = 0;
        try
        {
            foreach (var label in root.GetComponentsInChildren<UnityEngine.UI.Text>(true))
            {
                if (label == null || string.IsNullOrEmpty(label.text)) continue;
                string source = label.text;
                string translated = Lookup(source);
                if (!string.Equals(translated, source, StringComparison.Ordinal))
                {
                    label.text = translated;
                    changed++;
                }
            }

            // World-space screens store their captions in TextMesh, not uGUI.
            foreach (var label in root.GetComponentsInChildren<TextMesh>(true))
            {
                if (label == null || string.IsNullOrEmpty(label.text)) continue;
                string source = label.text;
                string translated = Lookup(source);
                if (!string.Equals(translated, source, StringComparison.Ordinal))
                {
                    label.text = translated;
                    changed++;
                }
            }

            // TextMeshPro (Unity.TextMeshPro.dll) is referenced by reflection so
            // the plugin does not need a compile-time dependency on it.
            foreach (var component in root.GetComponentsInChildren<Component>(true))
            {
                if (component == null) continue;
                string typeName = component.GetType().FullName ?? string.Empty;
                if (!typeName.StartsWith("TMPro.", StringComparison.Ordinal)
                    && !typeName.Contains("TextMeshPro")) continue;
                var prop = component.GetType().GetProperty("text");
                if (prop == null || !prop.CanRead || !prop.CanWrite) continue;
                try
                {
                    string source = prop.GetValue(component, null) as string;
                    if (string.IsNullOrEmpty(source)) continue;
                    string translated = Lookup(source);
                    if (!string.Equals(translated, source, StringComparison.Ordinal))
                    {
                        prop.SetValue(component, translated, null);
                        changed++;
                    }
                }
                catch { /* a few TMP variants expose text through a different API */ }
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[FCS] UI text localization failed: " + ex.Message);
        }
        return changed;
    }

    /// <summary>Exact, trimmed and case-insensitive lookup against the active language.</summary>
    private static string Lookup(string source)
    {
        string translated = Localize(source);
        if (!string.Equals(translated, source, StringComparison.Ordinal)) return translated;

        string trimmed = source.Trim();
        if (!string.Equals(trimmed, source, StringComparison.Ordinal))
        {
            translated = Localize(trimmed);
            if (!string.Equals(translated, trimmed, StringComparison.Ordinal)) return translated;
        }

        if (!string.IsNullOrEmpty(CurrentLanguageName)
            && AllLanguages.TryGetValue(CurrentLanguageName, out var lines))
        {
            foreach (var pair in lines)
            {
                if (string.Equals(pair.Key.Trim(), trimmed, StringComparison.OrdinalIgnoreCase)
                    && !string.IsNullOrEmpty(pair.Value))
                {
                    return pair.Value;
                }
            }
        }
        return source;
    }


    /// <summary>
    /// Replaces English phrases embedded inside a larger (possibly rich-text)
    /// string. TooltipFactory wraps captions in color tags, so an exact lookup
    /// on the whole string would fail while the plain English sentence inside
    /// it can still be translated. Only phrase-like keys are considered, which
    /// keeps short words such as "OK" from corrupting other text.
    /// </summary>
    private static List<KeyValuePair<string, string>> _embeddedPhrases;
    private static readonly Dictionary<string, string> _embeddedCache =
        new Dictionary<string, string>(StringComparer.Ordinal);

    public static string LocalizeEmbedded(string text)
    {
        if (string.IsNullOrEmpty(text)) return text;
        if (_embeddedCache.TryGetValue(text, out string cached)) return cached;
        if (_embeddedCache.Count > 512) _embeddedCache.Clear();
        if (_embeddedPhrases == null)
        {
            _embeddedPhrases = new List<KeyValuePair<string, string>>();
            if (AllLanguages.TryGetValue(CurrentLanguageName, out var lines))
            {
                foreach (var pair in lines)
                {
                    // Phrases (containing a space) and identifier-like keys
                    // (assembly/ClassID names shown in tooltips) are both
                    // translatable. Short words stay out to avoid corrupting
                    // unrelated text.
                    if (pair.Key.Length < 8) continue;
                    if (pair.Key.IndexOf(' ') < 0 && pair.Key.Length < 12) continue;
                    if (string.Equals(pair.Key, pair.Value, StringComparison.Ordinal)) continue;
                    _embeddedPhrases.Add(pair);
                }
                _embeddedPhrases.Sort((a, b) => b.Key.Length.CompareTo(a.Key.Length));
            }
        }
        foreach (var pair in _embeddedPhrases)
        {
            if (text.IndexOf(pair.Key, StringComparison.OrdinalIgnoreCase) < 0) continue;
            text = ReplaceIgnoreCase(text, pair.Key, pair.Value);
        }
        _embeddedCache[text] = text;
        return text;
    }

    /// <summary>
    /// Kit labels are composed at runtime from the owning device name, e.g.
    /// "Trash Receptacle Kit" and
    /// "A kit that allows you to build one Trash Receptacle Unit".
    /// An exact dictionary entry wins; otherwise a {0} template from the
    /// external dictionary is used, so no Chinese text lives in the sources.
    /// </summary>
    public static string LocalizeKit(string english, string itemName)
    {
        return LocalizeKit(CurrentLanguageName, english, itemName);
    }

    public static string LocalizeKit(string language, string english, string itemName)
    {
        if (string.IsNullOrEmpty(english)) return english;

        string source = english.Trim();
        string exact = Translate(language, source);
        if (!string.Equals(exact, source, StringComparison.Ordinal)) return exact;

        string item = itemName?.Trim();
        if (string.IsNullOrEmpty(item) || source.IndexOf(item, StringComparison.OrdinalIgnoreCase) < 0)
            return english;

        string patternKey = ReplaceIgnoreCase(source, item, "{0}");
        string pattern = Translate(language, patternKey);
        if (string.Equals(pattern, patternKey, StringComparison.Ordinal)) return english;

        return pattern.Replace("{0}", Translate(language, item));
    }

    /// <summary>
    /// Biome names come straight from the world data ("CragField"), which is not
    /// a language key. Try the raw name, then a capitalised variant.
    /// </summary>
    public static string TranslateBiome(string raw)
    {
        if (string.IsNullOrEmpty(raw)) return raw;

        string hit = Translate(DefaultLanguage, raw);
        if (!string.IsNullOrEmpty(hit) && !string.Equals(hit, raw, StringComparison.Ordinal))
        {
            return hit;
        }

        string capitalised = char.ToUpperInvariant(raw[0]) + raw.Substring(1);
        if (!string.Equals(capitalised, raw, StringComparison.Ordinal))
        {
            hit = Translate(DefaultLanguage, capitalised);
            if (!string.IsNullOrEmpty(hit) && !string.Equals(hit, capitalised, StringComparison.Ordinal))
            {
                return hit;
            }
        }

        return raw;
    }

    /// <summary>
    /// Elevator floor names are stored as English text ("Home", "Custom Floor")
    /// and printed straight into an InputField, so they need their own lookup.
    /// </summary>
    public static string LocalizeFloorName(string name)
    {
        if (string.IsNullOrEmpty(name)) return name;

        if (string.Equals(name, "Home", StringComparison.OrdinalIgnoreCase))
        {
            return Translate(DefaultLanguage, "Elevator Home");
        }

        return Translate(DefaultLanguage, name);
    }

    private static string ReplaceIgnoreCase(string source, string find, string replacement)
    {
        var sb = new System.Text.StringBuilder();
        int index = 0;
        while (index < source.Length)
        {
            int hit = source.IndexOf(find, index, StringComparison.OrdinalIgnoreCase);
            if (hit < 0) { sb.Append(source, index, source.Length - index); break; }
            sb.Append(source, index, hit - index);
            sb.Append(replacement);
            index = hit + find.Length;
        }
        return sb.ToString();
    }

    /// <summary>Localizes a format template and then applies string.Format.</summary>
    public static string LocalizeFormat(string english, params object[] args)
    {
        string template = Localize(english);
        try { return string.Format(template, args); }
        catch { return template; }
    }

}
