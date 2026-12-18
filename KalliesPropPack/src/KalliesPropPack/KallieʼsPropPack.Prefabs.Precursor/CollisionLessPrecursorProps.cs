using System.Reflection;
using Nautilus.Assets;
using Nautilus.Assets.PrefabTemplates;
using UnityEngine;

namespace KallieʼsPropPack.Prefabs.Precursor;

public static class CollisionLessPrecursorProps
{
	private struct Prop
	{
		public string CloneClassId { get; }

		public string NewName { get; }

		public Prop(string cloneClassId, string newName)
		{
			CloneClassId = cloneClassId;
			NewName = newName;
		}
	}

	private static readonly Prop[] Props = new Prop[8]
	{
		new Prop("2a836e22-26fc-4853-98c8-fcb1f639f9ad", "nocollision_precursor_block_deco_glow"),
		new Prop("3c9344a2-4715-4773-9c58-dc0437002278", "nocollision_precursor_block_deco_square3"),
		new Prop("5ecd846d-1629-4d3c-9119-f4f16179a408", "nocollision_precursor_block_deco_square2"),
		new Prop("96edb813-c7c7-4c44-9bf4-5f1975edeff8", "nocollision_precursor_block_deco_plain"),
		new Prop("b7950b62-8f0b-46a5-903b-7f31480eb88b", "nocollision_precursor_block_deco_square1"),
		new Prop("d3e933a0-1ba0-4f38-9733-9f81ca8ba444", "no_collision_precursor_block_deco_maze1"),
		new Prop("f72d8e76-691f-4ddb-a274-0fcc236dd43d", "no_collision_precursor_block_deco_weird"),
		new Prop("fa5e644a-777b-4b54-a92a-0241752b8e06", "no_collision_precursor_block_deco_maze2")
	};

	public static void RegisterAll()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		Prop[] props = Props;
		for (int i = 0; i < props.Length; i++)
		{
			Prop prop = props[i];
			PrefabInfo val = PrefabInfo.WithTechType(prop.NewName, false, (Assembly)null);
			PrefabInfo val2 = (val).WithFileName("KallieʼsPropPack/Precursor/No Collision/" + prop.NewName);
			CustomPrefab val3 = new CustomPrefab(val2);
			val3.SetGameObject((PrefabTemplate)new CloneTemplate(val2, prop.CloneClassId)
			{
				ModifyPrefab = delegate(GameObject obj)
				{
					Collider[] componentsInChildren = obj.GetComponentsInChildren<Collider>();
					foreach (Collider val4 in componentsInChildren)
					{
						Object.DestroyImmediate((Object)(object)val4);
					}
				}
			});
			val3.Register();
		}
	}
}
