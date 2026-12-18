using IceDragon.MonoBehaviours.FreezeEffect;
using IceDragon.Registration;
using UWE;
using UnityEngine;

namespace IceDragon.MonoBehaviours;

public class FrozenBrineItem : MonoBehaviour, IPropulsionCannonAmmo
{
	public float health = 10f;

	public void OnGrab()
	{
	}

	public void OnShoot()
	{
	}

	public void OnRelease()
	{
	}

	public void OnImpact()
	{
		Object.Destroy((Object)(object)((Component)this).gameObject);
		if (Vector3.Distance(((Component)this).transform.position, ((Component)MainCamera.camera).transform.position) < 40f)
		{
			FMODUWE.PlayOneShot(ModAudio.IceExplode, ((Component)this).transform.position, 1f);
		}
		int num = UWE.Utils.OverlapSphereIntoSharedBuffer(((Component)this).transform.position, 5f, -1, QueryTriggerInteraction.Collide);
		for (int i = 0; i < num; i++)
		{
			Collider val = UWE.Utils.sharedColliderBuffer[i];
			if (!((Object)(object)val == (Object)null))
			{
				AddIceFreeze(val);
			}
		}
	}

	public bool GetAllowedToGrab()
	{
		return true;
	}

	public bool GetAllowedToShoot()
	{
		return true;
	}

	public static void AddIceFreeze(Collider collider)
	{
		Rigidbody componentInParent = ((Component)collider).GetComponentInParent<Rigidbody>();
		if (!((Object)(object)componentInParent == (Object)null))
		{
			Radical.EnsureComponent<FreezeEntity>(((Component)componentInParent).gameObject);
		}
	}
}
