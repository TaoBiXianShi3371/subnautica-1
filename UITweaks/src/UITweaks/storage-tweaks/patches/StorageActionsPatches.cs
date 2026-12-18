using HarmonyLib;

namespace UITweaks.StorageTweaks
{
	using Common.Harmony;

	internal static partial class StorageActions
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

				if (__instance.GetComponent<IStorageActions>() is IStorageActions storageActions)
				{
					string actions = storageActions.actions;
					if (actions != null)
						HandReticle.main.SetTextRaw(HandReticle.TextType.Hand, actions);

					storageActions.processActions();
				}
			}
		}

		[OptionalPatch, PatchClass]
		static class ColliderPatches
		{
			static bool prepare() => tweakEnabled;

			[HarmonyPostfix, Patch(typeof(ColoredLabel), "OnEnable")]
			static void ColoredLabel_OnEnable_Postfix(ColoredLabel __instance)
			{
				if (__instance != null && StorageHandlerProcessor.hasHandlers(Utils.getPrefabClassId(__instance)))
					setColliderEnabled(__instance, false);
			}

			[HarmonyPrefix, Patch(typeof(PickupableStorage), "OnHandHover")]
			static bool PickupableStorage_OnHandHover_Prefix(PickupableStorage __instance)
			{
				setColliderEnabled(__instance, false);
				if (HandReticle.main != null)
					HandReticle.main.SetTextRaw(HandReticle.TextType.Hand, "");

				return false;
			}
		}
	}
}
