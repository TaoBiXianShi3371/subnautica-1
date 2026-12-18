using HarmonyLib;

namespace UpgradedJumpJetModule;

/// <summary>
/// Exosuit's thrustConsumption, jumpJetsUpgraded and _jetsActive are private in the real game assembly.
/// </summary>
internal static class ExosuitAccess
{
	public static readonly AccessTools.FieldRef<Exosuit, float> ThrustConsumption =
		AccessTools.FieldRefAccess<Exosuit, float>("thrustConsumption");

	public static readonly AccessTools.FieldRef<Exosuit, bool> JumpJetsUpgraded =
		AccessTools.FieldRefAccess<Exosuit, bool>("jumpJetsUpgraded");

	public static readonly AccessTools.FieldRef<Exosuit, bool> JetsActive =
		AccessTools.FieldRefAccess<Exosuit, bool>("_jetsActive");
}
