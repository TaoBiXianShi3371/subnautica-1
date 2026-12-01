using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Collections.Generic;
using Nautilus.Assets;
using Nautilus.Crafting;
using Nautilus.Handlers;
using Nautilus.Options;
using Nautilus.Utility;
using NautilusExpander;
using UnityEngine;

namespace CyclopsLaserCannonModule;

internal class CannonPrefab : ModPrefab_Craftable
{
	public static TechType TechTypeID { get; private set; }

	public static CannonOptions Config { get; } = new CannonOptions();


	[SetsRequiredMembers]
	// The English name and tooltip must be passed untranslated here: Nautilus registers them as the
		// English lines for the TechType, and the other languages come from language/*.json by key.
	internal CannonPrefab()
		: base(Localization.TechTypeNameKey, Localization.ItemName, Localization.ItemDescription, (TechType)1537, null, (TechType)4226, (TechGroup)6, (TechCategory)11, (EquipmentType)8, (QuickSlotType)0, (CraftData.BackgroundType)0, new Vector2int(1, 1), null)
	{
	}//IL_0037: Unknown result type (might be due to invalid IL or missing references)


	protected override void PrePatch()
	{
		OptionsPanelHandler.RegisterModOptions(Config);
	}

	protected override void PostPatch()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		PrefabInfo info = ((CustomPrefab)this).Info;
		TechTypeID = (info).TechType;
	}

	protected override RecipeData GetRecipe()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		RecipeData val = new RecipeData();
		val.craftAmount = 1;
		val.Ingredients = new List<Ingredient>((IEnumerable<Ingredient>)(object)new Ingredient[4]
		{
			new Ingredient((TechType)2122, 2),
			new Ingredient((TechType)66, 2),
			new Ingredient((TechType)34, 2),
			new Ingredient((TechType)44, 2)
		});
		return val;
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

	protected override CrafTreeTypesData GetCraftTreeTypesData()
	{
		return new CrafTreeTypesData
		{
			TreeTypes = new List<CraftTreeType>
			{
				new CraftTreeType((CraftTree.Type)9, null)
			}
		};
	}

	protected override TabNode GetTabNodeData()
	{
		return null;
	}

	protected override Sprite GetItemSprite()
	{
		return ImageUtils.LoadSpriteFromFile(Main.modFolder + "/Assets/CyclopsLaserCannonModule.png", (TextureFormat)25);
	}
}
