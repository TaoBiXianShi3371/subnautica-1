using System;
using HarmonyLib;

namespace ForcefieldHatches;

[HarmonyPatch(typeof(SpriteManager), "Get", new Type[] { typeof(TechType) })]
internal static class IconPatch2
{
	private static void Prefix(ref TechType techType)
	{
		if (techType != 0 && techType == ForcefieldHatchPiece.TechType)
		{
			techType = TechType.BaseHatch;
		}
	}
}
