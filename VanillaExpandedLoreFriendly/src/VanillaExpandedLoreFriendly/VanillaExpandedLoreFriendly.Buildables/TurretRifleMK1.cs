using UnityEngine;
using Object = UnityEngine.Object;

namespace VanillaExpandedLoreFriendly.Buildables;

public class TurretRifleMK1 : TurretBase
{
	public override void OnEnable()
	{
		base.OnEnable();
	}

	public override void Awake()
	{
		base.Awake();
		this.transform.Find("Model/0/Armature.003").SetParent(this.transform);
	}

	public override void Start()
	{
		base.Start();
		waitForSec_resetFireAnimDelay = new WaitForSeconds(0.24f);
		rotateSpeed = 100f;
		Transform val = this.gameObject.transform.Find("Armature.003/TurretHolder 1/TurretCore 1/turret");
		aimObject = val.gameObject;
		ammunitionName = "turretblastermk1_ammo";
		PoolContainer pool = PoolDefs.pools["fx_muzzlesmoke"];
		PoolContainer pool2 = PoolDefs.pools["bullet_blastermk1"];
		fire_fxs = new PoolObjectSpawnpoint[4]
		{
			new PoolObjectSpawnpoint
			{
				spawnpoint = (val.Find("sp_fxSmoke")).gameObject,
				pool = pool
			},
			new PoolObjectSpawnpoint
			{
				spawnpoint = (val.Find("sp_fxSmoke (1)")).gameObject,
				pool = pool
			},
			new PoolObjectSpawnpoint
			{
				spawnpoint = (val.Find("sp_bullet")).gameObject,
				pool = pool2
			},
			new PoolObjectSpawnpoint
			{
				spawnpoint = (val.Find("sp_bullet (1)")).gameObject,
				pool = pool2
			}
		};
	}
}
