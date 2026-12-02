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

internal class SeamothTorpedoArmPrefab : CraftableModdedArm
{
[SetsRequiredMembers]
	internal SeamothTorpedoArmPrefab(SpawnableArmFragment fragment)
		: base("SeamothTorpedoArmModule", "Seamoth torpedo arm", "A standard payload delivery system adapted to fire torpedoes.", (ArmType)1, (ArmTemplate)4, TechType.SeamothFragment, fragment)
	{
	}

	protected override RegisterArmRequest RegisterArm()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		return new RegisterArmRequest((CraftableModdedArm)(object)this, (IArmModdingRequest)(object)new SeamothTorpedoArmModdingRequest());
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
			new Ingredient((TechType)59, 1)
		});
		return val;
	}

	protected override IEnumerator ModifyGameObjectAsync(IOut<bool> success)
	{
		SeamothStorageContainer component = ((CraftableModdedArm)this).PrefabClone.GetComponent<SeamothStorageContainer>();
		component.width = 4;
		component.height = 4;
		success.Set(true);
		yield break;
	}

	protected override Sprite GetItemSprite()
	{
		return SpriteManager.Get(TechType.ExosuitTorpedoArmModule);
	}

	protected override EncyData GetEncyclopediaData()
	{
		return null;
	}

	protected override void SetCustomLanguageText()
	{
		LanguageHandler.RegisterLocalization("German", new Dictionary<string, string>
		{
			{ "SeamothTorpedoArmModule", "Seemotte-Torpedoarm" },
			{ "Tooltip_SeamothTorpedoArmModule", "Ein Trägersystem für Standard-Nutzlast zum Abfeuern von Torpedos." }
		});
		LanguageHandler.RegisterLocalization("French", new Dictionary<string, string>
		{
			{ "SeamothTorpedoArmModule", "Bras-torpille pour combinaison Seamoth" },
			{ "Tooltip_SeamothTorpedoArmModule", "Un tube de lancement standard adapté pour tirer une torpille.." }
		});
		LanguageHandler.RegisterLocalization("Hungarian", new Dictionary<string, string>
		{
			{ "SeamothTorpedoArmModule", "Csikóhal torpedókarja" },
			{ "Tooltip_SeamothTorpedoArmModule", "Szabványos fegyverrendszer, amely alkalmas torpedók kilövésére." }
		});
	}
}
