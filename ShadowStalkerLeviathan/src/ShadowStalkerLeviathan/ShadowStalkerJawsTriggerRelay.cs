using UnityEngine;

namespace ShadowStalkerLeviathanMod;

public class ShadowStalkerJawsTriggerRelay : MonoBehaviour
{
	public ShadowStalkerMeleeAttack attackController;

	private void OnTriggerEnter(Collider other)
	{
		if (!((Object)(object)other == (Object)null) && !((Object)(object)attackController == (Object)null) && ((Behaviour)attackController).isActiveAndEnabled)
		{
			attackController.TryAttack(((Component)other).gameObject);
		}
	}
}
