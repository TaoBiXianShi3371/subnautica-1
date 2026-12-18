using System;
using System.Collections.Generic;
using HarmonyLib;
using Ramune.SeaglideUpgrades.Prefabs.Deployables;

namespace Ramune.SeaglideUpgrades.Patches;

[HarmonyPatch(typeof(PlayerTool))]
public static class PlayerToolPatch
{
	public static Dictionary<TechType, Action<float>> ModdedSeaglideTechTypes;

	[HarmonyPatch("animToolName", MethodType.Getter)]
	[HarmonyPostfix]
	public static void Postfix(PlayerTool __instance, ref string __result)
	{
		Pickupable pickupable = __instance.pickupable;
		TechType techType = pickupable != null ? pickupable.GetTechType() : TechType.None;
		if (ModdedSeaglideTechTypes.ContainsKey(techType))
		{
			__result = "seaglide";
		}
	}

	static PlayerToolPatch()
	{
		Dictionary<TechType, Action<float>> handlers = new Dictionary<TechType, Action<float>>
		{
			{
				TechType.Seaglide,
				delegate(float multiplier)
				{
					SeaglideUpgrades.SetSeaglideSpeed(SeaglideUpgrades.config.vanillaSpeed, SeaglideUpgrades.config.vanillaAcceleration, SeaglideUpgrades.config.vanillaMultiplier * multiplier);
				}
			},
			{
				SeaglideMK1.Prefab.Info.TechType,
				delegate(float multiplier)
				{
					SeaglideUpgrades.SetSeaglideSpeed(42f, 42f, SeaglideUpgrades.config.speedmk1 * multiplier);
				}
			},
			{
				SeaglideMK2.Prefab.Info.TechType,
				delegate(float multiplier)
				{
					SeaglideUpgrades.SetSeaglideSpeed(50f, 50f, SeaglideUpgrades.config.speedmk2 * multiplier);
				}
			},
			{
				SeaglideMK3.Prefab.Info.TechType,
				delegate(float multiplier)
				{
					SeaglideUpgrades.SetSeaglideSpeed(58f, 58f, SeaglideUpgrades.config.speedmk3 * multiplier);
				}
			}
		};
		ModdedSeaglideTechTypes = handlers;
	}
}
