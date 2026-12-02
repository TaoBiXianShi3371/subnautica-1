using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Bootstrap;
using HarmonyLib;
using Nautilus.Assets;
using UnityEngine;

namespace MoreModifiedItems.DeathrunRemade;

internal static class DeathrunCompat
{
	private static bool _deathrunCheck;

	private static bool _deathrunVersionCheck;

	private static bool _deathrunCheckFailed;

	private static FieldInfo _nextUpdate;

	private static FieldInfo _equipment;

	private static MethodInfo UpdatePhotoSynthesisTank;

	private static MethodInfo UpdateChemosynthesisTank;

	private static PluginInfo DeathrunPlugin { get; set; }

	private static Type DeathrunAPI { get; set; }

	private static MethodInfo AddSuitCrushDepth { get; set; }

	private static MethodInfo AddNitrogenModifier { get; set; }

	public static Type DeathrunTank { get; private set; }

	public static bool DeathrunLoaded()
	{
		if (_deathrunCheck)
		{
			return DeathrunPlugin != null;
		}
		_deathrunCheck = true;
		if (!Chainloader.PluginInfos.TryGetValue("com.github.tinyhoot.DeathrunRemade", out var value))
		{
			return false;
		}
		DeathrunPlugin = value;
		return true;
	}

	public static bool VersionCheck()
	{
		if (_deathrunVersionCheck)
		{
			return !_deathrunCheckFailed;
		}
		_deathrunVersionCheck = true;
		if (!DeathrunLoaded())
		{
			Plugin.Log.LogDebug("Deathrun not loaded");
			_deathrunCheckFailed = true;
			return false;
		}
		if (DeathrunPlugin.Metadata.Version < Version.Parse("0.1.5"))
		{
			Plugin.Log.LogWarning("Deathrun version below 0.1.5 detected. Nitrogen Modifier API was implimented in 0.1.5. Please update your Deathrun Remade");
			_deathrunCheckFailed = true;
			return false;
		}
		DeathrunAPI = AccessTools.TypeByName("DeathrunRemade.DeathrunAPI");
		if (DeathrunAPI == null)
		{
			Plugin.Log.LogWarning("DeathrunAPI not found");
			_deathrunCheckFailed = true;
			return false;
		}
		AddSuitCrushDepth = DeathrunAPI.GetMethod("AddSuitCrushDepth", new Type[2]
		{
			typeof(TechType),
			typeof(IEnumerable<float>)
		});
		if (AddSuitCrushDepth == null)
		{
			Plugin.Log.LogWarning("AddSuitCrushDepth not found");
			_deathrunCheckFailed = true;
			return false;
		}
		AddNitrogenModifier = DeathrunAPI?.GetMethod("AddNitrogenModifier", new Type[2]
		{
			typeof(TechType),
			typeof(IEnumerable<float>)
		});
		if (AddNitrogenModifier == null)
		{
			Plugin.Log.LogWarning("AddNitrogenModifier not found");
			_deathrunCheckFailed = true;
			return false;
		}
		return true;
	}

	public static void AddSuitCrushDepthMethod(TechType techType, IEnumerable<float> depths)
	{
		if (VersionCheck())
		{
			Plugin.Log.LogDebug($"Adding crush depths for {techType}");
			AddSuitCrushDepth.Invoke(null, new object[2] { techType, depths });
		}
	}

	public static void AddNitrogenModifierMethod(TechType techType, IEnumerable<float> nitrogen)
	{
		if (VersionCheck())
		{
			Plugin.Log.LogDebug($"Adding nitrogen modifiers for {techType}");
			AddNitrogenModifier.Invoke(null, new object[2] { techType, nitrogen });
		}
	}

	public static void PatchDeathrunTank()
	{
		if (!DeathrunLoaded())
		{
			return;
		}
		DeathrunTank = AccessTools.TypeByName("DeathrunRemade.Components.DeathrunTank");
		if (DeathrunTank == null)
		{
			Plugin.Log.LogError("Failed to load DeathrunRemade.Components.DeathrunTank");
			return;
		}
		_nextUpdate = AccessTools.Field(DeathrunTank, "_nextUpdate");
		if (_nextUpdate == null)
		{
			Plugin.Log.LogError("Failed to load DeathrunRemade.Components.DeathrunTank._nextUpdate");
			return;
		}
		_equipment = AccessTools.Field(DeathrunTank, "_equipment");
		if (_equipment == null)
		{
			Plugin.Log.LogError("Failed to load DeathrunRemade.Components.DeathrunTank._equipment");
			return;
		}
		MethodInfo methodInfo = AccessTools.Method(DeathrunTank, "Update", (Type[])null, (Type[])null);
		if (methodInfo == null)
		{
			Plugin.Log.LogError("Failed to load DeathrunRemade.Components.DeathrunTank.Update");
			return;
		}
		UpdatePhotoSynthesisTank = AccessTools.Method(DeathrunTank, "UpdatePhotoSynthesisTank", (Type[])null, (Type[])null);
		if (UpdatePhotoSynthesisTank == null)
		{
			Plugin.Log.LogError("Failed to load DeathrunRemade.Components.DeathrunTank.UpdatePhotoSynthesisTank");
			return;
		}
		UpdateChemosynthesisTank = AccessTools.Method(DeathrunTank, "UpdateChemosynthesisTank", (Type[])null, (Type[])null);
		if (UpdateChemosynthesisTank == null)
		{
			Plugin.Log.LogError("Failed to load DeathrunRemade.Components.DeathrunTank.UpdateChemosynthesisTank");
			return;
		}
		HarmonyMethod val = new HarmonyMethod(typeof(DeathrunCompat).GetMethod("UpdateDeathrunTank", BindingFlags.Static | BindingFlags.Public));
		Plugin.harmony.Patch((MethodBase)methodInfo, val, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
	}

	public static void UpdateDeathrunTank(object __instance)
	{
		float num = (float)_nextUpdate.GetValue(__instance);
		if (Time.time < num)
		{
			return;
		}
		Equipment val = (Equipment)_equipment.GetValue(__instance);
		InventoryItem itemInSlot = val.GetItemInSlot("Tank");
		if (itemInSlot == null)
		{
			return;
		}
		Pickupable item = itemInSlot.item;
		if (item == null)
		{
			return;
		}
		PrefabIdentifier component = item.GetComponent<PrefabIdentifier>();
		if (component == null)
		{
			return;
		}
		string classId = ((UniqueIdentifier)component).ClassId;
		PrefabInfo info = LightweightUltraHighCapacityPhotosynthesisTank.Instance.Info;
		if (classId == info.ClassID)
		{
			UpdatePhotoSynthesisTank.Invoke(__instance, null);
			UpdatePhotoSynthesisTank.Invoke(__instance, null);
			UpdatePhotoSynthesisTank.Invoke(__instance, null);
			return;
		}
		string classId2 = ((UniqueIdentifier)component).ClassId;
		info = LightweightUltraHighCapacityChemosynthesisTank.Instance.Info;
		if (classId2 == info.ClassID)
		{
			UpdateChemosynthesisTank.Invoke(__instance, null);
			UpdateChemosynthesisTank.Invoke(__instance, null);
			UpdateChemosynthesisTank.Invoke(__instance, null);
		}
	}
}
