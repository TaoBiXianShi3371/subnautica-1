using HarmonyLib;

namespace UITweaks.StorageTweaks
{
	using Common.Harmony;

	internal static partial class StorageLabelFixers
	{
		[OptionalPatch, PatchClass]
		static class ColoredLabel_OnProtoDeserialize_Patch
		{
			static bool prepare() => tweakEnabled;

			[HarmonyPrefix, Patch(typeof(ColoredLabel), "OnProtoDeserialize")]
			static void prefix(ColoredLabel __instance)
			{
				var input = __instance?.signInput?.inputField;

				if (input != null && __instance.text != null && input.characterLimit < __instance.text.Length)
					input.characterLimit = __instance.text.Length;
			}
		}
	}
}
