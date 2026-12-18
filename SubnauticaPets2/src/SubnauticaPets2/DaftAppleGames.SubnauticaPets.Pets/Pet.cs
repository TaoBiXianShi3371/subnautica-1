using System.Collections;
using DaftAppleGames.ModTools.Extensions;
using Nautilus.Assets;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaftAppleGames.SubnauticaPets.Pets;

internal class Pet : MonoBehaviour
{
	[SerializeField]
	private float scaleFactor = 1f;

	internal float timeBeforePetNeutral = 1800f;

	internal float timeBeforePetSad = 3600f;

	internal float timeBeforePetDevastated = 5400f;

	private float _timeSinceLastInteraction;

	private static readonly int Dead = Animator.StringToHash("dead");

	private PetStateController _petStateController;

	private MoveOnSurface _moveOnSurface;

	private MoveOnGround _moveOnGround;

	private Animator _animator;

	private PetAnimator _petAnimator;

	private FMOD_CustomEmitter _fmodEmitter;

	private TechTag _techTag;

	private PrefabIdentifier _prefabIdentifier;

	private SkyApplier _skyApplier;

	private readonly RaycastHit[] _baseCheckCache = (RaycastHit[])(object)new RaycastHit[10];

	private Ray _rayOrigin;

	private BaseRoot _baseRootCache;

	private bool _canMove;

	private const float DelayBeforeDestroy = 10f;

	private LiveMixin _liveMixin;

	private Rigidbody _rigidBody;

	internal Base Base { get; set; }

	internal PetHappiness Happiness { get; private set; }

	internal string BaseId
	{
		get
		{
			if (!((Object)(object)Base != (Object)null))
			{
				return "NO BASE!";
			}
			return ((UniqueIdentifier)((Component)Base).GetComponent<PrefabIdentifier>()).Id;
		}
	}

	internal float ScaleFactor => scaleFactor;

	internal TechType TechType => _techTag.type;

	internal string PrefabId => ((UniqueIdentifier)_prefabIdentifier).Id;

	internal bool IsDead { get; private set; }

	internal string PetTypeString
	{
		get
		{
			if ((Object)(object)_techTag == (Object)null)
			{
				SubnauticaPetsPlugin.ModDebugLog.LogDebug("Pet _techTag is null!!!");
				return "Unknown";
			}
			return _techTag.type.ToString().Substring(0, _techTag.type.ToString().Length - 3).AddSpacesInCamelCase();
		}
	}

	internal string PetNameString => PetName.AddSpacesInCamelCase();

	internal string PetName { get; set; }

	private void OnDisable()
	{
		SubnauticaPetsPlugin.PetSaver.UnregisterPet(this);
	}

	private void Awake()
	{
		_animator = ((Component)this).GetComponentInChildren<Animator>();
		((Behaviour)_animator).enabled = true;
		_techTag = ((Component)this).GetComponent<TechTag>();
		_prefabIdentifier = ((Component)this).GetComponent<PrefabIdentifier>();
		_liveMixin = ((Component)this).GetComponent<LiveMixin>();
		_skyApplier = ((Component)this).GetComponent<SkyApplier>();
		_fmodEmitter = ((Component)this).GetComponent<FMOD_CustomEmitter>();
		_rigidBody = ((Component)this).GetComponent<Rigidbody>();
		_petAnimator = ((Component)this).GetComponent<PetAnimator>();
	}

	private void Start()
	{
		if (!((Object)((Component)this).gameObject).name.Contains("Clone"))
		{
			SubnauticaPetsPlugin.ModDebugLog.LogDebug("Start called on Pet Prefab: " + ((Object)((Component)this).gameObject).name);
			return;
		}
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("In Pet Start for: " + ((Object)((Component)this).gameObject).name);
		UpdateActions();
		SetMoveMethod();
		((MonoBehaviour)this).StartCoroutine(CleanUpComponentsAfterDelay());
		LoadPetData();
		DeriveBase();
		SubnauticaPetsPlugin.PetSaver.RegisterPet(this);
	}

