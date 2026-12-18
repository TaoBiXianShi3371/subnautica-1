using Nautilus.Handlers;
using Nautilus.Options;

namespace PrawnDrillArmUpgrades;

internal sealed class PrawnDrillArmUpgradesOptions : ModOptions
{
	public PrawnDrillArmUpgradesOptions()
		: base("Prawn Drill Arm Upgrades")
	{
		OptionsPanelHandler.RegisterModOptions(this);
		AddItem(PrawnDrillArmUpgrades.Mk2SpeedMultiplier.ToModSliderOption(step: 0.5f, floatFormat: "{0:F1}"));
		AddItem(PrawnDrillArmUpgrades.Mk3SpeedMultiplier.ToModSliderOption(step: 1f, floatFormat: "{0:F0}"));
		AddItem(PrawnDrillArmUpgrades.Mk3UltraMode50x.ToModToggleOption());
		AddItem(PrawnDrillArmUpgrades.Mk2YieldBonusPercent.ToModSliderOption(step: 5f, floatFormat: "{0:F0}"));
		AddItem(PrawnDrillArmUpgrades.Mk3YieldBonusPercent.ToModSliderOption(step: 5f, floatFormat: "{0:F0}"));
	}
}
