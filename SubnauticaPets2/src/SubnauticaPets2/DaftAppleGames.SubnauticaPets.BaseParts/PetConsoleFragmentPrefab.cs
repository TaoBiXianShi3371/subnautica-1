using System;
using System.Reflection;
using DaftAppleGames.SubnauticaPets.Pets;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Utility;
using Nautilus.Utility.MaterialModifiers;
using UnityEngine;
using CellLevel = LargeWorldEntity.CellLevel;
using Object = UnityEngine.Object;

namespace DaftAppleGames.SubnauticaPets.BaseParts;

internal static class PetConsoleFragmentPrefab
{
	public static PrefabInfo Info;

	private const string PrefabAssetName = "PetConsoleDamaged.prefab";

	private const string ClassId = "PetConsoleFragment";

	private const string CloneClassId = "7eaf11d3-5b65-4325-a249-d69c7cc838b0";

	private const string EncKey = "PetConsole";

	public static void Register()
	{
		Info = PrefabInfo.WithTechType("PetConsoleFragment", (string)null, (string)null, "English", false, (Assembly)null);
		CustomPrefab val = new CustomPrefab(Info);
		CloneTemplate gameObject = new CloneTemplate(Info, "7eaf11d3-5b65-4325-a249-d69c7cc838b0")
		{
			ModifyPrefab = delegate(GameObject obj)
			{
				if ((obj) == null)
				{
					SubnauticaPetsPlugin.ModDebugLog.LogDebug("PetConsoleFragmentPrefab cloned obj is null!");
				}
				SubnauticaPetsPlugin.ModDebugLog.LogDebug("ConsoleFragmentPrefab cloned. Obj is: " + ((Object)obj).name);
				obj.SetActive(false);
				GameObject val2 = Radical.FindChild(SubnauticaPetsPlugin.ModAssetUtils.GetPrefabInstanceFromAssetBundle("PetConsoleDamaged.prefab", activeState: false), "newmodel");
				if ((val2) == null)
				{
					SubnauticaPetsPlugin.ModDebugLog.LogDebug("PetConsoleFragmentPrefab: Unable to find 'newmodel' in prefab: PetConsoleDamaged.prefab!");
				}
				else
				{
					GameObject val3 = Radical.FindChild(obj, "model");
					if ((val3) == null)
					{
						SubnauticaPetsPlugin.ModDebugLog.LogDebug("PetConsoleFragmentPrefab: Couldn't find old model! All children:");
					}
					else
					{
						SubnauticaPetsPlugin.ModDebugLog.LogDebug("Found old model!");
						val2.transform.SetParent(val3.transform.parent);
						val2.transform.localPosition = new Vector3(0f, 0f, 0f);
						val2.transform.localRotation = new Quaternion(0f, 0f, 0f, 0f);
						val3.SetActive(false);
						MaterialUtils.ApplySNShaders(val2, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
						PrefabUtils.AddBasicComponents(obj, "PetConsoleFragment", Info.TechType, CellLevel.Medium);
						PrefabUtils.AddResourceTracker(obj, (TechType)10001);
						PetPrefabConfigUtils.ConfigureSkyApplier(obj);
						PetPrefabConfigUtils.UpdatePickupable(obj, isPickupable: false);
						PetPrefabConfigUtils.SetRigidBodyKinematic(obj, isKinematic: true);
						obj.AddComponent<PetConsoleFragment>();
					}
				}
			}
		};
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("PetConsoleFragmentPrefab: SetGameObject...");
		val.SetGameObject(gameObject);
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("PetConsoleFragmentPrefab: SetSpawns...");
		SpawnLocation[] array = (SpawnLocation[])(object)new SpawnLocation[10]
		{
			new SpawnLocation(new Vector3(-49.88f, -30.49f, -407.04f), new Vector3(75.39f, 133.3f, 184.94f)),
			new SpawnLocation(new Vector3(288.63f, -105.24f, 414.9f), new Vector3(275.5f, 103.87f, 81.24f)),
			new SpawnLocation(new Vector3(74.52f, -48.4f, 389.12f), new Vector3(290.15f, 73.77f, 242.85f)),
			new SpawnLocation(new Vector3(-398.39f, -140.44f, 666.46f), new Vector3(295.26f, 18.29f, 333.94f)),
			new SpawnLocation(new Vector3(-1632.7f, -358.51f, 77.22f), new Vector3(286.08f, 56.34f, 149.44f)),
			new SpawnLocation(new Vector3(-507.13f, -98.74f, -56.38f), new Vector3(89.73f, 86.47f, 13.13f)),
			new SpawnLocation(new Vector3(-632.11f, -111.64f, -37.28f), new Vector3(278.92f, 172.84f, 321.07f)),
			new SpawnLocation(new Vector3(-1452.19f, -348.24f, 768.21f), new Vector3(68.13f, 56.04f, 153.21f)),
			new SpawnLocation(new Vector3(81.92f, -35.9f, 128.91f), new Vector3(290.41f, 250.65f, 255.06f)),
			new SpawnLocation(new Vector3(392.7f, -28.9f, -175.9f), new Vector3(285.41f, 124.5f, 73.68f))
		};
		GadgetExtensions.SetSpawns((ICustomPrefab)(object)val, array);
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("PetConsoleFragmentPrefab: CreateFragment...");
		GadgetExtensions.CreateFragment((ICustomPrefab)(object)val, PetConsolePrefab.Info.TechType, 5f, 3, "PetConsole", true, true);
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("PetConsoleFragmentPrefab: Register...");
		val.Register();
	}
}
