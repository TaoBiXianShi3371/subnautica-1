using UWE;
using UnityEngine;

namespace IceDragon.MonoBehaviours;

public class IceDragonMeleeAttack : MonoBehaviour, IManagedUpdateBehaviour, IManagedBehaviour
{
	private static readonly int BiteAnimID = Animator.StringToHash("bite");

	private static readonly int LowerBiteAnimID = Animator.StringToHash("lower_bite");

	public float biteAggressionThreshold = 0.2f;

	public float biteInterval = 3f;

	public float normalBiteDuration = 0.5f;

	public float reachBiteDuration = 1.5f;

	public float biteDamage = 100f;

	public float cyclopsDamage = 240f;

	private float _timeLastBite;

	public float biteAggressionDecrement = 0.4f;

	public IceDragonGrab grab;

	public GameObject mouth;

	public GameObject lowerTrigger;

	public LastTarget lastTarget;

	public Creature creature;

	public LiveMixin liveMixin;

	public Animator animator;

	public FMOD_CustomEmitter biteSoundEmitter;

	public PlayerCinematicController cinematicController;

	public GameObject damageFX;

	public bool ignoreSameKind = false;

	public bool canBiteCreature = true;

	public bool canBitePlayer = true;

	public bool canBiteVehicle = true;

	public bool canBiteCyclops = true;

	private bool _frozen;

	private bool _wasBiting;

	private bool _initBiting;

	private bool _lastBiteIsLower;

	private bool _lastBiteIsLowerAndOnPlayer;

	public int managedUpdateIndex { get; set; }

	public string GetProfileTag()
	{
		return "IceDragonMeleeAttack";
	}

	private void OnEnable()
	{
		BehaviourUpdateUtils.Register((IManagedUpdateBehaviour)(object)this);
	}

	protected virtual void OnDisable()
	{
		BehaviourUpdateUtils.Deregister((IManagedUpdateBehaviour)(object)this);
		animator.SetBool(BiteAnimID, false);
		animator.SetBool(LowerBiteAnimID, false);
		_wasBiting = false;
	}

	private void OnDestroy()
	{
		BehaviourUpdateUtils.Deregister((IManagedUpdateBehaviour)(object)this);
	}

	private bool CanBite(GameObject target)
	{
		if (_frozen)
		{
			return false;
		}
		if (creature.Aggression.Value < biteAggressionThreshold)
		{
			return false;
		}
		if (Time.time < _timeLastBite + biteInterval)
		{
			return false;
		}
		return CanDealDamageTo(target);
	}

	private bool CanDealDamageTo(GameObject target)
	{
		Player component = target.GetComponent<Player>();
		if ((Object)(object)component != (Object)null && !component.CanBeAttacked())
		{
			return false;
		}
		bool flag = (Object)(object)target.GetComponent<SubControl>() != (Object)null;
		if (flag && (Object)(object)target != (Object)(object)lastTarget.target)
		{
			return false;
		}
		if ((!canBitePlayer || (Object)(object)component == (Object)null) && (!canBiteCreature || (Object)(object)target.GetComponent<Creature>() == (Object)null) && (!canBiteVehicle || (Object)(object)target.GetComponent<Vehicle>() == (Object)null) && (!canBiteCyclops || (!flag && (Object)(object)target.GetComponent<CyclopsDecoy>() == (Object)null)))
		{
			return false;
		}
		Vector3 val = target.transform.position - ((Component)this).transform.position;
		float magnitude = ((Vector3)val).magnitude;
		int num = UWE.Utils.RaycastIntoSharedBuffer(((Component)this).transform.position, val, magnitude, -5, QueryTriggerInteraction.Ignore);
		for (int i = 0; i < num; i++)
		{
			Collider collider = ((RaycastHit)UWE.Utils.sharedHitBuffer[i]).collider;
			GameObject val2 = (((Object)(object)collider.attachedRigidbody != (Object)null) ? ((Component)collider.attachedRigidbody).gameObject : ((Component)collider).gameObject);
			if (!((Object)(object)val2 == (Object)(object)target) && !((Object)(object)val2 == (Object)(object)((Component)this).gameObject) && !((Object)(object)val2.GetComponent<Creature>() != (Object)null))
			{
				return false;
			}
		}
		return true;
	}

	private float GetBiteDamage(GameObject target)
	{
		if ((Object)(object)target.GetComponent<SubControl>() != (Object)null)
		{
			return cyclopsDamage;
		}
		return biteDamage;
	}

	private GameObject GetTarget(Collider collider)
	{
		GameObject gameObject = ((Component)collider).gameObject;
		if ((Object)(object)gameObject.GetComponent<LiveMixin>() == (Object)null && (Object)(object)collider.attachedRigidbody != (Object)null)
		{
			gameObject = ((Component)collider.attachedRigidbody).gameObject;
		}
		return gameObject;
	}

