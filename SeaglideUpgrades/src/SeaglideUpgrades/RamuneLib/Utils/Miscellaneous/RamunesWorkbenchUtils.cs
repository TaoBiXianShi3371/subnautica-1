using Nautilus.Utility.ModMessages;
using UnityEngine;

namespace RamuneLib.Utils.Miscellaneous;

/// <summary>
/// Sends tab and crafting-node registrations to Ramune's Workbench (com.ramune.RamunesWorkbench)
/// through Nautilus global mod messages. Payload layout is fixed by that mod.
/// </summary>
internal static class RamunesWorkbenchUtils
{
	internal const string RamunesWorkbench = "RamunesWorkbench";

	internal static class Tabs
	{
		internal static string Equipment => "Equipment";
	}

	internal static void AddTabNode(string tabName, Sprite sprite, params string[] stepsToTab)
	{
		ModMessageSystem.SendGlobal(RamunesWorkbench, new object[7] { true, null, tabName, sprite, null, null, stepsToTab });
	}

	internal static void AddCraftNode(TechType techType, params string[] stepsToTab)
	{
		ModMessageSystem.SendGlobal(RamunesWorkbench, new object[7] { false, null, null, null, null, techType, stepsToTab });
	}
}
