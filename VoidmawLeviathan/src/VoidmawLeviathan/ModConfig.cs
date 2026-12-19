using Nautilus.Handlers;
using Nautilus.Json;
using Nautilus.Options.Attributes;

namespace VoidmawLeviathan;

[Menu("Voidmaw Leviathan")]
public class ModConfig : ConfigFile
{
	[Toggle("Spawn: Northern Blood Kelp",
		Tooltip = "Enable or disable spawning in Northern Blood Kelp Canyon (-580, -380, 1380)",
		LabelLanguageId = "Spawn: Northern Blood Kelp",
		TooltipLanguageId = "Enable or disable spawning in Northern Blood Kelp Canyon (-580, -380, 1380)")]
	public bool SpawnNorthernBloodKelp = true;

	[Toggle("Spawn: Deep Grand Reef",
		Tooltip = "Enable or disable spawning in Deep Grand Reef (-780, -300, -1380)",
		LabelLanguageId = "Spawn: Deep Grand Reef",
		TooltipLanguageId = "Enable or disable spawning in Deep Grand Reef (-780, -300, -1380)")]
	public bool SpawnDeepGrandReef = true;

	[Toggle("Spawn: Bulb Zone (Koosh)",
		Tooltip = "Enable or disable spawning in Bulb Zone / Koosh Drop-off (1320, -160, 580)",
		LabelLanguageId = "Spawn: Bulb Zone (Koosh)",
		TooltipLanguageId = "Enable or disable spawning in Bulb Zone / Koosh Drop-off (1320, -160, 580)")]
	public bool SpawnBulbZone = true;

	[Toggle("Spawn: Crash Zone Trench",
		Tooltip = "Enable or disable spawning in Deep East Crash Zone Trench (1280, -210, -950)",
		LabelLanguageId = "Spawn: Crash Zone Trench",
		TooltipLanguageId = "Enable or disable spawning in Deep East Crash Zone Trench (1280, -210, -950)")]
	public bool SpawnCrashZoneTrench = true;

	[Toggle("Spawn: Crater Edge (Void)",
		Tooltip = "Enable or disable spawning in Southern Crater Edge / Void (150, -320, -1850)",
		LabelLanguageId = "Spawn: Crater Edge (Void)",
		TooltipLanguageId = "Enable or disable spawning in Southern Crater Edge / Void (150, -320, -1850)")]
	public bool SpawnCraterEdgeVoid = true;

	[Toggle("Ignore Cyclops When Engine OFF",
		Tooltip = "When enabled (default), Voidmaw will leave your Cyclops alone when its engine is turned OFF or docked.",
		LabelLanguageId = "Ignore Cyclops When Engine OFF",
		TooltipLanguageId = "When enabled (default), Voidmaw will leave your Cyclops alone when its engine is turned OFF or docked.")]
	public bool IgnoreCyclopsWhenEngineOff = true;

	public static ModConfig Instance { get; private set; }

	public static void Initialize()
	{
		Instance = OptionsPanelHandler.RegisterModOptions<ModConfig>();
	}
}
