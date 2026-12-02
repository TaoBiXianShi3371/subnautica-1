using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using Common;
using UWE;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace ModdedArmsHelper.API;

public class SeamothDrillable : MonoBehaviour, IManagedUpdateBehaviour, IManagedBehaviour
{
	private Drillable drillable;

	[CompilerGenerated]
	private Drillable.OnDrilled m_onDrilled;

	private MeshRenderer[] renderers;

	private float timeLastDrilled;

	private List<GameObject> lootPinataObjects = new List<GameObject>();

	private SeaMoth drillingMoth;

	public int managedUpdateIndex { get; set; }

	public float drillDamage { get; set; } = 10f;


	public event Drillable.OnDrilled onDrilled
	{
		[CompilerGenerated]
		add
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			Drillable.OnDrilled val = this.m_onDrilled;
			Drillable.OnDrilled val2;
			do
			{
				val2 = val;
				Drillable.OnDrilled value2 = (Drillable.OnDrilled)Delegate.Combine((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_onDrilled, value2, val2);
			}
			while (val != val2);
		}
		[CompilerGenerated]
		remove
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Expected O, but got Unknown
			Drillable.OnDrilled val = this.m_onDrilled;
			Drillable.OnDrilled val2;
			do
			{
				val2 = val;
				Drillable.OnDrilled value2 = (Drillable.OnDrilled)Delegate.Remove((Delegate)(object)val2, (Delegate)(object)value);
				val = Interlocked.CompareExchange(ref this.m_onDrilled, value2, val2);
			}
			while (val != val2);
		}
	}

	public void SetDrillDamage(float value)
	{
		Assembly callingAssembly = Assembly.GetCallingAssembly();
		SNLogger.Log($"Received 'SetDrillDamage' message from [{callingAssembly.GetName().Name}] with value: [{value}]");
		drillDamage = value;
	}

	private void OnEnable()
	{
		BehaviourUpdateUtils.RegisterForUpdate(this);
	}

	private void OnDisable()
	{
		BehaviourUpdateUtils.Deregister(this);
	}

	private void OnDestroy()
	{
		BehaviourUpdateUtils.Deregister(this);
	}

	public void ManagedFixedUpdate()
	{
	}

	public void ManagedLateUpdate()
	{
	}

	private void Awake()
	{
		drillable = ((Component)this).GetComponent<Drillable>();
		renderers = ((Component)this).GetComponentsInChildren<MeshRenderer>();
	}

	public string GetProfileTag()
	{
		return "SeamothDrillable";
	}

	public void HoverDrillable()
	{
		SeamothArmManager componentInParent = ((Component)Player.main).GetComponentInParent<SeamothArmManager>();
		if (componentInParent != null && componentInParent.HasDrill())
		{
			HandReticle.main.SetText((HandReticle.TextType)0, Language.main.GetFormat<string>("DrillResource", Language.main.Get(drillable.primaryTooltip)), false, (GameInput.Button)4);
			HandReticle.main.SetText((HandReticle.TextType)1, drillable.secondaryTooltip, true, (GameInput.Button)44);
			HandReticle.main.SetIcon((HandReticle.IconType)7, 1f);
		}
		else
		{
			HandReticle.main.SetText((HandReticle.TextType)0, drillable.primaryTooltip, true, (GameInput.Button)44);
			HandReticle.main.SetText((HandReticle.TextType)1, "NeedExoToMine", true, (GameInput.Button)44);
		}
	}

	public void OnDrill(Vector3 position, SeaMoth seamoth, float damage, out GameObject hitObject)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		float num = 0f;
		for (int i = 0; i < drillable.health.Length; i++)
		{
			num += drillable.health[i];
		}
		drillingMoth = seamoth;
		Vector3 center = Vector3.zero;
		int num2 = FindClosestMesh(position, out center);
		hitObject = ((Component)renderers[num2]).gameObject;
		timeLastDrilled = Time.time;
		if (!(num > 0f))
		{
			return;
		}
		float num3 = drillable.health[num2];
		drillable.health[num2] = Mathf.Max(0f, drillable.health[num2] - damage);
		num -= num3 - drillable.health[num2];
		if (num3 > 0f && drillable.health[num2] <= 0f)
		{
			((Component)renderers[num2]).gameObject.SetActive(false);
			SpawnFX(drillable.breakFX, center);
			if (drillable.resources.Length != 0)
			{
				((MonoBehaviour)this).StartCoroutine(SpawnLootAsync(center));
			}
		}
		if (num <= 0f)
		{
			SpawnFX(drillable.breakAllFX, center);
			Drillable.OnDrilled obj = this.m_onDrilled;
			if (obj != null)
			{
				obj.Invoke(drillable);
			}
			if (drillable.deleteWhenDrilled)
			{
				float num4 = ((!drillable.lootPinataOnSpawn) ? 0f : 6f);
				((MonoBehaviour)drillable).Invoke("DestroySelf", num4);
			}
		}
	}

	private void ClipWithTerrain(ref Vector3 position)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = position;
		val.y = ((Component)this).transform.position.y + 5f;
		int num = ApiShims.RaycastIntoSharedBuffer(new Ray(val, Vector3.down), 10f, -5, (QueryTriggerInteraction)0);
		for (int i = 0; i < num; i++)
		{
			RaycastHit val2 = ApiShims.sharedHitBuffer[i];
			if ((Object)(object)((Component)(val2).collider).gameObject.GetComponentInParent<VoxelandChunk>() != (Object)null)
			{
				position.y = Mathf.Max(position.y, (val2).point.y + 0.3f);
				break;
			}
		}
	}

	private IEnumerator SpawnLootAsync(Vector3 position)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (drillable.resources.Length == 0)
		{
			yield break;
		}
		int numResources = Random.Range(drillable.minResourcesToSpawn, drillable.maxResourcesToSpawn);
		TaskResult<GameObject> prefabResult = new TaskResult<GameObject>();
		for (int i = 0; i < numResources; i++)
		{
			yield return ChooseRandomResourceAsync((IOut<GameObject>)(object)prefabResult);
			GameObject val = prefabResult.Get();
			if (val != null)
			{
				GameObject val2 = Object.Instantiate<GameObject>(val);
				Vector3 position2 = position;
				float num = 1f;
				position2.x += Random.Range(0f - num, num);
				position2.z += Random.Range(0f - num, num);
				position2.y += Random.Range(0f - num, num);
				ClipWithTerrain(ref position2);
				val2.transform.position = position2;
				Vector3 onUnitSphere = Random.onUnitSphere;
				onUnitSphere.y = 0f;
				onUnitSphere = Vector3.Normalize(onUnitSphere);
				onUnitSphere.y = 1f;
				val2.GetComponent<Rigidbody>().isKinematic = false;
				val2.GetComponent<Rigidbody>().AddForce(onUnitSphere);
				val2.GetComponent<Rigidbody>().AddTorque(Vector3.right * Random.Range(3f, 6f));
				if (drillable.lootPinataOnSpawn)
				{
					((MonoBehaviour)this).StartCoroutine(AddResourceToPinata(val2));
				}
			}
		}
	}

	private IEnumerator AddResourceToPinata(GameObject resource)
	{
		yield return (object)new WaitForSeconds(1.5f);
		lootPinataObjects.Add(resource);
	}

	private int FindClosestMesh(Vector3 position, out Vector3 center)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		float num = float.PositiveInfinity;
		center = Vector3.zero;
		for (int i = 0; i < renderers.Length; i++)
		{
			if (!((Component)renderers[i]).gameObject.activeInHierarchy)
			{
				continue;
			}
			Bounds encapsulatedAABB = ApiShims.GetEncapsulatedAABB(((Component)renderers[i]).gameObject, -1);
			Vector3 val = (encapsulatedAABB).center - position;
			float sqrMagnitude = (val).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				num = sqrMagnitude;
				result = i;
				center = (encapsulatedAABB).center;
				if (sqrMagnitude <= 0.5f)
				{
					break;
				}
			}
		}
		return result;
	}

	private IEnumerator ChooseRandomResourceAsync(IOut<GameObject> result)
	{
		for (int i = 0; i < drillable.resources.Length; i++)
		{
			Drillable.ResourceType val = drillable.resources[i];
			if (val.chance >= 1f)
			{
				CoroutineTask<GameObject> task = CraftData.GetPrefabForTechTypeAsync(val.techType, true);
				yield return task;
				result.Set(task.GetResult());
				break;
			}
			if (((Component)Player.main).gameObject.GetComponent<PlayerEntropy>().CheckChance(val.techType, val.chance))
			{
				CoroutineTask<GameObject> task = CraftData.GetPrefabForTechTypeAsync(val.techType, true);
				yield return task;
				result.Set(task.GetResult());
				break;
			}
		}
	}

	private void SpawnFX(GameObject fx, Vector3 position)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Object.Instantiate<GameObject>(fx).transform.position = position;
	}

	public void ManagedUpdate()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Expected O, but got Unknown
		if (timeLastDrilled + 0.5f > Time.time)
		{
			drillable.modelRoot.transform.position = ((Component)this).transform.position + new Vector3(Mathf.Sin(Time.time * 60f), Mathf.Cos(Time.time * 58f + 0.5f), Mathf.Cos(Time.time * 64f + 2f)) * 0.011f;
		}
		if (lootPinataObjects.Count <= 0 || drillingMoth == null)
		{
			return;
		}
		List<GameObject> list = new List<GameObject>();
		foreach (GameObject lootPinataObject in lootPinataObjects)
		{
			if ((Object)(object)lootPinataObject == (Object)null)
			{
				list.Add(lootPinataObject);
				continue;
			}
			Vector3 val = ((Component)drillingMoth).transform.position + new Vector3(0f, 0.8f, 0f);
			lootPinataObject.transform.position = Vector3.Lerp(lootPinataObject.transform.position, val, Time.deltaTime * 5f);
			if (!(Vector3.Distance(lootPinataObject.transform.position, val) < 3f))
			{
				continue;
			}
			Pickupable componentInChildren = lootPinataObject.GetComponentInChildren<Pickupable>();
			if (componentInChildren == null)
			{
				continue;
			}
			SeamothArmManager component = ((Component)drillingMoth).GetComponent<SeamothArmManager>();
			if (!component.HasRoomForItem(componentInChildren))
			{
				if ((Object)(object)Player.main.GetVehicle() == (Object)(object)drillingMoth)
				{
					ErrorMessage.AddMessage(Language.main.Get("ContainerCantFit"));
				}
			}
			else
			{
				string text = Language.main.Get(componentInChildren.GetTechName());
				ErrorMessage.AddMessage(Language.main.GetFormat<string>("VehicleAddedToStorage", text));
				uGUI_IconNotifier.main.Play(componentInChildren.GetTechType(), (uGUI_IconNotifier.AnimationType)0, (uGUI_IconNotifier.AnimationDone)null);
				componentInChildren.Initialize();
				InventoryItem val2 = new InventoryItem(componentInChildren);
				component.GetRoomForItem(componentInChildren).UnsafeAdd(val2);
				componentInChildren.PlayPickupSound();
			}
			list.Add(lootPinataObject);
		}
		if (list.Count <= 0)
		{
			return;
		}
		foreach (GameObject item in list)
		{
			lootPinataObjects.Remove(item);
		}
	}
}
