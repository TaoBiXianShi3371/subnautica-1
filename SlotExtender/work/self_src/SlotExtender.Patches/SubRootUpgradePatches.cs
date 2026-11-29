using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace SlotExtender.Patches;

internal static class SubRootUpgradePatches
{
	[HarmonyPatch(typeof(SubRoot), "SetCyclopsUpgrades")]
	internal static class SetCyclopsUpgradesPatch
	{
		[HarmonyPrefix]
		private static bool Prefix(SubRoot __instance)
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Expected I4, but got Unknown
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Expected I4, but got Unknown
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			if (!SlotConfig.CyclopsExtraSlots)
			{
				return true;
			}
			if ((Object)(object)__instance.upgradeConsole == (Object)null)
			{
				return false;
			}
			LiveMixin component = ((Component)__instance).GetComponent<LiveMixin>();
			if ((Object)(object)component != (Object)null && !component.IsAlive())
			{
				return false;
			}
			__instance.shieldUpgrade = false;
			__instance.sonarUpgrade = false;
			__instance.vehicleRepairUpgrade = false;
			__instance.decoyTubeSizeIncreaseUpgrade = false;
			__instance.thermalReactorUpgrade = false;
			int cyclopsSlotCount = CyclopsSlotCount;
			TechType[] array = (TechType[])(object)new TechType[cyclopsSlotCount];
			Equipment modules = __instance.upgradeConsole.modules;
			for (int i = 0; i < cyclopsSlotCount; i++)
			{
				TechType techTypeInSlot = modules.GetTechTypeInSlot("Module" + (i + 1));
				switch (techTypeInSlot - 1551)
				{
				case 0:
					__instance.shieldUpgrade = true;
					break;
				case 1:
					__instance.sonarUpgrade = true;
					break;
				case 2:
					__instance.vehicleRepairUpgrade = true;
					break;
				case 3:
					__instance.decoyTubeSizeIncreaseUpgrade = true;
					break;
				case 6:
					__instance.thermalReactorUpgrade = true;
					break;
				default:
					if ((int)techTypeInSlot != 0)
					{
						((Component)__instance).BroadcastMessage("CyclopsUpgradeModuleChange", (object)techTypeInSlot, (SendMessageOptions)1);
					}
					break;
				}
				array[i] = (TechType)(int)techTypeInSlot;
			}
			if ((Object)(object)__instance.slotModSFX != (Object)null)
			{
				__instance.slotModSFX.Play();
			}
			((Component)__instance).BroadcastMessage("RefreshUpgradeConsoleIcons", (object)array, (SendMessageOptions)0);
			return false;
		}
	}

	[HarmonyPatch(typeof(SubRoot), "SetExtraDepth")]
	internal static class SetExtraDepthPatch
	{
		[HarmonyPrefix]
		private static bool Prefix(SubRoot __instance)
		{
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			if (!SlotConfig.CyclopsExtraSlots)
			{
				return true;
			}
			if ((Object)(object)__instance.upgradeConsole == (Object)null)
			{
				return false;
			}
			Dictionary<TechType, float> hullReinforcement = HullReinforcement;
			float num = 0f;
			Equipment modules = __instance.upgradeConsole.modules;
			for (int i = 1; i <= CyclopsSlotCount; i++)
			{
				TechType techTypeInSlot = modules.GetTechTypeInSlot("Module" + i);
				if (hullReinforcement != null && hullReinforcement.TryGetValue(techTypeInSlot, out var value) && value > num)
				{
					num = value;
				}
			}
			CrushDamage component = ((Component)__instance).GetComponent<CrushDamage>();
			if ((Object)(object)component != (Object)null)
			{
				component.SetExtraCrushDepth(num);
			}
			return false;
		}
	}

	private static Dictionary<TechType, float> _hullReinforcement;

	private static int CyclopsSlotCount => 6 + SlotConfig.ExtraModuleSlots;

	private static Dictionary<TechType, float> HullReinforcement
	{
		get
		{
			if (_hullReinforcement == null)
			{
				FieldInfo fieldInfo = AccessTools.Field(typeof(SubRoot), "hullReinforcement");
				_hullReinforcement = ((fieldInfo != null) ? (fieldInfo.GetValue(null) as Dictionary<TechType, float>) : null);
			}
			return _hullReinforcement;
		}
	}
}
