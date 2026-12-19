using System.Collections.Generic;
using UnityEngine;

namespace SeaStraw.Items;

public class Refiller : MonoBehaviour
{
	private List<string> slots = new List<string>();

	private Equipment equipment;

	public static Refiller Main { get; private set; }

	public List<Straw> Straws { get; private set; } = new List<Straw>();

	private void Awake()
	{
		Main = this;
	}

	private void Start()
	{
		if (Inventory.main == null)
		{
			return;
		}
		equipment = Inventory.main.equipment;
		slots = new List<string>();
		if (equipment != null)
		{
			equipment.GetSlots(EquipmentType.Chip, slots);
		}
	}

	private void OnDestroy()
	{
		if (Main == this)
		{
			Main = null;
		}
	}

	private void Update()
	{
		if (Straws.Count == 0 || !GetEquipped())
		{
			return;
		}
		for (int i = Straws.Count - 1; i >= 0; i--)
		{
			Straw straw = Straws[i];
			if (straw == null)
			{
				Straws.RemoveAt(i);
			}
			else
			{
				straw.RefillSlow();
			}
		}
	}

	private bool GetEquipped()
	{
		if (equipment == null)
		{
			return false;
		}
		TechType chipTechType = RefillerChipPrefab.Info.TechType;
		foreach (string slot in slots)
		{
			if (equipment.GetTechTypeInSlot(slot) == chipTechType)
			{
				return true;
			}
		}
		return false;
	}
}
