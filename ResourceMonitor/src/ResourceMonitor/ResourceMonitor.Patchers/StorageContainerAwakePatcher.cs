using System.Collections.Generic;
using HarmonyLib;
using ResourceMonitor.Components;
using UnityEngine;

namespace ResourceMonitor.Patchers;

[HarmonyPatch(typeof(StorageContainer))]
[HarmonyPatch("Awake")]
public class StorageContainerAwakePatcher
{
	private static readonly List<ResourceMonitorLogic> registeredResourceMonitors = new List<ResourceMonitorLogic>();

	[HarmonyPostfix]
	public static void Postfix(StorageContainer __instance)
	{
		if ((Object)(object)__instance == (Object)null)
		{
			return;
		}
		foreach (ResourceMonitorLogic registeredResourceMonitor in registeredResourceMonitors)
		{
			registeredResourceMonitor.AlertNewStorageContainerPlaced(__instance);
		}
	}

	public static void RegisterForNewStorageContainerUpdates(ResourceMonitorLogic resourceMonitor)
	{
		registeredResourceMonitors.Add(resourceMonitor);
	}

	public static void ClearRegisteredResourceMonitors()
	{
		registeredResourceMonitors.Clear();
	}
}
