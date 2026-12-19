using System;
using UnityEngine;
using Object = UnityEngine.Object;
using ShakeMode = MainCameraControl.ShakeMode;

namespace ShadowStalkerLeviathanMod;

public class ShadowStalkerMeleeAttack : MonoBehaviour
{
	public LiveMixin liveMixin;

	public GameObject mouth;

	public float biteDamage = 85f;

	private ShadowStalkerAudioController audioController;

	private ShadowStalkerVehicleGrabber grabber;

	private ShadowStalkerAI cachedAi;

	private SpineUndulationController cachedUndulation;

	private float lastAttackTime;

	public float LastAttackTime => lastAttackTime;

	public float GetLastAttackTime()
	{
		return lastAttackTime;
	}

	private void Start()
	{
		audioController = ((Component)this).GetComponent<ShadowStalkerAudioController>();
		grabber = ((Component)this).GetComponent<ShadowStalkerVehicleGrabber>();
		cachedAi = ((Component)this).GetComponent<ShadowStalkerAI>();
		cachedUndulation = ((Component)this).GetComponent<SpineUndulationController>();
		biteDamage = CreatureConfig.PlayerDamage;
		if ((Object)(object)liveMixin == (Object)null)
		{
			liveMixin = ((Component)this).GetComponent<LiveMixin>();
		}
		if ((Object)(object)mouth == (Object)null)
		{
			mouth = ((Component)this).gameObject;
		}
	}

	public bool CanBite(GameObject target)
	{
		if (ShadowStalkerAI.IsPlayerIgnoredByMode())
		{
			return false;
		}
		if ((Object)(object)liveMixin != (Object)null && !liveMixin.IsAlive())
		{
			return false;
		}
		if ((Object)(object)cachedAi == (Object)null)
		{
			cachedAi = ((Component)this).GetComponent<ShadowStalkerAI>();
		}
		if ((Object)(object)cachedAi != (Object)null && (cachedAi.isFrozenInStasis || cachedAi.currentState == ShadowStalkerAI.AIState.DeadSinking))
		{
			return false;
		}
		if ((Object)(object)grabber != (Object)null && grabber.IsHoldingAnyPrey)
		{
			return false;
		}
		if (Time.time < lastAttackTime + CreatureConfig.AttackCooldown)
		{
			return false;
		}
		if ((Object)(object)target == (Object)null)
		{
			return false;
		}
		return true;
	}

