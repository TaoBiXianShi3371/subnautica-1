using UnityEngine;

namespace VoidmawLeviathan;

public class VoidmawMouthTrigger : MonoBehaviour
{
	public VoidmawAttackBehavior attack;

	private void OnTriggerEnter(Collider other)
	{
		if (attack != null && other != null && !other.isTrigger)
		{
			attack.OnTouchTarget(other.gameObject);
		}
	}

	private void OnTriggerStay(Collider other)
	{
		if (attack != null && other != null && !other.isTrigger)
		{
			attack.OnTouchTarget(other.gameObject);
		}
	}
}
