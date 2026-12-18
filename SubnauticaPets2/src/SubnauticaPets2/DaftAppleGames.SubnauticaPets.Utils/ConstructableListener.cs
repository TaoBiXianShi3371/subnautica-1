using UnityEngine;
using UnityEngine.Events;
using Object = UnityEngine.Object;

namespace DaftAppleGames.SubnauticaPets.Utils;

public class ConstructableListener : MonoBehaviour, IConstructable, IObstacle
{
	public UnityEvent onConstructed = new UnityEvent();

	public bool IsDeconstructionObstacle()
	{
		return false;
	}

	public bool CanDeconstruct(out string reason)
	{
		reason = string.Empty;
		return false;
	}

	public void OnConstructedChanged(bool constructed)
	{
		if (constructed)
		{
			SubnauticaPetsPlugin.ModDebugLog.LogDebug($"ConstructedChanged to: {constructed} on {((Object)((Component)this).gameObject).name}. Invoking Events...");
			onConstructed.Invoke();
		}
	}
}
