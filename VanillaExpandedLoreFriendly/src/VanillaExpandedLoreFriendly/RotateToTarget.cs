using UnityEngine;
using Object = UnityEngine.Object;

namespace VanillaExpandedLoreFriendly;

public class RotateToTarget : MonoBehaviour
{
	public LiveMixin target;

	public float speed = 50f;

	private void Update()
	{
		if (!((target) == null))
		{
			if (!target.IsAlive())
			{
				target = null;
			}
			else
			{
				this.transform.rotation = Quaternion.Lerp(this.transform.rotation, Quaternion.LookRotation(target.transform.position - this.transform.position, Vector3.up), speed * Time.deltaTime);
			}
		}
	}
}
