using System;
using System.Reflection;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Extensions;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace IncreasedChunkDrops.Patches;

[HarmonyPatch(typeof(BreakableResource), "BreakIntoResources")]
internal class BreakableResource_BreakIntoResources_Patch
{
	private static Func<BreakableResource, AssetReferenceGameObject> chooseRandomResource;

	private static bool chooseRandomResourceResolved;

	[HarmonyPostfix]
	[HarmonyPriority(0)]
	public static void Postfix(BreakableResource __instance, bool __runOriginal)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		if (!__runOriginal || (Object)(object)__instance == (Object)null)
		{
			return;
		}
		Transform transform = ((Component)__instance).transform;
		Vector3 up = transform.up;
		Vector3 val = transform.position + up * __instance.verticalSpawnOffset;
		int num = Mathf.Clamp(Main.SMLConfig.ExtraCount, 0, 100);
		int num2 = Mathf.Clamp(Main.SMLConfig.ExtraCountMax, num, 100);
		int num3 = Random.Range(num, num2 + 1);
		while (num3 > 0)
		{
			AssetReferenceGameObject val2 = null;
			bool flag = false;
			for (int i = 0; i < __instance.numChances; i++)
			{
				val2 = ChooseRandomResource(__instance);
				if (val2 != null)
				{
					num3--;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				val2 = __instance.defaultPrefabReference;
				num3--;
			}
			if (val2 != null)
			{
				AsyncOperationHandle<GameObject> val3 = ((AssetReference)GameObjectExtensions.ForceValid<AssetReferenceGameObject>(val2)).InstantiateAsync(val, Quaternion.identity, (Transform)null);
				val3.Completed += delegate(AsyncOperationHandle<GameObject> task)
				{
					//IL_0000: Unknown result type (might be due to invalid IL or missing references)
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					OnResourceSpawned(task, up);
				};
			}
		}
	}

	private static void OnResourceSpawned(AsyncOperationHandle<GameObject> task, Vector3 up)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Invalid comparison between Unknown and I4
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		if ((int)task.Status != 1)
		{
			return;
		}
		GameObject result = task.Result;
		if (!((Object)(object)result == (Object)null))
		{
			LargeWorldEntity.Register(result);
			result.SetActive(true);
			Rigidbody component = result.GetComponent<Rigidbody>();
			if (!((Object)(object)component == (Object)null))
			{
				component.isKinematic = false;
				component.maxDepenetrationVelocity = 0.5f;
				component.maxAngularVelocity = 1f;
				component.AddTorque(Vector3.right * Random.Range(6f, 12f));
				component.AddForce(up * 0.2f);
			}
		}
	}

	private static AssetReferenceGameObject ChooseRandomResource(BreakableResource resource)
	{
		if (!chooseRandomResourceResolved)
		{
			chooseRandomResourceResolved = true;
			MethodInfo methodInfo = AccessTools.Method(typeof(BreakableResource), "ChooseRandomResource", (Type[])null, (Type[])null);
			if (methodInfo != null)
			{
				chooseRandomResource = (Func<BreakableResource, AssetReferenceGameObject>)Delegate.CreateDelegate(typeof(Func<BreakableResource, AssetReferenceGameObject>), methodInfo);
			}
			else
			{
				ManualLogSource logSource = Main.logSource;
				if (logSource != null)
				{
					logSource.LogWarning((object)"BreakableResource.ChooseRandomResource not found; extra drops will fall back to the default resource.");
				}
			}
		}
		if (chooseRandomResource == null)
		{
			return null;
		}
		return chooseRandomResource(resource);
	}
}
