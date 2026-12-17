using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using ModdedArmsHelper.API;
using ModdedArmsHelper.API.Interfaces;
using Nautilus.Crafting;
using Nautilus.Utility;
using NautilusExpander;
using UnityEngine;

namespace PlasmaCannonArm;

internal class PlasmaCannonArmPrefab : CraftableModdedArm
{
    /// <summary>Assigned once the prefab is constructed; used by the legacy unlock patch.</summary>
    internal static TechType ArmTechType { get; private set; }

    [SetsRequiredMembers]
    internal PlasmaCannonArmPrefab()
        : base("ExosuitPlasmaCannonArm", "P.R.A.W.N Plasma Cannon Arm", "Allows P.R.A.W.N suit to firing small plasma bullets.", ArmType.ExosuitArm, ArmTemplate.TorpedoArm, TechType.Exosuit, null)
    {
        ArmTechType = Info.TechType;
    }

    protected override RegisterArmRequest RegisterArm()
    {
        return new RegisterArmRequest(this, new PlasmaCannonArmModdingRequest());
    }

    protected override EncyData GetEncyclopediaData()
    {
        return null;
    }

    protected override void SetCustomLanguageText()
    {
    }

    protected override Sprite GetItemSprite()
    {
        return ImageUtils.LoadSpriteFromFile(Main.modFolder + "/Assets/PlasmaCannonArm.png");
    }

    protected override RecipeData GetRecipe()
    {
        return new RecipeData
        {
            craftAmount = 1,
            Ingredients = new List<Ingredient>
            {
                new Ingredient(TechType.TitaniumIngot, 1),
                new Ingredient(TechType.PrecursorIonCrystal, 1),
                new Ingredient(TechType.AdvancedWiringKit, 1),
                new Ingredient(TechType.ComputerChip, 1)
            }
        };
    }

    protected override IEnumerator ModifyGameObjectAsync(IOut<bool> success)
    {
        GameObject gameObject = PrefabClone.transform.Find("model").gameObject;
        Object.DestroyImmediate(Radical.FindChild(PrefabClone, "GameObject"));
        Object.DestroyImmediate(PrefabClone.GetComponent<SeamothStorageContainer>());
        Object.DestroyImmediate(PrefabClone.transform.Find("model/exosuit_rig_armLeft:exosuit_torpedoLauncher_geo").gameObject);

        GameObject obj = Radical.FindChild(PrefabClone, "collider");
        BoxCollider boxCollider = obj.AddComponent<BoxCollider>();
        boxCollider.size = new Vector3(1.87f, 0.48f, 0.69f);
        boxCollider.center = new Vector3(0.01f, 0.01f, 0f);
        Object.DestroyImmediate(obj.GetComponent<CapsuleCollider>());

        GameObject plasmaArm = Object.Instantiate(Main.assetBundle.LoadAsset<GameObject>("PlasmaArm"), gameObject.transform);
        plasmaArm.name = "exosuit_plasma_arm";
        plasmaArm.transform.localPosition = new Vector3(-0.02f, -0.15f, -0.2f);
        plasmaArm.transform.localScale = new Vector3(0.13f, 0.13f, 0.13f);
        plasmaArm.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
        Object.DestroyImmediate(Radical.FindChild(plasmaArm, "SFX"));

        Renderer renderer = plasmaArm.GetComponent<Renderer>();
        Texture2D mainTex = Main.assetBundle.LoadAsset<Texture2D>("PlasmaArm_MainTex");
        Texture2D illum = Main.assetBundle.LoadAsset<Texture2D>("PlasmaArm_Illum");
        Texture2D bumpMap = Main.assetBundle.LoadAsset<Texture2D>("PlasmaArm_BumpMap");
        Shader shader = Shader.Find("MarmosetUBER");
        Material[] materials = renderer.materials;
        foreach (Material material in materials)
        {
            material.name = "plasmaArm";
            material.shader = shader;
            material.EnableKeyword("MARMO_EMISSION");
            material.EnableKeyword("_ZWRITE_ON");
            material.SetTexture(Shader.PropertyToID("_MainTex"), mainTex);
            material.SetTexture(Shader.PropertyToID("_BumpMap"), bumpMap);
            material.SetTexture(Shader.PropertyToID("_Illum"), illum);
        }

        success.Set(true);
        yield break;
    }
}
