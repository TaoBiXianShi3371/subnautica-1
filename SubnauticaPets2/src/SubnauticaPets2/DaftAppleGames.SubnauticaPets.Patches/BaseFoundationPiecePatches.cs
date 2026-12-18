using DaftAppleGames.SubnauticaPets.Pets;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaftAppleGames.SubnauticaPets.Patches;

[HarmonyPatch(typeof(BaseFoundationPiece))]
internal class BaseFoundationPiecePatches
{
	private const float CollisionFilterMargin = 2f;

	[HarmonyPatch("Start")]
	[HarmonyPostfix]
	public static void Start_Postfix(BaseFoundationPiece __instance)
	{
		if (((Object)((Component)__instance).gameObject).name != "BaseMoonpool(Clone)" || SubnauticaPetsPlugin.ConfigFile.DisableMoonpoolCollider)
		{
			return;
		}
		Transform val = ((Component)__instance).transform.Find("entrance");
		if ((val) == null)
		{
			SubnauticaPetsPlugin.ModDebugLog.LogError("Could not find the Moonpool entrance collider transform.");
			return;
		}
		BoxCollider component = ((Component)val).GetComponent<BoxCollider>();
		if ((component) == null)
		{
			SubnauticaPetsPlugin.ModDebugLog.LogError("Could not find the Moonpool entrance BoxCollider.");
			return;
		}
		GameObject val2 = new GameObject("PetMoonpoolBlocker");
		val2.transform.SetParent(((Component)__instance).transform, true);
		val2.transform.position = ((Component)component).transform.position + new Vector3(0f, -1f, 0f);
		val2.transform.rotation = ((Component)component).transform.rotation;
		val2.transform.localScale = ((Component)component).transform.lossyScale;
		BoxCollider val3 = val2.AddComponent<BoxCollider>();
		val3.size = component.size + new Vector3(0f, 2f, 0f);
		GameObject val4 = new GameObject("PetMoonpoolCollisionFilter");
		val4.transform.SetParent(val2.transform, false);
		BoxCollider val5 = val4.AddComponent<BoxCollider>();
		val5.size = val3.size + Vector3.one * 2f;
		((Collider)val5).isTrigger = true;
		MoonpoolPetCollisionFilter moonpoolPetCollisionFilter = val4.AddComponent<MoonpoolPetCollisionFilter>();
		moonpoolPetCollisionFilter.Init(val3, val5);
		moonpoolPetCollisionFilter.PrimeExistingOverlaps();
		Physics.SyncTransforms();
	}
}
