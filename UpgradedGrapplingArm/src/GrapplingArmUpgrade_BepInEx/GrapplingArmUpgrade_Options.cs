using Nautilus.Handlers;
using Nautilus.Options;

namespace GrapplingArmUpgrade_BepInEx;

internal class GrapplingArmUpgrade_Options : ModOptions
{
	public GrapplingArmUpgrade_Options()
		: base("Grappling Arm Upgrade Options")
	{
		OptionsPanelHandler.RegisterModOptions(this);
		// ToModToggleOption / ToModSliderOption already write the value back to the config entry.
		AddItem(Main_Plugin.EnableMod.ToModToggleOption());
		AddItem(Main_Plugin.ArmCooldown.ToModSliderOption(step: 0.1f, floatFormat: "{0:F1}"));
		AddItem(Main_Plugin.HookMaxDistance.ToModSliderOption(step: 1f, floatFormat: "{0}"));
		AddItem(Main_Plugin.InitialHookSpeed.ToModSliderOption(step: 1f, floatFormat: "{0}"));
		AddItem(Main_Plugin.ExosuitAcceleration.ToModSliderOption(step: 1f, floatFormat: "{0}"));
		AddItem(Main_Plugin.AttachedObjectAcceleration.ToModSliderOption(step: 1f, floatFormat: "{0}"));
	}
}
