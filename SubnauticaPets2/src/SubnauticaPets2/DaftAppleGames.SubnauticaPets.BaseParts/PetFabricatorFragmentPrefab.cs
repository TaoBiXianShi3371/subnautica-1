using System.Reflection;
using DaftAppleGames.SubnauticaPets.Pets;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Utility;
using UnityEngine;
using CellLevel = LargeWorldEntity.CellLevel;
using Object = UnityEngine.Object;

namespace DaftAppleGames.SubnauticaPets.BaseParts;

internal static class PetFabricatorFragmentPrefab
{
	public static PrefabInfo Info;

	private const string ClassId = "PetFabricatorFragment";

	private const string CloneClassId = "8029a9ce-ab75-46d0-a8ab-63138f6f83e4";

	private const string EncKey = "PetFabricator";

	public static void Register()
	{
		Info = PrefabInfo.WithTechType("PetFabricatorFragment", (string)null, (string)null, "English", false, (Assembly)null);
		CustomPrefab val = new CustomPrefab(Info);
		CloneTemplate gameObject = new CloneTemplate(Info, "8029a9ce-ab75-46d0-a8ab-63138f6f83e4")
		{
			ModifyPrefab = delegate(GameObject obj)
			{
				if ((obj) == null)
				{
					SubnauticaPetsPlugin.ModDebugLog.LogDebug("FabricatorFragmentPrefab cloned obj is null!");
				}
				SubnauticaPetsPlugin.ModDebugLog.LogDebug("FabricatorFragmentPrefab cloned. Obj is: " + ((Object)obj).name);
				obj.SetActive(false);
				PrefabUtils.AddBasicComponents(obj, "PetFabricatorFragment", Info.TechType, CellLevel.Medium);
				PrefabUtils.AddResourceTracker(obj, (TechType)10001);
				PetPrefabConfigUtils.ConfigureSkyApplier(obj);
				PetPrefabConfigUtils.UpdatePickupable(obj, isPickupable: false);
				PetPrefabConfigUtils.SetRigidBodyKinematic(obj, isKinematic: true);
				PetPrefabConfigUtils.ResizeCollider(obj, new Vector3(0f, 0.61f, 0.24f), new Vector3(1.02f, 1.2f, 0.52f));
				obj.AddComponent<PetFabricatorFragment>();
			}
		};
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("PetFabricatorFragment: SetGameObject...");
		val.SetGameObject(gameObject);
		SpawnLocation[] array = (SpawnLocation[])(object)new SpawnLocation[9]
		{
			new SpawnLocation(new Vector3(-172.27f, -43.07f, -234.29f), new Vector3(346.22f, 345.14f, 8.72f)),
			new SpawnLocation(new Vector3(-385.88f, -124.79f, 623.95f), new Vector3(8.71f, 0.62f, 2.86f)),
			new SpawnLocation(new Vector3(-1603.49f, -355.97f, 79.63f), new Vector3(5.06f, 2.32f, 354.08f)),
			new SpawnLocation(new Vector3(-773.64f, -224.83f, -729.66f), new Vector3(13.85f, 0.46f, 354.31f)),
			new SpawnLocation(new Vector3(-31.72f, -32.77f, -418.56f), new Vector3(348.2f, 355.2f, 347.04f)),
			new SpawnLocation(new Vector3(12.01f, -28.85f, -243.06f), new Vector3(11.23f, 0.61f, 1.94f)),
			new SpawnLocation(new Vector3(76.28f, -30.01f, -88.79f), new Vector3(290.52f, 172.81f, 186.37f)),
			new SpawnLocation(new Vector3(82.5f, -40.76f, 117.07f), new Vector3(3.6f, 357.73f, 330.99f)),
			new SpawnLocation(new Vector3(376.36f, -26.6f, -209.09f), new Vector3(292.15f, 131.21f, 226.02f))
		};
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("PetFabricatorFragment: SetSpawns...");
		GadgetExtensions.SetSpawns((ICustomPrefab)(object)val, array);
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("PetFabricatorFragment: CreateFragment...");
		GadgetExtensions.CreateFragment((ICustomPrefab)(object)val, PetFabricatorPrefab.Info.TechType, 5f, 3, "PetFabricator", true, true);
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("PetFabricatorFragment: Register...");
		val.Register();
	}
}
