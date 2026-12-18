using System;
using Nautilus.Json;
using Nautilus.Options;
using Nautilus.Options.Attributes;
using UnityEngine;

namespace PersistentCommands.Configuration;

[Menu("Persistent Commands")]
public class SMLConfig : ConfigFile
{
	private bool confirmed = false;

	[Toggle(Id = "NoCost", Label = "Free Crafting")]
	[OnChange("ToggleCheat")]
	public bool NoCost;

	[Toggle(Id = "NoBlueprints", Label = "Blueprints not required")]
	[OnChange("ToggleCheat")]
	public bool NoBlueprints;

	[Toggle(Id = "NoEnergy", Label = "No Energy Cost")]
	[OnChange("ToggleCheat")]
	public bool NoEnergy;

	[Toggle(Id = "NoPressure", Label = "No Crush Damage")]
	[OnChange("ToggleCheat")]
	public bool NoPressure;

	[Toggle(Id = "NoOxygen", Label = "Oxygen Not Required")]
	[OnChange("ToggleCheat")]
	public bool NoOxygen;

	[Toggle(Id = "NoAggression", Label = "Creature Aggression")]
	[OnChange("ToggleCheat")]
	public bool NoAggression;

	[Toggle(Id = "NoRadiation", Label = "No Radiation")]
	[OnChange("ToggleCheat")]
	public bool NoRadiation;

	[Toggle(Id = "FastBuild", Label = "Fast Build")]
	[OnChange("ToggleCheat")]
	public bool FastBuild;

	[Toggle(Id = "FastGrow", Label = "Fast Grow")]
	[OnChange("ToggleCheat")]
	public bool FastGrow;

	[Toggle(Id = "FastHatch", Label = "Fast Hatching")]
	[OnChange("ToggleCheat")]
	public bool FastHatch;

	[Toggle(Id = "FastScan", Label = "Fast Scanning")]
	[OnChange("ToggleCheat")]
	public bool FastScan;

	[Button("Reset Achievements", Order = 0)]
	public void ResetAchievements(ButtonClickedEventArgs e)
	{
		if (confirmed)
		{
			confirmed = false;
			ErrorMessage.AddMessage(Localization.Translate("Achievements have been reset."));
			PlatformUtils platformUtils = PlatformUtils.main;
			if (platformUtils != null)
			{
				PlatformServices services = platformUtils.GetServices();
				if (services != null)
				{
					services.ResetAchievements();
				}
			}
			return;
		}
		confirmed = true;
		ErrorMessage.AddMessage(Localization.Translate("Press again to reset Achievements."));
	}

	private void ToggleCheat(ToggleChangedEventArgs e)
	{
		if ((UnityEngine.Object)Player.main == (UnityEngine.Object)null)
		{
			return;
		}
		if (Enum.TryParse<GameModeOption>(e.Id, out GameModeOption result))
		{
			if (e.Value)
			{
				GameModeUtils.ActivateCheat(result);
			}
			else
			{
				GameModeUtils.DeactivateCheat(result);
			}
		}
		else if ((UnityEngine.Object)NoCostConsoleCommand.main != (UnityEngine.Object)null)
		{
			switch (e.Id)
			{
			case "FastBuild":
				FastCheatAccess.SetFastBuildCheat(NoCostConsoleCommand.main, e.Value);
				break;
			case "FastGrow":
				FastCheatAccess.SetFastGrowCheat(NoCostConsoleCommand.main, e.Value);
				break;
			case "FastHatch":
				FastCheatAccess.SetFastHatchCheat(NoCostConsoleCommand.main, e.Value);
				break;
			case "FastScan":
				FastCheatAccess.SetFastScanCheat(NoCostConsoleCommand.main, e.Value);
				break;
			}
		}
	}
}
