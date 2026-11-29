using System.Collections.Generic;
using System.Reflection;
using BepInEx.Configuration;
using ECCLibrary;
using Nautilus.Assets;
using Nautilus.Handlers;
using Nautilus.Options;

namespace DeExtinction;

public static class CreatureSpawnsToggler
{
    private const string Tooltip =
        "Only prevents new spawns of creatures. A restart is required after changing this option.";

    /// <summary>
    /// Percentage applied to every egg's spawn probability. 100 leaves the mod as designed; lower
    /// values thin out the egg clutches, 0 removes them entirely.
    /// </summary>
    public static ConfigEntry<int> EggSpawnMultiplier;

    private static Dictionary<TechType, SpawnableItem> _itemsByTechType;

    /// <summary>Falls back to the English text when the language is not loaded yet or has no entry.</summary>
    private static string Translate(string key) => Language.main != null ? Language.main.Get(key) : key;

    public static void CreateModOptions(ConfigFile config)
    {
        ModOptions options = new CreatureSpawnsOptions();

        EggSpawnMultiplier = config.Bind("Spawns", "EggSpawnMultiplier", 100,
            new ConfigDescription("Percentage applied to every egg's spawn chance. 100 = as designed, 50 = half as many eggs, 0 = no eggs.",
                new AcceptableValueRange<int>(0, 300)));
        var eggOption = ModSliderOption.Create("EggSpawnMultiplier", Translate("Egg spawn rate (%)"),
            0f, 300f, EggSpawnMultiplier.Value, 100f, "{0:F0}", 1f,
            Translate("Percentage applied to every egg's spawn chance. 100 = as designed, 50 = half as many eggs, 0 = no eggs."));
        eggOption.OnChanged += (_, args) => EggSpawnMultiplier.Value = (int)args.Value;
        options.AddItem(eggOption);

        foreach (var item in _itemsByTechType)
        {
            string id = item.Key.ToString();
            string name = Translate(id);

            var configEntry = config.Bind("Spawns", id, true, new ConfigDescription(name));
            bool isSpawningEnabled = configEntry.Value;

            var option = ModToggleOption.Create(id, name, isSpawningEnabled, Translate(Tooltip));
            option.OnChanged += (_, args) =>
            {
                configEntry.Value = args.Value;
                ErrorMessage.AddMessage($"<color=#FFA000>{Translate("Restart required for settings changes to apply")}</color>");
            };
            item.Value.SpawningEnabled = isSpawningEnabled;
            options.AddItem(option);
        }

        OptionsPanelHandler.RegisterModOptions(options);
    }

    public static void CollectCreatures()
    {
        _itemsByTechType = new Dictionary<TechType, SpawnableItem>();
        var properties = typeof(CreaturePrefabManager).GetProperties(BindingFlags.Static | BindingFlags.Public | BindingFlags.GetProperty);
        foreach (var property in properties)
        {
            PrefabInfo prefabInfo = default;
            if (property.PropertyType == typeof(PrefabInfo))
            {
                prefabInfo = (PrefabInfo)property.GetValue(null);
            }
            else if (property.PropertyType.IsSubclassOf(typeof(CreatureAsset)))
            {
                var asset = (CreatureAsset)property.GetValue(null);
                prefabInfo = asset.PrefabInfo;
            }

            if (prefabInfo.TechType == TechType.None || string.IsNullOrEmpty(prefabInfo.ClassID))
                continue;

            // SnowThalassacean is an unfinished creature: registered for spawning by console only, with
            // no egg, no loot distribution and no coordinated spawn, so a toggle for it would do
            // nothing. Upstream shipped it with "???" as its name, which showed up as such on the
            // options screen.
            if (prefabInfo.ClassID == "SnowThalassacean")
                continue;

            _itemsByTechType.Add(prefabInfo.TechType, new SpawnableItem());
        }
    }

    public static bool GetCanSpawn(PrefabInfo info)
    {
        if (_itemsByTechType.TryGetValue(info.TechType, out SpawnableItem item))
        {
            return item.SpawningEnabled;
        }
        Plugin.Logger.LogWarning($"PrefabInfo {info} not found in toggleable creature spawn options");
        return true;
    }

    private class SpawnableItem
    {
        public bool SpawningEnabled { get; set; }
    }
}
