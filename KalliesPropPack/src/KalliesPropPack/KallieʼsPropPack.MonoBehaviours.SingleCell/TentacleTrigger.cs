using UnityEngine;

namespace KallieʼsPropPack.MonoBehaviours.SingleCell;

public class TentacleTrigger : MonoBehaviour
{
	public SclTentacleBehaviour tentacle;

	private void OnTriggerEnter(Collider other)
	{
		if ((Object)(object)((Component)other).gameObject.GetComponentInParent<SubRoot>() != (Object)null || (Object)(object)((Component)other).gameObject.GetComponentInParent<Vehicle>() != (Object)null)
		{
			tentacle.OnSensorFelt();
		}
	}
}
