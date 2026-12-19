using System.Collections.Generic;
using Nautilus.Json;

namespace SeamothAirBladder.Config;

public class SeamothAirBladderStateConfig : ConfigFile
{
	public Dictionary<string, float> VehicleAirStates { get; set; } = new Dictionary<string, float>();

	public SeamothAirBladderStateConfig()
		: base("seamothairbladder", null)
	{
	}
}
