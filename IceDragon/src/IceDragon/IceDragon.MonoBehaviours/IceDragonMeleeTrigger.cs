using UnityEngine;

namespace IceDragon.MonoBehaviours;

public class IceDragonMeleeTrigger : MonoBehaviour
{
	public IceDragonMeleeAttack melee;

	public bool lower;

	private void OnTriggerEnter(Collider collider)
	{
		if ((!collider.isTrigger || ((Component)collider).gameObject.layer == LayerID.Useable) && (!lower || ((Component)collider).gameObject.CompareTag("Player") || ((Component)collider).gameObject.layer == LayerID.Vehicle))
		{
			melee.OnTouch(collider, lower);
		}
	}
}
