namespace ImprovedGravTrap;

public static class Extensions
{
	public static bool IsEnhancedGravTrap(this TechType techType)
	{
		return techType == ImprovedTrap_Craftable.techType;
	}
}
