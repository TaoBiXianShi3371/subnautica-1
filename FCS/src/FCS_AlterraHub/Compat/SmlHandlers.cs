using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using FMOD;
using Nautilus.Assets;
using Nautilus.Handlers;
using UnityEngine;

namespace SMLHelper.V2.Handlers
{
    public static class LanguageHandler
    {
        public static void SetLanguageLine(string lineId, string text, string language = "English")
        {
            try
            {
                Nautilus.Handlers.LanguageHandler.SetLanguageLine(lineId, text, language);
                string chinese = FcsLocalization.Translate("Chinese (Simplified)", text);
                if (!string.Equals(chinese, text, StringComparison.Ordinal))
                {
                    Nautilus.Handlers.LanguageHandler.SetLanguageLine(lineId, chinese,
                        "Chinese (Simplified)");
                }
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogWarning("[FCS] Language line failed (" + lineId + "): " + ex.Message);
            }
        }
    }

    public class CraftDataHandlerInstance
    {
        public SMLHelper.V2.Crafting.TechData GetTechData(TechType techType)
            => SmlConvert.FromNautilus(Nautilus.Handlers.CraftDataHandler.GetRecipeData(techType));
        public void AddBuildable(TechType techType) { }
    }

    public static class CraftDataHandler
    {
        public static CraftDataHandlerInstance Main { get; } = new CraftDataHandlerInstance();

        public static SMLHelper.V2.Crafting.TechData GetTechData(TechType techType) => Main.GetTechData(techType);

        public static void SetEquipmentType(TechType techType, EquipmentType equipmentType)
            => Nautilus.Handlers.CraftDataHandler.SetEquipmentType(techType, equipmentType);

        public static void SetQuickSlotType(TechType techType, QuickSlotType slotType)
            => Nautilus.Handlers.CraftDataHandler.SetQuickSlotType(techType, slotType);
    }

    public class TechTypeHandlerInstance
    {
        public TechType AddTechType(string id, string name, string description, bool unlockAtStart = false)
        {
            PrefabInfo info = PrefabInfo.WithTechType(id,
                FcsLocalization.Localize(name), FcsLocalization.Localize(description),
                "English", unlockAtStart, null);
            TechTypeHandler.Remember(id, info.TechType);
            return info.TechType;
        }
    }

    public static class TechTypeHandler
    {
        public static TechTypeHandlerInstance Main { get; } = new TechTypeHandlerInstance();
        private static readonly Dictionary<string, TechType> Known =
            new Dictionary<string, TechType>(StringComparer.OrdinalIgnoreCase);

        public static void Remember(string id, TechType techType)
        {
            if (!string.IsNullOrEmpty(id)) Known[id] = techType;
        }

        public static bool TryGetModdedTechType(string id, out TechType techType)
        {
            if (Known.TryGetValue(id, out techType)) return true;
            try
            {
                return Enum.TryParse(id, true, out techType) && techType != TechType.None;
            }
            catch
            {
                techType = TechType.None;
                return false;
            }
        }

        /// <summary>Used by patchers that gate a feature on another mod's TechType.</summary>
        public static bool ModdedTechTypeExists(string id)
        {
            return TryGetModdedTechType(id, out _);
        }
    }

    public class OptionsPanelHandlerInstance
    {
        public T RegisterModOptions<T>() where T : SMLHelper.V2.Json.ConfigFile, new() => new T();
    }

    public static class OptionsPanelHandler
    {
        public static OptionsPanelHandlerInstance Main { get; } = new OptionsPanelHandlerInstance();
    }

    public class ConsoleCommandsHandlerInstance
    {
        public void RegisterConsoleCommands(Type type)
        {
            try { Nautilus.Handlers.ConsoleCommandsHandler.RegisterConsoleCommands(type); }
            catch (Exception ex) { UnityEngine.Debug.LogWarning("[FCS] Console commands: " + ex.Message); }
        }
    }

    public static class ConsoleCommandsHandler
    {
        public static ConsoleCommandsHandlerInstance Main { get; } = new ConsoleCommandsHandlerInstance();
    }

    public static class SpriteHandler
    {
        public static void RegisterSprite(TechType techType, Sprite sprite)
            => Nautilus.Handlers.SpriteHandler.RegisterSprite(techType, sprite);

        public static void RegisterSprite(SpriteManager.Group group, string id, Sprite sprite)
            => Nautilus.Handlers.SpriteHandler.RegisterSprite(group, id, sprite);

        public static void RegisterSprite(TechType techType, string path)
            => Nautilus.Handlers.SpriteHandler.RegisterSprite(techType, path);

        public static void RegisterSprite(SpriteManager.Group group, string id, string path)
            => Nautilus.Handlers.SpriteHandler.RegisterSprite(group, id, path);
    }

