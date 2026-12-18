using UnityEngine;
using Object = UnityEngine.Object;

namespace VanillaExpandedLoreFriendly;

public class PoolObjectBullet : PoolObject
{
	private TurretBullet _bullet;

	public TurretBullet Bullet
	{
		get
		{
			if ((_bullet) == null)
			{
				_bullet = this.GetComponent<TurretBullet>();
			}
			return _bullet;
		}
	}

	private void Awake()
	{
	}
}
