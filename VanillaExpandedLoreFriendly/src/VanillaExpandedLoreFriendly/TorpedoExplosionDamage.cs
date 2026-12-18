using UnityEngine;
using Object = UnityEngine.Object;

namespace VanillaExpandedLoreFriendly;

public class TorpedoExplosionDamage : MonoBehaviour
{
	public float damage = 50f;

	public float radius = 3.95f;

	private void OnEnable()
	{
		Collider[] array = Physics.OverlapSphere(this.transform.position, radius, -1, (QueryTriggerInteraction)1);
		Collider[] array2 = array;
		foreach (Collider val in array2)
		{
			LiveMixin component = val.GetComponent<LiveMixin>();
			if ((component) != null)
			{
				component.TakeDamage(damage, this.transform.position, (DamageType)0, (GameObject)null);
			}
		}
		FMODAsset[] sounds_torpedoExplosion = Registries.sounds_torpedoExplosion;
		FMODUWE.PlayOneShot(sounds_torpedoExplosion[Random.Range(0, sounds_torpedoExplosion.Length)], this.transform.position, Plugin.ingameConfig.torpedoExplosionVolume);
	}
}
