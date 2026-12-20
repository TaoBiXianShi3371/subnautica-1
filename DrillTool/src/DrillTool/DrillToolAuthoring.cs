using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Extensions;
using Nautilus.Handlers;
using UWE;
using UnityEngine;
using UnityEngine.U2D;
using Object = UnityEngine.Object;

namespace DrillTool;

public static class DrillToolAuthoring
{
    private const string UiAtlasTag = "ui";

    private const string UiAtlasAssetName = "DrillTool_UI";

    public static AssetBundle DrillArmAnimationsBundle;

    public static AssetBundle UiBundle;

    public static SpriteAtlas UiAtlas;

    public static PrefabInfo Info { get; private set; }

    public static void Register()
    {
        SpriteAtlasManager.atlasRequested += OnAtlasRequested;

        DrillArmAnimationsBundle = Plugin.LoadBundle("drillarmanimations");
        UiBundle = Plugin.LoadBundle("ui");
        UiAtlas = UiBundle.LoadAsset<SpriteAtlas>(UiAtlasAssetName);
        Texture2D dataBankTexture = UiBundle.LoadAsset<Texture2D>("DrillTool_DataBankHeader");
        Sprite popupSprite = UiAtlas.GetSprite("DrillTool_DataBankPopup");
        Sprite iconSprite = UiAtlas.GetSprite("DrillTool_Icon");
        if (dataBankTexture == null)
        {
            Plugin.Logger.LogError("Failed loading the encyclopedia image");
        }
        if (popupSprite == null)
        {
            Plugin.Logger.LogError("Failed loading the popup sprite");
        }
        if (iconSprite == null)
        {
            Plugin.Logger.LogError("Failed loading the icon sprite");
        }

        Info = PrefabInfo.WithTechType("DrillTool", false, null)
            .WithIcon(iconSprite)
            .WithSizeInInventory(new Vector2int(2, 2));

        ConfigFileLoader.LoadConfigFolder();

        CustomPrefab prefab = new CustomPrefab(Info);
        SetupRecipe(prefab);
        prefab.SetPdaGroupCategory(TechGroup.Personal, TechCategory.Tools)
            .WithAnalysisTech(popupSprite, null, null)
            .WithEncyclopediaEntry("Tech/Equipment", popupSprite, dataBankTexture, null, null);
        // Unlocking the Seamoth blueprint also unlocks the drill tool blueprint.
        // SetUnlock is called after WithAnalysisTech so this prefab's own AnalysisTech stays unchanged.
        prefab.SetUnlock(TechType.Seamoth, 1);
        prefab.SetEquipment(EquipmentType.Hand);
        SetupObj(prefab);
        prefab.Register();
    }

    public static void Unregister()
    {
        SpriteAtlasManager.atlasRequested -= OnAtlasRequested;
    }

    private static void SetupObj(CustomPrefab prefab)
    {
        CloneTemplate template = new CloneTemplate(Info, TechType.Terraformer);
        template.ModifyPrefabAsync = ModifyPrefabAsync;
        prefab.SetGameObject(template);
    }

    private static void SetupRecipe(CustomPrefab prefab)
    {
        RecipeData recipeData = new RecipeData
        {
            craftAmount = 1,
            Ingredients = ConfigFileLoader.NormalIngredients()
        };
        prefab.SetRecipe(recipeData)
            .WithFabricatorType(CraftTree.Type.Fabricator)
            .WithStepsToFabricatorTab(CraftTreeHandler.Paths.FabricatorTools)
            .WithCraftingTime(5f);
    }

    private static void OnAtlasRequested(string atlasTag, Action<SpriteAtlas> action)
    {
        if (atlasTag == UiAtlasTag && action != null)
        {
            if (UiAtlas == null && UiBundle != null)
            {
                UiAtlas = UiBundle.LoadAsset<SpriteAtlas>(UiAtlasAssetName);
            }
            if (UiAtlas != null)
            {
                action(UiAtlas);
            }
        }
    }

