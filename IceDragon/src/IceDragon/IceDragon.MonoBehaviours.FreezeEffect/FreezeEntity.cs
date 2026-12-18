using System.Collections;
using System.Collections.Generic;
using UWE;
using UnityEngine;

namespace IceDragon.MonoBehaviours.FreezeEffect;

public class FreezeEntity : MonoBehaviour
{
	private const float playerAnimationSpeedMultiplier = 2.5f;

	private Rigidbody rb;

	private Creature creature;

	private Player player;

	private readonly List<GameObject> iceCubes = new List<GameObject>();

	private bool noResetOnDelete = false;

	private void Start()
	{
		rb = GetComponentInParent<Rigidbody>();
		player = GetComponentInParent<Player>();
		creature = GetComponentInParent<Creature>();
		if (rb == null || rb.isKinematic || rb.GetComponentInChildren<VFXSchoolFish>() != null || (player != null && player.motorMode == Player.MotorMode.Walk) || (creature != null && creature.GetComponent<IceDragonAttack>() != null))
		{
			noResetOnDelete = true;
			Object.DestroyImmediate(this);
		}
		else
		{
			SpawnIceCubes();
		}
	}

	private void SpawnIceCubes()
	{
		if (player != null)
		{
			player.cinematicModeActive = true;
			StartCoroutine(SpawnPlayerIceCube());
			Invoke("DestroyComponent", IceCubeFreezeAnimator.GetTotalAnimationTime() * 0.4f);
			InvokeRepeating("DamagePlayer", 0f, 0.4f);
			return;
		}
		Collider[] componentsInChildren = GetComponentsInChildren<Collider>();
		foreach (Collider val in componentsInChildren)
		{
			if (!val.isTrigger && val.gameObject.activeInHierarchy && val.enabled)
			{
				StartCoroutine(SpawnGenericIceCube(val));
			}
		}
		UWE.Utils.SetIsKinematicAndUpdateInterpolation(rb, true, false);
		SendMessage("OnFreezeByStasisSphere", SendMessageOptions.DontRequireReceiver);
		Creature obj = creature;
		if (obj != null)
		{
			Animator animator = obj.GetAnimator();
			if (animator != null)
			{
				animator.speed = 0f;
			}
		}
		Invoke("DestroyComponent", IceCubeFreezeAnimator.GetTotalAnimationTime());
	}

	private IEnumerator SpawnPlayerIceCube()
	{
		TaskResult<GameObject> result = new TaskResult<GameObject>();
		yield return GetIceCubePrefab(result);
		GameObject iceCube = Object.Instantiate(result.Get(), transform, false);
		iceCube.SetActive(true);
		iceCube.transform.position = MainCamera.camera.transform.position;
		iceCube.transform.localPosition += new Vector3(0f, 0f, -0.15f);
		iceCube.transform.Rotate(0f, 90f, 0f, Space.Self);
		iceCube.transform.localScale = Vector3.one * 1f;
		IceCubeFreezeAnimator animator = iceCube.GetComponent<IceCubeFreezeAnimator>();
		animator.targetScale = 1f;
		animator.animSpeed = 2.5f;
		iceCubes.Add(iceCube);
	}

	private void DamagePlayer()
	{
		player.liveMixin.TakeDamage(1f, transform.position, DamageType.Cold, null);
	}

	private IEnumerator SpawnGenericIceCube(Collider collider)
	{
		TaskResult<GameObject> result = new TaskResult<GameObject>();
		yield return GetIceCubePrefab(result);
		GameObject iceCubePrefab = result.Get();
		GameObject iceCube = Object.Instantiate(iceCubePrefab, transform, false);
		iceCube.SetActive(true);
		Renderer renderer = iceCube.GetComponentInChildren<Renderer>();
		Bounds bounds = renderer.bounds;
		Vector3 prefabSize = bounds.size;
		float prefabMax = Mathf.Max(prefabSize.x, prefabSize.y, prefabSize.z);
		bounds = collider.bounds;
		Vector3 colliderSize = bounds.size;
		float colliderMaxSize = Mathf.Max(colliderSize.x, colliderSize.y, colliderSize.z);
		float newScale = colliderMaxSize / prefabMax;
		Transform iceCubeTransform = iceCube.transform;
		bounds = collider.bounds;
		iceCubeTransform.position = bounds.center;
		iceCubeTransform.rotation = collider.transform.rotation;
		iceCubeTransform.Rotate(0f, 90f, 0f, Space.Self);
		iceCubeTransform.localScale = Vector3.zero;
		IceCubeFreezeAnimator iceCubeFreezeAnimator = iceCube.GetComponent<IceCubeFreezeAnimator>();
		iceCubeFreezeAnimator.targetScale = newScale;
		iceCubes.Add(iceCube);
	}

	private IEnumerator GetIceCubePrefab(IOut<GameObject> outPrefab)
	{
		IPrefabRequest prefabRequest = PrefabDatabase.GetPrefabAsync("Kallies_GlacialRock_2_Transparent");
		yield return prefabRequest;
		if (!prefabRequest.TryGetPrefab(out GameObject originalPrefab))
		{
			Plugin.Logger.LogError("Failed to ice cube prefab!");
			yield break;
		}
		GameObject iceCube = UWE.Utils.InstantiateDeactivated(originalPrefab);
		Object.DestroyImmediate(iceCube.transform.GetChild(0).GetComponent<MeshCollider>());
		Object.DestroyImmediate(iceCube.GetComponent<PrefabIdentifier>());
		Object.DestroyImmediate(iceCube.GetComponent<LargeWorldEntity>());
		Object.DestroyImmediate(iceCube.GetComponent<ConstructionObstacle>());
		Radical.EnsureComponent<IceCubeFreezeAnimator>(iceCube);
		outPrefab.Set(iceCube);
	}

	private void UnFreeze()
	{
		if (!gameObject.activeInHierarchy || noResetOnDelete)
		{
			return;
		}
		UWE.Utils.SetIsKinematicAndUpdateInterpolation(rb, false, false);
		SendMessage("OnUnfreezeByStasisSphere", SendMessageOptions.DontRequireReceiver);
		foreach (GameObject iceCube in iceCubes)
		{
			Object.DestroyImmediate(iceCube);
		}
		Creature obj = creature;
		if (obj != null)
		{
			Animator animator = obj.GetAnimator();
			if (animator != null)
			{
				animator.speed = 1f;
			}
		}
		Player obj2 = player;
		if (obj2 != null)
		{
			obj2.cinematicModeActive = false;
		}
	}

	private void OnDestroy()
	{
		UnFreeze();
	}

	private void DestroyComponent()
	{
		Object.DestroyImmediate(this);
	}
}
