using System;
using UnityEngine;

using Object = UnityEngine.Object;

namespace KallieʼsPropPack.MonoBehaviours;

public class DestroyIfIdMatches : MonoBehaviour
{
	public string[] ids = Array.Empty<string>();

	private void Start()
	{
		if (ShouldIKillMyself())
		{
			KillSelf();
		}
	}

	private void KillSelf()
	{
		Object.Destroy((Object)(object)((Component)this).gameObject);
	}

	private bool ShouldIKillMyself()
	{
		UniqueIdentifier component = ((Component)this).gameObject.GetComponent<UniqueIdentifier>();
		if ((Object)(object)component == (Object)null)
		{
			return false;
		}
		string id = component.Id;
		string[] array = ids;
		foreach (string text in array)
		{
			if (text == id)
			{
				return true;
			}
		}
		return false;
	}
}
