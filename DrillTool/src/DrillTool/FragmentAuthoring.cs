using System.Collections;
using System.Reflection;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Handlers;
using Nautilus.Utility;
using UWE;
using UnityEngine;

namespace DrillTool;

public static class FragmentAuthoring
{
    public static PrefabInfo Info { get; private set; }

    public static void Register()
    {
        Info = PrefabInfo.WithTechType("DrillToolFragment", null, null, "English", false, null);
        SetupWorldEntityInfo();
        CustomPrefab prefab = new CustomPrefab(Info);
        SetupScanningGadget(prefab);
        SetupObj(prefab);
        prefab.Register();
    }

    private static void SetupWorldEntityInfo()
    {
        WorldEntityInfo info = new WorldEntityInfo();
        info.classId = Info.ClassID;
        info.techType = Info.TechType;
        info.slotType = EntitySlot.Type.Small;
        info.prefabZUp = false;
        info.cellLevel = LargeWorldEntity.CellLevel.Near;
        info.localScale = Vector3.one;
        WorldEntityDatabaseHandler.AddCustomInfo(Info.ClassID, info);
    }

    private static void SetupScanningGadget(CustomPrefab prefab)
    {
        TechType techType = DrillToolAuthoring.Info.TechType;
        prefab.CreateFragment(techType, 4f, ConfigFileLoader.NormalScans(), techType.ToString(), true, true);
    }

    private static void SetupObj(CustomPrefab prefab)
    {
        CloneTemplate template = new CloneTemplate(Info, TechType.PropulsionCannonFragment);
        template.ModifyPrefabAsync = ModifyPrefabAsync;
        prefab.SetGameObject(template);
    }

    private static IEnumerator ModifyPrefabAsync(GameObject obj)
    {
        Object.Destroy(obj.transform.Find("model").gameObject);
        Object.Destroy(obj.transform.Find("collision").gameObject);

        IPrefabRequest fragmentHandle = PrefabDatabase.GetPrefabForFilenameAsync("WorldEntities/Tools/Terraformer_damaged.prefab");
        yield return fragmentHandle;
        if (fragmentHandle.TryGetPrefab(out GameObject damagedPrefab))
        {
            GameObject damagedObj = Object.Instantiate(damagedPrefab);
            Transform cube = damagedObj.transform.Find("Cube");
            cube.SetParent(obj.transform);
            cube.localPosition = new Vector3(0f, 0.2116f, -0.34f);
            Object.DestroyImmediate(damagedObj);
        }
        else
        {
            Plugin.Logger.LogError("Failed loading the broken terraformer model");
        }

        IPrefabRequest drillToolHandle = PrefabDatabase.GetPrefabAsync(DrillToolAuthoring.Info.ClassID);
        yield return drillToolHandle;
        if (drillToolHandle.TryGetPrefab(out GameObject drillToolObj))
        {
            GameObject drillToolModel = drillToolObj.transform.Find("terraformer_anim").gameObject;
            GameObject drillToolModelObj = Object.Instantiate(drillToolModel);
            Transform drillToolModelTransform = drillToolModelObj.transform;
            drillToolModelTransform.SetParent(obj.transform);
            drillToolModelTransform.localPosition = new Vector3(0f, 0.15f, -0.35f);
            drillToolModelTransform.localEulerAngles = new Vector3(-3f, 0f, 0f);
            Renderer[] renderers = obj.GetComponentsInChildren<Renderer>(true);
            obj.GetComponent<SkyApplier>().renderers = renderers;
            EnergyEffect originalEnergy = drillToolObj.GetComponent<EnergyEffect>();
            EnergyEffect energyEffect = obj.AddComponent<EnergyEffect>();
            ReflectionHelper.CopyFields(originalEnergy, energyEffect, BindingFlags.Default);
            energyEffect.modelsWithEmissive = new[] { drillToolModelObj };
            DrillToolFragment fragment = obj.AddComponent<DrillToolFragment>();
            fragment.energyEffect = energyEffect;
        }
        else
        {
            Plugin.Logger.LogError("Failed loading the drill tool model");
        }
    }
}
