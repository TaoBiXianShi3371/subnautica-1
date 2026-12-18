using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace VanillaExpandedLoreFriendly.Buildables;

public class TurretTorpedo : TurretBase
{
	public DisplayTorpedo[] turretTorpedos;

	private bool _loaded = false;

	private PoolContainer pool_fx_muzzleSmoke;

	private PoolContainer pool_torpedo;

	public override void OnEnable()
	{
		base.OnEnable();
	}

	public override void Awake()
	{
		base.Awake();
		this.transform.Find("Model/0/Armature.005").SetParent(this.transform);
	}

	public override void Fire()
	{
		if (!_loaded)
		{
			return;
		}
		bool flag = false;
		if (!Vars.config.infiniteTurretAmmo)
		{
			foreach (Battery ammunition in ammunitions)
			{
				if ((ammunition) != null && ammunition.charge > 0f)
				{
					flag = true;
					ammunition.charge -= 1f;
					if (ammunition.charge <= 0f)
					{
						Object.Destroy(ammunition.gameObject);
					}
					break;
				}
			}
		}
		else
		{
			flag = true;
		}
		if (!flag)
		{
			return;
		}
		List<int> list = new List<int>();
		for (int i = 0; i < turretTorpedos.Length; i++)
		{
			DisplayTorpedo displayTorpedo = turretTorpedos[i];
			if (displayTorpedo.IsTorpedoActive)
			{
				list.Add(i);
			}
		}
		if (list.Count != 0)
		{
			DisplayTorpedo displayTorpedo2 = turretTorpedos[Random.Range(0, list.Count)];
			GameObject displayTorpedo3 = displayTorpedo2.displayTorpedo;
			displayTorpedo3.gameObject.SetActive(false);
			this.StartCoroutine(VETurretMethods.ActivateAfterDelay(displayTorpedo3, VETurretMethods.delay_torpedoRestore));
			pool_fx_muzzleSmoke.TakeObjectFromPool(displayTorpedo2.sp_smoke.transform.position, Quaternion.identity);
			RotateToTarget component = (pool_torpedo.TakeObjectFromPool(displayTorpedo3.transform.position, displayTorpedo3.transform.rotation)).GetComponent<RotateToTarget>();
			component.target = targetingCore.Target;
			FMODUWE.PlayOneShot(fire_sound, this.transform.position, Plugin.ingameConfig.turretFireVolume);
		}
	}

	public override void Start()
	{
		base.Start();
		waitForSec_resetFireAnimDelay = new WaitForSeconds(1f);
		rotateSpeed = 100f;
		Transform val = this.gameObject.transform.Find("Armature.005/root/mainRotator/cannon");
		aimObject = val.gameObject;
		ammunitionName = "turrettorpedo_ammo";
		pool_fx_muzzleSmoke = PoolDefs.pools["fx_muzzlesmoke"];
		pool_torpedo = PoolDefs.pools["bullet_torpedo"];
		turretTorpedos = new DisplayTorpedo[8]
		{
			new DisplayTorpedo
			{
				displayTorpedo = (val.Find("1")).gameObject,
				sp_smoke = (val.Find("1/sp_smoke")).gameObject
			},
			new DisplayTorpedo
			{
				displayTorpedo = (val.Find("2")).gameObject,
				sp_smoke = (val.Find("2/sp_smoke")).gameObject
			},
			new DisplayTorpedo
			{
				displayTorpedo = (val.Find("3")).gameObject,
				sp_smoke = (val.Find("3/sp_smoke")).gameObject
			},
			new DisplayTorpedo
			{
				displayTorpedo = (val.Find("4")).gameObject,
				sp_smoke = (val.Find("4/sp_smoke")).gameObject
			},
			new DisplayTorpedo
			{
				displayTorpedo = (val.Find("5")).gameObject,
				sp_smoke = (val.Find("5/sp_smoke")).gameObject
			},
			new DisplayTorpedo
			{
				displayTorpedo = (val.Find("6")).gameObject,
				sp_smoke = (val.Find("6/sp_smoke")).gameObject
			},
			new DisplayTorpedo
			{
				displayTorpedo = (val.Find("7")).gameObject,
				sp_smoke = (val.Find("7/sp_smoke")).gameObject
			},
			new DisplayTorpedo
			{
				displayTorpedo = (val.Find("8")).gameObject,
				sp_smoke = (val.Find("8/sp_smoke")).gameObject
			}
		};
		_loaded = true;
	}
}
