using System;
using System.Collections;
using System.IO;
using ECCLibrary;
using ECCLibrary.Data;
using MoonHarvestLeviathan.Assets;
using MoonHarvestLeviathan.Behaviours;
using MoonHarvestLeviathan.Configuration;
using MoonHarvestLeviathan.Localization;
using Nautilus.Assets;
using Nautilus.Utility;
using UnityEngine;

namespace MoonHarvestLeviathan.Creatures;

internal sealed class MoonHarvestLeviathanAsset : CreatureAsset
{
    private const float BaseHealth = 7000f;

    private const float BaseBiteDamage = 85f;

    private const float RoamSpeed = 9f;

    private const float AttackSpeed = 14f;

    private readonly AssetBundleProvider assets;

    private readonly CreatureSettings settings;

    public MoonHarvestLeviathanAsset(PrefabInfo prefabInfo, AssetBundleProvider assets, CreatureSettings settings)
        : base(prefabInfo)
    {
        this.assets = assets;
        this.settings = settings;
    }

    protected override CreatureTemplate CreateTemplate()
    {
        CreatureTemplate template = new CreatureTemplate((Func<GameObject>)assets.GetCreatureModel, BehaviourType.Leviathan, EcoTargetType.Leviathan, BaseHealth * settings.HealthMultiplier);
        template.CellLevel = LargeWorldEntity.CellLevel.Far;
        template.Mass = 4000f;
        template.EyeFOV = -0.75f;
        template.BioReactorCharge = 4000f;
        template.CanBeInfected = false;
        template.ScannerRoomScannable = true;
        template.RespawnData = new RespawnData(false, false, 300f);
        template.SwimRandomData = new SwimRandomData(0.2f, RoamSpeed, new Vector3(90f, 30f, 90f), 4f, 1f, true);
        template.StayAtLeashData = new StayAtLeashData(0.6f, RoamSpeed, 160f, 1f, 4f);
        template.AvoidTerrainData = new AvoidTerrainData(0.9f, RoamSpeed, 32f, 45f, 0.65f, 12f);
        template.LocomotionData = new LocomotionData(16f, 0.28f, 2.5f, 0.55f, false, false, false);
        template.AttackLastTargetData = new AttackLastTargetData(0.85f, AttackSpeed, 0.55f, 12f, 12f, 3f, 8f, true);
        template.BehaviourLODData = new BehaviourLODData(80f, 300f, 900f);
        template.SizeDistribution = new AnimationCurve(new Keyframe[2]
        {
            new Keyframe(0f, 0.96f),
            new Keyframe(1f, 1f)
        });
        template.AddAggressiveWhenSeeTargetData(new AggressiveWhenSeeTargetData(EcoTargetType.Shark, 1.8f, settings.AggressionRange, 3, true, false, 0f, 0f));
        if (settings.AttackVehicles)
        {
            template.AggressiveToPilotingVehicleData = new AggressiveToPilotingVehicleData(Mathf.Min(settings.AggressionRange, 120f), 1.5f, 1f);
        }
        if (settings.AttackCyclops)
        {
            template.AttackCyclopsData = new AttackCyclopsData(0.95f, 14f, 180f, 0.45f, 4f, 0.01f, 0.75f);
        }
        return template;
    }

    protected override IEnumerator ModifyPrefab(GameObject prefab, CreatureComponents components)
    {
        Transform mouth = TransformSearch.FindRequired(prefab.transform, "Mouth");
        float biteDamage = BaseBiteDamage * settings.DamageMultiplier;
        CreaturePrefabUtils.AddMeleeAttack<MeleeAttack>(prefab, components, mouth.gameObject, true, biteDamage, 1.2f, settings.AttackVehicles).canBiteCyclops = settings.AttackCyclops;
        Animator rootAnimator = components.Animator;
        Animator prefabAnimator = prefab.GetComponent<Animator>();
        AnimatorSwimAnimation swimAnimation = prefab.GetComponentInChildren<AnimatorSwimAnimation>(true);
        Animator modelAnimator = swimAnimation != null ? swimAnimation.GetComponent<Animator>() : null;
        if (rootAnimator == null || prefabAnimator == null || rootAnimator != prefabAnimator)
        {
            throw new InvalidDataException("ECC did not resolve the root compatibility Animator while the prefab was inactive.");
        }
        if (modelAnimator == null || modelAnimator == rootAnimator || modelAnimator.runtimeAnimatorController == null)
        {
            throw new InvalidDataException("The animated FBX root has no independent controller-driven Animator.");
        }
        rootAnimator.runtimeAnimatorController = null;
        rootAnimator.applyRootMotion = false;
        rootAnimator.cullingMode = AnimatorCullingMode.CullCompletely;
        rootAnimator.updateMode = AnimatorUpdateMode.Normal;
        rootAnimator.logWarnings = false;
        rootAnimator.enabled = false;
        modelAnimator.applyRootMotion = false;
        modelAnimator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        modelAnimator.updateMode = AnimatorUpdateMode.Normal;
        modelAnimator.logWarnings = false;
        modelAnimator.enabled = true;
        components.CreatureFlinch.enabled = false;
        components.DeadAnimationOnEnable.enabled = false;
        SkinnedMeshRenderer[] renderers = prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        for (int i = 0; i < renderers.Length; i++)
        {
            renderers[i].updateWhenOffscreen = false;
        }
        yield break;
    }

    protected override void ApplyMaterials(GameObject prefab)
    {
        Renderer[] renderers = prefab.GetComponentsInChildren<Renderer>(true);
        for (int i = 0; i < renderers.Length; i++)
        {
            Material[] materials = renderers[i].materials;
            foreach (Material material in materials)
            {
                Texture texture = material.GetTexture("_MetallicGlossMap");
                if (texture == null)
                {
                    throw new InvalidDataException("Renderer '" + renderers[i].name + "' is missing its runtime specular map.");
                }
                MaterialUtils.ApplyUBERShader(material, 4f, 1f, 1f, MaterialUtils.MaterialType.Opaque);
                material.SetTexture("_SpecTex", texture);
                material.SetColor("_SpecColor", Color.white);
                material.SetFloat("_SpecInt", 1f);
                material.SetFloat("_Shininess", 4f);
                material.SetFloat("_Fresnel", 0.24f);
                material.EnableKeyword("MARMO_SPECMAP");
                material.EnableKeyword("_ZWRITE_ON");
            }
        }
    }

    protected override void PostRegister()
    {
        CreatureDataUtils.AddCreaturePDAEncyclopediaEntry(
            this,
            "Lifeforms/Fauna/Leviathans",
            LocalizationRegistrar.GetEnglish("Ency_MoonHarvestLeviathan"),
            LocalizationRegistrar.GetEnglish("EncyDesc_MoonHarvestLeviathan"),
            12f,
            assets.GetPdaTexture(),
            assets.GetIcon());
    }
}
