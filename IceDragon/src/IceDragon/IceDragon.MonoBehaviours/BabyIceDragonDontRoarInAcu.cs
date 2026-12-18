using ECCLibrary.Mono;
using UnityEngine;

namespace IceDragon.MonoBehaviours;

public class BabyIceDragonDontRoarInAcu : MonoBehaviour, IScheduledUpdateBehaviour, IManagedBehaviour
{
	public CreatureVoice voice;

	public WaterParkCreature creature;

	public int scheduledUpdateIndex { get; set; }

	public string GetProfileTag()
	{
		return "IceDragon.MonoBehaviours:BabyIceDragonDontRoarInACU";
	}

	public void ScheduledUpdate()
	{
		((Behaviour)voice).enabled = !((WaterParkItem)creature).IsInsideWaterPark();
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
