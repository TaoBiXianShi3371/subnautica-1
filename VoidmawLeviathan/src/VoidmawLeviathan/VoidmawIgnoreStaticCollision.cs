using UnityEngine;

namespace VoidmawLeviathan;

public class VoidmawIgnoreStaticCollision : MonoBehaviour
{
	public Collider targetCollider;

	private void OnCollisionEnter(Collision collision)
	{
		if (collision.gameObject.isStatic || collision.rigidbody == null)
		{
			if (targetCollider != null && collision.collider != null)
			{
				Physics.IgnoreCollision(targetCollider, collision.collider, true);
			}
		}
	}
}
