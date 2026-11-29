using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using FMOD;
using Newtonsoft.Json;
using UnityEngine;

namespace SMLHelper.V2.Crafting
{
    // Ingredient is supplied by the game assembly (global namespace).

    public class TechData
    {
        public List<Ingredient> Ingredients = new List<Ingredient>();
        public List<TechType> LinkedItems = new List<TechType>();
        public int craftAmount { get; set; } = 1;
        public int ingredientCount => Ingredients.Count;
        public int linkedItemCount => LinkedItems.Count;
        public Ingredient GetIngredient(int index) => Ingredients[index];
        public TechType GetLinkedItem(int index) => LinkedItems[index];
    }

    public class RecipeData : TechData { }
}

namespace SMLHelper.V2.Utility
{
    public static class ImageUtils
    {
        public static Texture2D LoadTextureFromFile(string path, TextureFormat format = TextureFormat.BC7)
            => Nautilus.Utility.ImageUtils.LoadTextureFromFile(path, format);

        public static Sprite LoadSpriteFromFile(string path, TextureFormat format = TextureFormat.BC7)
            => Nautilus.Utility.ImageUtils.LoadSpriteFromFile(path, format);

        public static Sprite LoadSpriteFromTexture(Texture2D texture)
            => Nautilus.Utility.ImageUtils.LoadSpriteFromTexture(texture);
    }

    public static class SaveUtils
    {
        public static string GetCurrentSaveDataDir() => Nautilus.Utility.SaveUtils.GetCurrentSaveDataDir();
    }

    public static class KeyCodeUtils
    {
        public static string KeyCodeToString(KeyCode keyCode) => keyCode.ToString();
        public static KeyCode StringToKeyCode(string s)
            => Enum.TryParse<KeyCode>(s, out var key) ? key : KeyCode.None;
        public static bool GetKeyDown(KeyCode keyCode) => Input.GetKeyDown(keyCode);
        public static bool GetKeyDown(string s) => GetKeyDown(StringToKeyCode(s));
        public static bool GetKeyHeld(KeyCode keyCode) => Input.GetKey(keyCode);
        public static bool GetKeyHeld(string s) => GetKeyHeld(StringToKeyCode(s));
        public static bool GetKeyUp(KeyCode keyCode) => Input.GetKeyUp(keyCode);
        public static bool GetKeyUp(string s) => GetKeyUp(StringToKeyCode(s));
        public static float GetKeyHeldTime(KeyCode keyCode) => 0f;
        public static float GetKeyHeldTime(string s) => 0f;
        public static float GetAnalogValueForKey(KeyCode keyCode) => 0f;
        public static float GetAnalogValueForKey(string s) => 0f;
    }

    public static class AudioUtils
    {
        public const string UnderwaterCreatures = "bus:/master/all/SFX/creatures";
        public const string SurfaceCreatures = "bus:/master/all/SFX/creatures surface";
        public const string PDAVoice = "bus:/master/all/all voice/AI voice";
        public const string VoiceOvers = "bus:/master/all/all voice/VOs";
        public const string Music = "bus:/master/nofilter/music";
        public const string EnvironmentalMusic = "bus:/master/nofilter/music/mutable music";
        public const string UnderwaterAmbient = "bus:/master/all/SFX/backgrounds";
        public const string SurfaceAmbient = "bus:/master/all/SFX/backgrounds/surface";
        public const string PlayerSFXs = "bus:/master/all/SFX/reverbsend";

        public static Sound CreateSound(string path, MODE mode = MODE.DEFAULT)
        {
            try
            {
                if (!File.Exists(path)) return default(Sound);
                FMOD.System core = FMODUnity.RuntimeManager.CoreSystem;
                Sound sound;
                return core.createSound(path, mode, out sound) == RESULT.OK ? sound : default(Sound);
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogWarning("[FCS] AudioUtils.CreateSound failed: " + ex.Message);
                return default(Sound);
            }
        }

        public static Sound CreateSound(AudioClip audio, MODE mode = MODE.DEFAULT) => default(Sound);

        public static Channel PlaySound(Sound sound, SoundChannel volumeControl = SoundChannel.Master)
        {
            try
            {
                FMOD.System core = FMODUnity.RuntimeManager.CoreSystem;
                ChannelGroup group;
                core.getMasterChannelGroup(out group);
                Channel channel;
                return core.playSound(sound, group, false, out channel) == RESULT.OK ? channel : default(Channel);
            }
            catch
            {
                return default(Channel);
            }
        }

