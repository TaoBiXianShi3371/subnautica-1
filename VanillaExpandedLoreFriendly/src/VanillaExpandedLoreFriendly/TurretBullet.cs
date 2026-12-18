using UnityEngine;
using Object = UnityEngine.Object;
using VanillaExpandedLoreFriendly.Buildables;

namespace VanillaExpandedLoreFriendly;

public class TurretBullet : MonoBehaviour
{
	public PoolObjectBullet poolObject;

	public GameObject firedBy;

	public float damage;

	public float speed;

	private Rigidbody rigi;

	public PoolContainer hitFxPool;

	public RotateToTarget rotateToTarget;

	private void Awake()
	{
		rigi = this.GetComponent<Rigidbody>();
		rotateToTarget = this.GetComponent<RotateToTarget>();
	}

	private void Update()
	{
		if ((rotateToTarget) == null)
		{
			VelocityForward();
			return;
		}
		LiveMixin target = rotateToTarget.target;
		if ((target) != null)
		{
			Rigidbody obj = rigi;
			Vector3 val = target.transform.position - this.transform.position;
			obj.velocity = val.normalized * speed * Time.deltaTime;
		}
		else
		{
			VelocityForward();
		}
	}

	private void VelocityForward()
	{
		rigi.velocity = this.transform.forward * speed * Time.deltaTime;
	}

	private void OnTriggerEnter(Collider col)
	{
		if (!col.isTrigger && !(col.GetComponent<TurretColliderPart>() != null))
		{
			LiveMixin component = col.GetComponent<LiveMixin>();
			if ((component) != null)
			{
				component.TakeDamage(damage, this.transform.position, (DamageType)0, firedBy);
			}
			if (hitFxPool != null)
			{
				hitFxPool.TakeObjectFromPool(this.transform.position, Quaternion.identity);
			}
			poolObject.AddObjectToPool();
		}
	}
}
