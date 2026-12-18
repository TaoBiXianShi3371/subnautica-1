using UnityEngine;

namespace IceDragon.MonoBehaviours;

public class BabyIceDragonAggression : AggressiveWhenSeeTarget
{
	public bool ignoreVehicles = true;

	protected override GameObject GetAggressionTarget()
	{
		IEcoTarget obj = EcoRegionManager.main.FindNearestTarget(base.targetType, ((Component)this).transform.position, new EcoRegion.TargetFilter(NewIsTargetValid), base.maxSearchRings);
		return (obj != null) ? obj.GetGameObject() : null;
	}

	private bool NewIsTargetValid(IEcoTarget target)
	{
		return IsTargetValid((target != null) ? target.GetGameObject() : null);
	}

	private bool IsTargetValid(GameObject target)
	{
		if (target == null)
		{
			return false;
		}
		if ((Object)(object)target == (Object)(object)((Component)Player.main).gameObject)
		{
			return false;
		}
		if (ignoreVehicles && (Object)(object)Player.main.GetVehicle() != (Object)null && (Object)(object)target == (Object)(object)((Component)Player.main.GetVehicle()).gameObject)
		{
			return false;
		}
		return base.IsTargetValid(target);
	}
}
