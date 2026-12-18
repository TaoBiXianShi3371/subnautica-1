using HarmonyLib;
using UnityEngine;

namespace DaftAppleGames.MoreAquariums.Patches;

[HarmonyPatch(typeof(Aquarium))]
internal class AquariumPatches
{
	[HarmonyPatch("OnEnable")]
	[HarmonyPrefix]
	private static bool OnEnable_Prefix(Aquarium __instance)
	{
		if ((__instance.storageContainer != null))
		{
			return true;
		}
		return false;
	}

	[HarmonyPatch("Start")]
	[HarmonyPostfix]
	private static void Start_Postfix(Aquarium __instance)
	{
		if (!MoreAquariumsPlugin.ConfigFile.BubbleAudioEnabled)
		{
			return;
		}
		if ((__instance.GetComponent<CustomAquarium>() != null))
		{
			return;
		}
		Transform val = __instance.gameObject.transform.Find("Bubbles");
		if ((val != null))
		{
			AquariumConfigurator.AddCustomEmitter(val.gameObject);
		}
	}

	[HarmonyPatch("AddItem")]
	[HarmonyPostfix]
	private static void AddItem_Postfix(Aquarium __instance, InventoryItem item)
	{
		FishManager component = __instance.GetComponent<FishManager>();
		if ((component != null))
		{
			object trackByItem = AquariumAccess.GetTrackByItem(__instance, item.item.gameObject);
			if (trackByItem != null)
			{
				component.AddFish(trackByItem);
			}
		}
	}

	[HarmonyPatch("RemoveItem")]
	[HarmonyPrefix]
	private static void RemoveItem_Prefix(Aquarium __instance, InventoryItem item, out object __state)
	{
		if (!(__instance.GetComponent<FishManager>() != null))
		{
			__state = null;
		}
		else
		{
			__state = AquariumAccess.GetTrackByItem(__instance, item.item.gameObject);
		}
	}

	[HarmonyPatch("RemoveItem")]
	[HarmonyPostfix]
	private static void RemoveItem_Postfix(Aquarium __instance, object __state)
	{
		FishManager component = __instance.GetComponent<FishManager>();
		if ((component != null) && __state != null)
		{
			component.RemoveFish(__state);
		}
	}
}
