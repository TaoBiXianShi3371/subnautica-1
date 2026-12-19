using Nautilus.Handlers;
using Nautilus.Json;
using Nautilus.Options.Attributes;

namespace NeonStarworLeviathan;

[Menu("Neon Starworm Leviathan")]
public class ModConfig : ConfigFile
{
	[Toggle("Spawn: Dunes", Tooltip = "Enable or disable spawning in Dunes (-1400, -250, 500)")]
	public bool SpawnDunes = true;

	[Toggle("Spawn: Mountains", Tooltip = "Enable or disable spawning in Mountains (1050, -270, 1100)")]
	public bool SpawnMountains = true;

	[Toggle("Spawn: Blood Kelp", Tooltip = "Enable or disable spawning in Blood Kelp (-964, -292, -565)")]
	public bool SpawnBloodKelp = true;

	[Toggle("Spawn: Crater Edge (Void)", Tooltip = "Enable or disable spawning in Crater Edge / Void (-1600, -250, 100)")]
	public bool SpawnVoid = true;

	[Toggle("Spawn: Lost River", Tooltip = "Enable or disable spawning in Lost River (-317, -685, 255)")]
	public bool SpawnLostRiver = true;

	[Toggle("Spawn: Underwater Islands", Tooltip = "Enable or disable spawning in Underwater Islands (-126, -77, 1092)")]
	public bool SpawnUnderwaterIslands = true;

	[Toggle("Drain Vehicle Energy", Tooltip = "When enabled, leviathan attacks on vehicles drain battery power (default: ON)")]
	public bool DrainVehicleEnergy = true;

	[Slider("Energy Drain (% per attack)", 5f, 50f, DefaultValue = 20f, Step = 5f, Format = "{0:F0}%")]
	public float EnergyDrainAmount = 20f;

	public static ModConfig Instance { get; private set; }

	public static void Initialize()
	{
		Instance = OptionsPanelHandler.RegisterModOptions<ModConfig>();
	}
}
