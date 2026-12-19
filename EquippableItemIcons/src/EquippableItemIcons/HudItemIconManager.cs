using EquippableItemIcons.API;
using UnityEngine;

namespace EquippableItemIcons;

internal class HudItemIconManager : MonoBehaviour
{
	public static HudItemIconManager main;

	private static float FramesSinceCheck;

	public void Awake()
	{
		if (main != null)
		{
			Destroy(this);
		}
		else
		{
			main = this;
		}
	}

	public void OnEquipmentChanged(string slot, InventoryItem item)
	{
		foreach (HudItemIcon hudItemIcon in Registries.hudItemIcons)
		{
			if (hudItemIcon == null)
			{
				continue;
			}
			try
			{
				hudItemIcon.UpdateEquipped();
			}
			catch (System.Exception ex)
			{
				if (QMod.Logger != null)
				{
					QMod.Logger.LogWarning("HudItemIcon '" + hudItemIcon.name + "' equipment callback failed: " + ex);
				}
			}
		}
	}

	public void Update()
	{
		foreach (HudItemIcon hudItemIcon in Registries.hudItemIcons)
		{
			if (hudItemIcon != null && hudItemIcon.AutomaticSetup)
			{
				hudItemIcon.Update();
			}
		}
		if (FramesSinceCheck >= 5f)
		{
			if (Registries.hudItemIcons.Count > 0 || Registries.activeIcons.Count > 0)
			{
				Registries.UpdatePositions();
			}
			FramesSinceCheck = 0f;
		}
		FramesSinceCheck += 1f;
	}
}