        public static Channel PlaySound(Sound sound) => PlaySound(sound, SoundChannel.Master);
        public static Channel PlaySound(string path, MODE mode = MODE.DEFAULT) => PlaySound(CreateSound(path, mode));
        public static Channel PlaySound(string path, SoundChannel volumeControl, MODE mode = MODE.DEFAULT)
            => PlaySound(CreateSound(path, mode), volumeControl);
        public static Channel PlaySound(AudioClip audio, MODE mode = MODE.DEFAULT) => default(Channel);
        public static Channel PlaySound(AudioClip audio, SoundChannel volumeControl, MODE mode = MODE.DEFAULT) => default(Channel);
    }
}

namespace SMLHelper.V2.Json
{
    public class ConfigFileEventArgs : EventArgs
    {
        public string FilePath { get; set; }
    }

    /// <summary>
    /// Minimal stand-in for the SMLHelper JSON config. Reads the shipped
    /// Configurations/*.json so that existing settings keep working.
    /// </summary>
    public class ConfigFile
    {
        public event EventHandler<ConfigFileEventArgs> OnStartedLoading;
        public event EventHandler<ConfigFileEventArgs> OnFinishedLoading;
        public event EventHandler<ConfigFileEventArgs> OnStartedSaving;
        public event EventHandler<ConfigFileEventArgs> OnFinishedSaving;

        public string JsonFilename { get; }
        public string JsonPath { get; }
        public string JsonFilePath => Path.Combine(JsonPath, JsonFilename + ".json");
        public JsonConverter[] AlwaysIncludedJsonConverters => Array.Empty<JsonConverter>();

        public ConfigFile(string jsonFilename, string subfolder = "Configurations")
        {
            JsonFilename = jsonFilename;
            Assembly caller = Assembly.GetCallingAssembly() ?? Assembly.GetExecutingAssembly();
            JsonPath = Path.Combine(Path.GetDirectoryName(caller.Location), subfolder);
            if (!File.Exists(JsonFilePath))
            {
                try
                {
                    foreach (string dir in Directory.GetDirectories(BepInEx.Paths.PluginPath))
                    {
                        string candidate = Path.Combine(dir, subfolder, JsonFilename + ".json");
                        if (File.Exists(candidate))
                        {
                            JsonPath = Path.Combine(dir, subfolder);
                            break;
                        }
                    }
                }
                catch { }
            }
            Load();
        }

        public void Load(bool createFileIfNotExist = true)
        {
            OnStartedLoading?.Invoke(this, new ConfigFileEventArgs { FilePath = JsonFilePath });
            try
            {
                if (File.Exists(JsonFilePath))
                {
                    JsonConvert.PopulateObject(File.ReadAllText(JsonFilePath), this,
                        new JsonSerializerSettings { ObjectCreationHandling = ObjectCreationHandling.Replace });
                }
                else if (createFileIfNotExist)
                {
                    Save();
                }
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogWarning("[FCS] Failed to load config " + JsonFilePath + ": " + ex.Message);
            }
            OnFinishedLoading?.Invoke(this, new ConfigFileEventArgs { FilePath = JsonFilePath });
        }

        public void Save()
        {
            OnStartedSaving?.Invoke(this, new ConfigFileEventArgs { FilePath = JsonFilePath });
            try
            {
                Directory.CreateDirectory(JsonPath);
                File.WriteAllText(JsonFilePath,
                    JsonConvert.SerializeObject(this, Formatting.Indented));
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogWarning("[FCS] Failed to save config " + JsonFilePath + ": " + ex.Message);
            }
            OnFinishedSaving?.Invoke(this, new ConfigFileEventArgs { FilePath = JsonFilePath });
        }

        public void LoadWithConverters(bool createFileIfNotExist = true, params JsonConverter[] converters) => Load(createFileIfNotExist);
        public void SaveWithConverters(params JsonConverter[] converters) => Save();
    }
}

namespace SMLHelper.V2.Options
{
    public class ToggleChangedEventArgs : EventArgs { public bool Value { get; set; } }
    public class KeybindChangedEventArgs : EventArgs { public KeyCode Key { get; set; } }
    public class ChoiceChangedEventArgs : EventArgs { public int Index { get; set; } }
    public class SliderChangedEventArgs : EventArgs { public float Value { get; set; } }
}

