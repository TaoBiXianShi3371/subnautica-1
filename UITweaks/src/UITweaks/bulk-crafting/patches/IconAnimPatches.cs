using HarmonyLib;
using UnityEngine;

namespace UITweaks
{
	using Common;
	using Common.Harmony;

	static partial class BulkCraftingTooltip
	{
		[OptionalPatch, PatchClass]
		static class IconAnimPatches
		{
			const float maxAnimTime = 3f;
			static float initialAnimInterval = -1f;

			static bool prepare()
			{
				bool fasterAnim = Settings.BulkCraftEnabled.Value && Settings.FasterAnim.Value;

				if (uGUI_IconNotifier.main != null) // in case we changing option in runtime
				{
					if (!fasterAnim)
					{
						if (initialAnimInterval >= 0f)
							uGUI_IconNotifier.main.interval = initialAnimInterval;
					}
					else if (initialAnimInterval < 0f)
					{
						init(uGUI_IconNotifier.main);
					}
				}

				return fasterAnim;
			}

			[HarmonyPostfix, Patch(typeof(uGUI_IconNotifier), "Awake")]
			static void captureInterval(uGUI_IconNotifier __instance) => init(__instance);

			static void init(uGUI_IconNotifier notifier)
			{
				if (notifier != null && initialAnimInterval < 0f)
					initialAnimInterval = notifier.interval;
			}

			[HarmonyPostfix, Patch(typeof(uGUI_IconNotifier), "Play")]
			static void changeAnimInterval(uGUI_IconNotifier __instance)
			{
				int queueCount = GameAccess.iconNotifierQueueCount(__instance);
				if (queueCount > 0 && initialAnimInterval >= 0f)
					__instance.interval = Mathf.Min(maxAnimTime / queueCount, initialAnimInterval);
			}
		}
	}
}
