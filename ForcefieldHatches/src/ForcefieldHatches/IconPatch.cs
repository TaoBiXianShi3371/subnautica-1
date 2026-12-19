using System;
using HarmonyLib;
using UnityEngine;

namespace ForcefieldHatches;

[HarmonyPatch(typeof(SpriteManager), "Get", new Type[]
{
	typeof(TechType),
	typeof(Sprite)
})]
internal static class IconPatch
{
	private static void Prefix(ref TechType techType)
	{
		if (techType != 0 && techType == ForcefieldHatchPiece.TechType)
		{
			techType = TechType.BaseHatch;
		}
	}
}
