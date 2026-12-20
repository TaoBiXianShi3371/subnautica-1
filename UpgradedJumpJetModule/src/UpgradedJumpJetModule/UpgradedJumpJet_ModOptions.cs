using Nautilus.Handlers;
using Nautilus.Options;

namespace UpgradedJumpJetModule;

internal class UpgradedJumpJet_ModOptions : ModOptions
{
	public UpgradedJumpJet_ModOptions()
		: base("Upgraded Jump Jet Mod Options")
	{
		OptionsPanelHandler.RegisterModOptions(this);
		// ToModSliderOption already writes the slider value back to the config entry.
		AddItem(Main_Plugin.UpgradedJetForce.ToModSliderOption(step: 1f, floatFormat: "{0}"));
		AddItem(Main_Plugin.UpgradedJetAcceleration.ToModSliderOption(step: 0.1f, floatFormat: "{0:F1}"));
		AddItem(Main_Plugin.UpgradedJumpForce.ToModSliderOption(step: 1f, floatFormat: "{0}"));
		AddItem(Main_Plugin.UpgradedJetCapacity.ToModSliderOption(step: 0.5f, floatFormat: "{0:F1}"));
	}
}
