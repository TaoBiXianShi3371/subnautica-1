using System.Collections.Generic;
using UnityEngine;

namespace ImprovedGravTrap.Monobehaviours;

internal class GravTrapObjectsType : MonoBehaviour
{
	private int _techTypeListIndex = 0;

	public int techTypeListIndex
	{
		get
		{
			return _techTypeListIndex;
		}
		set
		{
			int count = Main_Plugin.AllowedTypes != null ? Main_Plugin.AllowedTypes.Count : 0;
			if (count <= 0)
			{
				_techTypeListIndex = 0;
				return;
			}
			_techTypeListIndex = ((value % count) + count) % count;
		}
	}

	public string GetCurrentListName()
	{
		List<TechTypeList> lists = Main_Plugin.AllowedTypes;
		if (lists == null || lists.Count == 0)
		{
			return Localization.Translate("GravTrapList_All", "All");
		}
		string name = lists[_techTypeListIndex % lists.Count].name;
		return Localization.Translate("GravTrapList_" + name, name);
	}

	public bool IsValidTarget(GameObject obj)
	{
		if (Main_Plugin.AllowedTypes == null || Main_Plugin.AllowedTypes.Count == 0)
		{
			return false;
		}
		bool result = false;
		TechType objectTechType = GetObjectTechType(obj);
		Pickupable component = obj.GetComponent<Pickupable>();
		List<TechType> techTypes = Main_Plugin.AllowedTypes[techTypeListIndex % Main_Plugin.AllowedTypes.Count].techTypes;
		if (objectTechType == TechType.EscapePod || objectTechType == TechType.Player)
		{
			return false;
		}
		if (!component || !component.attached)
		{
			for (int i = 0; i < techTypes.Count; i++)
			{
				if (techTypes[i] == objectTechType)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public TechType GetObjectTechType(GameObject obj)
	{
		if ((object)obj.GetComponentInParent<SinkingGroundChunk>() != null || obj.name.Contains("TreaderShale"))
		{
			return TechType.ShaleChunk;
		}
		if (obj.TryGetComponent(out GasPod gasPod))
		{
			return GameAccess.IsGasDetonated(gasPod) ? TechType.None : TechType.GasPod;
		}
		if (obj.TryGetComponent(out Pickupable pickupable))
		{
			return pickupable.GetTechType();
		}
		return CraftData.GetTechType(obj);
	}

	public void HandleAttracted(GameObject obj, bool added)
	{
		if (added)
		{
			if (obj.TryGetComponent(out Crash crash))
			{
				crash.AttackLastTarget();
			}
			else if (obj.TryGetComponent(out SinkingGroundChunk chunk))
			{
				Object.Destroy(chunk);
				BoxCollider box = obj.AddComponent<BoxCollider>();
				box.size = new Vector3(0.736f, 0.51f, 0.564f);
				box.center = new Vector3(0.076f, 0.224f, 0.012f);
				Transform models = obj.transform.Find("models");
				if (models != null)
				{
					models.localPosition = Vector3.zero;
				}
			}
			else
			{
				Pickupable component = obj.GetComponent<Pickupable>();
				if (component != null && component.GetTechType() == TechType.JeweledDiskPiece)
				{
					Rigidbody rigidbody = obj.GetComponent<Rigidbody>();
					if (rigidbody != null)
					{
						rigidbody.mass = 1f;
						rigidbody.useGravity = false;
					}
					Radical.EnsureComponent<WorldForces>(obj);
				}
			}
		}
		if (GetComponent<EnhancedGravSphere>() != null && obj.TryGetComponent(out GasPod gas))
		{
			GameAccess.SetGasGrabbed(gas, added);
			if (!added)
			{
				GameAccess.PrepareDetonation(gas);
			}
		}
	}
}
