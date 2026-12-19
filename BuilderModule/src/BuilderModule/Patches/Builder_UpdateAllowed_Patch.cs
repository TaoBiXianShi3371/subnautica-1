using HarmonyLib;

namespace BuilderModule.Patches;

[HarmonyPatch(typeof(Builder), "UpdateAllowed")]
public static class Builder_UpdateAllowed_Patch
{
	[HarmonyPostfix]
	public static void Postfix()
	{
		if (!Builder.canPlace && Player.main != null)
		{
			Vehicle vehicle = Player.main.GetVehicle();
			if (vehicle != null && BuilderComponent.IsModuleActive(vehicle))
			{
				GameAccess.BuilderCanPlace() = true;
			}
		}
	}
}
