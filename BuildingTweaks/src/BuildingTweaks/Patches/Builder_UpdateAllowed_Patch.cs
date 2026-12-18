using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace BuildingTweaks.Patches;

[HarmonyPatch(typeof(Builder), "UpdateAllowed")]
internal class Builder_UpdateAllowed_Patch
{
	private static readonly TechType[] BasePieces =
	{
		TechType.BaseHatch,
		TechType.BaseWindow,
		TechType.BaseReinforcement,
		TechType.BaseLadder,
		TechType.BaseFiltrationMachine,
		TechType.BaseBulkhead,
		TechType.BaseBioReactor,
		TechType.BaseNuclearReactor,
		TechType.BaseWaterPark,
		TechType.BaseUpgradeConsole
	};

	private static readonly string[] BasePieceNames = BuildBasePieceNames();

	private static string[] BuildBasePieceNames()
	{
		string[] names = new string[BasePieces.Length];
		for (int i = 0; i < BasePieces.Length; i++)
		{
			names[i] = BasePieces[i].AsString();
		}
		return names;
	}

	[HarmonyPostfix]
	public static void Postfix(ref bool __result)
	{
		try
		{
			TechType current = GameAccess.BuilderConstructableTechType();
			if (IsBasePiece(current))
			{
				return;
			}

			GameObject prefab = GameAccess.BuilderPrefab();
			if (Builder_Update_Patches.UpdatePlacement
				&& (Main.Config.AttachToTarget || (GameAccess.BuilderPlacementTarget() != null && prefab != null && prefab.GetComponentInChildren<ConstructableBase>() == null)))
			{
				Collider hitCollider;
				__result = GameAccess.BuilderCheckAsSubModule(out hitCollider);
			}

			if (Main.Config.FullOverride)
			{
				__result = true;
			}
		}
		catch (Exception ex)
		{
			Main.LogErrorOnce("Builder_UpdateAllowed_Patch.Postfix", ex);
		}
	}

	[HarmonyPrefix]
	public static void Prefix()
	{
		try
		{
			GameAccess.BuilderAllowedOnConstructables() = true;
			GameAccess.BuilderAllowedInBase() = true;
			GameAccess.BuilderAllowedInSub() = true;
			GameAccess.BuilderAllowedOutside() = true;

			List<SurfaceType> allowedSurfaceTypes = GameAccess.BuilderAllowedSurfaceTypes();
			if (allowedSurfaceTypes != null
				&& allowedSurfaceTypes.Contains(SurfaceType.Wall)
				&& !allowedSurfaceTypes.Contains(SurfaceType.Ceiling))
			{
				allowedSurfaceTypes.Add(SurfaceType.Ceiling);
			}
		}
		catch (Exception ex)
		{
			Main.LogErrorOnce("Builder_UpdateAllowed_Patch.Prefix", ex);
		}
	}

	private static bool IsBasePiece(TechType techType)
	{
		for (int i = 0; i < BasePieces.Length; i++)
		{
			if (BasePieces[i] == techType)
			{
				return true;
			}
		}

		string name = techType.AsString();
		for (int i = 0; i < BasePieceNames.Length; i++)
		{
			if (name.EndsWith(BasePieceNames[i], StringComparison.Ordinal))
			{
				return true;
			}
		}

		return false;
	}
}
