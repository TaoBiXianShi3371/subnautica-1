using UnityEngine;
using Object = UnityEngine.Object;

namespace VanillaExpandedLoreFriendly;

public class VEMeatHarvestCounter : MonoBehaviour
{
	public int maxCount = 4;

	private int _count;

	public int count
	{
		get
		{
			return _count;
		}
		set
		{
			_count = value;
			if (value >= maxCount)
			{
				Object.Destroy((this.GetComponentInParent<LiveMixin>()).gameObject);
			}
		}
	}
}
