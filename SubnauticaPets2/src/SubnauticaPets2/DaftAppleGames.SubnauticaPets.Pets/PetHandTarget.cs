using UnityEngine;
using static GameInput;
using TextType = HandReticle.TextType;
using IconType = HandReticle.IconType;

namespace DaftAppleGames.SubnauticaPets.Pets;

internal class PetHandTarget : HandTarget, IHandTarget
{
	private Pet _pet;

	private void Start()
	{
		_pet = ((Component)this).GetComponent<Pet>();
		if ((_pet) == null)
		{
			SubnauticaPetsPlugin.ModDebugLog.LogError("PetHandTarget: GameObject MUST have a Pet component!");
		}
	}

	public void OnHandHover(GUIHand hand)
	{
		if ((_pet) == null)
		{
			return;
		}
		HandReticle main = HandReticle.main;
		if (GameInput.GetButtonDown(Button.RightHand))
		{
			SubnauticaPetsPlugin.ModDebugLog.LogDebug("PetHandTarget: Walking to player...");
			_pet.MoveToPlayer();
		}
		else if (hand.IsFreeToInteract())
		{
			main.SetIcon(IconType.Hand, 1f);
			if (_pet.IsDead)
			{
				main.SetText(TextType.Hand, string.Format(Language.main.Get("SubnauticaPets_CorpseOf"), _pet.PetName), false, Button.None);
				return;
			}
			main.SetText(TextType.Hand, string.Format(Language.main.Get("SubnauticaPets_PetNamed"), _pet.PetName), false, Button.LeftHand);
			main.SetText(TextType.HandSubscript, string.Format(Language.main.Get("SubnauticaPets_BeckonPet"), _pet.PetName), false, Button.RightHand);
		}
	}

	public void OnHandClick(GUIHand hand)
	{
		if ((_pet) != null)
		{
			SubnauticaPetsPlugin.ModDebugLog.LogDebug("PetHandTarget: In OnHandClick");
			if (hand.IsFreeToInteract() && !_pet.IsDead)
			{
				SubnauticaPetsPlugin.ModDebugLog.LogDebug("PetHandTarget: Playing animation...");
				_pet.PlayAnimation();
			}
		}
	}
}
