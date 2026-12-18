using System.Collections;
using IceDragon.Registration;
using Nautilus.Utility;
using Nautilus.Utility.MaterialModifiers;
using UnityEngine;

namespace IceDragon.MonoBehaviours;

public class IceDragonRangedAttack : RangedAttackLastTarget
{
	public IceDragonGrab grab;

	public float launchVelocity = 120f;

	public float shootDelay = 1.25f;

	public bool isBaby;

	public GameObject projectile;

	public Collider[] bodyColliders;

	protected override void Cast(RangedAttackType attackType, Vector3 directionToTarget)
	{
		StartCoroutine(ShootProjectileCoroutine(directionToTarget));
		FMODUWE.PlayOneShot(ModAudio.ShootIce, transform.position, 1f);
	}

	private IEnumerator ShootProjectileCoroutine(Vector3 dir)
	{
		creature.GetAnimator().SetTrigger("shoot_ice");
		yield return new WaitForSeconds(shootDelay);
		GameObject instance = Object.Instantiate(projectile, ammoSpawnPoint.position, ammoSpawnPoint.rotation);
		instance.SetActive(false);
		instance.transform.forward = ammoSpawnPoint.forward;
		Rigidbody rb = instance.GetComponent<Rigidbody>();
		WorldForces worldForces = instance.AddComponent<WorldForces>();
		worldForces.useRigidbody = rb;
		ApplyMaterialsAndLighting(instance);
		instance.AddComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.glass;
		IgnoreCollisions(projectile.GetComponent<Collider>());
		instance.SetActive(true);
		Vector3 forceDirection = ammoSpawnPoint.forward + dir * 0.5f;
		rb.AddForce(forceDirection.normalized * launchVelocity, ForceMode.Impulse);
		IceProjectile iceProjectile = instance.AddComponent<IceProjectile>();
		iceProjectile.fractureVfxChild = instance.transform.Find("Fracture").gameObject;
		iceProjectile.shotByBabyIceDragon = isBaby;
	}

	private static void ApplyMaterialsAndLighting(GameObject obj)
	{
		Transform projectileRoot = obj.transform.Find("IceDragonProjectile");
		MaterialUtils.ApplySNShaders(projectileRoot.gameObject, 5.4f, 50f, 1.1f, new MaterialModifier[2]
		{
			new FresnelModifier(0.65f),
			new DoubleSidedModifier(new MaterialUtils.MaterialType[1] { MaterialUtils.MaterialType.Transparent })
		});
		Radical.EnsureComponent<SkyApplier>(projectileRoot.gameObject).renderers = projectileRoot.GetComponents<Renderer>();
		Material sharedMaterial = projectileRoot.GetComponent<Renderer>().sharedMaterial;
		Transform fracture = obj.transform.Find("Fracture");
		Renderer[] componentsInChildren = fracture.GetComponentsInChildren<Renderer>();
		foreach (Renderer renderer in componentsInChildren)
		{
			renderer.sharedMaterial = sharedMaterial;
		}
		fracture.gameObject.AddComponent<SkyApplier>().renderers = fracture.GetComponentsInChildren<Renderer>(true);
	}

	public override float Evaluate(Creature creature, float time)
	{
		if (grab != null && grab.IsHoldingVehicle())
		{
			return 0f;
		}
		return base.Evaluate(creature, time);
	}

	private void IgnoreCollisions(Collider projectileCollider)
	{
		if (projectileCollider == null)
		{
			Plugin.Logger.LogWarning("Projectile collider not found");
			return;
		}
		Collider[] array = bodyColliders;
		foreach (Collider val in array)
		{
			if (val != null)
			{
				Physics.IgnoreCollision(val, projectileCollider);
			}
		}
	}

	public override void Perform(Creature creature, float time, float deltaTime)
	{
		base.Perform(creature, time, deltaTime);
		if (currentTarget != null)
		{
			swimBehaviour.LookAt(currentTarget.transform);
		}
	}

	public override void StopPerform(Creature creature, float time)
	{
		base.StopPerform(creature, time);
		swimBehaviour.LookAt(null);
	}
}
