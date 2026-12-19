using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UtilityStuffs;

namespace EquippableItemIcons.API;

public class ActivatedEquippableItem : HudItemIcon
{
	public delegate bool DetailedAllowedEvent(List<TechType> techTypes);

	public delegate void DetailedEvent(List<TechType> techTypes);

	public enum ActivationType
	{
		Toggle,
		OnceOff,
		Held
	}

	public bool active;

	public ToggleEvent Activate;

	public ToggleEvent Deactivate;

	public FMODAsset ActivateSound = Utility.GetFmodAsset("event:/sub/cyclops/install_mod");

	public FMODAsset DeactivateSound = Utility.GetFmodAsset("event:/tools/battery_die");

	public FMODAsset ActivateFailSound = Utility.GetFmodAsset("event:/tools/transfuser/fail");

	public bool playSounds = true;

	public AllowedEvent CanActivate;

	public DetailedAllowedEvent DetailedCanActivate;

	public DetailedEvent DetailedActivate;

	public float MaxCharge = 100f;

	public float MinCharge;

	public float ChargeRate = 20f;

	public float DrainRate = 5f;

	public float charge;

	public float RechargeDelay;

	public float MaxIconFill = 50f;

	public float MinIconFill = -50f;

	public KeyCode activateKey;

	public ActivationType activationType;

	public bool OnKeyDown = true;

	private float TimeCharge;

	public ActivatedEquippableItem(string name, Sprite sprite, TechType itemTechType)
		: base(name, sprite, itemTechType)
	{
	}

	internal override void Update()
	{
		base.Update();
		if (!equipped)
		{
			if (active)
			{
				HandleDeactivation();
			}
			return;
		}
		if (activationType == ActivationType.Held)
		{
			if (Input.GetKey(activateKey))
			{
				if (!active && ((DetailedCanActivate != null) ? DetailedCanActivate(equippedTechTypes) : ((CanActivate != null) ? CanActivate() : CanActivateDefault())))
				{
					HandleActivation();
				}
			}
			else if (active)
			{
				HandleDeactivation();
			}
		}
		else
		{
			bool keyEvent = OnKeyDown ? Input.GetKeyDown(activateKey) : Input.GetKeyUp(activateKey);
			if (keyEvent)
			{
				bool allowed = (DetailedCanActivate != null) ? DetailedCanActivate(equippedTechTypes) : ((CanActivate != null) ? CanActivate() : CanActivateDefault());
				if (allowed)
				{
					if (!active)
					{
						HandleActivation();
					}
					else
					{
						HandleDeactivation();
					}
				}
				else if (CanActivateDefault() && QMod.config.SoundsActive && playSounds && ActivateFailSound != null)
				{
					Utils.PlayFMODAsset(ActivateFailSound);
				}
			}
		}
		if (activationType == ActivationType.OnceOff)
		{
			if (Time.time >= TimeCharge)
			{
				charge = Mathf.Min(charge + ChargeRate * Time.deltaTime, MaxCharge);
			}
		}
		else if (active)
		{
			charge = Mathf.Max(charge - DrainRate * Time.deltaTime, 0f);
			if (charge <= 0f)
			{
				HandleDeactivation();
			}
		}
		else if (charge < MaxCharge)
		{
			charge = Mathf.Min(charge + ChargeRate * Time.deltaTime, MaxCharge);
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

	internal virtual void HandleActivation()
	{
		if (activationType == ActivationType.OnceOff && charge < DrainRate)
		{
			if (QMod.config.SoundsActive && playSounds && ActivateFailSound != null)
			{
				Utils.PlayFMODAsset(ActivateFailSound);
			}
			return;
		}
		if (DetailedActivate != null)
		{
			DetailedActivate(equippedTechTypes);
		}
		else
		{
			Activate?.Invoke();
		}
		if (activationType == ActivationType.OnceOff)
		{
			charge -= DrainRate;
			TimeCharge = Time.time + RechargeDelay;
		}
		else
		{
			active = true;
		}
		if (QMod.config.SoundsActive && playSounds && ActivateSound != null && Player.main != null)
		{
			Utils.PlayFMODAsset(ActivateSound, Player.main.transform, 20f);
		}
	}

	internal virtual void HandleDeactivation()
	{
		Deactivate?.Invoke();
		if (activationType != ActivationType.OnceOff)
		{
			active = false;
		}
		if (QMod.config.SoundsActive && playSounds && DeactivateSound != null && Player.main != null)
		{
			Utils.PlayFMODAsset(DeactivateSound, Player.main.transform, 20f);
		}
	}

	public virtual bool CanActivateDefault()
	{
		Player main = Player.main;
		if (main != null && !main.isPiloting && GameAccess.PlayerMode(main) == Player.Mode.Normal)
		{
			PDA pda = main.GetPDA();
			return (pda == null || !pda.isOpen) && !Cursor.visible;
		}
		return false;
	}
}
