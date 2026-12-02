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

internal class SeamothClawArmPrefab : CraftableModdedArm
{
[SetsRequiredMembers]
	internal SeamothClawArmPrefab(SpawnableArmFragment fragment)
		: base("SeamothClawArmModule", "Seamoth claw arm", "Your arms, enhanced!", (ArmType)1, (ArmTemplate)0, TechType.SeamothFragment, fragment)
	{
	}

	protected override RegisterArmRequest RegisterArm()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		return new RegisterArmRequest((CraftableModdedArm)(object)this, (IArmModdingRequest)(object)new SeamothClawArmModdingRequest());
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
			new Ingredient((TechType)30, 1),
			new Ingredient((TechType)33, 1),
			new Ingredient((TechType)44, 1)
		});
		return val;
	}

	protected override Sprite GetItemSprite()
	{
		return SpriteManager.Get((TechType)2118);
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
			{ "SeamothClawArmModule", "Seemotten-Greifarm" },
			{ "Tooltip_SeamothClawArmModule", "Ihre Arme, nur besser!" }
		});
		LanguageHandler.RegisterLocalization("French", new Dictionary<string, string>
		{
			{ "SeamothClawArmModule", "Bras pince pour combinaison Seamoth" },
			{ "Tooltip_SeamothClawArmModule", "Décuplez la puissance de vos bras!" }
		});
		LanguageHandler.RegisterLocalization("Hungarian", new Dictionary<string, string>
		{
			{ "SeamothClawArmModule", "Csikóhal karomkeze" },
			{ "Tooltip_SeamothClawArmModule", "A továbbfejlesztett karjaid!" }
		});
	}
}
