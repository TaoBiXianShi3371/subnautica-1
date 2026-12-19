using System;
using HarmonyLib;

namespace ArmorSuit.Patches;

[HarmonyPatch(typeof(Player), "Awake")]
internal class PlayerPatch
{
	[HarmonyPostfix]
	public static void Postfix(Player __instance)
	{
		try
		{
			Radical.EnsureComponent<ArmorSuitMono>(__instance.gameObject);
		}
		catch (Exception ex)
		{
			QMod.Log?.LogError("PlayerPatch failed: " + ex);
		}
	}
}

[HarmonyPatch(typeof(Player), "Start")]
internal static class PlayerStartPatch
{
	// Runs before Player.Start caches/changes equipment models so the vanilla suit textures are
	// captured before any ArmorSuit texture is applied (same timing as SuitLib's Player.Start patch).
	[HarmonyPrefix]
	private static void Prefix(Player __instance)
	{
		try
		{
			ArmorSuitVisuals.Initialize(__instance);
		}
		catch (Exception ex)
		{
			QMod.Log?.LogWarning("Could not initialise suit visuals: " + ex.Message);
		}
	}

	[HarmonyPostfix]
	private static void Postfix(Player __instance)
	{
		try
		{
			ArmorSuitVisuals.OnEquipmentChanged(__instance);
			ArmorSuitMono mono = __instance.GetComponent<ArmorSuitMono>();
			if (mono != null)
			{
				mono.RefreshEquipped();
			}
		}
		catch (Exception ex)
		{
			QMod.Log?.LogWarning("Could not refresh suit visuals: " + ex.Message);
		}
	}
}

[HarmonyPatch(typeof(Player), "EquipmentChanged")]
internal static class PlayerEquipmentChangedPatch
{
	[HarmonyPostfix]
	private static void Postfix(Player __instance)
	{
		try
		{
			ArmorSuitVisuals.OnEquipmentChanged(__instance);
			ArmorSuitMono mono = __instance.GetComponent<ArmorSuitMono>();
			if (mono != null)
			{
				mono.RefreshEquipped();
			}
		}
		catch (Exception ex)
		{
			QMod.Log?.LogWarning("Could not update suit visuals: " + ex.Message);
		}
	}
}
