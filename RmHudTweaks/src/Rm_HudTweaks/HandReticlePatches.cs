using HarmonyLib;
using UnityEngine;

namespace Rm_HudTweaks;

[HarmonyPatch(typeof(HandReticle))]
internal class HandReticlePatches
{
	internal static float CyclopsLastSpeedHover;

	internal static bool ShowCyclopsCrosshair;

	// HandReticle keeps these fields private in the current game assembly; use compiled FieldRefs
	// (LateUpdate runs every frame, so plain reflection would be too slow).
	private static readonly AccessTools.FieldRef<HandReticle, string> TextUseRef =
		AccessTools.FieldRefAccess<HandReticle, string>("textUse");

	private static readonly AccessTools.FieldRef<HandReticle, string> TextUseSubscriptRef =
		AccessTools.FieldRefAccess<HandReticle, string>("textUseSubscript");

	private static readonly AccessTools.FieldRef<HandReticle, float> DesiredIconScaleRef =
		AccessTools.FieldRefAccess<HandReticle, float>("desiredIconScale");

	private static readonly AccessTools.FieldRef<HandReticle, HandReticle.IconType> DesiredIconTypeRef =
		AccessTools.FieldRefAccess<HandReticle, HandReticle.IconType>("desiredIconType");

	[HarmonyPatch("SetText")]
	[HarmonyPrefix]
	private static bool SetText_Prefix(HandReticle __instance, HandReticle.TextType type, ref string text, ref GameInput.Button button)
	{
		if (type != HandReticle.TextType.Hand)
		{
			if (type == HandReticle.TextType.HandSubscript)
			{
				return !Config.HideText2_;
			}
			return true;
		}
		bool hideNames_ = Config.HideNames_;
		bool hideInputIcon_ = Config.HideInputIcon_;
		if (hideNames_ && hideInputIcon_)
		{
			return false;
		}
		if (hideNames_)
		{
			text = string.Empty;
		}
		if (hideInputIcon_)
		{
			button = GameInput.Button.None;
		}
		return true;
	}

	[HarmonyPatch("LateUpdate")]
	[HarmonyPrefix]
	private static void LateUpdate_Prefix(HandReticle __instance)
	{
		if (Config.HideToolControlsText_)
		{
			TextUseRef(__instance) = string.Empty;
		}
		if (Config.HideToolInfo_)
		{
			TextUseSubscriptRef(__instance) = string.Empty;
		}
		DesiredIconScaleRef(__instance) *= Config.CrosshairScale_;
		if (ShowCyclopsCrosshair)
		{
			if (CyclopsLastSpeedHover == 0f || Time.realtimeSinceStartup - CyclopsLastSpeedHover < Config.CyclopsSpeedLingerTime_)
			{
				DesiredIconTypeRef(__instance) = (HandReticle.IconType)Config.CyclopsCrosshairIcon_;
				return;
			}
			CyclopsLastSpeedHover = 0f;
			ShowCyclopsCrosshair = false;
		}
		if (Config.HideCrosshair_ && DesiredIconTypeRef(__instance) == HandReticle.IconType.Default)
		{
			DesiredIconTypeRef(__instance) = HandReticle.IconType.None;
		}
	}

	[HarmonyPatch("SetIcon")]
	[HarmonyPrefix]
	private static void SetIcon_Prefix(ref HandReticle.IconType type)
	{
		if (Config.HideInteractIcons_)
		{
			type = HandReticle.IconType.Default;
		}
	}
}
