using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UtilityStuffs;

namespace EquippableItemIcons.API;

public class ChargableEquippableItem : HudItemIcon
{
	public delegate bool DetailedAllowedEvent(List<TechType> techTypes);

	public delegate void DetailedEvent(List<TechType> techTypes);

	public const float SoundCooldown = 3f;

	public float timeNextSound;

	public bool charging;

	public ToggleEvent StartCharging;

	public ToggleEvent ReleasedCharging;

	public FMODAsset ChargingStartSound = Utility.GetFmodAsset("event:/sub/cyclops/install_mod");

	public FMODAsset ChargingReleasedSound = Utility.GetFmodAsset("event:/tools/battery_die");

	public FMODAsset CantChargeSound = Utility.GetFmodAsset("event:/tools/transfuser/fail");

	public bool playSounds = true;

	public AllowedEvent CanActivate;

	public DetailedAllowedEvent DetailedCanActivate;

	public DetailedEvent DetailedActivate;

	public float MaxCharge = 100f;

	public float MinCharge;

	public float ChargeRate = 20f;

	public float MinChargeRequiredToTrigger;

	public float charge;

	public bool AutoReleaseOnMaxCharge;

	public float MaxIconFill = 50f;

	public float MinIconFill = -50f;

	public KeyCode activateKey;

	public ChargableEquippableItem(string name, Sprite sprite, TechType itemTechType)
		: base(name, sprite, itemTechType)
	{
	}

	internal override void Update()
	{
		base.Update();
		if (!equipped || !AutomaticSetup)
		{
			return;
		}
		bool key = Input.GetKey(activateKey);
		if (key)
		{
			bool allowed = (DetailedCanActivate != null) ? DetailedCanActivate(equippedTechTypes) : ((CanActivate != null) ? CanActivate() : CanActivateDefault());
			if (allowed)
			{
				HandleActivation();
			}
			else if (QMod.config.SoundsActive && playSounds && CantChargeSound != null && CanActivateDefault() && Time.time >= timeNextSound)
			{
				timeNextSound = Time.time + SoundCooldown;
				Utils.PlayFMODAsset(CantChargeSound);
			}
		}
		else if (charge != MinCharge && charge >= MinChargeRequiredToTrigger)
		{
			HandleDeactivation();
		}
		else
		{
			charge = MinCharge;
		}
		if (AutoIconFade)
		{
			UpdateFill();
		}
	}

	public void UpdateFill()
	{
		if (itemIcon == null)
		{
			return;
		}
		uGUI_Icon foreground = GameAccess.Foreground(itemIcon);
		uGUI_Icon background = GameAccess.Background(itemIcon);
		if (foreground == null || background == null)
		{
			return;
		}
		itemIcon.SetProgress(0f, FillMethod.Vertical);
		float num = MaxCharge > 0f ? 100f / (MaxCharge / charge) : 0f;
		float num2 = Mathf.Lerp(MinIconFill, MaxIconFill, num / 100f);
		((Graphic)foreground).material.SetFloat(ShaderPropertyID._FillValue, num2);
		if (fadeBackground)
		{
			((Graphic)background).material.SetFloat(ShaderPropertyID._FillValue, num2);
		}
	}

	private void HandleActivation()
	{
		if (charge == MinCharge)
		{
			StartCharging?.Invoke();
		}
		if (charge != MaxCharge)
		{
			charge = Mathf.Min(charge + ChargeRate * Time.deltaTime, MaxCharge);
		}
		if (charge == MaxCharge && AutoReleaseOnMaxCharge)
		{
			HandleDeactivation();
		}
	}

	private void HandleDeactivation()
	{
		ReleasedCharging?.Invoke();
		charge = MinCharge;
		timeNextSound = Time.time + SoundCooldown;
		if (QMod.config.SoundsActive && playSounds && ChargingReleasedSound != null && Player.main != null)
		{
			Utils.PlayFMODAsset(ChargingReleasedSound, Player.main.transform, 20f);
		}
	}

	public bool CanActivateDefault()
	{
		Player main = Player.main;
		if (main != null && !main.isPiloting && GameAccess.PlayerMode(main) == Player.Mode.Normal)
		{
			PDA pda = main.GetPDA();
			return pda == null || !pda.isOpen;
		}
		return false;
	}
}
