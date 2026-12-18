using DaftAppleGames.ModTools.Extensions;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaftAppleGames.SubnauticaPets.Utils;

public class CleanUpSerializer : MonoBehaviour
{
	private void Update()
	{
		CleanUp();
	}

	private void CleanUp()
	{
		if (((Component)this).gameObject.layer != LayerMask.NameToLayer("Default"))
		{
			((Component)this).gameObject.SetLayer("Default", includeChildren: true);
			Object.Destroy(this);
		}
	}
}
