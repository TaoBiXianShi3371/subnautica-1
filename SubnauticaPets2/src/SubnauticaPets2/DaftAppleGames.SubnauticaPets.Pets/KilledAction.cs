using UnityEngine;

namespace DaftAppleGames.SubnauticaPets.Pets;

internal class KilledAction : PetAction
{
	private SimpleMovement _simpleMovement;

	internal override void Init()
	{
		_simpleMovement = ((Component)this).GetComponent<SimpleMovement>();
	}

	internal override void StartAction()
	{
		_simpleMovement.DisableForDeath();
	}

	internal override void EndAction()
	{
	}

	internal override void UpdateAction()
	{
	}
}
