using UnityEngine;

namespace IceDragon.MonoBehaviours;

public class BabyIceDragonTailUpdater : MonoBehaviour, IScheduledUpdateBehaviour, IManagedBehaviour
{
	public TrailManager manager;

	public float minSize = 0.1f;

	public float maxSize = 1f;

	public float minSnapSpeed = 10f;

	public float maxSnapSpeed = 80f;

	public int scheduledUpdateIndex { get; set; }

	public string GetProfileTag()
	{
		return "IceDragon.MonoBehaviours:BabyIceDragonTailUpdater";
	}

	public void ScheduledUpdate()
	{
		manager.segmentSnapSpeed = Mathf.Lerp(maxSnapSpeed, minSnapSpeed, Mathf.InverseLerp(minSize, maxSize, ((Component)this).transform.localScale.x));
	}

	private void OnEnable()
	{
		UpdateSchedulerUtils.Register((IScheduledUpdateBehaviour)(object)this);
	}

	private void OnDisable()
	{
		UpdateSchedulerUtils.Deregister((IScheduledUpdateBehaviour)(object)this);
	}
}
