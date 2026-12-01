using HarmonyLib;
using UnityEngine;

namespace CyclopsLaserCannonModule.Patch;

[HarmonyPatch(typeof(CyclopsExternalCams))]
[HarmonyPatch("Start")]
public class CyclopsExternalCams_Start_Patch
{
	[HarmonyPostfix]
	public static void Postfix(CyclopsExternalCams __instance)
	{
		GameObject gameObject = ((Component)((Component)__instance).transform.parent).gameObject;
		if (!((Object)gameObject).name.Equals("__LIGHTMAPPED_PREFAB__"))
		{
			Radical.EnsureComponent<CannonControl>(gameObject);
		}
	}
}
