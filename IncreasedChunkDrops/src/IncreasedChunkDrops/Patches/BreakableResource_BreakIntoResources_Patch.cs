using System;
using System.Reflection;
using HarmonyLib;
using Nautilus.Extensions;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using Random = UnityEngine.Random;

namespace IncreasedChunkDrops.Patches;

[HarmonyPatch(typeof(BreakableResource), nameof(BreakableResource.BreakIntoResources))]
internal class BreakableResource_BreakIntoResources_Patch
{
	private static Func<BreakableResource, AssetReferenceGameObject> chooseRandomResource;
	private static bool chooseRandomResourceResolved;

	[HarmonyPostfix]
	[HarmonyPriority(Priority.Last)]
	public static void Postfix(BreakableResource __instance, bool __runOriginal)
	{
		if (!__runOriginal || __instance == null)
		{
			return;
		}

		Transform breakTransform = __instance.transform;
		Vector3 up = breakTransform.up;
		Vector3 position = breakTransform.position + up * __instance.verticalSpawnOffset;

		int min = Mathf.Clamp(Main.SMLConfig.ExtraCount, 0, 100);
		int max = Mathf.Clamp(Main.SMLConfig.ExtraCountMax, min, 100);
		int extraSpawns = Random.Range(min, max + 1);

		while (extraSpawns > 0)
		{
			AssetReferenceGameObject resource = null;
			bool found = false;
			for (int i = 0; i < __instance.numChances; i++)
			{
				resource = ChooseRandomResource(__instance);
				if (resource != null)
				{
					extraSpawns--;
					found = true;
					break;
				}
			}

			if (!found)
			{
				resource = __instance.defaultPrefabReference;
				extraSpawns--;
			}

			if (resource == null)
			{
				continue;
			}

			AsyncOperationHandle<GameObject> handle = resource.ForceValid()
				.InstantiateAsync(position, Quaternion.identity, null);
			handle.Completed += delegate(AsyncOperationHandle<GameObject> task)
			{
				OnResourceSpawned(task, up);
			};
		}
	}

	private static void OnResourceSpawned(AsyncOperationHandle<GameObject> task, Vector3 up)
	{
		if (task.Status != AsyncOperationStatus.Succeeded)
		{
			return;
		}

		GameObject result = task.Result;
		if (result == null)
		{
			return;
		}

		LargeWorldEntity.Register(result);
		result.SetActive(true);
		Rigidbody component = result.GetComponent<Rigidbody>();
		if (component == null)
		{
			return;
		}

		component.isKinematic = false;
		component.maxDepenetrationVelocity = 0.5f;
		component.maxAngularVelocity = 1f;
		component.AddTorque(Vector3.right * Random.Range(6f, 12f));
		component.AddForce(up * 0.2f);
	}

	/// <summary>
	/// BreakableResource.ChooseRandomResource is private in the game assembly. The upstream DLL was
	/// built against a publicized Assembly-CSharp, so resolve it once into a cached delegate.
	/// </summary>
	private static AssetReferenceGameObject ChooseRandomResource(BreakableResource resource)
	{
		if (!chooseRandomResourceResolved)
		{
			chooseRandomResourceResolved = true;
			MethodInfo method = AccessTools.Method(typeof(BreakableResource), "ChooseRandomResource");
			if (method != null)
			{
				chooseRandomResource = (Func<BreakableResource, AssetReferenceGameObject>)Delegate.CreateDelegate(
					typeof(Func<BreakableResource, AssetReferenceGameObject>), method);
			}
			else
			{
				Main.logSource?.LogWarning("BreakableResource.ChooseRandomResource not found; extra drops will fall back to the default resource.");
			}
		}

		return chooseRandomResource != null ? chooseRandomResource(resource) : null;
	}
}
