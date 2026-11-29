using System.Collections.Generic;

namespace ECCLibrary;

internal static class SanityChecking
{
	private static readonly HashSet<TechType> RegisteredTechTypes = new HashSet<TechType>();

	public static bool TryRegisterTechTypeForFirstTime(TechType techType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return RegisteredTechTypes.Add(techType);
	}
}
