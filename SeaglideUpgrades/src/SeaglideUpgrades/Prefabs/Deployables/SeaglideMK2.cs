using System;
using System.Collections.Generic;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Ramune.SeaglideUpgrades.Monos;
using RamuneLib.Utils;
using RamuneLib.Utils.Miscellaneous;
using UnityEngine;

namespace Ramune.SeaglideUpgrades.Prefabs.Deployables;

public static class SeaglideMK2
{
	public static CustomPrefab Prefab = CreatePrefab();

	public static Texture2D Texture;

	public static Texture2D Illum;

	public static readonly List<Action<GameObject>> ModifyPrefabCallbacks = new List<Action<GameObject>>();

	private static CustomPrefab CreatePrefab()
	{
		CustomPrefab prefab = new CustomPrefab(
			"SeaglideMK2",
			"Seaglide <color=#bde170>MK2</color>",
			"SPEED: +25%\nConverts torque into thrust underwater via propeller.",
			ImageUtils.GetSprite("SeaglideMK2.Sprite"));
		JsonUtils.ApplyJsonRecipe(prefab, "SeaglideMK2");
		prefab.SetEquipment(EquipmentType.Hand);
		prefab.SetUnlock(TechType.Seaglide, 1);
		PrefabInfo info = prefab.Info;
		info.WithSizeInInventory(new Vector2int(2, 3));
		return prefab;
	}

	public static void Register()
	{
		CloneTemplate template = new CloneTemplate(Prefab.Info, TechType.Seaglide)
		{
			ModifyPrefab = delegate(GameObject go)
			{
				SeaglideLightController controller = Radical.EnsureComponent<SeaglideLightController>(go);
				controller.techType = Prefab.Info.TechType;
				EnsureTextures();

				SkinnedMeshRenderer[] renderers = go.GetComponentsInChildren<SkinnedMeshRenderer>(true);
				if (SeaglideUpgrades.config.specTexChoice == 1)
				{
					foreach (SkinnedMeshRenderer renderer in renderers)
					{
						renderer.material.SetTexture(ShaderPropertyID._SpecTex, Texture);
					}
				}

				foreach (SkinnedMeshRenderer renderer in renderers)
				{
					renderer.material.SetTexture(ShaderPropertyID._MainTex, Texture);
				}

				foreach (SkinnedMeshRenderer renderer in renderers)
				{
					renderer.material.SetTexture(ShaderPropertyID._Illum, Illum);
				}

				foreach (Action<GameObject> callback in ModifyPrefabCallbacks)
				{
					callback(go);
				}
			}
		};
		Prefab.SetGameObject(template);
		Prefab.Register();
		RamunesWorkbenchUtils.AddCraftNode(Prefab.Info.TechType, RamunesWorkbenchUtils.Tabs.Equipment, Localization.WorkbenchTabName);
	}

	// The 17-20 MB texture PNGs are decoded on first use instead of during plugin startup.
	private static void EnsureTextures()
	{
		if (Texture == null)
		{
			Texture = ImageUtils.GetTexture("SeaglideMK2.Texture");
		}

		if (Illum == null)
		{
			Illum = ImageUtils.GetTexture("SeaglideMK2.Illum");
		}
	}
}
