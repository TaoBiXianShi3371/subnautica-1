using Nautilus.Json;
using Nautilus.Options.Attributes;
using Ramune.SeaglideUpgrades.Monos;
using Ramune.SeaglideUpgrades.Patches;
using Ramune.SeaglideUpgrades.Prefabs.Deployables;
using UnityEngine;

namespace Ramune.SeaglideUpgrades;

[Menu("SeaglideUpgrades")]
public class Config : ConfigFile
{
	[Toggle("<color=#ffc600>Configuration:</color> <alpha=#00>---------------------------------------------------------------------------------------------------</alpha>")]
	public bool DividerCfg = false;

	[Choice(" • Specular Texture", new string[] { "Vanilla", "Modded" })]
	public int specTexChoice = 1;

	[Slider(" • <color=#37B8FD>MK1</color> Speed Multiplier", Format = "{0:F1}x", DefaultValue = 1f, Min = 0.1f, Max = 5f, Step = 0.1f, Tooltip = "Changes are applied immediately.")]
	[OnChange("OnChangeSpeedMK1")]
	public float speedmk1 = 1f;

	[Slider(" • <color=#C6FF53>MK2</color> Speed Multiplier", Format = "{0:F1}x", DefaultValue = 1f, Min = 0.1f, Max = 5f, Step = 0.1f, Tooltip = "Changes are applied immediately.")]
	[OnChange("OnChangeSpeedMK2")]
	public float speedmk2 = 1f;

	[Slider(" • <color=#FE6A4D>MK3</color> Speed Multiplier", Format = "{0:F1}x", DefaultValue = 1f, Min = 0.1f, Max = 5f, Step = 0.1f, Tooltip = "Changes are applied immediately.")]
	[OnChange("OnChangeSpeedMK3")]
	public float speedmk3 = 1f;

	[Toggle("<color=#ffc600>Vanilla Seaglide:</color> <alpha=#00>---------------------------------------------------------------------------------------------------</alpha>")]
	public bool boolVanilla = true;

	[Slider(" • Seaglide Speed", Format = "{0:F2}", DefaultValue = 25f, Min = 0.1f, Max = 100f, Step = 0.01f, Tooltip = "Changes are applied immediately. This setting affects ONLY the vanilla Seaglide.")]
	[OnChange("OnChangeSpeedVanilla")]
	public float vanillaSpeed = 25f;

	[Slider(" • Seaglide Acceleration", Format = "{0:F2}", DefaultValue = 36.56f, Min = 0.1f, Max = 100f, Step = 0.01f, Tooltip = "Changes are applied immediately. This setting affects ONLY the vanilla Seaglide.")]
	[OnChange("OnChangeSpeedVanilla")]
	public float vanillaAcceleration = 36.56f;

	[Slider(" • Seaglide Speed Multiplier", Format = "{0:F1}x", DefaultValue = 1f, Min = 0.1f, Max = 5f, Step = 0.1f, Tooltip = "Changes are applied immediately.")]
	[OnChange("OnChangeSpeedVanilla")]
	public float vanillaMultiplier = 1f;

	[Toggle("<color=#ffc600>Seaglide <color=#37B8FD>MK1</color>:</color> <alpha=#00>---------------------------------------------------------------------------------------------------</alpha>")]
	public bool boolmk1 = true;

	[Slider(" • <color=#37B8FD>MK1</color> Light Red (<color=#FFDD44>R</color>)", Format = "{0:F1}", DefaultValue = 0f, Min = 0f, Max = 1f, Step = 0.1f, Tooltip = "Changes are applied immediately.")]
	[OnChange("OnChangeMK1")]
	public float redmk1 = 0f;

	[Slider(" • <color=#37B8FD>MK1</color> Light Green (<color=#FFDD44>G</color>)", Format = "{0:F1}", DefaultValue = 0.6f, Min = 0f, Max = 1f, Step = 0.1f, Tooltip = "Changes are applied immediately.")]
	[OnChange("OnChangeMK1")]
	public float greenmk1 = 0.6f;

	[Slider(" • <color=#37B8FD>MK1</color> Light Blue (<color=#FFDD44>B</color>)", Format = "{0:F1}", DefaultValue = 0.8f, Min = 0f, Max = 1f, Step = 0.1f, Tooltip = "Changes are applied immediately.")]
	[OnChange("OnChangeMK1")]
	public float bluemk1 = 0.8f;

