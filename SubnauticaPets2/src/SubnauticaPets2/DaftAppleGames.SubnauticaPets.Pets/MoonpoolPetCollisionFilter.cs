using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaftAppleGames.SubnauticaPets.Pets;

internal class MoonpoolPetCollisionFilter : MonoBehaviour
{
	private readonly HashSet<Collider> ignoredColliders = new HashSet<Collider>();

	private BoxCollider blockerCollider;

	private BoxCollider filterTrigger;

	internal void Init(BoxCollider moonpoolBlocker, BoxCollider moonpoolFilterTrigger)
	{
		blockerCollider = moonpoolBlocker;
		filterTrigger = moonpoolFilterTrigger;
	}

	internal void PrimeExistingOverlaps()
	{
		if ((blockerCollider) != null && (filterTrigger) != null)
		{
			Physics.SyncTransforms();
			Bounds bounds = ((Collider)filterTrigger).bounds;
			Vector3 center = bounds.center;
			bounds = ((Collider)filterTrigger).bounds;
			Collider[] array = Physics.OverlapBox(center, bounds.extents, ((Component)filterTrigger).transform.rotation, -1, QueryTriggerInteraction.Ignore);
			foreach (Collider other in array)
			{
				IgnoreForNonPet(other);
			}
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		IgnoreForNonPet(other);
	}

	private void OnTriggerExit(Collider other)
	{
		if ((other) != null && ignoredColliders.Remove(other) && (blockerCollider) != null)
		{
			Physics.IgnoreCollision((Collider)(object)blockerCollider, other, false);
		}
	}

	private void OnDisable()
	{
		RestoreIgnoredCollisions();
	}

	private void OnDestroy()
	{
		RestoreIgnoredCollisions();
	}

	private void IgnoreForNonPet(Collider other)
	{
		if ((other) != null && !((Object)(object)other == (Object)(object)blockerCollider) && !((Object)(object)other == (Object)(object)filterTrigger) && !other.isTrigger && (((Component)other).GetComponentInParent<Pet>()) == null && (blockerCollider) != null && !Physics.GetIgnoreCollision((Collider)(object)blockerCollider, other))
		{
			Physics.IgnoreCollision((Collider)(object)blockerCollider, other, true);
			ignoredColliders.Add(other);
		}
	}

	private void RestoreIgnoredCollisions()
	{
		if ((blockerCollider) != null)
		{
			foreach (Collider ignoredCollider in ignoredColliders)
			{
				if ((ignoredCollider) != null)
				{
					Physics.IgnoreCollision((Collider)(object)blockerCollider, ignoredCollider, false);
				}
			}
		}
		ignoredColliders.Clear();
	}
}