    public static class PingHandler
    {
        /// <summary>
        /// Create a real custom PingType through Nautilus so the Alterra Hub
        /// station beacon is actually available in the ping manager.
        /// </summary>
        public static PingType RegisterNewPingType(string id, Sprite sprite)
        {
            try
            {
                var builder = Nautilus.Handlers.EnumHandler.AddEntry<PingType>(
                    id, Assembly.GetExecutingAssembly());
                if (builder == null) return PingType.None;
                if (sprite != null)
                {
                    try { builder.WithIcon(sprite); }
                    catch (Exception ex)
                    {
                        UnityEngine.Debug.LogWarning("[FCS] Ping icon failed (" + id + "): " + ex.Message);
                    }
                }
                PingType result = builder;
                return result;
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogWarning("[FCS] Ping type registration failed (" + id + "): " + ex.Message);
                return PingType.None;
            }
        }
    }

    public static class CoordinatedSpawnsHandler
    {
        public static void RegisterCoordinatedSpawn(SMLHelper.V2.Assets.SpawnInfo info)
        {
            try
            {
                var spawn = new Nautilus.Handlers.SpawnInfo(info.TechType, info.Position, info.Rotation);
                Nautilus.Handlers.CoordinatedSpawnsHandler.RegisterCoordinatedSpawn(spawn);
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogWarning("[FCS] Coordinated spawn unavailable: " + ex.Message);
            }
        }
    }

    public class CustomSoundHandlerInstance
    {
        public void RegisterCustomSound(string id, string path)
        {
            try
            {
                if (!File.Exists(path)) return;
                Nautilus.Handlers.CustomSoundHandler.RegisterCustomSound(id, path,
                    "bus:/master/all/SFX/backgrounds", MODE.DEFAULT);
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogWarning("[FCS] Custom sound failed (" + id + "): " + ex.Message);
            }
        }
    }

    public static class CustomSoundHandler
    {
        public static CustomSoundHandlerInstance Main { get; } = new CustomSoundHandlerInstance();
    }

    public static class PDAHandler
    {
        public static void AddCustomScannerEntry(PDAScanner.EntryData entryData)
        {
            try { Nautilus.Handlers.PDAHandler.AddCustomScannerEntry(entryData); }
            catch (Exception ex) { UnityEngine.Debug.LogWarning("[FCS] Scanner entry failed: " + ex.Message); }
        }
    }

    public static class CraftTreeHandler
    {
        // Kept as a marker: the original code reflects over this assembly looking
        // for SMLHelper.V2.Patchers.CraftTreePatcher.

        public static void AddTabNode(CraftTree.Type tree, string name, string displayName, Sprite sprite,
            params string[] steps)
        {
            try
            {
                Nautilus.Handlers.CraftTreeHandler.AddTabNode(tree, name, displayName, sprite, steps);
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogWarning("[FCS] AddTabNode failed (" + name + "): " + ex.Message);
            }
        }
    }

    public static class KnownTechHandler
    {
        public static void SetAnalysisTechEntry(TechType techTypeToBeAnalysed, IEnumerable<TechType> techTypesToUnlock)
        {
            try
            {
                Nautilus.Handlers.KnownTechHandler.SetAnalysisTechEntry(techTypeToBeAnalysed, techTypesToUnlock);
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogWarning("[FCS] SetAnalysisTechEntry failed: " + ex.Message);
            }
        }
    }

    public static class BioReactorHandler
    {
        /// <summary>
        /// The vanilla bio reactor keeps its per-item charge values in a private
        /// static dictionary; registering the custom fuel there is what the old
        /// SMLHelper handler did.
        /// </summary>
        public static void SetBioReactorCharge(TechType techType, float charge)
        {
            try
            {
                var dict = typeof(BaseBioReactor)
                    .GetField("charge", BindingFlags.Static | BindingFlags.NonPublic)
                    ?.GetValue(null) as Dictionary<TechType, float>;
                if (dict != null)
                {
                    dict[techType] = charge;
                }
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogWarning("[FCS] SetBioReactorCharge failed: " + ex.Message);
            }
        }
    }
}

namespace SMLHelper.V2.Commands
{
    public static class CommandsMarker { }
}

namespace SMLHelper.V2.Patchers
{
    /// <summary>
    /// The original Home Solutions code uses reflection to find this type and calls
    /// CraftTreePatcher.CraftTreeRoot / AddTabNode. Nautilus' CraftTreeHandler is used
    /// through the same surface to keep that reflection path alive.
    /// </summary>
    public static class CraftTreePatcher
    {
        public static object CraftTreeRoot => null;

        public static void AddTabNode(CraftTree.Type tree, string name, string displayName, Sprite sprite, params string[] steps)
        {
            try
            {
                Nautilus.Handlers.CraftTreeHandler.AddTabNode(tree, name, displayName, sprite, steps);
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogWarning("[FCS] AddTabNode failed (" + name + "): " + ex.Message);
            }
        }
    }
}
