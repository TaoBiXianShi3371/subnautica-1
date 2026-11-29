using static GameInput;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;

namespace QuickSlotsPlus.Patches;

[HarmonyPatch(typeof(GameInputSystem), "Initialize")]
public class GameInputSystem_Initialize_Patch
{
	private const int NitroxBaseId = 1000;

	private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		FieldInfo fieldInfo = AccessTools.Field(typeof(GameInput), "AllActions");
		List<CodeInstruction> list = new List<CodeInstruction>(instructions);
		for (int i = 0; i < list.Count; i++)
		{
			if (CodeInstructionExtensions.LoadsField(list[i], fieldInfo, false))
			{
				list.Insert(i + 1, new CodeInstruction(OpCodes.Call, (object)AccessTools.Method(typeof(GameInputSystem_Initialize_Patch), "AddMissingNitroxButtons", (Type[])null, (Type[])null)));
				QuickSlotsPlus.logger.LogInfo((object)"Transpiled GameInputSystem.Initialize for Nitrox keybinds.");
				return list;
			}
		}
		QuickSlotsPlus.logger.LogWarning((object)"Could not find GameInput.AllActions in GameInputSystem.Initialize, Nitrox may hang on startup.");
		return list;
	}

	public static Button[] AddMissingNitroxButtons(Button[] allActions)
	{
		Button[] array = (from Button button in Enum.GetValues(typeof(Button))
			where (int)button >= 1000 && !allActions.Contains(button)
			select button).ToArray();
		if (array.Length == 0)
		{
			return allActions;
		}
		QuickSlotsPlus.logger.LogInfo((object)("Added missing Nitrox buttons to GameInputSystem.Initialize: " + string.Join(", ", array.Select((Button button) => (int)button))));
		return allActions.Concat(array).ToArray();
	}
}
