using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Common;
using CustomBatteries.API;
using CustomBatteries.Items;
using HarmonyLib;
using Nautilus.Assets;
using Nautilus.Extensions;
using UnityEngine;
using Object = UnityEngine.Object;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace CustomBatteries.Patchers;

internal static class EnergyMixinPatcher
{
	private static readonly AccessTools.FieldRef<EnergyMixin, StorageSlot> BatterySlot =
		AccessTools.FieldRefAccess<EnergyMixin, StorageSlot>("batterySlot");

	internal static void Patch(Harmony harmony)
	{
		MethodInfo methodInfo = AccessTools.Method(typeof(EnergyMixin), "NotifyHasBattery", (Type[])null, (Type[])null);
		MethodInfo methodInfo2 = AccessTools.Method(typeof(EnergyMixinPatcher), "NotifyHasBatteryPostfix", (Type[])null, (Type[])null);
		HarmonyMethod val = new HarmonyMethod(methodInfo2);
		harmony.Patch((MethodBase)methodInfo, (HarmonyMethod)null, val, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
		MethodInfo methodInfo3 = AccessTools.Method(typeof(EnergyMixin), "Awake", (Type[])null, (Type[])null);
		MethodInfo methodInfo4 = AccessTools.Method(typeof(EnergyMixinPatcher), "AwakePrefix", (Type[])null, (Type[])null);
		HarmonyMethod val2 = new HarmonyMethod(methodInfo4);
		harmony.Patch((MethodBase)methodInfo3, val2, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
	}

	public static void NotifyHasBatteryPostfix(ref EnergyMixin __instance, InventoryItem item)
	{
		if (CbDatabase.PowerCellItems.Count == 0)
		{
			return;
		}
		TechType? obj;
		if (item == null)
		{
			obj = null;
		}
		else
		{
			Pickupable item2 = item.item;
			obj = ((item2 != null) ? new TechType?(item2.GetTechType()) : null);
		}
		TechType? val = obj;
		if (!val.HasValue || (int)val.Value == 0)
		{
			return;
		}
		TechType powerCellTechType = val.Value;
		if (CbDatabase.PowerCellItems.Find(delegate(CbCore pc)
		{
			PrefabInfo info = pc.Info;
			return info.TechType == powerCellTechType;
		}) == null)
		{
			return;
		}
		if (__instance.batteryModels == null)
		{
			return;
		}
		int num = -1;
		for (int i = 0; i < __instance.batteryModels.Length; i++)
		{
			if (__instance.batteryModels[i].techType == powerCellTechType)
			{
				num = i;
				break;
			}
		}
		if (num >= 0 && __instance.batteryModels[num].model != null)
		{
			__instance.batteryModels[num].model.SetActive(true);
		}
	}

	public static void AwakePrefix(ref EnergyMixin __instance)
	{
		if (!__instance.allowBatteryReplacement || (CbDatabase.BatteryItems.Count == 0 && CbDatabase.PowerCellItems.Count == 0))
		{
			return;
		}
		List<TechType> compatibleBatteries = __instance.compatibleBatteries;
		List<EnergyMixin.BatteryModels> Models = new List<EnergyMixin.BatteryModels>((IEnumerable<EnergyMixin.BatteryModels>)(((object)__instance.batteryModels) ?? ((object)new EnergyMixin.BatteryModels[0])));
		GameObject val = null;
		GameObject val2 = null;
		GameObject ionBatteryModel = null;
		GameObject ionPowerCellModel = null;
		List<TechType> list = new List<TechType>();
		List<GameObject> list2 = new List<GameObject>();
		for (int i = 0; i < Models.Count; i++)
		{
			EnergyMixin.BatteryModels val3 = Models[i];
			TechType techType2 = val3.techType;
			TechType val4 = techType2;
			if ((int)val4 <= 504)
			{
				if ((int)val4 != 43)
				{
					if ((int)val4 == 504)
					{
						val = val3.model;
					}
				}
				else
				{
					val2 = val3.model;
				}
			}
			else if ((int)val4 != 4209)
			{
				if ((int)val4 == 4210)
				{
					ionBatteryModel = val3.model;
				}
			}
			else
			{
				ionPowerCellModel = val3.model;
			}
			list.Add(Models[i].techType);
			list2.Add(Models[i].model);
		}
		Renderer[] componentsInChildren = ((Component)__instance).gameObject.GetComponentsInChildren<Renderer>(true);
		foreach (Renderer val5 in componentsInChildren)
		{
			if ((Object)(object)GetComponentExtensions.GetComponentInParent<Battery>(((Component)val5).gameObject, true) != (Object)null)
			{
				continue;
			}
			object obj;
			if (val5 == null)
			{
				obj = null;
			}
			else
			{
				Material material = val5.material;
				if (material == null)
				{
					obj = null;
				}
				else
				{
					Texture mainTexture = material.mainTexture;
					obj = ((mainTexture != null) ? ((Object)mainTexture).name : null);
				}
			}
			switch ((string)obj)
			{
			case "battery_01":
				val = val ?? (val = ((Component)val5).gameObject);
				break;
			case "battery_ion":
				ionBatteryModel = ionBatteryModel ?? (ionBatteryModel = ((Component)val5).gameObject);
				break;
			case "power_cell_01":
				val2 = val2 ?? (val2 = ((Component)val5).gameObject);
				break;
			case "engine_power_cell_ion":
				ionPowerCellModel = ionPowerCellModel ?? (ionPowerCellModel = ((Component)val5).gameObject);
				break;
			}
		}
		if ((Object)(object)val != (Object)null && !list.Contains((TechType)504))
		{
			Models.Add(new EnergyMixin.BatteryModels
			{
				model = val,
				techType = (TechType)504
			});
			list.Add((TechType)504);
			list2.Add(val);
		}
		if (!list.Contains((TechType)4210))
		{
			if ((Object)(object)ionBatteryModel != (Object)null)
			{
				Models.Add(new EnergyMixin.BatteryModels
				{
					model = ionBatteryModel,
					techType = (TechType)4210
				});
				list.Add((TechType)4210);
				list2.Add(ionBatteryModel);
			}
			else if ((Object)(object)val != (Object)null)
			{
				ionBatteryModel = Object.Instantiate<GameObject>(val, val.transform.parent);
				((Object)ionBatteryModel).name = "precursorIonBatteryModel";
				Models.Add(new EnergyMixin.BatteryModels
				{
					model = ionBatteryModel,
					techType = (TechType)4210
				});
				list.Add((TechType)4210);
				list2.Add(ionBatteryModel);
				AssetReferenceGameObject val6 = GameObjectExtensions.ForceValid<AssetReferenceGameObject>(new AssetReferenceGameObject("WorldEntities/Tools/PrecursorIonBattery.prefab"));
				AsyncOperationHandle<GameObject> val7 = ((AssetReferenceT<GameObject>)(object)val6).LoadAssetAsync();
				val7.Completed += delegate(AsyncOperationHandle<GameObject> task)
				{
					if ((int)task.Status != 1)
					{
						QuickLogger.Error("Failed to load PrecursorIonBattery prefab");
					}
					else
					{
						GameObject result2 = task.Result;
						object obj3;
						if (result2 == null)
						{
							obj3 = null;
						}
						else
						{
							Renderer componentInChildren2 = result2.GetComponentInChildren<Renderer>();
							obj3 = ((componentInChildren2 != null) ? componentInChildren2.material : null);
						}
						Material val11 = (Material)obj3;
						if ((Object)(object)val11 != (Object)null)
						{
							ionBatteryModel.GetComponentInChildren<Renderer>().material = new Material(val11);
						}
					}
				};
			}
		}
		if ((Object)(object)val2 != (Object)null && !list.Contains((TechType)43))
		{
			Models.Add(new EnergyMixin.BatteryModels
			{
				model = val2,
				techType = (TechType)43
			});
			list.Add((TechType)43);
			list2.Add(val2);
		}
		if (!list.Contains((TechType)4209))
		{
			if ((Object)(object)ionPowerCellModel != (Object)null)
			{
				Models.Add(new EnergyMixin.BatteryModels
				{
					model = ionPowerCellModel,
					techType = (TechType)4209
				});
				list.Add((TechType)4209);
				list2.Add(ionPowerCellModel);
			}
			else if ((Object)(object)val2 != (Object)null)
			{
				ionPowerCellModel = Object.Instantiate<GameObject>(val2, val2.transform.parent);
				((Object)ionPowerCellModel).name = "PrecursorIonPowerCellModel";
				Models.Add(new EnergyMixin.BatteryModels
				{
					model = ionPowerCellModel,
					techType = (TechType)4209
				});
				list.Add((TechType)4209);
				list2.Add(ionPowerCellModel);
				AssetReferenceGameObject val8 = GameObjectExtensions.ForceValid<AssetReferenceGameObject>(new AssetReferenceGameObject("WorldEntities/Tools/PrecursorIonPowerCell.prefab"));
				AsyncOperationHandle<GameObject> val7 = ((AssetReferenceT<GameObject>)(object)val8).LoadAssetAsync();
				val7.Completed += delegate(AsyncOperationHandle<GameObject> task)
				{
					if ((int)task.Status != 1)
					{
						QuickLogger.Error("Failed to load PrecursorIonPowerCell prefab");
					}
					else
					{
						GameObject result = task.Result;
						object obj2;
						if (result == null)
						{
							obj2 = null;
						}
						else
						{
							Renderer componentInChildren = result.GetComponentInChildren<Renderer>();
							obj2 = ((componentInChildren != null) ? componentInChildren.material : null);
						}
						Material val10 = (Material)obj2;
						if ((Object)(object)val10 != (Object)null)
						{
							ionPowerCellModel.GetComponentInChildren<Renderer>().material = new Material(val10);
						}
					}
				};
			}
		}
		List<GameObject> list3 = new List<GameObject>((IEnumerable<GameObject>)(((object)__instance.controlledObjects) ?? ((object)new GameObject[0])));
		GameObject[] array = (GameObject[])(((object)__instance.controlledObjects) ?? ((object)new GameObject[0]));
		foreach (GameObject item in array)
		{
			if (!list2.Contains(item))
			{
				list3.Add(item);
			}
		}
		__instance.controlledObjects = list3.ToArray();
		if (compatibleBatteries.Contains((TechType)504) || compatibleBatteries.Contains((TechType)4210))
		{
			AddMissingTechTypesToList(compatibleBatteries, CbDatabase.BatteryItems);
			if ((Object)(object)val != (Object)null && (Object)(object)ionBatteryModel != (Object)null)
			{
				AddCustomModels(val, ionBatteryModel, ref Models, CbDatabase.BatteryModels, list);
			}
		}
		if (compatibleBatteries.Contains((TechType)43) || compatibleBatteries.Contains((TechType)4209))
		{
			AddMissingTechTypesToList(compatibleBatteries, CbDatabase.PowerCellItems);
			if ((Object)(object)val2 != (Object)null && (Object)(object)ionPowerCellModel != (Object)null)
			{
				AddCustomModels(val2, ionPowerCellModel, ref Models, CbDatabase.PowerCellModels, list);
			}
		}
		__instance.batteryModels = Models.ToArray();
		if (__instance.batteryModels == null || __instance.batteryModels.Length == 0)
		{
			return;
		}
		StorageSlot batterySlot = BatterySlot(__instance);
		if (batterySlot == null || batterySlot.storedItem == null)
		{
			return;
		}
		TechType techType = batterySlot.storedItem.techType;
		if (__instance.batteryModels.Any((EnergyMixin.BatteryModels x) => x.techType == techType))
		{
			for (int l = 0; l < __instance.batteryModels.Length; l++)
			{
				EnergyMixin.BatteryModels val9 = __instance.batteryModels[l];
				val9.model.SetActive(val9.techType == techType);
			}
		}
	}

	private static void AddCustomModels(GameObject originalModel, GameObject ionModel, ref List<EnergyMixin.BatteryModels> Models, Dictionary<TechType, CBModelData> customModels, List<TechType> existingTechtypes)
	{
		SkyApplier val = null;
		List<Renderer> list = null;
		foreach (KeyValuePair<TechType, CBModelData> customModel in customModels)
		{
			if (existingTechtypes.Contains(customModel.Key))
			{
				continue;
			}
			CBModelData value = customModel.Value;
			GameObject val2 = ((value != null && value.UseIonModelsAsBase) ? ionModel : originalModel);
			Renderer componentInChildren = val2.GetComponentInChildren<Renderer>();
			SkyApplier[] componentsInParent = val2.GetComponentsInParent<SkyApplier>();
			foreach (SkyApplier val3 in componentsInParent)
			{
				Renderer[] renderers = val3.renderers;
				foreach (Renderer val4 in renderers)
				{
					if ((Object)(object)val4 == (Object)(object)componentInChildren)
					{
						val = val3;
						list = new List<Renderer>(val.renderers);
						break;
					}
				}
				if ((Object)(object)val != (Object)null)
				{
					break;
				}
			}
			GameObject val5 = Object.Instantiate<GameObject>(val2, val2.transform.parent);
			((Object)val5).name = TechTypeExtensions.AsString(customModel.Key, false) + "_model";
			val5.SetActive(false);
			Renderer componentInChildren2 = val5.GetComponentInChildren<Renderer>();
			if ((Object)(object)componentInChildren2 != (Object)null)
			{
				if (customModel.Value != null)
				{
					if ((Object)(object)((CustomModelData)customModel.Value).CustomTexture != (Object)null)
					{
						componentInChildren2.material.SetTexture(ShaderPropertyID._MainTex, (Texture)(object)((CustomModelData)customModel.Value).CustomTexture);
					}
					if ((Object)(object)((CustomModelData)customModel.Value).CustomNormalMap != (Object)null)
					{
						componentInChildren2.material.SetTexture(ShaderPropertyID._BumpMap, (Texture)(object)((CustomModelData)customModel.Value).CustomNormalMap);
					}
					if ((Object)(object)((CustomModelData)customModel.Value).CustomSpecMap != (Object)null)
					{
						componentInChildren2.material.SetTexture(ShaderPropertyID._SpecTex, (Texture)(object)((CustomModelData)customModel.Value).CustomSpecMap);
					}
					if ((Object)(object)((CustomModelData)customModel.Value).CustomIllumMap != (Object)null)
					{
						componentInChildren2.material.SetTexture(ShaderPropertyID._Illum, (Texture)(object)((CustomModelData)customModel.Value).CustomIllumMap);
						componentInChildren2.material.SetFloat(ShaderPropertyID._GlowStrength, ((CustomModelData)customModel.Value).CustomIllumStrength);
						componentInChildren2.material.SetFloat(ShaderPropertyID._GlowStrengthNight, ((CustomModelData)customModel.Value).CustomIllumStrength);
					}
				}
				if ((Object)(object)val != (Object)null)
				{
					list.Add(componentInChildren2);
				}
			}
			Models.Add(new EnergyMixin.BatteryModels
			{
				model = val5,
				techType = customModel.Key
			});
			existingTechtypes.Add(customModel.Key);
		}
		if ((Object)(object)val != (Object)null)
		{
			val.renderers = list.ToArray();
		}
	}

	private static void AddMissingTechTypesToList(List<TechType> compatibleTechTypes, List<CbCore> toBeAdded)
	{
		for (int num = toBeAdded.Count - 1; num >= 0; num--)
		{
			PrefabInfo info = toBeAdded[num].Info;
			TechType techType = info.TechType;
			if (compatibleTechTypes.Contains(techType))
			{
				continue;
			}
			compatibleTechTypes.Add(techType);
		}
	}
}