	public void OnTouch(Collider collider)
	{
		if (!((Object)(object)collider == (Object)null) && ((Behaviour)this).isActiveAndEnabled)
		{
			TryAttack(((Component)collider).gameObject);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!((Object)(object)other == (Object)null) && ((Behaviour)this).isActiveAndEnabled)
		{
			TryAttack(((Component)other).gameObject);
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (collision != null && !((Object)(object)collision.collider == (Object)null) && ((Behaviour)this).isActiveAndEnabled && (collision.contacts == null || collision.contacts.Length == 0 || !(((Component)this).transform.InverseTransformPoint((collision.contacts[0]).point).z < -2f)))
		{
			TryAttack(((Component)collision.collider).gameObject);
		}
	}

	public bool TryAttack(GameObject hitObject)
	{
		if ((Object)(object)hitObject == (Object)null)
		{
			return false;
		}
		if (ShadowStalkerAI.IsPlayerIgnoredByMode())
		{
			return false;
		}
		if (LayerID.TerrainCollider > 0 && hitObject.layer == LayerID.TerrainCollider)
		{
			return false;
		}
		if ((Object)(object)hitObject == (Object)(object)((Component)this).gameObject || (Object)(object)hitObject.transform.root == (Object)(object)((Component)this).transform)
		{
			return false;
		}
		if ((Object)(object)liveMixin != (Object)null && !liveMixin.IsAlive())
		{
			return false;
		}
		if ((Object)(object)grabber != (Object)null && grabber.IsHoldingAnyPrey)
		{
			return false;
		}
		if (Time.time < lastAttackTime + CreatureConfig.AttackCooldown)
		{
			return false;
		}
		if ((Object)(object)cachedAi == (Object)null)
		{
			cachedAi = ((Component)this).GetComponent<ShadowStalkerAI>();
		}
		ShadowStalkerAI shadowStalkerAI = cachedAi;
		if ((Object)(object)shadowStalkerAI != (Object)null && (shadowStalkerAI.isFrozenInStasis || shadowStalkerAI.currentState == ShadowStalkerAI.AIState.DeadSinking))
		{
			return false;
		}
		if ((Object)(object)hitObject.GetComponentInParent<Creature>() != (Object)null)
		{
			return false;
		}
		bool flag = (Object)(object)shadowStalkerAI != (Object)null && shadowStalkerAI.isVoidTitan;
		float damageAmount = (flag ? 140f : CreatureConfig.SeamothDamage);
		float damageAmount2 = (flag ? 140f : CreatureConfig.PrawnSuitDamage);
		float damageAmount3 = (flag ? 450f : CreatureConfig.CyclopsDamage);
		float damageAmount4 = (flag ? 100f : CreatureConfig.PlayerDamage);
		SeaMoth val = hitObject.GetComponentInParent<SeaMoth>() ?? hitObject.GetComponent<SeaMoth>() ?? hitObject.GetComponentInChildren<SeaMoth>();
		if ((Object)(object)val != (Object)null && (Object)(object)((Vehicle)val).liveMixin != (Object)null && ((Vehicle)val).liveMixin.IsAlive())
		{
			if ((Object)(object)grabber != (Object)null && grabber.CanGrabVehicle((Vehicle)(object)val))
			{
				lastAttackTime = Time.time;
				grabber.GrabVehicle((Vehicle)(object)val);
				return true;
			}
			ExecuteAttack(((Vehicle)val).liveMixin, damageAmount, flag ? "SeaMoth [Void Titan 140 DMG]" : "SeaMoth (70 DMG)", ((Component)val).gameObject);
			ApplyVehicleKnockback(((Component)val).GetComponent<Rigidbody>(), flag ? 9f : 4.5f);
			ShakeCameraIfNearby(((Component)val).transform.position, flag ? 6f : 3.5f);
			return true;
		}
		Exosuit val2 = hitObject.GetComponentInParent<Exosuit>() ?? hitObject.GetComponent<Exosuit>() ?? hitObject.GetComponentInChildren<Exosuit>();
		if ((Object)(object)val2 != (Object)null && (Object)(object)((Vehicle)val2).liveMixin != (Object)null && ((Vehicle)val2).liveMixin.IsAlive())
		{
			if ((Object)(object)grabber != (Object)null && grabber.CanGrabVehicle((Vehicle)(object)val2))
			{
				lastAttackTime = Time.time;
				grabber.GrabVehicle((Vehicle)(object)val2);
				return true;
			}
			ExecuteAttack(((Vehicle)val2).liveMixin, damageAmount2, flag ? "Exosuit / Prawn Suit [Void Titan 140 DMG]" : "Exosuit / Prawn Suit (70 DMG)", ((Component)val2).gameObject);
			ApplyVehicleKnockback(((Component)val2).GetComponent<Rigidbody>(), flag ? 7f : 3.5f);
			ShakeCameraIfNearby(((Component)val2).transform.position, flag ? 5f : 3f);
			return true;
		}
		SubRoot val3 = hitObject.GetComponentInParent<SubRoot>() ?? hitObject.GetComponent<SubRoot>() ?? hitObject.GetComponentInChildren<SubRoot>();
		if ((Object)(object)val3 != (Object)null && val3.isCyclops)
		{
			LiveMixin val4 = ((Component)val3).GetComponent<LiveMixin>() ?? ((Component)val3).GetComponentInChildren<LiveMixin>();
			if ((Object)(object)val4 != (Object)null && val4.IsAlive())
			{
				ExecuteAttack(val4, damageAmount3, flag ? "Cyclops Submarine [Void Titan 450 DMG]" : "Cyclops Submarine (200 DMG)", ((Component)val3).gameObject);
				ApplyVehicleKnockback(((Component)val3).GetComponent<Rigidbody>(), flag ? 1.5f : 0.5f);
				ShakeCameraIfNearby(((Component)val3).transform.position, flag ? 5f : 2.5f);
				return true;
			}
		}
		Vehicle val5 = hitObject.GetComponentInParent<Vehicle>() ?? hitObject.GetComponent<Vehicle>() ?? hitObject.GetComponentInChildren<Vehicle>();
		if ((Object)(object)val5 != (Object)null && (Object)(object)val5.liveMixin != (Object)null && val5.liveMixin.IsAlive())
		{
			if ((Object)(object)grabber != (Object)null && grabber.CanGrabVehicle(val5))
			{
				lastAttackTime = Time.time;
				grabber.GrabVehicle(val5);
				return true;
			}
			ExecuteAttack(val5.liveMixin, damageAmount, flag ? "Vehicle [Void Titan 140 DMG]" : "Vehicle (70 DMG)", ((Component)val5).gameObject);
			ApplyVehicleKnockback(((Component)val5).GetComponent<Rigidbody>(), flag ? 8f : 4f);
			ShakeCameraIfNearby(((Component)val5).transform.position, flag ? 5.5f : 3.5f);
			return true;
		}
		Player val6 = hitObject.GetComponentInParent<Player>() ?? hitObject.GetComponent<Player>() ?? hitObject.GetComponentInChildren<Player>();
		if ((Object)(object)val6 == (Object)null && (Object)(object)Player.main != (Object)null && ((Object)(object)hitObject == (Object)(object)((Component)Player.main).gameObject || hitObject.transform.IsChildOf(((Component)Player.main).transform)))
		{
			val6 = Player.main;
		}
		if ((Object)(object)val6 != (Object)null && (Object)(object)val6.liveMixin != (Object)null && val6.liveMixin.IsAlive())
		{
			if (Lifepod18Manager.IsPlayerInsideLifepod18(val6))
			{
				return false;
			}
			if (!ShadowStalkerAI.IsPlayerInAnyVehicleOrSub(val6))
			{
				if ((Object)(object)grabber != (Object)null && grabber.CanGrabPlayer(val6))
				{
					lastAttackTime = Time.time;
					grabber.GrabPlayer(val6);
					return true;
				}
				ExecuteAttack(val6.liveMixin, damageAmount4, flag ? "Player [Void Titan 100 DMG]" : "Player (85 DMG)", ((Component)val6).gameObject);
				ShakeCameraIfNearby(((Component)val6).transform.position, flag ? 6.5f : 4.5f);
				return true;
			}
			Vehicle val7 = val6.GetVehicle() ?? val6.currentMountedVehicle;
			if ((Object)(object)val7 != (Object)null && (Object)(object)val7.liveMixin != (Object)null && val7.liveMixin.IsAlive())
			{
				if ((Object)(object)grabber != (Object)null && grabber.CanGrabVehicle(val7))
				{
					lastAttackTime = Time.time;
					grabber.GrabVehicle(val7);
					return true;
				}
				ExecuteAttack(val7.liveMixin, damageAmount, flag ? "Piloted Vehicle [Void Titan 140 DMG]" : "Piloted Vehicle (70 DMG)", ((Component)val7).gameObject);
				ApplyVehicleKnockback(((Component)val7).GetComponent<Rigidbody>(), flag ? 9f : 4.5f);
				ShakeCameraIfNearby(((Component)val7).transform.position, flag ? 6f : 3.5f);
				return true;
			}
			SubRoot val8 = val6.currentSub ?? ((Component)val6).GetComponentInParent<SubRoot>();
			if ((Object)(object)val8 != (Object)null && val8.isCyclops)
			{
				LiveMixin val9 = ((Component)val8).GetComponent<LiveMixin>() ?? ((Component)val8).GetComponentInChildren<LiveMixin>();
				if ((Object)(object)val9 != (Object)null && val9.IsAlive())
				{
					ExecuteAttack(val9, damageAmount3, flag ? "Piloted Cyclops [Void Titan 450 DMG]" : "Piloted Cyclops (200 DMG)", ((Component)val8).gameObject);
					ApplyVehicleKnockback(((Component)val8).GetComponent<Rigidbody>(), flag ? 1.5f : 0.5f);
					ShakeCameraIfNearby(((Component)val8).transform.position, flag ? 5f : 2.5f);
					return true;
				}
			}
			return false;
		}
		return false;
	}

	private void ExecuteAttack(LiveMixin targetLiveMixin, float damageAmount, string targetLabel, GameObject targetObj)
	{
		lastAttackTime = Time.time;
		if ((Object)(object)cachedUndulation == (Object)null)
		{
			cachedUndulation = ((Component)this).GetComponent<SpineUndulationController>();
		}
		if ((Object)(object)cachedUndulation != (Object)null)
		{
			cachedUndulation.TriggerBiteJawAnimation();
		}
		if ((Object)(object)cachedAi == (Object)null)
		{
			cachedAi = ((Component)this).GetComponent<ShadowStalkerAI>();
		}
		if ((Object)(object)cachedAi != (Object)null)
		{
			cachedAi.OnBiteAttackTriggered(targetObj);
		}
		if ((Object)(object)audioController != (Object)null)
		{
			audioController.PlayAttackScream();
		}
		float num = (((Object)(object)cachedAi != (Object)null && cachedAi.isVoidTitan) ? 16f : 8f);
		targetLiveMixin.TakeDamage(damageAmount, ((Component)this).transform.position + ((Component)this).transform.forward * num, (DamageType)0, ((Component)this).gameObject);
	}

	private void ApplyVehicleKnockback(Rigidbody targetRb, float linearForce)
	{
		if ((Object)(object)targetRb != (Object)null)
		{
			Vector3 val = ((Component)targetRb).transform.position - (((Component)this).transform.position + ((Component)this).transform.forward * 6f);
			Vector3 val2 = (val).normalized;
			val2 += Vector3.up * 0.15f;
			(val2).Normalize();
			targetRb.AddForce(val2 * linearForce, (ForceMode)1);
			targetRb.angularVelocity = Vector3.zero;
		}
	}

	private void ShakeCameraIfNearby(Vector3 impactPoint, float intensity)
	{
		if ((Object)(object)Player.main != (Object)null && (Object)(object)MainCameraControl.main != (Object)null)
		{
			float num = Vector3.Distance(((Component)Player.main).transform.position, impactPoint);
			if (num < 50f)
			{
				float num2 = Mathf.Clamp01(1f - num / 50f);
				MainCameraControl.main.ShakeCamera(intensity * num2, 1.2f, (ShakeMode)1, 1f);
			}
		}
	}
}
