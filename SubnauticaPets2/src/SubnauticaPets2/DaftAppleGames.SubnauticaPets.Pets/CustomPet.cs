using UnityEngine;

namespace DaftAppleGames.SubnauticaPets.Pets;

internal class CustomPet : Creature
{
	private Pet _pet;

	public override void Start()
	{
		((Creature)this).Start();
		_pet = ((Component)this).GetComponent<Pet>();
	}
}
