using System.Collections.Generic;
using HarmonyLib;

namespace GrapplingArmUpgrade_BepInEx;

/// <summary>
/// Exosuit's arm fields and grapplingArms list are private in the real game assembly.
/// </summary>
internal static class ExosuitAccess
{
	public static readonly AccessTools.FieldRef<Exosuit, IExosuitArm> LeftArm =
		AccessTools.FieldRefAccess<Exosuit, IExosuitArm>("leftArm");

	public static readonly AccessTools.FieldRef<Exosuit, IExosuitArm> RightArm =
		AccessTools.FieldRefAccess<Exosuit, IExosuitArm>("rightArm");

	public static readonly AccessTools.FieldRef<Exosuit, List<ExosuitGrapplingArm>> GrapplingArms =
		AccessTools.FieldRefAccess<Exosuit, List<ExosuitGrapplingArm>>("grapplingArms");
}
