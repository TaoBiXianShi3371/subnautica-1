using UWE;
using UnityEngine;
using UnityEngine.UI;

namespace ShieldSuit.Hud;

/// <summary>
/// Minimal embedded port of <c>ActivatedEquippableItem</c> from Equippable Item Icons.
/// Keeps the upstream defaults (100 charge, 5/s drain, 20/s recharge, icon fill 60..-50,
/// activation sound, toggle-on-key-down behaviour).
/// </summary>
internal sealed class ActivatedEquippableItem : HudItemIcon
{
	public const string ActivateSoundPath = "event:/sub/cyclops/install_mod";

	public delegate void ToggleEvent();

	private static FMODAsset activateSound;

	public bool active;
	public ToggleEvent Activate;
	public ToggleEvent Deactivate;

	public float MaxCharge = 100f;
	public float MinCharge = 0f;
	public float ChargeRate = 20f;
	public float DrainRate = 5f;
	public float charge;

	public KeyCode activateKey = KeyCode.None;

	public ActivatedEquippableItem(string name, Sprite sprite, TechType itemTechType)
		: base(name, sprite, itemTechType)
	{
	}

	public override void Update()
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

		bool keyPressed = Input.GetKeyDown(activateKey);
		if (keyPressed && CanActivateDefault())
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

		if (active)
		{
			charge = Mathf.Max(charge - (DrainRate * Time.deltaTime), 0f);
			if (charge <= MinCharge)
			{
				HandleDeactivation();
			}
		}
		else if (charge < MaxCharge)
		{
			charge = Mathf.Min(charge + (ChargeRate * Time.deltaTime), MaxCharge);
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

		uGUI_Icon foreground = GetForeground(itemIcon);
		uGUI_Icon background = GetBackground(itemIcon);
		if (foreground == null || background == null)
		{
			return;
		}

		itemIcon.SetProgress(0f, FillMethod.Vertical);

		float chargePercent = MaxCharge > 0f ? Mathf.Clamp01(charge / MaxCharge) * 100f : 0f;
		float fillValue = Mathf.Lerp(MinIconFill, MaxIconFill, chargePercent / 100f);

		foreground.material.SetFloat(ShaderPropertyID._FillValue, fillValue);
		if (fadeBackground)
		{
			background.material.SetFloat(ShaderPropertyID._FillValue, fillValue);
		}
	}

	private void HandleActivation()
	{
		Activate?.Invoke();
		active = true;
		PlayActivateSound();
	}

	private void HandleDeactivation()
	{
		Deactivate?.Invoke();
		active = false;
	}

	private static void PlayActivateSound()
	{
		Player player = Player.main;
		if (player == null)
		{
			return;
		}

		if (activateSound == null)
		{
			activateSound = ScriptableObject.CreateInstance<FMODAsset>();
			activateSound.name = "shield_suit_activate";
			activateSound.path = ActivateSoundPath;
		}

		Utils.PlayFMODAsset(activateSound, player.transform);
	}

	public static bool CanActivateDefault()
	{
		Player player = Player.main;
		return player != null && !player.isPiloting && player.GetMode() == Player.Mode.Normal && !player.GetPDA().isOpen && !Cursor.visible;
	}
}