    private static IEnumerator ModifyPrefabAsync(GameObject obj)
    {
        PlayerTool terraformerScript = obj.GetComponent<PlayerTool>();
        DrillTool drillTool = obj.AddComponent<DrillTool>();
        drillTool.CopyComponent(terraformerScript);
        Object.DestroyImmediate(terraformerScript);
        obj.transform.Find("terraformer_anim/Terraformer_Export_Geo/Terraformer_body/Terraformer_front").gameObject.SetActive(false);
        Transform badBatteryObj = obj.transform.Find("battery_01");
        badBatteryObj.transform.localScale = Vector3.zero;
        badBatteryObj.GetComponent<MeshRenderer>().enabled = false;
        badBatteryObj.gameObject.SetActive(false);
        VFXFabricating fabricating = obj.GetComponentInChildren<VFXFabricating>();
        fabricating.posOffset = new Vector3(-0.4f, 0.17f, 0f);
        fabricating.eulerOffset = new Vector3(0f, 90f, 0f);
        fabricating.localMaxY = 0.15f;
        fabricating.localMinY = -0.2f;
        EnergyEffect energyEffect = obj.GetComponent<EnergyEffect>();
        GameObject batteryObj = obj.transform.Find("terraformer_anim/Terraformer_Export_Geo/Terraformer_body/battery_01").gameObject;
        energyEffect.toDisableOnPowerDown = new[] { batteryObj };

        IPrefabRequest exosuitHandle = PrefabDatabase.GetPrefabForFilenameAsync("WorldEntities/Tools/Exosuit.prefab");
        yield return exosuitHandle;
        if (!exosuitHandle.TryGetPrefab(out GameObject exosuitPrefabObj))
        {
            Plugin.Logger.LogError("Failed loading the exosuit prefab");
            yield break;
        }

        Exosuit exosuitPrefab = exosuitPrefabObj.GetComponent<Exosuit>();
        GameObject drillPrefab = PrivateAccess.GetArmPrefab(exosuitPrefab, TechType.ExosuitDrillArmModule);
        GameObject drillArmObj = Object.Instantiate(drillPrefab, obj.transform.Find("terraformer_anim"), true);
        Transform drillTransform = drillArmObj.transform;
        Object.DestroyImmediate(drillTransform.Find("exosuit_01_armRight/ArmRig/exosuit_arm_torpedoLauncher_geo").gameObject);
        Object.DestroyImmediate(drillTransform.Find("exosuit_01_armRight/ArmRig/exosuit_grapplingHook_geo").gameObject);
        Object.DestroyImmediate(drillTransform.Find("exosuit_01_armRight/ArmRig/exosuit_grapplingHook_hand_geo").gameObject);
        Object.DestroyImmediate(drillTransform.Find("exosuit_01_armRight/ArmRig/exosuit_hand_geo").gameObject);
        Object.DestroyImmediate(drillTransform.Find("exosuit_01_armRight/ArmRig/exosuit_propulsion_geo").gameObject);
        Object.DestroyImmediate(drillTransform.Find("exosuit_01_armRight/ArmRig/grapplingHook").gameObject);
        drillTransform.localPosition = new Vector3(0f, -0.066f, 0.125f);
        drillTransform.localRotation = Quaternion.Euler(0f, 0f, 60f);
        drillTransform.localScale = Vector3.one * 0.5f;

        Transform clavicle = drillTransform.Find("exosuit_01_armRight/ArmRig/clavicle");
        clavicle.localPosition = Vector3.zero;
        clavicle.localRotation = Quaternion.Euler(0f, 90f, 0f);
        clavicle.localScale = Vector3.one * 0.1f;
        Transform shoulder = clavicle.Find("shoulder");
        shoulder.localPosition = Vector3.zero;
        shoulder.localRotation = Quaternion.identity;
        Transform bicepPivot = shoulder.Find("bicepPivot");
        bicepPivot.localPosition = Vector3.zero;
        bicepPivot.localRotation = Quaternion.identity;
        Transform elbow = bicepPivot.Find("elbow");
        elbow.localPosition = Vector3.zero;
        elbow.localRotation = Quaternion.identity;
        Transform drill = elbow.Find("drill");
        drill.localPosition = Vector3.zero;
        drill.localRotation = Quaternion.identity;
        drill.localScale = Vector3.one * 10f;

        ExosuitDrillArm drillArmScript = drillArmObj.GetComponent<ExosuitDrillArm>();
        drillTool.hasBashAnimation = true;
        drillTool.hasFirstUseAnimation = false;
        drillTool.DrillAnimator = drillArmScript.animator;
        drillTool.fxSpawnPoint = drillArmScript.fxSpawnPoint;
        drillTool.fxControl = drillArmScript.fxControl;
        drillTool.Loop = drillArmScript.loop;
        drillTool.LoopHit = drillArmScript.loopHit;
        Object.DestroyImmediate(drillArmScript);

        AssetBundleRequest armAnimsHandle = DrillArmAnimationsBundle.LoadAssetAsync<RuntimeAnimatorController>("drill_OnlyFingers");
        yield return armAnimsHandle;
        drillTool.DrillAnimator.runtimeAnimatorController = armAnimsHandle.asset as RuntimeAnimatorController;
        drillTool.DrillAnimator.avatar = null;

        SkyApplier mainSky = obj.GetComponent<SkyApplier>();
        SkyApplier drillArmSky = drillArmObj.GetComponent<SkyApplier>();
        mainSky.renderers = mainSky.renderers.Concat(drillArmSky.renderers.Where(p => p != null)).ToArray();
        Object.DestroyImmediate(drillArmSky);
    }
}
