using System.Collections;
using Common;
using ModdedArmsHelper.API;
using ModdedArmsHelper.API.Interfaces;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace PlasmaCannonArm;

public class PlasmaCannonArmModdingRequest : IArmModdingRequest
{
    public IExosuitArm GetExosuitArmHandler(GameObject clonedArm)
    {
        return clonedArm.AddComponent<PlasmaCannonArmHandler>();
    }

    public ISeamothArm GetSeamothArmHandler(GameObject clonedArm)
    {
        return null;
    }

    public IEnumerator SetUpArmAsync(GameObject clonedArm, LowerArmHelper graphicsHelper, IOut<bool> success)
    {
        GameObject obj = Radical.FindChild(ArmServices.main.objectHelper.FindDeepChild(clonedArm, "elbow"), "torpedoLauncher");
        obj.name = "plasmaCannon";
        Object.DestroyImmediate(Radical.FindChild(obj, "reload"));
        Object.DestroyImmediate(Radical.FindChild(obj, "torpedo_innr1"));
        Object.DestroyImmediate(Radical.FindChild(obj, "torpedo_innr2"));
        Object.DestroyImmediate(Radical.FindChild(obj, "torpedo_outr1"));
        Object.DestroyImmediate(Radical.FindChild(obj, "torpedo_outr2"));
        Object.DestroyImmediate(Radical.FindChild(obj, "TorpedoFirst"));
        Object.DestroyImmediate(Radical.FindChild(obj, "TorpedoSecond"));
        Object.DestroyImmediate(Radical.FindChild(obj, "TorpedoReload"));
        Object.DestroyImmediate(Radical.FindChild(obj, "collider"));

        GameObject obj2 = Radical.FindChild(obj, "TorpedoSiloFirst");
        obj2.name = "PlasmaTubeRight";
        obj2.transform.localPosition = new Vector3(-1.27f, 0.02f, 0.18f);

        GameObject obj3 = Radical.FindChild(obj, "TorpedoSiloSecond");
        obj3.name = "PlasmaTubeLeft";
        obj3.transform.localPosition = new Vector3(-1.27f, 0.02f, -0.18f);

        GameObject armRig = ArmServices.main.objectHelper.FindDeepChild(clonedArm, "ArmRig");
        GameObject exosuitArmPlasmaCannonGeo = Radical.FindChild(armRig, "ArmModel");
        GameObject plasmaArm = graphicsHelper.AttachNewLowerArm(Main.assetBundle.LoadAsset<GameObject>("PlasmaArm"), true);
        plasmaArm.name = "PlasmaArm";

        AsyncOperationHandle<GameObject> loadRequest = AddressablesUtility.LoadAsync<GameObject>("WorldEntities/Environment/Precursor/Gun/Precursor_Gun_ControlRoom_CentralColumn.prefab");
        yield return loadRequest;
        if (loadRequest.Status == AsyncOperationStatus.Failed)
        {
            SNLogger.Error("Cannot find GameObject in Resources folder at path 'WorldEntities/Environment/Precursor/Gun/Precursor_Gun_ControlRoom_CentralColumn.prefab'");
            yield break;
        }

        GameObject glowSource = loadRequest.Result.transform.Find("precursor_column_maze_08_06_08_hlpr/precursor_column_maze_08_06_08_ctrl/precursor_column_maze_08_06_08/precursor_column_maze_08_06_08_glass_02_hlpr/precursor_column_maze_08_06_08_glass_02_ctrl/precursor_column_maze_08_06_08_glass_02").gameObject;

        Transform glowTubeLeft = plasmaArm.transform.Find("GlowTubeLeft");
        Transform glowTubeRight = plasmaArm.transform.Find("GlowTubeRight");

        GameObject glowLeft = Object.Instantiate(glowSource, glowTubeLeft);
        glowLeft.name = "glowLeft";
        glowLeft.transform.localPosition = Vector3.zero;
        glowLeft.transform.localScale = new Vector3(1.28f, 1.43f, 7.09f);
        glowLeft.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
        MeshRenderer glowLeftRenderer = glowLeft.GetComponent<MeshRenderer>();
        glowLeftRenderer.materials[1].color = new Color(0.113f, 0.721f, 0.203f, 1f);
        Material[] glowLeftMaterials = glowLeftRenderer.materials;
        for (int i = 0; i < glowLeftMaterials.Length; i++)
        {
            glowLeftMaterials[i].DisableKeyword("FX_ADDFOG");
        }

        GameObject glowRight = Object.Instantiate(glowLeft, glowTubeRight);
        glowRight.name = "glowRight";
        glowRight.transform.localPosition = Vector3.zero;
        glowRight.transform.localScale = new Vector3(1.28f, 1.43f, 7.09f);
        glowRight.transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
        glowRight.GetComponent<MeshRenderer>().materials[1].color = new Color(0.113f, 0.721f, 0.203f, 1f);

        Texture2D mainTex = Main.assetBundle.LoadAsset<Texture2D>("PlasmaArm_MainTex");
        Texture2D illum = Main.assetBundle.LoadAsset<Texture2D>("PlasmaArm_Illum");
        Texture2D bumpMap = Main.assetBundle.LoadAsset<Texture2D>("PlasmaArm_BumpMap");
        MeshRenderer plasmaArmRenderer = plasmaArm.GetComponent<MeshRenderer>();
        Shader shader = Shader.Find("MarmosetUBER");
        Material[] plasmaArmMaterials = plasmaArmRenderer.materials;
        foreach (Material material in plasmaArmMaterials)
        {
            material.shader = shader;
            material.EnableKeyword("MARMO_EMISSION");
            material.EnableKeyword("_ZWRITE_ON");
            material.SetTexture(Shader.PropertyToID("_MainTex"), mainTex);
            material.SetTexture(Shader.PropertyToID("_BumpMap"), bumpMap);
            material.SetTexture(Shader.PropertyToID("_Illum"), illum);
        }

        plasmaArm.transform.localPosition = new Vector3(-0.68f, 0.3f, -0.2f);
        plasmaArm.transform.localScale = new Vector3(0.13f, 0.13f, 0.13f);
        plasmaArm.transform.localRotation = Quaternion.Euler(0f, 270f, 180f);

        Object.DestroyImmediate(Radical.FindChild(exosuitArmPlasmaCannonGeo, "torpedo_innr1_geo"));
        Object.DestroyImmediate(Radical.FindChild(exosuitArmPlasmaCannonGeo, "torpedo_innr2_geo"));
        Object.DestroyImmediate(Radical.FindChild(exosuitArmPlasmaCannonGeo, "torpedo_outr1_geo"));
        Object.DestroyImmediate(Radical.FindChild(exosuitArmPlasmaCannonGeo, "torpedo_outr2_geo"));
        Object.DestroyImmediate(Radical.FindChild(exosuitArmPlasmaCannonGeo, "torpedo_reload_geo"));

        CoroutineTask<GameObject> powerTransmitterRequest = CraftData.GetPrefabForTechTypeAsync(TechType.PowerTransmitter, true);
        yield return powerTransmitterRequest;
        GameObject result = powerTransmitterRequest.GetResult();
        if (result == null)
        {
            SNLogger.Error($"Cannot get {TechType.PowerTransmitter} prefab from CraftData!");
            success.Set(false);
            yield break;
        }

        GameObject vfx = Object.Instantiate(result.GetComponent<PowerFX>().vfxPrefab, null, false);
        Main.plasma_Material = Object.Instantiate(vfx.GetComponent<LineRenderer>().material);
        Object.DestroyImmediate(vfx);
        success.Set(true);
    }
}
