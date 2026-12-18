using HarmonyLib;

namespace UITweaks.StorageTweaks
{
	using Common;
	using Common.Harmony;

	internal partial class StorageContentsInfo
	{
		[OptionalPatch, PatchClass]
		static class Patches
		{
			static bool prepare() => tweakEnabled;

			[HarmonyPostfix, Patch(typeof(StorageContainer), "OnHandHover")]
			static void StorageContainer_OnHandHover_Postfix(StorageContainer __instance)
			{
				if (__instance == null || !__instance.enabled || HandReticle.main == null)
					return;

				var constructable = __instance.GetComponent<Constructable>();
				if (constructable != null && !constructable.constructed)
					return;

				HandReticle.main.SetTextRaw(HandReticle.TextType.HandSubscript,
					__instance.gameObject.ensureComponent<StorageContentsInfo>().getInfo());
			}
		}
	}
}
