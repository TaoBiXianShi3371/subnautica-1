using BelowZeroCreatures.BzCreatureAudio;
using UnityEngine;
using Object = UnityEngine.Object;

namespace BelowZeroCreatures.MonoBehaviours;

public class BzCreatureVoice : MonoBehaviour, IScheduledUpdateBehaviour, IManagedBehaviour
{
	private static readonly int CallVariantParam = Animator.StringToHash("callVariant");

	[SerializeField]
	private int roarTriggerParam;

	[SerializeField]
	internal FMOD_CustomEmitter emitter;

	[SerializeField]
	private Animator animator;

	[SerializeField]
	private LiveMixin liveMixin;

	[SerializeField]
	private FMODAsset[] sounds;

	[SerializeField]
	private float minDelay;

	[SerializeField]
	private float maxDelay;

	[SerializeField]
	internal int minCallVariant = 1;

	[SerializeField]
	internal int maxCallVariant;

	[SerializeField]
	internal bool callVariantMatchesSoundIndex;

	[SerializeField]
	internal Transform emitterTransform;

	private float _timePlayNext;

	public int scheduledUpdateIndex { get; set; }

	public static BzCreatureVoice StartApplyingToCreature(GameObject creaturePrefab, string triggerName, float minDelay, float maxDelay, params string[] roarSounds)
	{
		BzCreatureVoice bzCreatureVoice = creaturePrefab.AddComponent<BzCreatureVoice>();
		bzCreatureVoice.animator = creaturePrefab.GetComponentInChildren<Animator>();
		bzCreatureVoice.sounds = (FMODAsset[])(object)new FMODAsset[roarSounds.Length];
		for (int i = 0; i < roarSounds.Length; i++)
		{
			bzCreatureVoice.sounds[i] = BzCreaturesAudio.GetBzCreatureFmodAsset(roarSounds[i]);
		}
		bzCreatureVoice.minDelay = minDelay;
		bzCreatureVoice.maxDelay = maxDelay;
		if (!string.IsNullOrEmpty(triggerName))
		{
			bzCreatureVoice.roarTriggerParam = Animator.StringToHash(triggerName);
		}
		bzCreatureVoice.emitterTransform = creaturePrefab.transform;
		bzCreatureVoice.liveMixin = creaturePrefab.GetComponent<LiveMixin>();
		return bzCreatureVoice;
	}

	private void Start()
	{
		_timePlayNext = Time.time + Random.Range(minDelay, maxDelay) * Random.value;
	}

	public void ScheduledUpdate()
	{
		if (!(Time.time < _timePlayNext))
		{
			_timePlayNext = Time.time + Random.Range(minDelay, maxDelay);
			Play();
		}
	}

	private void Play()
	{
		if ((Object)(object)liveMixin != (Object)null && !liveMixin.IsAlive())
		{
			((Behaviour)this).enabled = false;
			return;
		}
		int num = Random.Range(0, sounds.Length);
		if (callVariantMatchesSoundIndex)
		{
			animator.SetInteger(CallVariantParam, num + minCallVariant);
		}
		else if (maxCallVariant > 0)
		{
			animator.SetInteger(CallVariantParam, Random.Range(minCallVariant, maxCallVariant + 1));
		}
		if (animator != null && roarTriggerParam != 0)
		{
			animator.SetTrigger(roarTriggerParam);
		}
		FMODAsset asset = sounds[num];
		emitter.SetAsset(asset);
		emitter.Play();
	}

	public string GetProfileTag()
	{
		return "BzCreatureRoar";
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
