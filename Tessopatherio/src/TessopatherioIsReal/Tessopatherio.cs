using System.Collections;
using System.Collections.Generic;
using ECCLibrary;
using ECCLibrary.Data;
using ECCLibrary.Mono;
using Nautilus.Assets;
using Nautilus.Utility;
using UnityEngine;

namespace TessopatherioIsReal;

public class Tessopatherio : CreatureAsset
{
    public Tessopatherio(PrefabInfo prefabInfo)
        : base(prefabInfo)
    {
        CreatureDataUtils.AddCreaturePDAEncyclopediaEntry(
            this,
            "Lifeforms/Fauna/Leviathans",
            Localization.Translate("Tessopatherio_Title"),
            Localization.Translate("Tessopatherio_EncyDesc"),
            8f,
            Plugin.AssetBundle.LoadAsset<Texture2D>("TessopatherioPDAEntry"),
            Plugin.AssetBundle.LoadAsset<Sprite>("TessopatherioPopup"));
    }

    protected override CreatureTemplate CreateTemplate()
    {
        CreatureTemplate template = new CreatureTemplate(
            Plugin.AssetBundle.LoadAsset<GameObject>("Tessopatherio"),
            BehaviourType.Leviathan,
            EcoTargetType.Leviathan,
            5000f);
        template.CellLevel = LargeWorldEntity.CellLevel.VeryFar;
        template.SwimRandomData = new SwimRandomData(0.1f, 10f, new Vector3(45f, 15f, 45f), 3f, 1f, true);
        template.StayAtLeashData = new StayAtLeashData(0.8f, 13f, 75f, 1f, 3f);
        template.AvoidTerrainData = new AvoidTerrainData(0.5f, 12f, 30f, 35f, 0.5f, 10f);
        template.CanBeInfected = false;
        template.Mass = 2500f;
        template.EyeFOV = -0.75f;
        template.AnimateByVelocityData = new AnimateByVelocityData(16f, 45f, 45f, false, 0.5f);
        template.LocomotionData = new LocomotionData(13f, 0.6f, 3f, 0.5f, false, false, false);
        template.ScannerRoomScannable = true;
        template.AttackLastTargetData = new AttackLastTargetData(0.8f, 18f, 0.75f, 5f, 8f, 3f, 5f, true);
        template.AggressiveWhenSeeTargetList = new List<AggressiveWhenSeeTargetData>
        {
            new AggressiveWhenSeeTargetData(EcoTargetType.Shark, 1.5f, 125f, 3, true, false, 0f, 0f),
            new AggressiveWhenSeeTargetData(EcoTargetType.MediumFish, 0.3f, 75f, 2, true, false, 0f, 0f)
        };
        template.AggressiveToPilotingVehicleData = new AggressiveToPilotingVehicleData(40f, 0.6f, 1f);
        template.FleeOnDamageData = new FleeOnDamageData(0.5f, 14f, 25f, 3f, 20f, 1f);
        template.BehaviourLODData = new BehaviourLODData(60f, 250f, 500f);
        template.SizeDistribution = new AnimationCurve(new Keyframe[2]
        {
            new Keyframe(0f, 0.8f),
            new Keyframe(1f, 1f)
        });
        return template;
    }

    protected override void ApplyMaterials(GameObject prefab)
    {
        Material[] sharedMaterials = prefab.GetComponentInChildren<Renderer>(true).sharedMaterials;
        Material val = sharedMaterials[0];
        Material val2 = sharedMaterials[1];
        MaterialUtils.ApplyUBERShader(val, 5f, 2f, 3f, MaterialUtils.MaterialType.Opaque);
        MaterialUtils.ApplyUBERShader(val2, 6f, 2f, 1.25f, MaterialUtils.MaterialType.Transparent);
        val.EnableKeyword("UWE_DETAILMAP");
        val.SetTexture("_DetailBumpTex", val.GetTexture("_BumpMap"));
        val.SetTexture("_DetailDiffuseTex", val.GetTexture("_MainTex"));
        val.SetTexture("_DetailSpecTex", val.GetTexture("_SpecTex"));
        val.SetVector("_DetailIntensities", new Vector4(0.1f, 0.3f, 0.2f, 0f));
    }

    protected override IEnumerator ModifyPrefab(GameObject prefab, CreatureComponents components)
    {
        CreatureVoice roar = prefab.AddComponent<CreatureVoice>();
        FMOD_CustomEmitter emitter = prefab.AddComponent<FMOD_CustomEmitter>();
        emitter.followParent = true;
        roar.emitter = emitter;
        roar.minInterval = 22.5f;
        roar.maxInterval = 40f;
        roar.closeIdleSound = AudioUtils.GetFmodAsset("tessopatherio_roar", (string)null);
        roar.farIdleSound = AudioUtils.GetFmodAsset("tessopatherio_roarfar", (string)null);
        roar.farThreshold = 100f;
        roar.playSoundOnStart = true;
        roar.animator = components.Animator;
        roar.animatorTriggerParam = "roar";

        GameObject mouth = prefab.SearchChild("Mouth");
        TessopatherioMeleeAttack meleeAttack = CreaturePrefabUtils.AddMeleeAttack<TessopatherioMeleeAttack>(
            prefab, components, mouth, true, 60f, 8f, true);
        meleeAttack.canBeFed = true;
        meleeAttack.eatHungerDecrement = 0.05f;
        meleeAttack.eatHappyIncrement = 0.1f;
        meleeAttack.biteAggressionDecrement = 0.02f;
        meleeAttack.biteAggressionThreshold = 0.1f;
        meleeAttack.lastTarget = components.LastTarget;
        meleeAttack.creature = components.Creature;
        meleeAttack.liveMixin = components.LiveMixin;
        meleeAttack.animator = components.Creature.GetAnimator();

        Transform trailBase = prefab.SearchChild("Spine.001").transform;
        TrailManagerBuilder trailManagerBuilder = new TrailManagerBuilder(components, trailBase, 5.5f, -1f);
        trailManagerBuilder.Trails = new Transform[8]
        {
            trailBase.SearchChild("Spine.002").transform,
            trailBase.SearchChild("Spine.003").transform,
            trailBase.SearchChild("Spine.004").transform,
            trailBase.SearchChild("Spine.005").transform,
            trailBase.SearchChild("Spine.006").transform,
            trailBase.SearchChild("Spine.007").transform,
            trailBase.SearchChild("Spine.008").transform,
            trailBase.SearchChild("Spine.009").transform
        };
        trailManagerBuilder.Apply();
        yield break;
    }
}
