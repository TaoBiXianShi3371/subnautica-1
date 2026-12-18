using Nautilus.Assets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Handlers;
using Nautilus.Utility;
using UnityEngine;

namespace IceDragon.Registration;

public static class IcebergBiome
{
	public static void Register()
	{
		WaterscapeVolume.Settings settings = BiomeUtils.CreateBiomeSettings(new Vector3(10f, 5f, 4f), 1.5f, new Color(0f, 0.571f, 0.745f, 1f), 0.5f, new Color(0.099f, 0.287f, 0.396f, 1f), 0.2f, 50f, 0.8f, 1f, 1f);
		BiomeHandler.RegisterBiome("Icebergs", settings, new BiomeHandler.SkyReference("SkyMountains"));
		BiomeHandler.AddBiomeMusic("icebergs", ModAudio.BiomeMusic, FMODGameParams.InteriorState.Always);
		ConsoleCommandsHandler.AddBiomeTeleportPosition("icebergs", new Vector3(-339f, 0f, 1046f));
		RegisterAtmosphereVolume(PrefabInfo.WithTechType("IcebergsBiomeSphereVolume", false, null));
	}

	private static void RegisterAtmosphereVolume(PrefabInfo info)
	{
		CustomPrefab prefab = new CustomPrefab(info);
		AtmosphereVolumeTemplate template = new AtmosphereVolumeTemplate(info, AtmosphereVolumeTemplate.VolumeShape.Sphere, "Icebergs", 10, LargeWorldEntity.CellLevel.VeryFar);
		prefab.SetGameObject(template);
		prefab.Register();
	}
}
