using System;
using System.Collections.Generic;

namespace VanillaExpandedLoreFriendly;

[Serializable]
public class VESavedVars
{
	public bool saved = false;

	public bool any_player_base_found = false;

	public Dictionary<string, VESavedTurretVars> savedTurrets = new Dictionary<string, VESavedTurretVars>();

	public Dictionary<string, string> savedTeleporterNames = new Dictionary<string, string>();

	public Dictionary<string, string> drillingStations = new Dictionary<string, string>();

	public Dictionary<string, VEResourceDeposit> resourceDeposits = new Dictionary<string, VEResourceDeposit>();
}
