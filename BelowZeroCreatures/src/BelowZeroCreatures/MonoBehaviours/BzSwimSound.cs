using BelowZeroCreatures.BzCreatureAudio;
using UnityEngine;
using Object = UnityEngine.Object;

namespace BelowZeroCreatures.MonoBehaviours;

public class BzSwimSound : MonoBehaviour, IScheduledUpdateBehaviour, IManagedBehaviour
{
	[SerializeField]
	private FMODAsset[] sounds;

	[SerializeField]
	private LiveMixin liveMixin;

	[SerializeField]
	private float minDelay;

	[SerializeField]
	private float maxDelay;

	private float _timePlayNext;

	public int scheduledUpdateIndex { get; set; }

	public static void ApplyToCreature(GameObject creaturePrefab, float delay, params string[] swimSounds)
	{
		BzSwimSound bzSwimSound = creaturePrefab.AddComponent<BzSwimSound>();
		bzSwimSound.sounds = (FMODAsset[])(object)new FMODAsset[swimSounds.Length];
		for (int i = 0; i < swimSounds.Length; i++)
		{
			bzSwimSound.sounds[i] = BzCreaturesAudio.GetBzCreatureFmodAsset(swimSounds[i]);
		}
		bzSwimSound.minDelay = delay;
		bzSwimSound.maxDelay = delay + 0.5f;
		bzSwimSound.liveMixin = creaturePrefab.GetComponent<LiveMixin>();
	}

	private void Start()
	{
		_timePlayNext = Time.time + Random.Range(minDelay, maxDelay);
	}

	public void ScheduledUpdate()
	{
		if (!(Time.time < _timePlayNext))
		{
			if ((Object)(object)liveMixin != (Object)null && !liveMixin.IsAlive())
			{
				((Behaviour)this).enabled = false;
				return;
			}
			_timePlayNext = Time.time + Random.Range(minDelay, maxDelay);
			FMODAsset val = sounds[Random.Range(0, sounds.Length)];
			FMODUWE.PlayOneShot(val, ((Component)this).transform.position, 1f);
		}
	}

	public string GetProfileTag()
	{
		return "BzSwimSound";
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
