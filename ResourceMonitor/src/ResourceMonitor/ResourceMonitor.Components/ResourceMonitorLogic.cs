using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ResourceMonitor.Patchers;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ResourceMonitor.Components;

public class ResourceMonitorLogic : MonoBehaviour, IConstructable, IObstacle
{
	private static readonly float COOLDOWN_TIME_BETWEEN_PICKING_UP_LAST_ITEM_TYPE = 0.7f;

	private ResourceMonitorDisplay rmd;

	private GameObject seaBase;

	private float timerTillNextPickup = 0f;

	private bool isEnabled = false;

	private bool runStartUpOnEnable = false;

	private Coroutine startupCoroutine;

	private bool startupFinished;

	private readonly HashSet<StorageContainer> trackedContainers = new HashSet<StorageContainer>();

	public static List<string> DONT_TRACK_GAMEOBJECTS { get; private set; } = new List<string>();


	public SortedDictionary<TechType, TrackedResource> TrackedResources { get; private set; } = new SortedDictionary<TechType, TrackedResource>();


	public bool IsBeingDeleted { get; private set; } = false;


	private IEnumerator Startup()
	{
		if (IsBeingDeleted)
		{
			yield break;
		}
		yield return (object)new WaitForEndOfFrame();
		if (IsBeingDeleted)
		{
			yield break;
		}
		GameObject gameObject = ((Component)this).gameObject;
		GameObject gameObject2;
		if ((Object)(object)gameObject == (Object)null)
		{
			gameObject2 = null;
		}
		else
		{
			Transform transform = gameObject.transform;
			if ((Object)(object)transform == (Object)null)
			{
				gameObject2 = null;
			}
			else
			{
				Transform parent = transform.parent;
				gameObject2 = (((Object)(object)parent != (Object)null) ? ((Component)parent).gameObject : null);
			}
		}
		Base parentBase = ((Component)this).GetComponentInParent<Base>();
		seaBase = (((Object)(object)parentBase != (Object)null) ? ((Component)parentBase).gameObject : gameObject2);
		// The module can be parented to the base's ModulesRoot rather than the Base itself.
		// Prefer the Base component so storage containers anywhere in the base are found.
		for (int waitFrames = 0; (Object)(object)seaBase == (Object)null && waitFrames < 10; waitFrames++)
		{
			yield return null;
			parentBase = ((Component)this).GetComponentInParent<Base>();
			Transform parent = ((Component)this).transform.parent;
			seaBase = (((Object)(object)parentBase != (Object)null) ? ((Component)parentBase).gameObject : (((Object)(object)parent != (Object)null) ? ((Component)parent).gameObject : null));
		}
		if ((Object)(object)seaBase == (Object)null)
		{
			ErrorMessage.AddMessage("[ResourceMonitor] ERROR: Can not work out what base it was placed inside.");
			Console.WriteLine("[ResourceMonitor] ERROR: Can not work out what base it was placed inside.");
			yield break;
		}
		TrackExistingStorageContainers();
		StorageContainerAwakePatcher.RegisterForNewStorageContainerUpdates(this);
		InGameMenuQuitPatcher.AddEventHandlerIfMissing(CleanUp);
		startupFinished = true;
		EntryPoint.logger?.LogInfo($"[ResourceMonitor] Startup complete: base={seaBase.name}, tracked containers={trackedContainers.Count}, resource types={TrackedResources.Count}");
		if ((Object)(object)rmd == (Object)null)
		{
			TurnDisplayOn();
		}
	}

	public void OnEnable()
	{
		if (runStartUpOnEnable)
		{
			StartStartup();
			runStartUpOnEnable = false;
		}
	}

	public void OnConstructedChanged(bool constructed)
	{
		if (constructed)
		{
			isEnabled = true;
			if (((Behaviour)this).isActiveAndEnabled)
			{
				StartStartup();
			}
			else
			{
				runStartUpOnEnable = true;
			}
		}
		else if (isEnabled)
		{
			TurnDisplayOff();
		}
	}

	private void StartStartup()
	{
		if (startupCoroutine != null)
		{
			((MonoBehaviour)this).StopCoroutine(startupCoroutine);
		}
		startupFinished = false;
		startupCoroutine = ((MonoBehaviour)this).StartCoroutine(Startup());
	}

	public bool CanDeconstruct(out string reason)
	{
		reason = null;
		return true;
	}

	private void TurnDisplayOn()
	{
		if (!IsBeingDeleted)
		{
			if ((Object)(object)rmd != (Object)null)
			{
				TurnDisplayOff();
			}
			rmd = ((Component)this).gameObject.AddComponent<ResourceMonitorDisplay>();
			rmd.Setup(this);
		}
	}

	private void TurnDisplayOff()
	{
		if (!IsBeingDeleted && (Object)(object)rmd != (Object)null)
		{
			rmd.TurnDisplayOff();
			Object.Destroy(rmd);
			rmd = null;
		}
	}

	private void TrackExistingStorageContainers()
	{
		StorageContainer[] componentsInChildren = seaBase.GetComponentsInChildren<StorageContainer>();
		StorageContainer[] array = componentsInChildren;
		foreach (StorageContainer sc in array)
		{
			TrackStorageContainer(sc);
		}
	}

	public void AlertNewStorageContainerPlaced(StorageContainer sc)
	{
		((MonoBehaviour)this).StartCoroutine("TrackNewStorageContainerCoroutine", (object)sc);
	}