namespace SMLHelper.V2.Options.Attributes
{
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class MenuAttribute : Attribute
    {
        public string Name { get; }
        public MenuAttribute(string name) { Name = name; }
    }

    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class ToggleAttribute : Attribute
    {
        public string Label { get; set; }
        public int Order { get; set; }
        public string Tooltip { get; set; }
        public object DefaultValue { get; set; }
        public ToggleAttribute() { }
        public ToggleAttribute(string label) { Label = label; }
    }

    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class KeybindAttribute : Attribute
    {
        public string Label { get; set; }
        public int Order { get; set; }
        public string Tooltip { get; set; }
        public KeybindAttribute() { }
        public KeybindAttribute(string label) { Label = label; }
    }

    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class SliderAttribute : Attribute
    {
        public string Label { get; set; }
        public float Min { get; set; }
        public float Max { get; set; }
        public int Order { get; set; }
        public string Tooltip { get; set; }
        public object DefaultValue { get; set; }
        public float Step { get; set; }
        public string Format { get; set; }
        public SliderAttribute() { }
        public SliderAttribute(string label, float min, float max) { Label = label; Min = min; Max = max; }
    }

    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class ChoiceAttribute : Attribute
    {
        public string Label { get; set; }
        public int Order { get; set; }
        public string Tooltip { get; set; }
        public object DefaultValue { get; set; }
        public ChoiceAttribute() { }
        public ChoiceAttribute(string label) { Label = label; }
        public ChoiceAttribute(string label, params string[] choices) { Label = label; }
    }

    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class OnChangeAttribute : Attribute
    {
        public string MethodName { get; }
        public OnChangeAttribute(string methodName) { MethodName = methodName; }
    }

    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class ButtonAttribute : Attribute
    {
        public string Label { get; set; }
        public ButtonAttribute() { }
        public ButtonAttribute(string label) { Label = label; }
    }

    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class TextFieldAttribute : Attribute
    {
        public string Label { get; set; }
        public TextFieldAttribute() { }
        public TextFieldAttribute(string label) { Label = label; }
    }
}

namespace QModManager.API
{
    public class ModInfo
    {
        public string DisplayName { get; set; } = "FCS";
    }

    public class QModServices
    {
        public static QModServices Main { get; } = new QModServices();
        public ModInfo GetMyMod() => new ModInfo();
        public bool ModPresent(string id) => false;
        public void AddCriticalMessage(string message) => ErrorMessage.AddMessage(message);
        public object FindModById(string id) => null;
    }
}

namespace QModManager.API.ModLoading
{
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class QModCoreAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Method)]
    public sealed class QModPatchAttribute : Attribute { }
}

/// <summary>
/// New game builds removed the synchronous CraftData.GetPrefabForTechType.
/// A synchronous lookup through the prefab database keeps the old call sites working.
/// </summary>
public static class FCSCompat
{
    public static GameObject GetPrefabForTechType(TechType techType, bool verbose = false)
    {
        GameObject registered = FcsPrefabRegistry.Create(techType);
        if (registered != null) return registered;

        try
        {
            string classId = CraftData.GetClassIdForTechType(techType);
            if (!string.IsNullOrEmpty(classId))
            {
                GameObject byClassId = FcsPrefabRegistry.Create(classId);
                if (byClassId != null) return byClassId;
            }
            if (string.IsNullOrEmpty(classId)) return null;

            object request = UWE.PrefabDatabase.GetPrefabAsync(classId);
            if (request == null) return null;
            var method = request.GetType().GetMethod("TryGetPrefab");
            if (method == null) return null;
            object[] args = { null };
            bool ok = (bool)method.Invoke(request, args);
            return ok ? args[0] as GameObject : null;
        }
        catch
        {
            return null;
        }
    }
}

internal static class SmlConvert
{
    internal static Nautilus.Crafting.RecipeData ToNautilus(SMLHelper.V2.Crafting.TechData data)
    {
        if (data == null) return null;
        var result = new Nautilus.Crafting.RecipeData { craftAmount = data.craftAmount };
        foreach (var ingredient in data.Ingredients)
        {
            result.Ingredients.Add(ingredient);
        }
        return result;
    }

    internal static SMLHelper.V2.Crafting.TechData FromNautilus(Nautilus.Crafting.RecipeData data)
    {
        if (data == null) return null;
        var result = new SMLHelper.V2.Crafting.TechData { craftAmount = data.craftAmount };
        foreach (var ingredient in data.Ingredients)
        {
            result.Ingredients.Add(ingredient);
        }
        return result;
    }
}
