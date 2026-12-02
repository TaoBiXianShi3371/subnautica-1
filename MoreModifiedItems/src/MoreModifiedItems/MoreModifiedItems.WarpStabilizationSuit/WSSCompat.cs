using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using MoreModifiedItems.DeathrunRemade;
using MoreModifiedItems.Patchers;
using Nautilus.Assets;

namespace MoreModifiedItems.WarpStabilizationSuit;

internal static class WSSCompat
{
	internal static void Patch()
	{
		Type type = AccessTools.TypeByName("SuitLib.ModdedSuitsManager");
		if (type == null)
		{
			Plugin.Log.LogDebug("ModdedSuitsManager not found, skipping WSSCompat patch");
			return;
		}
		FieldInfo fieldInfo = AccessTools.Field(type, "moddedSuitsList");
		if (fieldInfo == null)
		{
			Plugin.Log.LogError("ModdedSuitsManager.moddedSuitsList not found, skipping WSSCompat patch");
			return;
		}
		MethodInfo methodInfo = AccessTools.Method(type, "AddModdedSuit", (Type[])null, (Type[])null);
		if (methodInfo == null)
		{
			Plugin.Log.LogError("ModdedSuitsManager.AddModdedSuit not found, skipping WSSCompat patch");
			return;
		}
		Type type2 = AccessTools.TypeByName("SuitLib.ModdedSuit");
		if (type2 == null)
		{
			Plugin.Log.LogError("ModdedSuit not found, skipping WSSCompat patch");
			return;
		}
		ConstructorInfo constructorInfo = AccessTools.FirstConstructor(type2, (Func<ConstructorInfo, bool>)((ConstructorInfo c) => c.GetParameters().Length == 7));
		if (constructorInfo == null)
		{
			Plugin.Log.LogError("ModdedSuit constructor not found, skipping WSSCompat patch");
			return;
		}
		FieldInfo fieldInfo2 = AccessTools.Field(type2, "itemTechType");
		if (fieldInfo2 == null)
		{
			Plugin.Log.LogError("ModdedSuit.itemTechType not found, skipping WSSCompat patch");
			return;
		}
		List<FieldInfo> declaredFields = AccessTools.GetDeclaredFields(type2);
		if (declaredFields == null)
		{
			Plugin.Log.LogError("ModdedSuit fieldInfos not found, skipping WSSCompat patch");
			return;
		}
		IList list = (IList)fieldInfo.GetValue(null);
		if (list == null)
		{
			Plugin.Log.LogError("ModdedSuitsManager.moddedSuitsList not found, skipping WSSCompat patch");
			return;
		}
		object obj = null;
		foreach (object item in list)
		{
			object value = fieldInfo2.GetValue(item);
			if (value.ToString() == "WarpStabilizationSuit")
			{
				obj = item;
				break;
			}
		}
		if (obj == null)
		{
			Plugin.Log.LogError("WarpStabilizationSuit not found, skipping WSSCompat patch");
			return;
		}
		StabilizedEnhancedStillsuit.CreateAndRegister();
		object obj2 = constructorInfo.Invoke(new object[7]);
		PrefabInfo info;
		TechType techType;
		foreach (FieldInfo item2 in declaredFields)
		{
			if (item2.FieldType == typeof(TechType))
			{
				ManualLogSource log = Plugin.Log;
				info = StabilizedEnhancedStillsuit.Instance.Info;
				techType = info.TechType;
				log.LogDebug(("Setting StabilizedEnhancedStillsuitModdedSuit itemTechType to " + techType.ToString()));
				info = StabilizedEnhancedStillsuit.Instance.Info;
				item2.SetValue(obj2, info.TechType);
			}
			else
			{
				item2.SetValue(obj2, item2.GetValue(obj));
			}
		}
		methodInfo.Invoke(null, new object[1] { obj2 });
		Plugin.Log.LogInfo("Registered StabilizedEnhancedStillsuit with Suitlib.");
		Plugin.harmony.PatchAll(typeof(WarpBallPatcher));
		Plugin.Log.LogInfo("Patched WarpBall");
		if (!DeathrunCompat.DeathrunLoaded() || !DeathrunCompat.VersionCheck())
		{
			Plugin.Log.LogInfo("DeathrunRemade not found or incompatible version, skipping mk2 and mk3 warp suits.");
			return;
		}
		StabilizedEnhancedStillsuitMK2.CreateAndRegister();
		object obj3 = constructorInfo.Invoke(new object[7]);
		foreach (FieldInfo item3 in declaredFields)
		{
			if (item3.FieldType == typeof(TechType))
			{
				ManualLogSource log2 = Plugin.Log;
				info = StabilizedEnhancedStillsuitMK2.Instance.Info;
				techType = info.TechType;
				log2.LogDebug(("Setting StabilizedEnhancedStillsuitMK2ModdedSuit itemTechType to " + techType.ToString()));
				info = StabilizedEnhancedStillsuitMK2.Instance.Info;
				item3.SetValue(obj3, info.TechType);
			}
			else
			{
				item3.SetValue(obj3, item3.GetValue(obj));
			}
		}
		methodInfo.Invoke(null, new object[1] { obj3 });
		Plugin.Log.LogInfo("Registered StabilizedEnhancedStillsuitMK2 with Suitlib.");
		StabilizedEnhancedStillsuitMK3.CreateAndRegister();
		object obj4 = constructorInfo.Invoke(new object[7]);
		foreach (FieldInfo item4 in declaredFields)
		{
			if (item4.FieldType == typeof(TechType))
			{
				ManualLogSource log3 = Plugin.Log;
				info = StabilizedEnhancedStillsuitMK3.Instance.Info;
				techType = info.TechType;
				log3.LogDebug(("Setting StabilizedEnhancedStillsuitMK3ModdedSuit itemTechType to " + techType.ToString()));
				info = StabilizedEnhancedStillsuitMK3.Instance.Info;
				item4.SetValue(obj4, info.TechType);
			}
			else
			{
				item4.SetValue(obj4, item4.GetValue(obj));
			}
		}
		methodInfo.Invoke(null, new object[1] { obj4 });
		Plugin.Log.LogInfo("Registered StabilizedEnhancedStillsuitMK3 with Suitlib.");
	}
}
