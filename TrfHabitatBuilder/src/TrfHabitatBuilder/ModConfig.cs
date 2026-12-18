using System;
using System.Collections.Generic;
using BepInEx.Configuration;
using Nautilus.Handlers;

namespace TrfHabitatBuilder;

/// <summary>
/// BepInEx configuration entries (replaces the upstream config.json / Common.Configuration.Config).
/// Nested upstream lists are stored as comma-separated strings.
/// </summary>
internal static class ModConfig
{
    public const string Section = "Habitat Builder";

    private const string DefaultLockedTabsTrfBuilder = "3,4";
    private const string DefaultLockedTabsVanillaBuilder = "0";
    private const string DefaultLockedBlueprintsVanillaBuilder =
        "ThermalPlant,BaseFiltrationMachine,BaseBioReactor,BaseNuclearReactor,BaseWaterPark";

    public static ConfigEntry<bool> BigInInventory { get; private set; }
    public static ConfigEntry<bool> RemoveVanillaBuilder { get; private set; }
    public static ConfigEntry<bool> SlowLoopAnim { get; private set; }
    public static ConfigEntry<float> PowerConsumption { get; private set; }
    public static ConfigEntry<bool> LimitBlueprints { get; private set; }
    public static ConfigEntry<bool> TabLockFix { get; private set; }
    public static ConfigEntry<string> LockedTabsTrfBuilder { get; private set; }
    public static ConfigEntry<string> LockedTabsVanillaBuilder { get; private set; }
    public static ConfigEntry<string> LockedBlueprintsTrfBuilder { get; private set; }
    public static ConfigEntry<string> LockedBlueprintsVanillaBuilder { get; private set; }

    private static List<int> lockedTabsTrfBuilder = new List<int>();
    private static List<int> lockedTabsVanillaBuilder = new List<int>();
    private static List<TechType> lockedBlueprintsTrfBuilder = new List<TechType>();
    private static List<TechType> lockedBlueprintsVanillaBuilder = new List<TechType>();

    public static void Init(ConfigFile config)
    {
        BigInInventory = config.Bind(Section, "bigInInventory", false,
            "If true, the new builder takes 2x2 slots in the inventory (requires restart).");
        RemoveVanillaBuilder = config.Bind(Section, "removeVanillaBuilder", false,
            "Hide the vanilla Habitat Builder from crafting menus; already crafted builders are not removed (requires restart).");
        SlowLoopAnim = config.Bind(Section, "slowLoopAnim", false,
            "Slows down the builder's rotation loop animation.");
        PowerConsumption = config.Bind(Section, "powerConsumption", 0.5f,
            new ConfigDescription("Power consumed per second while constructing or deconstructing (vanilla: 0.5).",
                new AcceptableValueRange<float>(0f, 5f)));
        LimitBlueprints = config.Bind(Section, "limitBlueprints", false,
            "Use lockedTabs* and lockedBlueprints* settings to limit tabs and blueprints for each builder.");
        TabLockFix = config.Bind(Section, "tabLockFix", true,
            "Prevent switching to locked tabs with hotkeys or gamepad buttons (requires limitBlueprints).");
        LockedTabsTrfBuilder = config.Bind(Section, "lockedTabsTrfBuilder", DefaultLockedTabsTrfBuilder,
            "Locked builder menu tab indexes for the new builder: 0 = Base Pieces, 1 = Exterior Modules, 2 = Interior Pieces, 3 = Interior Modules, 4 = Miscellaneous (comma-separated).");
        LockedTabsVanillaBuilder = config.Bind(Section, "lockedTabsVanillaBuilder", DefaultLockedTabsVanillaBuilder,
            "Locked builder menu tab indexes for the vanilla builder (comma-separated, same indexes as lockedTabsTrfBuilder).");
        LockedBlueprintsTrfBuilder = config.Bind(Section, "lockedBlueprintsTrfBuilder", string.Empty,
            "Locked blueprint TechTypes for the new builder (comma-separated TechType names, e.g. ThermalPlant,BaseWaterPark).");
        LockedBlueprintsVanillaBuilder = config.Bind(Section, "lockedBlueprintsVanillaBuilder", DefaultLockedBlueprintsVanillaBuilder,
            "Locked blueprint TechTypes for the vanilla builder (comma-separated TechType names).");

        ReloadLists();
        ValidateLists();

        LimitBlueprints.SettingChanged += onLimitBlueprintsChanged;
        TabLockFix.SettingChanged += onLimitBlueprintsChanged;
        LockedTabsTrfBuilder.SettingChanged += onLockedListChanged;
        LockedTabsVanillaBuilder.SettingChanged += onLockedListChanged;
        LockedBlueprintsTrfBuilder.SettingChanged += onLockedListChanged;
        LockedBlueprintsVanillaBuilder.SettingChanged += onLockedListChanged;
    }

    public static List<int> GetLockedTabs(TechType builderType)
    {
        return builderType == TechType.Builder ? lockedTabsVanillaBuilder : lockedTabsTrfBuilder;
    }

    public static List<TechType> GetLockedBlueprints(TechType builderType)
    {
        return builderType == TechType.Builder ? lockedBlueprintsVanillaBuilder : lockedBlueprintsTrfBuilder;
    }

    private static void onLimitBlueprintsChanged(object sender, EventArgs e)
    {
        UpdateBuilderPanel.Refresh();
    }

    private static void onLockedListChanged(object sender, EventArgs e)
    {
        ReloadLists();
        ValidateLists();
        UpdateBuilderPanel.Refresh();
    }

    private static void ReloadLists()
    {
        lockedTabsTrfBuilder = parseTabs(LockedTabsTrfBuilder.Value);
        lockedTabsVanillaBuilder = parseTabs(LockedTabsVanillaBuilder.Value);
        lockedBlueprintsTrfBuilder = parseTechTypes(LockedBlueprintsTrfBuilder.Value);
        lockedBlueprintsVanillaBuilder = parseTechTypes(LockedBlueprintsVanillaBuilder.Value);
    }

    private static void ValidateLists()
    {
        // Upstream disabled blueprint limiting if one of the builders had every tab locked.
        if ((lockedTabsTrfBuilder.Count >= 5 || lockedTabsVanillaBuilder.Count >= 5) && LimitBlueprints.Value)
        {
            LimitBlueprints.Value = false;
            Main.Log?.LogWarning("All builder menu tabs are locked for a builder; limitBlueprints has been disabled.");
        }
    }

    private static List<int> parseTabs(string value)
    {
        List<int> result = new List<int>();
        if (string.IsNullOrEmpty(value))
        {
            return result;
        }

        string[] parts = value.Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string part in parts)
        {
            if (int.TryParse(part.Trim(), out int index) && index >= 0 && index < 5 && !result.Contains(index))
            {
                result.Add(index);
            }
        }
        return result;
    }

    private static List<TechType> parseTechTypes(string value)
    {
        List<TechType> result = new List<TechType>();
        if (string.IsNullOrEmpty(value))
        {
            return result;
        }

        string[] parts = value.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string part in parts)
        {
            string name = part.Trim();
            if (name.Length == 0)
            {
                continue;
            }

            TechType techType;
            if (TechTypeExtensions.FromString(name, out techType, true) ||
                EnumHandler.TryGetValue(name, out techType))
            {
                if (techType != TechType.None && !result.Contains(techType))
                {
                    result.Add(techType);
                }
            }
            else
            {
                Main.Log?.LogWarning($"Unknown TechType '{name}' in lockedBlueprints settings; skipped.");
            }
        }
        return result;
    }
}
