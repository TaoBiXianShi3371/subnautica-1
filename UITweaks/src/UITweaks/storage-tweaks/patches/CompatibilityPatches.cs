using System.Collections.Generic;
using System.Reflection.Emit;

using HarmonyLib;

namespace UITweaks.StorageTweaks
{
	using Common.Harmony;

	// disables the conflicting 'Tweaks and Fixes' storage patch if that mod is installed
	[OptionalPatch, PatchClass]
	static class CompatibilityPatches
	{
		static bool prepare() =>
			Settings.StorageEnabled.Value && (Settings.AllInOneActions.Value || Settings.ShowContentsInfo.Value);

		[HarmonyTranspiler, Patch("Tweaks_Fixes.Storage_Patch+StorageContainer_Patch, Tweaks and Fixes", "OnHandHoverPrefix", true)]
		static IEnumerable<CodeInstruction> patchDisabler(IEnumerable<CodeInstruction> _)
		{
			yield return new CodeInstruction(OpCodes.Ldc_I4_1);
			yield return new CodeInstruction(OpCodes.Ret);
		}
	}
}