	[Slider(" • <color=#37B8FD>MK1</color> Light Range", Format = "{0:F1}x", DefaultValue = 1f, Min = 0f, Max = 5f, Step = 0.1f, Tooltip = "Changes are applied immediately.")]
	[OnChange("OnChangeMK1")]
	public float rangemk1 = 1f;

	[Slider(" • <color=#37B8FD>MK1</color> Light Intensity", Format = "{0:F1}x", DefaultValue = 1f, Min = 0f, Max = 5f, Step = 0.1f, Tooltip = "Changes are applied immediately.")]
	[OnChange("OnChangeMK1")]
	public float intensitymk1 = 1f;

	[Slider(" • <color=#37B8FD>MK1</color> Light Cone Size", Format = "{0:F1}x", DefaultValue = 1f, Min = 0f, Max = 5f, Step = 0.1f, Tooltip = "Changes are applied immediately.")]
	[OnChange("OnChangeMK1")]
	public float conesizemk1 = 1f;

	[Toggle("<color=#ffc600>Seaglide <color=#C6FF53>MK2</color>:</color> <alpha=#00>---------------------------------------------------------------------------------------------------</alpha>")]
	public bool boolmk2 = true;

	[Slider(" • <color=#C6FF53>MK2</color> Light Red (<color=#FFDD44>R</color>)", Format = "{0:F1}", DefaultValue = 0.5f, Min = 0f, Max = 1f, Step = 0.1f, Tooltip = "Changes are applied immediately.")]
	[OnChange("OnChangeMK2")]
	public float redmk2 = 0.5f;

	[Slider(" • <color=#C6FF53>MK2</color> Light Green (<color=#FFDD44>G</color>)", Format = "{0:F1}", DefaultValue = 0.8f, Min = 0f, Max = 1f, Step = 0.1f, Tooltip = "Changes are applied immediately.")]
	[OnChange("OnChangeMK2")]
	public float greenmk2 = 0.8f;

	[Slider(" • <color=#C6FF53>MK2</color> Light Blue (<color=#FFDD44>B</color>)", Format = "{0:F1}", DefaultValue = 0.3f, Min = 0f, Max = 1f, Step = 0.1f, Tooltip = "Changes are applied immediately.")]
	[OnChange("OnChangeMK2")]
	public float bluemk2 = 0.3f;

	[Slider(" • <color=#C6FF53>MK2</color> Light Range", Format = "{0:F1}x", DefaultValue = 1f, Min = 0f, Max = 5f, Step = 0.1f, Tooltip = "Changes are applied immediately.")]
	[OnChange("OnChangeMK2")]
	public float rangemk2 = 1f;

	[Slider(" • <color=#C6FF53>MK2</color> Light Intensity", Format = "{0:F1}x", DefaultValue = 1f, Min = 0f, Max = 5f, Step = 0.1f, Tooltip = "Changes are applied immediately.")]
	[OnChange("OnChangeMK2")]
	public float intensitymk2 = 1f;

	[Slider(" • <color=#C6FF53>MK2</color> Light Cone Size", Format = "{0:F1}x", DefaultValue = 1f, Min = 0f, Max = 5f, Step = 0.1f, Tooltip = "Changes are applied immediately.")]
	[OnChange("OnChangeMK2")]
	public float conesizemk2 = 1f;

	[Toggle("<color=#ffc600>Seaglide <color=#FE6A4D>MK3</color>:</color> <alpha=#00>---------------------------------------------------------------------------------------------------</alpha>")]
	public bool boolmk3 = true;

	[Slider(" • <color=#FE6A4D>MK3</color> Light Red (<color=#FFDD44>R</color>)", Format = "{0:F1}", DefaultValue = 0.8f, Min = 0f, Max = 1f, Step = 0.1f, Tooltip = "Changes are applied immediately.")]
	[OnChange("OnChangeMK3")]
	public float redmk3 = 0.8f;

	[Slider(" • <color=#FE6A4D>MK3</color> Light Green (<color=#FFDD44>G</color>)", Format = "{0:F1}", DefaultValue = 0.4f, Min = 0f, Max = 1f, Step = 0.1f, Tooltip = "Changes are applied immediately.")]
	[OnChange("OnChangeMK3")]
	public float greenmk3 = 0.4f;

