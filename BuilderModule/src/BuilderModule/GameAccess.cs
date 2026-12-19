using HarmonyLib;

namespace BuilderModule;

/// <summary>
/// Members that the upstream mod accessed through a publicized Assembly-CSharp are private or
/// protected in the real game assembly. Delegates are created once and reused on hot paths.
/// </summary>
internal static class GameAccess
{
	public static readonly AccessTools.FieldRef<Vehicle, EnergyInterface> EnergyInterface =
		AccessTools.FieldRefAccess<Vehicle, EnergyInterface>("energyInterface");

	public static readonly AccessTools.FieldRef<bool> BuilderCanPlace =
		AccessTools.StaticFieldRefAccess<bool>(AccessTools.Field(typeof(Builder), "<canPlace>k__BackingField"));
}