	public void OnTouch(Collider collider, bool lower)
	{
		if (!liveMixin.IsAlive() || !(Time.time > _timeLastBite + biteInterval) || !(creature.Aggression.Value >= 0.5f))
		{
			return;
		}
		GameObject target = GetTarget(collider);
		if (grab.IsHoldingVehicle())
		{
			return;
		}
		Player component = target.GetComponent<Player>();
		_lastBiteIsLower = lower;
		_lastBiteIsLowerAndOnPlayer = lower && (Object)(object)component != (Object)null;
		if ((Object)(object)component != (Object)null && component.CanBeAttacked() && !component.cinematicModeActive && (Object)(object)component.GetVehicle() == (Object)null)
		{
			float num = DamageSystem.CalculateDamage(biteDamage, DamageType.Normal, ((Component)component).gameObject, (GameObject)null);
			if (((Component)component).GetComponent<LiveMixin>().health - num <= 0f)
			{
				KillPlayer(lower);
				return;
			}
		}
		if (!lower && grab.GetCanGrabVehicle())
		{
			bool flag = false;
			SeaMoth component2 = target.GetComponent<SeaMoth>();
			if (component2 != null && !((Vehicle)component2).docked)
			{
				grab.GrabSeamoth(component2);
				flag = true;
			}
			Exosuit component3 = target.GetComponent<Exosuit>();
			if (component3 != null && !((Vehicle)component3).docked)
			{
				grab.GrabExosuit(component3);
				flag = true;
			}
			if (!flag)
			{
				Vehicle component4 = target.GetComponent<Vehicle>();
				if (component4 != null && !component4.docked)
				{
					grab.GrabModdedVehicle(component4);
					flag = true;
				}
			}
			if (flag)
			{
				return;
			}
		}
		OnTouchNormalPrey(collider, lower);
	}

	private void KillPlayer(bool lower)
	{
		_lastBiteIsLower = lower;
		_timeLastBite = Time.time;
		((MonoBehaviour)this).Invoke("StartCinematic", lower ? 0.06f : 0f);
		((MonoBehaviour)this).Invoke("DealDamageToPlayerForKill", 0.8f);
	}

	private void StartCinematic()
	{
		cinematicController.StartCinematicMode(Player.main);
	}

	private void DealDamageToPlayerForKill()
	{
		cinematicController.OnPlayerCinematicModeEnd();
		Player.main.liveMixin.TakeDamage(biteDamage * 2f, default(Vector3), DamageType.Normal, ((Component)this).gameObject);
	}

	private void OnTouchNormalPrey(Collider collider, bool lower)
	{
		if (!((Behaviour)this).enabled)
		{
			return;
		}
		GameObject target = GetTarget(collider);
		if ((ignoreSameKind && CreatureData.GetCreatureType(((Component)this).gameObject) == CreatureData.GetCreatureType(target)) || !liveMixin.IsAlive() || !CanBite(target))
		{
			return;
		}
		_timeLastBite = Time.time;
		LiveMixin component = target.GetComponent<LiveMixin>();
		if ((Object)(object)component != (Object)null && component.IsAlive())
		{
			if (_lastBiteIsLowerAndOnPlayer)
			{
				((MonoBehaviour)this).Invoke("DelayedDamagePlayer", 0.84f);
			}
			else
			{
				component.TakeDamage(GetBiteDamage(target), default(Vector3), DamageType.Normal, ((Component)this).gameObject);
			}
			component.NotifyCreatureDeathsOfCreatureAttack();
		}
		Vector3 val = collider.ClosestPointOnBounds((lower ? lowerTrigger : mouth).transform.position);
		if ((Object)(object)damageFX != (Object)null)
		{
			Object.Instantiate<GameObject>(damageFX, val, damageFX.transform.rotation);
		}
		biteSoundEmitter.Play();
		creature.Aggression.Add(0f - biteAggressionDecrement);
		gameObject.SendMessage("OnMeleeAttack", target, SendMessageOptions.DontRequireReceiver);
	}

	private void DelayedDamagePlayer()
	{
		Player.main.liveMixin.TakeDamage(GetBiteDamage(((Component)Player.main).gameObject), default(Vector3), DamageType.Normal, ((Component)this).gameObject);
	}

	private bool CanEat(BehaviourType behaviourType, bool holdingByPlayer = false)
	{
		return behaviourType == BehaviourType.SmallFish || behaviourType == BehaviourType.MediumFish || behaviourType == BehaviourType.Shark;
	}

	private bool TryEat(GameObject preyGameObject, bool holdingByPlayer = false)
	{
		BehaviourType behaviourType = CreatureData.GetBehaviourType(preyGameObject);
		if (!CanEat(behaviourType, holdingByPlayer))
		{
			return false;
		}
		((Component)this).SendMessage("OnFishEat", (object)preyGameObject, (SendMessageOptions)1);
		Peeper component = preyGameObject.GetComponent<Peeper>();
		if ((Object)(object)component != (Object)null && component.isHero)
		{
			InfectedMixin component2 = ((Component)this).GetComponent<InfectedMixin>();
			if ((Object)(object)component2 != (Object)null)
			{
				component2.Heal(0.5f);
			}
		}
		LiveMixin component3 = preyGameObject.GetComponent<LiveMixin>();
		if ((Object)(object)component3 != (Object)null && component3.IsAlive())
		{
			component3.Kill(DamageType.Normal);
		}
		if ((Object)(object)preyGameObject.GetComponent<Creature>() != (Object)null)
		{
			Object.Destroy((Object)(object)preyGameObject);
		}
		return true;
	}

	public void ManagedUpdate()
	{
		bool flag = Time.time - _timeLastBite < (_lastBiteIsLower ? reachBiteDuration : normalBiteDuration);
		if (flag != _wasBiting || !_initBiting)
		{
			animator.SetBool(BiteAnimID, flag && !_lastBiteIsLower);
			animator.SetBool(LowerBiteAnimID, flag && _lastBiteIsLower);
		}
		_wasBiting = flag;
		_initBiting = true;
	}

	public void OnFreezeByStasisSphere()
	{
		_frozen = true;
	}

	public void OnUnfreezeByStasisSphere()
	{
		_frozen = false;
	}

	private void OnKill()
	{
		((Behaviour)this).enabled = false;
	}
}