	[Slider(" • <color=#FE6A4D>MK3</color> Light Blue (<color=#FFDD44>B</color>)", Format = "{0:F1}", DefaultValue = 0.3f, Min = 0f, Max = 1f, Step = 0.1f, Tooltip = "Changes are applied immediately.")]
	[OnChange("OnChangeMK3")]
	public float bluemk3 = 0.3f;

	[Slider(" • <color=#FE6A4D>MK3</color> Light Range", Format = "{0:F1}x", DefaultValue = 1f, Min = 0f, Max = 5f, Step = 0.1f, Tooltip = "Changes are applied immediately.")]
	[OnChange("OnChangeMK3")]
	public float rangemk3 = 1f;

	[Slider(" • <color=#FE6A4D>MK3</color> Light Intensity", Format = "{0:F1}x", DefaultValue = 1f, Min = 0f, Max = 5f, Step = 0.1f, Tooltip = "Changes are applied immediately.")]
	[OnChange("OnChangeMK3")]
	public float intensitymk3 = 1f;

	[Slider(" • <color=#FE6A4D>MK3</color> Light Cone Size", Format = "{0:F1}x", DefaultValue = 1f, Min = 0f, Max = 5f, Step = 0.1f, Tooltip = "Changes are applied immediately.")]
	[OnChange("OnChangeMK3")]
	public float conesizemk3 = 1f;

	[Toggle("<color=#ffc600>Miscellaneous:</color> <alpha=#00>------------------------------------------------------------------------------------------------------------</alpha>")]
	public bool DividerMisc = false;

	[Toggle(" • Enable this mod", Tooltip = "Requires a restart to take effect, but allows you to disable the mod without uninstalling it")]
	public bool EnableThisMod = true;

	public static void OnChangeSpeedVanilla()
	{
		if (SeaglidePatch.ActiveSeaglideTechType == TechType.Seaglide
			&& PlayerToolPatch.ModdedSeaglideTechTypes.TryGetValue(TechType.Seaglide, out var apply))
		{
			apply(1f);
		}
	}

	public static void OnChangeSpeedMK1()
	{
		TechType techType = SeaglideMK1.Prefab.Info.TechType;
		if (SeaglidePatch.ActiveSeaglideTechType == techType
			&& PlayerToolPatch.ModdedSeaglideTechTypes.TryGetValue(techType, out var apply))
		{
			apply(1f);
		}
	}

	public static void OnChangeSpeedMK2()
	{
		TechType techType = SeaglideMK2.Prefab.Info.TechType;
		if (SeaglidePatch.ActiveSeaglideTechType == techType
			&& PlayerToolPatch.ModdedSeaglideTechTypes.TryGetValue(techType, out var apply))
		{
			apply(1f);
		}
	}

	public static void OnChangeSpeedMK3()
	{
		TechType techType = SeaglideMK3.Prefab.Info.TechType;
		if (SeaglidePatch.ActiveSeaglideTechType == techType
			&& PlayerToolPatch.ModdedSeaglideTechTypes.TryGetValue(techType, out var apply))
		{
			apply(1f);
		}
	}

	public static void OnChangeMK1()
	{
		Config c = SeaglideUpgrades.config;
		SeaglideLightControllerManager.Apply(SeaglideMK1.Prefab.Info.TechType, new Color(c.redmk1, c.greenmk1, c.bluemk1), c.rangemk1, c.intensitymk1, c.conesizemk1);
	}

	public static void OnChangeMK2()
	{
		Config c = SeaglideUpgrades.config;
		SeaglideLightControllerManager.Apply(SeaglideMK2.Prefab.Info.TechType, new Color(c.redmk2, c.greenmk2, c.bluemk2), c.rangemk2, c.intensitymk2, c.conesizemk2);
	}

	public static void OnChangeMK3()
	{
		Config c = SeaglideUpgrades.config;
		SeaglideLightControllerManager.Apply(SeaglideMK3.Prefab.Info.TechType, new Color(c.redmk3, c.greenmk3, c.bluemk3), c.rangemk3, c.intensitymk3, c.conesizemk3);
	}
}