	public IEnumerator TrackNewStorageContainerCoroutine(StorageContainer sc)
	{
		yield return (object)new WaitForEndOfFrame();
		GameObject gameObject;
		if ((Object)(object)sc == (Object)null)
		{
			gameObject = null;
		}
		else
		{
			GameObject gameObject2 = ((Component)sc).gameObject;
			if ((Object)(object)gameObject2 == (Object)null)
			{
				gameObject = null;
			}
			else
			{
				Transform transform = gameObject2.transform;
				if ((Object)(object)transform == (Object)null)
				{
					gameObject = null;
				}
				else
				{
					Transform parent = transform.parent;
					gameObject = (((Object)(object)parent != (Object)null) ? ((Component)parent).gameObject : null);
				}
			}
		}
		GameObject newSeaBase = gameObject;
		if ((Object)(object)newSeaBase != (Object)null && (Object)(object)newSeaBase == (Object)(object)seaBase)
		{
			TrackStorageContainer(sc);
		}
		((MonoBehaviour)this).StopCoroutine("TrackNewStorageContainerCoroutine");
	}

	private void TrackStorageContainer(StorageContainer sc)
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected O, but got Unknown
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Expected O, but got Unknown
		StorageContainer sc2 = sc;
		if ((Object)(object)sc2 == (Object)null || sc2.container == null)
		{
			return;
		}
		if (!trackedContainers.Add(sc2))
		{
			return;
		}
		foreach (string dONT_TRACK_GAMEOBJECT in DONT_TRACK_GAMEOBJECTS)
		{
			if (((Object)((Component)sc2).gameObject).name.ToLower().Contains(dONT_TRACK_GAMEOBJECT))
			{
				return;
			}
		}
		foreach (TechType itemType in sc2.container.GetItemTypes())
		{
			AddItemsToTracker(sc2, itemType, sc2.container.GetCount(itemType));
		}
		sc2.container.onAddItem += (OnAddItem)delegate(InventoryItem item)
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			AddItemsToTracker(sc2, item.item.GetTechType());
		};
		sc2.container.onRemoveItem += (OnRemoveItem)delegate(InventoryItem item)
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			RemoveItemsFromTracker(sc2, item.item.GetTechType());
		};
	}

	private void AddItemsToTracker(StorageContainer sc, TechType item, int amountToAdd = 1)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		if (!IsBeingDeleted && !DONT_TRACK_GAMEOBJECTS.Contains(TechTypeExtensions.AsString(item, false).ToLower()))
		{
			if (TrackedResources.ContainsKey(item))
			{
				TrackedResources[item].Amount = TrackedResources[item].Amount + amountToAdd;
				TrackedResources[item].Containers.Add(sc);
			}
			else
			{
				TrackedResources.Add(item, new TrackedResource
				{
					TechType = item,
					Amount = amountToAdd,
					Containers = new HashSet<StorageContainer> { sc }
				});
			}
			ResourceMonitorDisplay resourceMonitorDisplay = rmd;
			if ((Object)(object)resourceMonitorDisplay != (Object)null)
			{
				resourceMonitorDisplay.ItemModified(item, TrackedResources[item].Amount);
			}
		}
	}

	private void RemoveItemsFromTracker(StorageContainer sc, TechType item, int amountToRemove = 1)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		if (IsBeingDeleted || !TrackedResources.ContainsKey(item))
		{
			return;
		}
		TrackedResource trackedResource = TrackedResources[item];
		int num = (trackedResource.Amount -= amountToRemove);
		if (num <= 0)
		{
			TrackedResources.Remove(item);
		}
		else
		{
			int count = sc.container.GetCount(item);
			if (count <= 0)
			{
				trackedResource.Containers.Remove(sc);
			}
		}
		ResourceMonitorDisplay resourceMonitorDisplay = rmd;
		if ((Object)(object)resourceMonitorDisplay != (Object)null)
		{
			resourceMonitorDisplay.ItemModified(item, num);
		}
	}

	public void Update()
	{
		if (timerTillNextPickup > 0f)
		{
			timerTillNextPickup -= Time.deltaTime;
		}
	}

	public void AttemptToTakeItem(TechType item)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		if (IsBeingDeleted || timerTillNextPickup > 0f || !TrackedResources.ContainsKey(item))
		{
			return;
		}
		TrackedResource trackedResource = TrackedResources[item];
		int amount = trackedResource.Amount;
		if (trackedResource.Containers.Count < 1)
		{
			return;
		}
		StorageContainer val = trackedResource.Containers.ElementAt(0);
		if (!val.container.Contains(item))
		{
			return;
		}
		Pickupable val2 = val.container.RemoveItem(item);
		if (!((Object)(object)val2 != (Object)null))
		{
			return;
		}
		if (Inventory.main.Pickup(val2, false))
		{
			CrafterLogic.NotifyCraftEnd(((Component)Player.main).gameObject, item);
			if (amount == 1)
			{
				timerTillNextPickup = COOLDOWN_TIME_BETWEEN_PICKING_UP_LAST_ITEM_TYPE;
			}
		}
		else
		{
			val.container.AddItem(val2);
		}
	}

	public void OnApplicationQuit()
	{
		CleanUp();
	}

	public void CleanUp()
	{
		((MonoBehaviour)this).StopAllCoroutines();
		IsBeingDeleted = true;
		if ((Object)(object)rmd != (Object)null)
		{
			((MonoBehaviour)rmd).StopAllCoroutines();
			Object.Destroy(rmd.CanvasGameObject);
			Object.Destroy(rmd);
		}
	}

	public bool IsDeconstructionObstacle()
	{
		return true;
	}
}
