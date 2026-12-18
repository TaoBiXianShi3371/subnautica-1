using System;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Handlers;
using UnityEngine;

namespace IceDragon.Registration.Prefabs;

public static class IceDragonEgg
{
	public const string ClassId = "IceDragonEgg";

	public static PrefabInfo Info { get; private set; }

	public static void Register(TechType babyTechType)
	{
		PrefabInfo info = PrefabInfo.WithTechType("IceDragonEgg", false, null);
		info = info.WithIcon(ModRegistration.Assets.LoadAsset<Sprite>("IceDragonEggIcon"));
		Info = info.WithSizeInInventory(new Vector2int(4, 4));
		CustomPrefab prefab = new CustomPrefab(Info);
		EggTemplate template = new EggTemplate(Info, ModRegistration.Assets.LoadAsset<GameObject>("IceDragonEggPrefab"))
			.WithHatchingCreature(babyTechType)
			.WithCellLevel(LargeWorldEntity.CellLevel.Medium)
			.WithHatchingTime(2.8f)
			.WithMass(100f)
			.WithMaxHealth(3500f)
			.OnModifyPrefab(ModifyPrefab)
			.SetUndiscoveredTechType();
		prefab.AddGadget<EggGadget>(new EggGadget(prefab, 2).SetPickupSound("event:/loot/pickup_egg"));
		CraftDataHandler.SetPickupSound(template.UndiscoveredTechType, "event:/loot/pickup_egg");
		prefab.SetGameObject(template);
		prefab.Register();
	}

	private static void ModifyPrefab(GameObject prefab)
	{
		Material material = prefab.GetComponentInChildren<Renderer>(true).material;
		material.color = new Color(1.5f, 1.5f, 1.5f);
		material.SetFloat("_Shininess", 6f);
		material.SetFloat("_SpecInt", 2.5f);
		material.SetFloat("_Fresnel", 0f);
		material.SetFloat("_EmissionLM", 0.01f);
		material.SetFloat("_EmissionLMNight", 0.01f);
		material.SetFloat("_GlowStrength", 3f);
		material.SetFloat("_GlowStrengthNight", 2f);
		material.SetFloat("_IBLreductionAtNight", 0.9f);
	}
}
