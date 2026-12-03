using System;
using System.Reflection;
using HarmonyLib;

// PURPOSE: Ensure drones always have a functional compass on the GUI
// VALUE: Moderate. Could pass this off to individual drones.

namespace VehicleFramework.Patches
{
	[HarmonyPatch(typeof(uGUI_DepthCompass))]
	class UGUI_DepthCompassPatcher
	{
		/// <summary>DepthMode.Submersible — the enum is private, so its value is addressed by index.</summary>
		private const int SubmersibleMode = 3;

		private static readonly FieldInfo DepthModeField = AccessTools.Field(typeof(uGUI_DepthCompass), "_depthMode");

		[HarmonyPostfix]
		[HarmonyPatch("IsCompassEnabled")]
		public static void IsCompassEnabledPostfix(ref bool __result)
		{
			if (VehicleTypes.Drone.MountedDrone != null)
			{
				__result = true;
			}
		}

		// Upstream hooked GetDepthInfo, but its return type is the private DepthMode enum, which cannot be
		// named in a patch signature. Rewriting the readout right after UpdateDepth has run is equivalent:
		// the drone's depth replaces whatever the player readout produced.
		[HarmonyPostfix]
		[HarmonyPatch("UpdateDepth")]
		public static void UpdateDepthPostfix(uGUI_DepthCompass __instance)
		{
			var drone = VehicleTypes.Drone.MountedDrone;
			if (drone == null || DepthModeField == null)
			{
				return;
			}

			drone.GetDepth(out int depth, out int crushDepth);

			DepthModeField.SetValue(__instance, Enum.ToObject(DepthModeField.FieldType, SubmersibleMode));

			__instance.submersibleDepth.text = depth.ToString();
			__instance.submersibleCrushDepth.text = "   " + crushDepth;

			__instance.submersibleDepth.enabled = true;
			__instance.submersibleDepthSuffix.enabled = true;
			__instance.submersibleCrushDepth.enabled = true;
			__instance.submersibleBackground.enabled = true;

			__instance.shadow.enabled = false;
			__instance.halfMoon.enabled = false;
			__instance.depthText.enabled = false;
			__instance.suffixText.enabled = false;
		}
	}
}
