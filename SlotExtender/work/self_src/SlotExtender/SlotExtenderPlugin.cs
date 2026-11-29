using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace SlotExtender;

[BepInPlugin("com.senna.slotextender", "Slot Extender", "3.1.0")]
[BepInProcess("Subnautica.exe")]
public class SlotExtenderPlugin : BaseUnityPlugin
{
	internal const string PluginGuid = "com.senna.slotextender";

	internal const string PluginName = "Slot Extender";

	internal const string PluginVersion = "3.1.0";

	internal static ManualLogSource Log;

	private void Awake()
	{
		Log = ((BaseUnityPlugin)this).Logger;
		Localization.Load(((BaseUnityPlugin)this).Info.Location);
		SlotHelper.Initialize();
		ApplyPatches();
		Log.LogInfo((object)("Slot Extender 3.1.0 ready - " + $"chips {SlotHelper.ChipExtraSlotIds.Length}, " + $"seamoth {SlotHelper.SeamothSlotIds.Length}, " + $"exosuit {SlotHelper.ExosuitSlotIds.Length}, " + $"cyclops extra {SlotHelper.CyclopsExtraSlotIds.Length}"));
	}

	private static void ApplyPatches()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		Harmony val = new Harmony("com.senna.slotextender");
		Type[] types = Assembly.GetExecutingAssembly().GetTypes();
		foreach (Type type in types)
		{
			if (type.GetCustomAttributes(typeof(HarmonyPatch), inherit: true).Length != 0)
			{
				try
				{
					val.CreateClassProcessor(type).Patch();
				}
				catch (Exception arg)
				{
					Log.LogError((object)$"Failed to apply {type.FullName}: {arg}");
				}
			}
		}
	}
}
