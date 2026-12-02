using System.Diagnostics.CodeAnalysis;
using System.Collections;
using System.Collections.Generic;
using ModdedArmsHelper.API;
using ModdedArmsHelper.API.Interfaces;
using Nautilus.Crafting;
using Nautilus.Handlers;
using NautilusExpander;
using SeamothArms.ArmHandlerRequesters;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SeamothArms.ArmPrefabs;

internal class SeamothDrillArmPrefab : CraftableModdedArm
{
	public static TechType TechTypeID { get; private set; }

[SetsRequiredMembers]
	internal SeamothDrillArmPrefab(SpawnableArmFragment fragment)
		: base("SeamothDrillArmModule", "Seamoth drill arm", "Enables the mining of large resource deposits.", (ArmType)1, (ArmTemplate)1, TechType.SeamothFragment, fragment)
	{
		TechTypeID = Info.TechType;
	}

	protected override RegisterArmRequest RegisterArm()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		return new RegisterArmRequest((CraftableModdedArm)(object)this, (IArmModdingRequest)(object)new SeamothDrillArmModdingRequest());
	}

	protected override RecipeData GetRecipe()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		RecipeData val = new RecipeData();
		val.craftAmount = 1;
		val.Ingredients = new List<Ingredient>((IEnumerable<Ingredient>)(object)new Ingredient[3]
		{
			new Ingredient((TechType)16, 5),
			new Ingredient((TechType)40, 1),
			new Ingredient((TechType)36, 4)
		});
		return val;
	}

	protected override Sprite GetItemSprite()
	{
		return SpriteManager.Get(TechType.ExosuitDrillArmModule);
	}

	protected override EncyData GetEncyclopediaData()
	{
		return null;
	}

	protected override IEnumerator ModifyGameObjectAsync(IOut<bool> success)
	{
		success.Set(true);
		yield break;
	}

	protected override void SetCustomLanguageText()
	{
		LanguageHandler.RegisterLocalization("German", new Dictionary<string, string>
		{
			{ "SeamothDrillArmModule", "Seemotten-Bohrerarm" },
			{ "Tooltip_SeamothDrillArmModule", "Ermöglicht den Abbau von großen Rohstoffvorkommen." }
		});
		LanguageHandler.RegisterLocalization("French", new Dictionary<string, string>
		{
			{ "SeamothDrillArmModule", "Bras de forage pour combinaison Seamoth" },
			{ "Tooltip_SeamothDrillArmModule", "Permet de miner de grands dépôts de minéraux." }
		});
		LanguageHandler.RegisterLocalization("Hungarian", new Dictionary<string, string>
		{
			{ "SeamothDrillArmModule", "Csikóhal fúrókarja" },
			{ "Tooltip_SeamothDrillArmModule", "Lehetővé teszi nagyméretű erőforrások kibányászását." }
		});
	}
}