	private void SetPetHappiness()
	{
		_timeSinceLastInteraction += Time.deltaTime;
		if (_timeSinceLastInteraction < timeBeforePetNeutral)
		{
			Happiness = PetHappiness.Happy;
		}
		else if (_timeSinceLastInteraction < timeBeforePetSad)
		{
			Happiness = PetHappiness.Neutral;
		}
		else if (_timeSinceLastInteraction < timeBeforePetDevastated)
		{
			Happiness = PetHappiness.Sad;
		}
		else
		{
			Happiness = PetHappiness.Devastated;
		}
	}

	private void ParentToBase()
	{
		if ((Base) != null && !((Object)(object)((Component)this).transform.parent == (Object)(object)((Component)Base).transform))
		{
			SubnauticaPetsPlugin.ModDebugLog.LogDebug("Fixing parent for " + PetName);
			((Component)this).transform.SetParent(((Component)Base).transform);
			_skyApplier.SetSky((Skies)3);
		}
	}

	private void DeriveBase()
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("In DeriveBase for " + PetName);
		if ((Base) != null)
		{
			SubnauticaPetsPlugin.ModDebugLog.LogDebug("Base already set!");
			return;
		}
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("Base not set");
		if ((((Component)this).transform.parent) != null)
		{
			SubnauticaPetsPlugin.ModDebugLog.LogDebug("Looking for BaseRoot in parent");
			Base = ((Component)((Component)this).transform.parent).GetComponent<Base>();
			if ((Base) != null)
			{
				SubnauticaPetsPlugin.ModDebugLog.LogDebug("Setting Base to: " + ((Object)((Component)Base).gameObject).name + "...");
				return;
			}
		}
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("Looking for Base via RayCast...");
		_rayOrigin = new Ray(((Component)this).transform.position, ((Component)this).transform.up);
		int num = Physics.RaycastNonAlloc(_rayOrigin, _baseCheckCache, 10f);
		SubnauticaPetsPlugin.ModDebugLog.LogDebug($"RayCast hit {num} colliders");
		for (int i = 0; i < num; i++)
		{
			SubnauticaPetsPlugin.ModDebugLog.LogDebug("Looking in " + ((Component)_baseCheckCache[i].collider).gameObject.name + ".");
			Base = ((Component)_baseCheckCache[i].collider).transform.parent.GetComponentInChildren<Base>(true);
			if ((Base) != null)
			{
				SubnauticaPetsPlugin.ModDebugLog.LogDebug("Found BaseRoot in " + ((Object)((Component)Base).gameObject).name);
				return;
			}
		}
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("Can't find Base for Pet " + PetName + "!");
	}

	internal void LoadPetData()
	{
		if (SubnauticaPetsPlugin.LoadedPetDetailsHashSet == null)
		{
			return;
		}
		foreach (PetSaver.PetDetails item in SubnauticaPetsPlugin.LoadedPetDetailsHashSet)
		{
			if (item.PrefabId == PrefabId)
			{
				SubnauticaPetsPlugin.ModDebugLog.LogDebug("Pet: Found " + item.PrefabId + ", assigning Pet name");
				PetName = item.PetName;
				break;
			}
		}
	}

	private void LogPetData(string identifier)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug($"{identifier}: GameObject is: {((Object)((Component)this).gameObject).name}, ObjectId is: {((Object)((Component)this).gameObject).GetInstanceID()}, " + $"Transform is: ({((Component)this).gameObject.transform.position.x},{((Component)this).gameObject.transform.position.y}, {((Component)this).gameObject.transform.position.z}), Type is: {PetTypeString}, PrefabId is: {PrefabId}");
	}

	private void CleanUpComponents()
	{
		((Component)this).gameObject.DestroyComponentsInChildren<Constructable>();
		((Component)this).gameObject.DestroyComponentsInChildren<Pickupable>();
	}

	private IEnumerator CleanUpComponentsAfterDelay()
	{
		yield return (object)new WaitForSeconds(2f);
		CleanUpComponents();
	}

	private void SetMoveMethod()
	{
		_moveOnSurface = ((Component)this).GetComponent<MoveOnSurface>();
		_moveOnGround = ((Component)this).GetComponent<MoveOnGround>();
		_petStateController = ((Component)this).GetComponent<PetStateController>();
		_canMove = (_moveOnGround) != null || (_moveOnSurface) != null || (_petStateController) != null;
		if (!_canMove)
		{
			SubnauticaPetsPlugin.ModDebugLog.LogDebug("Pet: No ground movement behaviour found. Cannot move to player!");
		}
	}

	internal void PlaySound()
	{
		if ((_fmodEmitter) != null)
		{
			_fmodEmitter.Play();
		}
	}

	internal void PlayAnimation()
	{
		if ((_petAnimator) == null && (_animator) != null)
		{
			_animator.SetTrigger("flinch");
			PlaySound();
		}
		else if ((_petAnimator) != null)
		{
			_petAnimator.PlayRandomBodyAnim(playSound: true);
			_petAnimator.PlayRandomFaceAnim();
		}
		else
		{
			SubnauticaPetsPlugin.ModDebugLog.LogDebug("Pet: No animator found, so can't play animation.");
		}
	}

	internal void MoveToPlayer()
	{
		Vector3 val;
		if (!_canMove)
		{
			SubnauticaPetsPlugin.ModDebugLog.LogDebug("Pet: No movement component found, so can't walk to player");
		}
		else if ((_moveOnSurface) != null)
		{
			WalkBehaviour walkBehaviour = _moveOnSurface.walkBehaviour;
			Vector3 position = ((Component)Player.main).transform.position;
			val = ((Component)Player.main).transform.position - ((Component)this).transform.position;
			((SwimBehaviour)walkBehaviour).SwimTo(position, val.normalized, _moveOnSurface.moveVelocity);
		}
		else if ((_moveOnGround) != null)
		{
			SwimBehaviour swimBehaviour = ((Component)_moveOnGround).GetComponent<SwimBehaviour>();
			Vector3 position2 = ((Component)Player.main).transform.position;
			val = ((Component)Player.main).transform.position - ((Component)this).transform.position;
			swimBehaviour.SwimTo(position2, val.normalized, _moveOnGround.swimVelocity);
		}
		else if ((_petStateController) != null)
		{
			_petStateController.MoveToPosition(((Component)Player.main).transform.position);
		}
	}

	internal void UpdateActions()
	{
		Creature component = ((Component)this).GetComponent<Creature>();
		if ((component) != null)
		{
			component.ScanCreatureActions();
		}
	}

	internal void OnKill()
	{
		if (!IsDead)
		{
			IsDead = true;
			_rigidBody.collisionDetectionMode = (CollisionDetectionMode)3;
			_rigidBody.isKinematic = true;
			if ((_petStateController) != null)
			{
				_petStateController.Kill();
			}
			Happiness = PetHappiness.Dead;
			SubnauticaPetsPlugin.PetSaver.UnregisterPet(this, removeSavedDetails: true);
			SubnauticaPetsPlugin.ModDebugLog.LogDebug("Picked up the OnKill message in " + ((Object)((Component)this).gameObject).name);
			if (!string.IsNullOrEmpty(PetNameString))
			{
				ErrorMessage.AddMessage(Language.main.Get("Alert_PetDeadFarewell") + " " + PetNameString + "! " + Language.main.Get("Alert_PetDeadGoodBoy") + " " + PetTypeString + "!");
			}
			((MonoBehaviour)this).StartCoroutine(DestroyAfterDelay());
		}
	}

	internal void Kill()
	{
		if ((_liveMixin) != null)
		{
			_liveMixin.Kill((DamageType)0);
		}
	}

	private IEnumerator DestroyAfterDelay()
	{
		yield return (object)new WaitForSeconds(10f);
		Object.Destroy((Object)(object)((Component)this).gameObject);
	}

	internal static void KillAllPets()
	{
		Pet[] array = Object.FindObjectsOfType<Pet>();
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Kill();
		}
	}

	internal static bool IsPetTechType(TechType techType)
	{
		if (techType != AlienRobotPrefab.Info.TechType && techType != CaveCrawlerPrefab.Info.TechType && techType != BloodCrawlerPrefab.Info.TechType && techType != CrabSquidPrefab.Info.TechType && techType != CustomPetPrefabs.CatPetPrefab.Info.TechType && techType != CustomPetPrefabs.DogPetPrefab.Info.TechType && techType != CustomPetPrefabs.RabbitPetPrefab.Info.TechType && techType != CustomPetPrefabs.SealPetPrefab.Info.TechType && techType != CustomPetPrefabs.WalrusPetPrefab.Info.TechType)
		{
			return techType == CustomPetPrefabs.FoxPetPrefab.Info.TechType;
		}
		return true;
	}
}
