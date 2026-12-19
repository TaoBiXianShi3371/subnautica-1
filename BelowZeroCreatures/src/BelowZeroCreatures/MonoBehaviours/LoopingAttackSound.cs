using BelowZeroCreatures.BzCreatureAudio;
using FMOD.Studio;
using UnityEngine;

namespace BelowZeroCreatures.MonoBehaviours;

public class LoopingAttackSound : MonoBehaviour, IScheduledUpdateBehaviour, IManagedBehaviour
{
	private static readonly int Attacking = Animator.StringToHash("attacking");

	[SerializeField]
	private Animator animator;

	[SerializeField]
	private FMODAsset sound;

	[SerializeField]
	private float delay;

	[SerializeField]
	private Transform transformToPlayOn;

	[SerializeField]
	private FMOD_CustomLoopingEmitter emitter;

	private bool _wasAttacking;

	private float _timePlayNext;

	public int scheduledUpdateIndex { get; set; }

	public static void ApplyToCreature(GameObject creaturePrefab, float delay, string startSound, string eventName, Transform transformToPlayOn)
	{
		LoopingAttackSound loopingAttackSound = creaturePrefab.AddComponent<LoopingAttackSound>();
		loopingAttackSound.animator = creaturePrefab.GetComponentInChildren<Animator>();
		loopingAttackSound.sound = BzCreaturesAudio.GetBzCreatureFmodAsset(eventName);
		loopingAttackSound.delay = delay;
		loopingAttackSound.transformToPlayOn = transformToPlayOn;
		FMOD_CustomLoopingEmitter val = ((Component)transformToPlayOn).gameObject.AddComponent<FMOD_CustomLoopingEmitter>();
		((FMOD_CustomEmitter)val).followParent = true;
		((FMOD_CustomEmitter)val).playOnAwake = false;
		((FMOD_CustomEmitter)val).SetAsset(BzCreaturesAudio.GetBzCreatureFmodAsset(startSound));
		((FMOD_CustomEmitter)val).restartOnPlay = false;
		loopingAttackSound.emitter = val;
	}

	private void Start()
	{
		_timePlayNext = Time.time;
	}

	public void ScheduledUpdate()
	{
		if (Time.time < _timePlayNext)
		{
			return;
		}
		_timePlayNext = Time.time + delay;
		if (!animator.GetBool(Attacking))
		{
			_wasAttacking = false;
			((FMOD_CustomEmitter)emitter).Stop((STOP_MODE)0);
			return;
		}
		if (!_wasAttacking)
		{
			((FMOD_CustomEmitter)emitter).Play();
		}
		FMODUWE.PlayOneShot(sound, transformToPlayOn.position, 1f);
	}

	public string GetProfileTag()
	{
		return "LoopingAttackSound";
	}

	private void OnEnable()
	{
		UpdateSchedulerUtils.Register(this);
	}

	private void OnDisable()
	{
		UpdateSchedulerUtils.Deregister(this);
	}
}
