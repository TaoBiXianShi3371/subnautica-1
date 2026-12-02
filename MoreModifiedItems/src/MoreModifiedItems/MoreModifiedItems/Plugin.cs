using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Logging;
using HarmonyLib;
using MoreModifiedItems.BasicEquipment;
using MoreModifiedItems.DeathrunRemade;
using MoreModifiedItems.Patchers;
using MoreModifiedItems.WarpStabilizationSuit;
using Nautilus.Handlers;

namespace MoreModifiedItems;

[BepInPlugin("MoreModifiedItems", "More Modified Items", "2.0.5.1")]
[BepInDependency("com.snmodding.nautilus", "1.0.0.47")]
[BepInDependency("com.github.tinyhoot.DeathrunRemade", BepInDependency.DependencyFlags.SoftDependency)]
[BepInDependency("Indigocoder.WarpStabilizationSuit", BepInDependency.DependencyFlags.SoftDependency)]
[BepInIncompatibility("com.ahk1221.smlhelper")]
[BepInProcess("Subnautica.exe")]
public class Plugin : BaseUnityPlugin
{
	public static ManualLogSource Log { get; private set; }

	internal static Harmony harmony { get; private set; } = new Harmony("MoreModifiedItems");


	private void Awake()
	{
		Log = Logger;
		Logger.LogInfo("Beginning Registration");
		Localization.Register(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location));
		ScubaManifold.CreateAndRegister();
		TechType val = default(TechType);
		if (Chainloader.PluginInfos.ContainsKey("com.github.tinyhoot.DeathrunRemade") && TechTypeExtensions.FromString("deathrunremade_photosynthesistanksmall", out val, true))
		{
			CraftTreeHandler.RemoveNode(CraftTree.Type.Workbench, new string[2]
			{
				"deathrunremade_specialtanks",
				val.ToString()
			});
			CraftTreeHandler.AddCraftingNode(CraftTree.Type.Fabricator, val, new string[2] { "Personal", "Equipment" });
		}
		CraftTreeHandler.AddTabNode(CraftTree.Type.Workbench, "TankMenu", "Air Tank Upgrades", SpriteManager.Get(TechType.HighCapacityTank));
		LightweightUltraHighCapacityTank.CreateAndRegister();
		LightweightUltraHighCapacityPhotosynthesisTank.CreateAndRegister();
		LightweightUltraHighCapacityChemosynthesisTank.CreateAndRegister();
		CraftTreeHandler.AddTabNode(CraftTree.Type.Workbench, "FinsMenu", "Diving Fin Upgrades", SpriteManager.Get(TechType.UltraGlideFins));
		UltraGlideSwimChargeFins.CreateAndRegister();
		CraftTreeHandler.AddTabNode(CraftTree.Type.Workbench, "BodyMenu", "Suit Upgrades", SpriteManager.Get(TechType.WaterFiltrationSuit));
		DeathrunCompat.AddSuitCrushDepthMethod(TechType.WaterFiltrationSuit, new float[2] { 500f, 500f });
		DeathrunCompat.AddNitrogenModifierMethod(TechType.ReinforcedDiveSuit, new float[2] { 0.25f, 0.2f });
		EnhancedStillsuit.CreateAndRegister();
		ReinforcedEnhancedStillsuit.CreateAndRegister();
		ReinforcedStillsuitMK2.CreateAndRegister();
		ReinforcedStillsuitMK3.CreateAndRegister();
		Logger.LogInfo("Completed Registration");
		Logger.LogInfo("Beginning Patching");
		harmony.PatchAll(typeof(EquipmentPatcher));
		Logger.LogInfo("Patched EquipmentPatcher");
		harmony.PatchAll(typeof(PlayerPatcher));
		Logger.LogInfo("Patched PlayerPatcher");
		harmony.PatchAll(typeof(StillsuitPatcher));
		Logger.LogInfo("Patched StillsuitPatcher");
		harmony.PatchAll(typeof(UnderwaterMotorPatcher));
		Logger.LogInfo("Patched UnderwaterMotorPatcher");
		harmony.PatchAll(typeof(UpdateSwimChargePatcher));
		Logger.LogInfo("Patched UpdateSwimChargePatcher");
		Logger.LogInfo("Completed Patched");
		Logger.LogInfo("Beginning DeathrunRemade Compatibility Patching");
		DeathrunCompat.PatchDeathrunTank();
		Logger.LogInfo("Completed DeathrunRemade Compatibility Patching");
		Logger.LogInfo("Beginning WarpStabilizationSuit Compatibility Patching");
		WSSCompat.Patch();
		Logger.LogInfo("Completed WarpStabilizationSuit Compatibility Patching");
	}
}
