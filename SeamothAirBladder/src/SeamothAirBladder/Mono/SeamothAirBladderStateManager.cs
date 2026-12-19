using SeamothAirBladder.Config;
using UnityEngine;

namespace SeamothAirBladder.Mono;

public static class SeamothAirBladderStateManager
{
	private static SeamothAirBladderStateConfig? stateConfig;

	public static void Initialize()
	{
		if (stateConfig == null)
		{
			stateConfig = new SeamothAirBladderStateConfig();
			stateConfig.Load(true);
		}
	}

	public static bool TryRestoreAirState(string vehicleId, out float airRemaining)
	{
		Initialize();
		if (stateConfig.VehicleAirStates.TryGetValue(vehicleId, out float value))
		{
			airRemaining = value;
			return true;
		}

		airRemaining = 100f;
		return false;
	}

	public static void UpdateAirState(string vehicleId, float airRemaining)
	{
		Initialize();
		stateConfig.VehicleAirStates[vehicleId] = airRemaining;
	}

	public static void SaveAllAirStates()
	{
		Initialize();
		SeamothAirBladderBehavior[] behaviors = Object.FindObjectsOfType<SeamothAirBladderBehavior>();
		foreach (SeamothAirBladderBehavior behavior in behaviors)
		{
			behavior.UpdateAirStateInConfig();
		}

		stateConfig.Save();
	}
}
