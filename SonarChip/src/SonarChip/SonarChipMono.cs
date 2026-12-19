using System.IO;
using System.Reflection;
using EquippableItemIcons.API;
using Nautilus.Utility;
using UnityEngine;
using UtilityStuffs;

namespace SonarChip;

internal class SonarChipMono : MonoBehaviour
{
	public static ActivatedEquippableItem itemIcon;

	public void Awake()
	{
		if (itemIcon != null)
		{
			return;
		}

		string iconPath = Path.Combine(Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Assets"), "SonarChipIconRotate.png");
		itemIcon = new ActivatedEquippableItem("SonarChipIcon", ImageUtils.LoadSpriteFromFile(iconPath, TextureFormat.BC7), SonarChipItem.thisTechType);
		itemIcon.activateKey = QMod.config.ControlKey;
		itemIcon.MaxCharge = 5f;
		itemIcon.ChargeRate = 1f;
		itemIcon.RechargeDelay = 1f;
		itemIcon.DrainRate = 1f;
		itemIcon.ActivateSound = Utility.GetFmodAsset("event:/sub/seamoth/sonar_loop");
		itemIcon.DeactivateSound = null;
		itemIcon.activationType = ActivatedEquippableItem.ActivationType.OnceOff;
		itemIcon.Activate += Activate;
		Registries.RegisterHudItemIcon(itemIcon);
	}

	public static void Activate()
	{
		SNCameraRoot main = SNCameraRoot.main;
		if (main != null)
		{
			main.SonarPing();
		}
	}
}
