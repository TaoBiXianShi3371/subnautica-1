using UnityEngine;

namespace NeonStarworLeviathan;

public class NeonMouthTrigger : MonoBehaviour
{
	public NeonStarworAttackBehavior attack;

	private void OnTriggerEnter(Collider other)
	{
		if (attack != null && other != null)
		{
			attack.OnMouthTouch(other);
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (attack != null && other != null)
		{
			attack.OnMouthTouch(other);
		}
	}
}
