using UnityEngine;
using Object = UnityEngine.Object;

namespace DaftAppleGames.SubnauticaPets.BaseParts;

public class ConsoleConstructedNotifier : MonoBehaviour, IConstructable, IObstacle
{
	private PetConsole _petConsole;

	private void Awake()
	{
		_petConsole = ((Component)this).GetComponentInChildren<PetConsole>(true);
	}

	public bool IsDeconstructionObstacle()
	{
		return false;
	}

	public bool CanDeconstruct(out string reason)
	{
		reason = string.Empty;
		return true;
	}

	public void OnConstructedChanged(bool constructed)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug($"ConstructedChanged to: {constructed} on {((Object)((Component)this).gameObject).name}... Enable screen");
		_petConsole.SetConstructedState(constructed);
	}
}
