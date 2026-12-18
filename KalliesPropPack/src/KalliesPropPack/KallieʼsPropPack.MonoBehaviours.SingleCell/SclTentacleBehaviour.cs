using System.Collections.Generic;
using Nautilus.Utility;
using UWE;
using UnityEngine;

namespace KallieʼsPropPack.MonoBehaviours.SingleCell;

public class SclTentacleBehaviour : MonoBehaviour, IScheduledUpdateBehaviour, IManagedBehaviour
{
	private static readonly int IdleSpeed = Animator.StringToHash("idle_speed");

	public Animator animator;

	public Transform lightDetectionTransform;

	public Transform attackCenter;

	public float attackRadius = 20f;

	public float minIdleSpeed = 0.5f;

	public float maxIdleSpeed = 1f;

	public float lightDetectionRange = 100f;

	public float minLightIntensity = 0.1f;

	public float emergeDurationMin = 30f;

	public float emergeDurationMax = 60f;

	public float minBuryDuration = 7f;

	public float attackInterval = 10f;

	private float _timeLightLastSeen;

	private float _timeCanToggleBuryAgain;

	private bool _emerged;

	private float _myEmergeDuration;

	private float _timeFinishEmerge;

	private float _timeCanAttackAgain;

	private bool _alwaysActive;

	private static readonly FMODAsset HitSound = AudioUtils.GetFmodAsset("SclTentacleHit", (string)null);

	public int scheduledUpdateIndex { get; set; }

	private void Start()
	{
		_myEmergeDuration = Random.Range(emergeDurationMin, emergeDurationMax);
		_alwaysActive = true;
		_emerged = _alwaysActive;
		animator.SetBool("emerged", _emerged);
		animator.SetFloat(IdleSpeed, Random.Range(minIdleSpeed, maxIdleSpeed));
		_timeFinishEmerge = Time.time + 9f;
	}

	public void OnSensorFelt()
	{
		if (_emerged && !(Time.time < _timeFinishEmerge) && !(Time.time < _timeCanAttackAgain))
		{
			animator.SetTrigger("attack");
			((MonoBehaviour)this).Invoke("DealDamage", 2f);
			_timeCanAttackAgain = Time.time + attackInterval;
		}
	}

	private void DealDamage()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		int num = UWE.Utils.OverlapSphereIntoSharedBuffer(attackCenter.position, attackRadius, -1, (QueryTriggerInteraction)0);
		HashSet<SubRoot> hashSet = new HashSet<SubRoot>();
		HashSet<Vehicle> hashSet2 = new HashSet<Vehicle>();
		for (int i = 0; i < num; i++)
		{
			Collider val = UWE.Utils.sharedColliderBuffer[i];
			if ((Object)(object)val == (Object)null)
			{
				continue;
			}
			SubRoot componentInParent = ((Component)val).gameObject.GetComponentInParent<SubRoot>();
			if ((Object)(object)componentInParent != (Object)null)
			{
				hashSet.Add(componentInParent);
				continue;
			}
			Vehicle componentInParent2 = ((Component)val).gameObject.GetComponentInParent<Vehicle>();
			if ((Object)(object)componentInParent2 != (Object)null)
			{
				hashSet2.Add(componentInParent2);
			}
		}
		bool flag = false;
		Vector3 val2;
		foreach (SubRoot item in hashSet)
		{
			LiveMixin live = ((Component)item).GetComponent<LiveMixin>();
			if (live != null)
			{
				val2 = default(Vector3);
				live.TakeDamage(37f, val2, (DamageType)0, (GameObject)null);
			}
			if (item.rb != null)
			{
				val2 = ((Component)item).transform.position - ((Component)this).transform.position;
				Vector3 normalized = (val2).normalized;
				item.rb.AddForce(normalized * 8f, (ForceMode)2);
			}
			flag = true;
		}
		foreach (Vehicle item2 in hashSet2)
		{
			if (item2.liveMixin != null)
			{
				val2 = default(Vector3);
				item2.liveMixin.TakeDamage(20f, val2, (DamageType)0, (GameObject)null);
			}
			if (item2.useRigidbody != null)
			{
				val2 = ((Component)item2).transform.position - ((Component)this).transform.position;
				Vector3 normalized2 = (val2).normalized;
				item2.useRigidbody.AddForce(normalized2 * 17f, (ForceMode)2);
			}
			flag = true;
		}
		if (flag)
		{
			FMODUWE.PlayOneShot(HitSound, attackCenter.position, 1f);
		}
	}

	private void OnEnable()
	{
		UpdateSchedulerUtils.Register((IScheduledUpdateBehaviour)(object)this);
		animator.SetBool("emerged", _emerged);
	}

	private void OnDisable()
	{
		UpdateSchedulerUtils.Deregister((IScheduledUpdateBehaviour)(object)this);
	}

	public string GetProfileTag()
	{
		return "SclTentacle";
	}

	private void EvaluateRandom()
	{
		animator.SetFloat("random", Random.value);
	}

	public void ScheduledUpdate()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (_alwaysActive)
		{
			return;
		}
		RegistredLightSource nearestLight = RegistredLightSource.GetNearestLight(lightDetectionTransform.position, lightDetectionRange);
		if ((Object)(object)nearestLight != (Object)null && nearestLight.GetIntensity() > minLightIntensity)
		{
			_timeLightLastSeen = Time.time;
		}
		if (Time.time > _timeCanToggleBuryAgain)
		{
			bool flag = Time.time < _timeLightLastSeen + _myEmergeDuration;
			if (_emerged != flag)
			{
				_emerged = flag;
				EvaluateRandom();
				animator.SetBool("emerged", _emerged);
				_timeCanToggleBuryAgain = Time.time + (_emerged ? emergeDurationMin : minBuryDuration);
			}
		}
	}
}
