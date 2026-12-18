using UnityEngine;
using Object = UnityEngine.Object;

namespace VanillaExpandedLoreFriendly;

public class PoolObject : MonoBehaviour
{
	public PoolContainer assignedPool;

	public Coroutine coroutine_lifeTime;

	private void OnEnable()
	{
		if (assignedPool != null)
		{
			this.StartPoolObjectLifetimeCoroutine();
		}
	}

	private void OnDisable()
	{
		this.StopPoolObjectLifetimeCoroutine();
	}
}
