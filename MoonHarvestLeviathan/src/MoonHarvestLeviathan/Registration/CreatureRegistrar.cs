using ECCLibrary;
using MoonHarvestLeviathan.Assets;
using MoonHarvestLeviathan.Configuration;
using MoonHarvestLeviathan.Creatures;
using MoonHarvestLeviathan.Localization;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using UnityEngine;

namespace MoonHarvestLeviathan.Registration;

internal sealed class CreatureRegistrar
{
    private static readonly SpawnLocation DunesSpawn = new SpawnLocation(new Vector3(-1450f, -300f, 650f), new Vector3(0f, 210f, 0f));

    private readonly AssetBundleProvider assets;

    private readonly CreatureSettings settings;

    public CreatureRegistrar(AssetBundleProvider assets, CreatureSettings settings)
    {
        this.assets = assets;
        this.settings = settings;
    }

    public CreatureAsset Register()
    {
        PrefabInfo prefabInfo = PrefabInfo.WithTechType(
            PluginInfo.ClassId,
            LocalizationRegistrar.GetEnglish("MoonHarvestLeviathan"),
            LocalizationRegistrar.GetEnglish("Tooltip_MoonHarvestLeviathan"),
            "English",
            false,
            typeof(Plugin).Assembly);
        MoonHarvestLeviathanAsset moonHarvestLeviathanAsset = new MoonHarvestLeviathanAsset(prefabInfo.WithIcon(assets.GetIcon()), assets, settings);
        if (settings.EnableNaturalSpawn)
        {
            moonHarvestLeviathanAsset.CustomPrefab.SetSpawns(DunesSpawn);
        }
        moonHarvestLeviathanAsset.Register();
        return moonHarvestLeviathanAsset;
    }
}
