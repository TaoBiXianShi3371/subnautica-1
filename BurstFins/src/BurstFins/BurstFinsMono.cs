using EquippableItemIcons.API;
using UnityEngine;

namespace BurstFins;

internal class BurstFinsMono : MonoBehaviour
{
	public static ActivatedEquippableItem hudItemIcon;

	public static BurstFinsMono Instance { get; private set; }

	public void Awake()
	{
		Instance = this;
		Sprite sprite = SpriteManager.Get(TechType.UltraGlideFins);
		if (hudItemIcon == null)
		{
			hudItemIcon = new ActivatedEquippableItem("BurstFinsIcon", sprite, BurstFinsItem.thisTechType);
			hudItemIcon.backgroundSprite = sprite;
			hudItemIcon.activateKey = QMod.config.BurstFinsKey;
			hudItemIcon.equipmentType = EquipmentType.Foots;
			hudItemIcon.DrainRate = 20f;
			if (QMod.config.HeldKey)
			{
				hudItemIcon.activationType = ActivatedEquippableItem.ActivationType.Held;
			}
			Registries.RegisterHudItemIcon(hudItemIcon);
		}
	}

	private void OnDestroy()
	{
		if (Instance == this)
		{
			Instance = null;
		}
	}
}
