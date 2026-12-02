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

internal class SeamothGrapplingArmPrefab : CraftableModdedArm
{
[SetsRequiredMembers]
	internal SeamothGrapplingArmPrefab(SpawnableArmFragment fragment)
		: base("SeamothGrapplingArmModule", "Seamoth grappling arm", "Just for fun.", (ArmType)1, (ArmTemplate)2, TechType.SeamothFragment, fragment)
	{
	}

	protected override RegisterArmRequest RegisterArm()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		return new RegisterArmRequest((CraftableModdedArm)(object)this, (IArmModdingRequest)(object)new SeamothGrapplingArmModdingRequest());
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
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		RecipeData val = new RecipeData();
		val.craftAmount = 1;
		val.Ingredients = new List<Ingredient>((IEnumerable<Ingredient>)(object)new Ingredient[4]
		{
			new Ingredient((TechType)34, 1),
			new Ingredient((TechType)61, 1),
			new Ingredient((TechType)16, 2),
			new Ingredient((TechType)40, 1)
		});
		return val;
	}

	protected override Sprite GetItemSprite()
	{
		return SpriteManager.Get(TechType.ExosuitGrapplingArmModule);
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
			{ "SeamothGrapplingArmModule", "Seemotten-Wurfhakenarm" },
			{ "Tooltip_SeamothGrapplingArmModule", "Nur zum Spaß." }
		});
		LanguageHandler.RegisterLocalization("French", new Dictionary<string, string>
		{
			{ "SeamothGrapplingArmModule", "Bras-grappin pour combinaison Seamoth" },
			{ "Tooltip_SeamothGrapplingArmModule", "Juste pour le fun." }
		});
		LanguageHandler.RegisterLocalization("Hungarian", new Dictionary<string, string>
		{
			{ "SeamothGrapplingArmModule", "Tengeri Kamion csáklyázókarja" },
			{ "Tooltip_SeamothGrapplingArmModule", "Csak szórakozásból." }
		});
	}
}
