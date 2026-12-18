using FMOD.Studio;
using UnityEngine;

namespace IceDragon.MonoBehaviours;

public class IceDragonGrab : MonoBehaviour
{
	private enum VehicleType
	{
		None,
		Seamoth,
		Exosuit,
		Modded
	}

	public Creature creature;

	public Transform seamothAttachPoint;

	public FMOD_CustomEmitter grabSound;

	public float damagePerSecond = 17f;

	public float duration = 9.33f;

	public ParticleSystem coldEffect;

	private Vehicle _holdingVehicle;

	private VehicleType _holdingVehicleType;

	private float _timeVehicleGrabbed;

	private float _timeVehicleReleased;

	private Quaternion _vehicleInitialRotation;

	private Vector3 _vehicleInitialPosition;

	private static readonly int GrabSmall = Animator.StringToHash("grab_small");

	private static readonly int GrabLarge = Animator.StringToHash("grab_large");

	public void GrabModdedVehicle(Vehicle vehicle)
	{
		GrabVehicle(vehicle, VehicleType.Modded);
	}

	public void GrabSeamoth(SeaMoth seamoth)
	{
		GrabVehicle((Vehicle)(object)seamoth, VehicleType.Seamoth);
	}

	public void GrabExosuit(Exosuit exosuit)
	{
		GrabVehicle((Vehicle)(object)exosuit, VehicleType.Exosuit);
	}

	private void GrabVehicle(Vehicle vehicle, VehicleType type)
	{
		vehicle.SetPhysicsGrabbed(true);
		_holdingVehicle = vehicle;
		_holdingVehicleType = type;
		if (_holdingVehicleType == VehicleType.Exosuit)
		{
			SafeAnimator.SetBool(_holdingVehicle.mainAnimator, "reaper_attack", true);
			Exosuit component = ((Component)_holdingVehicle).GetComponent<Exosuit>();
			if ((Object)(object)component != (Object)null)
			{
				component.cinematicMode = true;
			}
		}
		creature.Aggression.Value = 0f;
		_timeVehicleGrabbed = Time.time;
		_vehicleInitialRotation = ((Component)vehicle).transform.rotation;
		_vehicleInitialPosition = ((Component)vehicle).transform.position;
		grabSound.Play();
		((MonoBehaviour)this).InvokeRepeating("DamageVehicle", 1f, 1f);
		((MonoBehaviour)this).InvokeRepeating("DamagePlayer", 1f, 0.4f);
		((MonoBehaviour)this).Invoke("ReleaseVehicle", duration);
		coldEffect.Play();
	}

	public bool GetCanGrabVehicle()
	{
		if (_timeVehicleReleased + 10f < Time.time)
		{
			return !IsHoldingVehicle();
		}
		return false;
	}

	public void ReleaseVehicle()
	{
		if ((Object)(object)_holdingVehicle != (Object)null)
		{
			if (_holdingVehicleType == VehicleType.Exosuit)
			{
				SafeAnimator.SetBool(_holdingVehicle.mainAnimator, "reaper_attack", false);
				Exosuit component = ((Component)_holdingVehicle).GetComponent<Exosuit>();
				if ((Object)(object)component != (Object)null)
				{
					component.cinematicMode = false;
				}
			}
			_holdingVehicle.SetPhysicsGrabbed(false);
			_holdingVehicle = null;
			_timeVehicleReleased = Time.time;
		}
		_holdingVehicleType = VehicleType.None;
		((MonoBehaviour)this).CancelInvoke("DamageVehicle");
		((MonoBehaviour)this).CancelInvoke("DamagePlayer");
		grabSound.Stop(STOP_MODE.ALLOWFADEOUT);
		coldEffect.Stop();
	}

	private void DamageVehicle()
	{
		if (!((Object)(object)_holdingVehicle == (Object)null))
		{
			_holdingVehicle.liveMixin.TakeDamage(damagePerSecond, default(Vector3), DamageType.Normal, null);
		}
	}

	private void DamagePlayer()
	{
		if (!((Object)(object)_holdingVehicle == (Object)null))
		{
			Player main = Player.main;
			if ((Object)(object)main.GetVehicle() == (Object)(object)_holdingVehicle)
			{
				main.liveMixin.TakeDamage(1f, transform.position, DamageType.Cold, null);
			}
		}
	}

	public void OnTakeDamage(DamageInfo damageInfo)
	{
		DamageType type = damageInfo.type;
		if ((type == DamageType.Poison || type == DamageType.Electrical) && _holdingVehicle != null)
		{
			ReleaseVehicle();
		}
	}

	public void Update()
	{
		if (_holdingVehicleType != 0 && (Object)(object)_holdingVehicle == (Object)null)
		{
			ReleaseVehicle();
		}
		creature.GetAnimator().SetBool(GrabSmall, IsHoldingSeamoth());
		creature.GetAnimator().SetBool(GrabLarge, IsHoldingLargeVehicle());
		if (!((Object)(object)_holdingVehicle == (Object)null))
		{
			float num = Mathf.Clamp01(Time.time - _timeVehicleGrabbed);
			if (num >= 1f)
			{
				((Component)_holdingVehicle).transform.position = seamothAttachPoint.position;
				((Component)_holdingVehicle).transform.rotation = ((Component)seamothAttachPoint).transform.rotation;
			}
			else
			{
				((Component)_holdingVehicle).transform.position = (seamothAttachPoint.position - _vehicleInitialPosition) * num + _vehicleInitialPosition;
				((Component)_holdingVehicle).transform.rotation = Quaternion.Lerp(_vehicleInitialRotation, ((Component)seamothAttachPoint).transform.rotation, num);
			}
		}
	}

	private void OnDisable()
	{
		if ((Object)(object)_holdingVehicle != (Object)null)
		{
			ReleaseVehicle();
		}
	}

	public bool IsHoldingVehicle()
	{
		return (Object)(object)_holdingVehicle != (Object)null;
	}

	public bool IsHoldingSmallVehicle()
	{
		return IsHoldingSeamoth();
	}

	public bool IsHoldingLargeVehicle()
	{
		VehicleType holdingVehicleType = _holdingVehicleType;
		if (holdingVehicleType == VehicleType.Exosuit || holdingVehicleType == VehicleType.Modded)
		{
			return (Object)(object)_holdingVehicle != (Object)null;
		}
		return false;
	}

	public bool IsHoldingSeamoth()
	{
		if (_holdingVehicleType == VehicleType.Seamoth)
		{
			return (Object)(object)_holdingVehicle != (Object)null;
		}
		return false;
	}

	public bool IsHoldingExosuit()
	{
		if (_holdingVehicleType == VehicleType.Exosuit)
		{
			return (Object)(object)_holdingVehicle != (Object)null;
		}
		return false;
	}
}
