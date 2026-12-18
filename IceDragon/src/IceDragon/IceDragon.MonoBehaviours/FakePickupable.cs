using UnityEngine;

namespace IceDragon.MonoBehaviours;

public class FakePickupable : HandTarget, IHandTarget
{
	private bool _pickedUp;

	private TechType _techType;

	public TechType overrideTechType;

	private TechType GetTechType()
	{
		if (overrideTechType != TechType.None)
		{
			return overrideTechType;
		}
		if (_techType == TechType.None)
		{
			_techType = CraftData.GetTechType(((Component)this).gameObject);
		}
		return _techType;
	}

	public void OnHandClick(GUIHand hand)
	{
		if (!_pickedUp && hand.IsFreeToInteract())
		{
			if (!Inventory.main.HasRoomFor(GetTechType()))
			{
				ErrorMessage.AddWarning(Language.main.Get("InventoryFull"));
				return;
			}
			Player.main.PlayGrab();
			PickUp();
		}
	}

	private void PickUp()
	{
		_pickedUp = true;
		CraftData.AddToInventory(GetTechType(), 1, false, true);
		Object.Destroy((Object)(object)((Component)this).gameObject);
	}

	public void OnHandHover(GUIHand hand)
	{
		HandReticle main = HandReticle.main;
		if (!hand.IsFreeToInteract())
		{
			return;
		}
		TechType techType = GetTechType();
		if (Inventory.main.HasRoomFor(techType))
		{
			string text = string.Empty;
			Vehicle vehicle = Player.main.GetVehicle();
			Exosuit val = (Exosuit)(object)((vehicle is Exosuit) ? vehicle : null);
			bool flag = (Object)(object)val == (Object)null || val.HasClaw();
			if (flag)
			{
				text = LanguageCache.GetPickupText(techType);
				main.SetIcon(HandReticle.IconType.Hand, 1f);
			}
			if (val != null)
			{
				GameInput.Button button = (flag ? GameInput.Button.LeftHand : GameInput.Button.None);
				if (val.leftArmType != TechType.ExosuitClawArmModule)
				{
					button = GameInput.Button.RightHand;
				}
				HandReticle.main.SetText(HandReticle.TextType.Hand, text, false, button);
			}
			else
			{
				HandReticle.main.SetText(HandReticle.TextType.Hand, text, false, GameInput.Button.LeftHand);
			}
		}
		else if (!Inventory.main.HasRoomFor(techType))
		{
			main.SetText(HandReticle.TextType.Hand, TechTypeExtensions.AsString(techType, false), true, GameInput.Button.None);
			main.SetText(HandReticle.TextType.HandSubscript, "InventoryFull", true, GameInput.Button.None);
		}
		else
		{
			main.SetText(HandReticle.TextType.Hand, TechTypeExtensions.AsString(techType, false), true, GameInput.Button.None);
			main.SetText(HandReticle.TextType.HandSubscript, string.Empty, false, GameInput.Button.None);
		}
	}
}
