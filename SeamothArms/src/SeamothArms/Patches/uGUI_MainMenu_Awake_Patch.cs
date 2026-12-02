using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ModdedArmsHelper.Patches;

[HarmonyPatch(typeof(uGUI_MainMenu))]
[HarmonyPatch("Awake")]
internal class uGUI_MainMenu_Awake_Patch
{
	[HarmonyPostfix]
	internal static void Postfix(uGUI_MainMenu __instance)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		if ((Object)(object)Main.helperRoot != (Object)null)
		{
			Object.DestroyImmediate(Main.helperRoot);
		}
		Main.helperRoot = new GameObject("ModdedArmsHelper");
		Main.helperRoot.transform.SetParent(((Component)uGUI.main).transform, false);
		if ((Object)(object)Main.cacheRoot != (Object)null)
		{
			Object.DestroyImmediate(Main.cacheRoot);
		}
		Main.cacheRoot = new GameObject("CacheRoot");
		Main.cacheRoot.transform.SetParent(Main.helperRoot.transform, false);
		Main.cacheRoot.AddComponent<ArmsCacheManager>();
	}
}
