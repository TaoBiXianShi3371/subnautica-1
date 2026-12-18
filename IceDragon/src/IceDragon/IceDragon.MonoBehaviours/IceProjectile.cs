using IceDragon.Registration;
using IceDragon.Registration.Prefabs;
using Nautilus.Assets;
using UWE;
using UnityEngine;

namespace IceDragon.MonoBehaviours;

public class IceProjectile : MonoBehaviour, IManagedUpdateBehaviour, IManagedBehaviour
{
	public GameObject fractureVfxChild;

	public float maxLifeTime = 10f;

	public float fractureDespawnDelay = 20f;

	public float damage = 40f;

	public bool shotByBabyIceDragon;

	private bool _fractured;

	private float _killTime;

	public int managedUpdateIndex { get; set; }

	public string GetProfileTag()
	{
		return "IceDragon.MonoBehaviours:IceProjectile";
	}

	private void Start()
	{
		_killTime = Time.time + maxLifeTime;
	}

	private void OnCollisionEnter(Collision collision)
	{
		LiveMixin componentInParent = collision.gameObject.GetComponentInParent<LiveMixin>();
		if ((Object)(object)componentInParent != (Object)null && (Object)(object)((Component)componentInParent).gameObject.GetComponent<IceDragonRangedAttack>() != (Object)null)
		{
			return;
		}
		Vector3 impulse = collision.impulse;
		bool flag = ((Vector3)impulse).magnitude > 4f;
		if ((Object)(object)componentInParent != (Object)null && componentInParent.IsAlive())
		{
			if (shotByBabyIceDragon && componentInParent.invincibleInCreative)
			{
				return;
			}
			componentInParent.TakeDamage(damage, ((Component)this).transform.position, DamageType.Normal, ((Component)this).gameObject);
			FrozenBrineItem.AddIceFreeze(collision.collider);
			flag = true;
		}
		if (flag)
		{
			Fracture();
		}
	}

	public void ManagedUpdate()
	{
		if (!_fractured && Time.time > _killTime)
		{
			Fracture();
		}
	}

	private void OnEnable()
	{
		BehaviourUpdateUtils.Register((IManagedUpdateBehaviour)(object)this);
	}

	private void OnDisable()
	{
		BehaviourUpdateUtils.Deregister((IManagedUpdateBehaviour)(object)this);
	}

	private void Fracture()
	{
		if (_fractured)
		{
			return;
		}
		_fractured = true;
		Object.Destroy((Object)(object)((Component)this).gameObject);
		int num = UWE.Utils.OverlapSphereIntoSharedBuffer(((Component)this).transform.position, (float)(shotByBabyIceDragon ? 1 : 7), -1, QueryTriggerInteraction.Collide);
		for (int i = 0; i < num; i++)
		{
			Collider val = UWE.Utils.sharedColliderBuffer[i];
			if (!((Object)(object)val == (Object)null))
			{
				FrozenBrineItem.AddIceFreeze(val);
			}
		}
		fractureVfxChild.transform.SetParent((Transform)null);
		Rigidbody[] componentsInChildren = fractureVfxChild.GetComponentsInChildren<Rigidbody>(true);
		Rigidbody[] array = componentsInChildren;
		foreach (Rigidbody val2 in array)
		{
			WorldForces val3 = ((Component)val2).gameObject.AddComponent<WorldForces>();
			val3.useRigidbody = val2;
			val3.underwaterGravity = 4f;
			FakePickupable fakePickupable = Radical.EnsureComponent<FakePickupable>(((Component)val2).gameObject);
			PrefabInfo info = FrozenBrineFragment.Info;
			fakePickupable.overrideTechType = ((PrefabInfo)info).TechType;
		}
		fractureVfxChild.SetActive(true);
		Vector3 position = ((Component)this).transform.position;
		Rigidbody[] array2 = componentsInChildren;
		foreach (Rigidbody val4 in array2)
		{
			val4.AddExplosionForce(400f, position, 15f, 0f);
		}
		if (Vector3.Distance(((Component)this).transform.position, ((Component)MainCamera.camera).transform.position) < 40f)
		{
			FMODUWE.PlayOneShot(ModAudio.IceExplode, ((Component)this).transform.position, 1f);
		}
		Object.Destroy((Object)(object)fractureVfxChild, fractureDespawnDelay);
	}
}
