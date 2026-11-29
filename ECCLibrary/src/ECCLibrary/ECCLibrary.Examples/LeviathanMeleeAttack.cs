using UnityEngine;

namespace ECCLibrary.Examples;

internal class LeviathanMeleeAttack : MeleeAttack
{
	public override void OnTouch(Collider collider)
	{
		((MeleeAttack)this).OnTouch(collider);
		ErrorMessage.AddMessage("Chomp!");
	}
}
