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

internal class SeamothPropulsionArmPrefab : CraftableModdedArm
{
[SetsRequiredMembers]
	internal SeamothPropulsionArmPrefab(SpawnableArmFragment fragment)
		: base("SeamothPropulsionArmModule", "Seamoth propulsion arm", "Industrial-strength propulsion cannon designed to fit the Alterra Seamoth.", (ArmType)1, (ArmTemplate)3, TechType.SeamothFragment, fragment)
	{
	}

	protected override RegisterArmRequest RegisterArm()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		return new RegisterArmRequest((CraftableModdedArm)(object)this, (IArmModdingRequest)(object)new SeamothPropulsionArmModdingRequest());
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
			new Ingredient((TechType)44, 1),
			new Ingredient((TechType)16, 1),
			new Ingredient((TechType)54, 2),
			new Ingredient((TechType)40, 1)
		});
		return val;
	}

	protected override Sprite GetItemSprite()
	{
		return SpriteManager.Get(TechType.ExosuitPropulsionArmModule);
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
		LanguageHandler.RegisterLocalization("English", new Dictionary<string, string>
		{
			{ "SeamothPropulsionCannonNoItems", "No suitable items found in seamoth storage containers." },
			{ "SeamothPropulsionCannonNoContainers", "This seamoth does not contain storage container." }
		});
		LanguageHandler.RegisterLocalization("German", new Dictionary<string, string>
		{
			{ "SeamothPropulsionArmModule", "Seemotte-Schubkanone" },
			{ "Tooltip_SeamothPropulsionArmModule", "Eine starke Schubkanone für den industriellen Einsatz, passend für Alterras Seemotte." },
			{ "SeamothPropulsionCannonNoItems", "In Seemotte-Lagerbehältern wurden keine geeigneten Gegenstände gefunden." },
			{ "SeamothPropulsionCannonNoContainers", "In diesem Seemotte gibt es kein Speichermodul." }
		});
		LanguageHandler.RegisterLocalization("French", new Dictionary<string, string>
		{
			{ "SeamothPropulsionArmModule", "Canon à propulsion pour combinaison Seamoth" },
			{ "Tooltip_SeamothPropulsionArmModule", "Canon à propulsion de qualité industrielle conçu pour s'ajuster combinaison Seamoth d'Alterra." },
			{ "SeamothPropulsionCannonNoItems", "Aucun article approprié trouvé dans les conteneurs de stockage Seamoth." },
			{ "SeamothPropulsionCannonNoContainers", "Ce Seamoth ne contient pas de conteneur de stockage." }
		});
		LanguageHandler.RegisterLocalization("Hungarian", new Dictionary<string, string>
		{
			{ "SeamothPropulsionArmModule", "Csikóhal Vonó-ágyúja" },
			{ "Tooltip_SeamothPropulsionArmModule", "Egy, kifejezetten az Alterra Csikóhalhoz tervezett ipari erősségű vonó-ágyú." },
			{ "SeamothPropulsionCannonNoItems", "Nincs megfelelő tárgy a Csikóhal tárolójában." },
			{ "SeamothPropulsionCannonNoContainers", "Ebben a Csikóhalban nincs tároló modul." }
		});
	}
}
