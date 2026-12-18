using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;
using Status = PowerSystem.Status;

namespace VanillaExpandedLoreFriendly.Buildables;

public class AmmunitionSupplier : MonoBehaviour
{
	public Constructable constructable;

	public StorageContainer container;

	public PowerRelay powerRelay;

	public Coroutine coroutine;

	public ParticleSystem hg_ammoCase;

	public ParticleSystem hg_fx1;

	public ParticleSystem hg_fx2;

	public float hg_rotateSpeed = 30f;

	public Status lastPower = (Status)2;

	public Dictionary<string, List<Battery>> ammunitions = new Dictionary<string, List<Battery>>
	{
		{
			"turretblastermk1_ammo",
			new List<Battery>()
		},
		{
			"turretplasma_ammo",
			new List<Battery>()
		},
		{
			"turrettorpedo_ammo",
			new List<Battery>()
		}
	};

	private void OnEnable()
	{
		if ((hg_ammoCase) == null)
		{
			hg_ammoCase = (this.transform.Find("Model/hg_ammocase")).GetComponent<ParticleSystem>();
		}
		if ((hg_fx1) == null)
		{
			hg_fx1 = (this.transform.Find("Model/hg_ammocase (1)")).GetComponent<ParticleSystem>();
		}
		if ((hg_fx2) == null)
		{
			hg_fx2 = (this.transform.Find("Model/fx3")).GetComponent<ParticleSystem>();
		}
		if ((constructable) == null)
		{
			constructable = this.GetComponent<Constructable>();
		}
		if ((container) == null)
		{
			container = this.GetComponent<StorageContainer>();
		}
		if (coroutine != null)
		{
			this.StopCoroutine(coroutine);
			coroutine = null;
		}
		coroutine = this.StartCoroutine(VEMethods.IAmmoSupplier(this));
	}

	private void Start()
	{
		if ((powerRelay) == null)
		{
			powerRelay = this.GetComponentInParent<PowerRelay>();
		}
		container.container.onAddItem += new OnAddItem(Container_onAddItem);
		container.container.onRemoveItem += new OnRemoveItem(Container_onRemoveItem);
		UpdateContainer();
	}

	private void Container_onRemoveItem(InventoryItem item)
	{
		Pickupable item2 = item.item;
		if (!(item2.gameObject).name.Contains("ammo"))
		{
			return;
		}
		string key = item2.GetTechType().ToString();
		if (ammunitions.TryGetValue(key, out var value))
		{
			Battery component = item2.GetComponent<Battery>();
			int num = value.IndexOf(component);
			if (num != -1)
			{
				value.RemoveAt(num);
			}
		}
	}

	private void Container_onAddItem(InventoryItem item)
	{
		Pickupable item2 = item.item;
		if (!(item2.gameObject).name.Contains("ammo"))
		{
			Player main = Player.main;
			if ((main) != null)
			{
				Inventory component = main.GetComponent<Inventory>();
				item2.transform.SetParent(component.storageRoot.transform);
				component.container.AddItem(item2);
				ErrorMessage.AddMessage(Vars.lang.txt_ammoSupplier_cannot_add_item);
			}
		}
		else
		{
			string key = item2.GetTechType().ToString();
			if (ammunitions.TryGetValue(key, out var value))
			{
				value.Add(item2.GetComponent<Battery>());
			}
		}
	}

	private void ClearContainer()
	{
		foreach (KeyValuePair<string, List<Battery>> ammunition in ammunitions)
		{
			ammunition.Value.Clear();
		}
	}

	private void UpdateContainer()
	{
		ClearContainer();
		foreach (Transform item in container.storageRoot.transform)
		{
			Transform val = item;
			Pickupable component = val.GetComponent<Pickupable>();
			if ((component) != null)
			{
				string key = component.GetTechType().ToString();
				if (ammunitions.TryGetValue(key, out var value))
				{
					value.Add(val.GetComponent<Battery>());
				}
			}
		}
	}

	private void Update()
	{
		Transform transform = hg_ammoCase.transform;
		transform.localRotation *= Quaternion.Euler(0f, hg_rotateSpeed * Time.deltaTime, 0f);
	}
}
