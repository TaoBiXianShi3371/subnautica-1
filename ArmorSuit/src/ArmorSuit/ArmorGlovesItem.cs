using System.IO;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Utility;
using UnityEngine;

namespace ArmorSuit;

internal class ArmorGlovesItem
{
	public static TechType techType { get; private set; }

	public static void Patch()
	{
		CustomPrefab prefab = new CustomPrefab("ArmorGlovesItem", "Armor Gloves", "A high tech adaptive pair of gloves which gives high damage reduction to a specific damage type", GetItemSprite());
		prefab.SetGameObject(new CloneTemplate(prefab.Info, TechType.ReinforcedGloves));
		prefab.Info.WithSizeInInventory(new Vector2int(2, 2));
		prefab.SetEquipment(EquipmentType.Gloves);
		prefab.Register();
		techType = prefab.Info.TechType;
	}

	public static Sprite GetItemSprite()
	{
		return ImageUtils.LoadSpriteFromFile(Path.Combine(ArmorSuitMono.AssetsFolder, "armorgloves.png"), TextureFormat.BC7);
	}
}
