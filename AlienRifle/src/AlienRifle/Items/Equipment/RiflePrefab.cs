using System;
using System.Collections;
using AlienRifle.MonoBehaviours;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Crafting;
using Nautilus.Handlers;
using Nautilus.Utility;
using UWE;
using UnityEngine;
using Object = UnityEngine.Object;

namespace AlienRifle.Items.Equipment;

/// <summary>
/// Registers the three rifle variants and builds their GameObjects. All three share the same
/// bundle prefab; each one gets its own copy, ClassId, recipe, materials and tuning.
/// </summary>
public static class RiflePrefab
{
    private const string BundlePrefabPath = "Assets/AlienRifle/Alien Rifle.prefab";
    private const string RelicPrefabPath = "WorldEntities/Doodads/Precursor/Prison/Relics/Alien_relic_07.prefab";

    private const string IdleClip = "Assets/AlienRifle/AlienRifleIdle.anim";
    private const string ShootClip = "Assets/AlienRifle/AlienRifleShoot.anim";
    private const string EquipClip = "Assets/AlienRifle/AlienRifleEquip.anim";
    private const string HolsterClip = "Assets/AlienRifle/AlienRifleHolster.anim";

    public static void RegisterAll()
    {
        // TechTypes first: the MK2 recipe consumes the base rifle and MK3 consumes MK2.
        foreach (RifleVariant variant in RifleVariant.All)
        {
            variant.CreateInfo();
        }

        Sprite tabSprite = RifleVariant.Base.Icon ?? SpriteManager.defaultSprite;

        // Workbench: a single "Weapons" tab, the three blueprints directly inside it.
        CraftTreeHandler.AddTabNode(CraftTree.Type.Workbench, RifleVariant.TabId, RifleVariant.TabDisplayName, tabSprite);

        foreach (RifleVariant variant in RifleVariant.All)
        {
            Register(variant);
        }
    }

    private static void Register(RifleVariant variant)
    {
        var recipe = new RecipeData();
        foreach ((TechType techType, int count) in variant.Ingredients())
        {
            recipe.Ingredients.Add(new Ingredient(techType, count));
        }

        var prefab = new CustomPrefab(variant.Info);
        prefab.SetGameObject(result => BuildGameObject(result, variant));
        // CraftingGadget registers the Workbench node itself. Do not call AddCraftingNode again here:
        // upstream did, and the game logged "Prevented attempt to add node with duplicate id" on every
        // workbench open.
        prefab.SetRecipe(recipe)
            .WithFabricatorType(CraftTree.Type.Workbench)
            .WithStepsToFabricatorTab(RifleVariant.TabId);
        prefab.SetEquipment(EquipmentType.Hand);
        CraftDataHandler.SetItemSize(variant.Info.TechType, 2, 2);
        CraftDataHandler.SetEquipmentType(variant.Info.TechType, EquipmentType.Hand);
        prefab.SetUnlock(TechType.PrecursorPrisonArtifact7, 1)
            .WithPdaGroupCategory(TechGroup.Workbench, TechCategory.Workbench);
        prefab.Register();

        GameAccess.BanFromCannons(variant.Info.TechType);
    }

    private static IEnumerator BuildGameObject(IOut<GameObject> result, RifleVariant variant)
    {
        if (Plugin.bundle == null)
        {
            Plugin.Logger.LogError("Asset bundle was not loaded; cannot build " + variant.ClassId);
            result.Set(null);
            yield break;
        }

        GameObject template = Plugin.bundle.LoadAsset<GameObject>(BundlePrefabPath);
        if (template == null)
        {
            Plugin.Logger.LogError("Could not load " + BundlePrefabPath + " from the asset bundle.");
            result.Set(null);
            yield break;
        }

        // Each variant needs its own object: they differ in ClassId and materials.
        GameObject obj = Object.Instantiate(template);
        obj.name = variant.ClassId;
        obj.SetActive(false);

        obj.EnsureComponent<PrefabIdentifier>().ClassId = variant.ClassId;
        obj.EnsureComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Near;
        obj.EnsureComponent<TechTag>().type = variant.TechType;

        Pickupable pickupable = obj.EnsureComponent<Pickupable>();
        pickupable.isPickupable = true;

        SkyApplier sky = obj.EnsureComponent<SkyApplier>();
        sky.renderers = obj.GetComponentsInChildren<MeshRenderer>();
        sky.anchorSky = Skies.Auto;

        Plugin.Logger.LogInfo("Building " + variant.ClassId + ": loading relic mesh and material");
        IPrefabRequest relicRequest = PrefabDatabase.GetPrefabForFilenameAsync(RelicPrefabPath);
        yield return relicRequest;
        if (!relicRequest.TryGetPrefab(out GameObject originalRifle))
        {
            Plugin.Logger.LogError("Could not load " + RelicPrefabPath + "; the rifle cannot be built.");
            Object.Destroy(obj);
            result.Set(null);
            yield break;
        }

        Transform rifleMeshT = obj.transform.Find("RifleMesh");
        MeshRenderer rifleMesh = rifleMeshT.GetComponent<MeshRenderer>();

        // Body material: a copy of the relic's material, tinted per variant. sharedMaterial is read
        // so the game's own relic never gets a material instance attached to it.
        Material relicMaterial = originalRifle.GetComponentInChildren<MeshRenderer>().sharedMaterial;
        Material bodyMaterial = new Material(relicMaterial);
        ApplyVariantLook(bodyMaterial, variant);
        Material[] meshMaterials = rifleMesh.materials;
        Material[] bodyMaterials = new Material[Mathf.Max(1, meshMaterials.Length)];
        bodyMaterials[0] = bodyMaterial;
        for (int i = 1; i < bodyMaterials.Length; i++)
        {
            bodyMaterials[i] = meshMaterials[i];
            ApplyVariantLook(bodyMaterials[i], variant);
        }

        rifleMesh.materials = bodyMaterials;
        rifleMeshT.GetComponent<MeshFilter>().sharedMesh = originalRifle.GetComponentInChildren<MeshFilter>().sharedMesh;

        VFXFabricating vfx = rifleMeshT.gameObject.EnsureComponent<VFXFabricating>();
        vfx.localMinY = -0.4f;
        vfx.localMaxY = 0.2f;
        vfx.posOffset = new Vector3(-0.054f, 0.1f, -0.06f);
        vfx.eulerOffset = new Vector3(0f, 0f, 90f);
        vfx.scaleFactor = 1f;

        WorldForces forces = obj.EnsureComponent<WorldForces>();
        forces.underwaterGravity = 0f;
        forces.useRigidbody = obj.EnsureComponent<Rigidbody>();
        forces.useRigidbody.useGravity = false;

        RifleTool rifle = obj.EnsureComponent<RifleTool>();
        rifle.pickupable = pickupable;
        rifle.mainCollider = obj.GetComponentInChildren<Collider>();
        rifle.ikAimRightArm = true;
        rifle.ikAimLeftArm = true;
        rifle.chargeEffect = rifleMeshT.Find("chargeparticles").GetComponent<ParticleSystem>();
        rifle.shootEffect = rifleMeshT.Find("shooteffect").GetComponent<ParticleSystem>();
        rifle.chargeMeter = rifleMeshT.Find("HUD/ChargeBar");
        rifle.bulletLinePrefab = rifleMeshT.Find("LinePrefab").gameObject;
        rifle.bulletLinePrefab.EnsureComponent<BulletLineFade>();
        rifle.socket = PlayerTool.Socket.RightHand;
        rifle.defaultPos = obj.transform.Find("DefaultPosition");
        rifle.leftHandIKTarget = rifleMeshT.Find("IKLeftTarget");
        rifle.rightHandIKTarget = rifleMeshT.Find("IKRightTarget");
        rifle.idleAnim = Plugin.bundle.LoadAsset<AnimationClip>(IdleClip);
        rifle.shootAnim = Plugin.bundle.LoadAsset<AnimationClip>(ShootClip);
        // Upstream bundle ships no equip/holster clips; these stay null and the stasis rifle's own
        // deploy/unequip animations are used, exactly as before.
        rifle.equipAnim = Plugin.bundle.LoadAsset<AnimationClip>(EquipClip);
        rifle.holsterAnim = Plugin.bundle.LoadAsset<AnimationClip>(HolsterClip);

        rifle.overheat = rifleMeshT.Find("HeatBarTop").GetComponent<MeshRenderer>().material;
        MaterialUtils.ApplyUBERShader(rifle.overheat, 0f, 0f, rifle.heatGlowStrength, MaterialUtils.MaterialType.Opaque);
        rifleMeshT.Find("HeatBarBottom").GetComponent<MeshRenderer>().material = rifle.overheat;
        rifle.meshTransform = rifleMeshT;

        // energyMixin itself is protected on PlayerTool; base.Awake() resolves it from this component.
        EnergyMixin energy = obj.EnsureComponent<EnergyMixin>();
        energy.allowBatteryReplacement = true;
        energy.defaultBattery = TechType.None;

        // Battery persistence. EnergyMixin keeps the battery item under storageRoot (a
        // ChildObjectIdentifier) and the game writes that subtree into the save. Two rules the upstream
        // prefab broke, which is the real reason batteries vanished on reload:
        //  1. The ChildObjectIdentifier must sit directly under the root object. The serializer records
        //     only the immediate parent; upstream's RifleMesh/Battery (whose parent RifleMesh carries no
        //     identifier) came back parentless, was swapped for a temporary "MISSING PARENT OBJECT", and
        //     the battery went with it to be destroyed a minute later. Upstream masked this with a
        //     sidecar file.
        //  2. ClassId is [SerializeField] so Instantiate copies it, but it is a fresh GUID on first
        //     access. Pin it, or the ClassId in the save never matches the node in a new instance.
        GameObject batteryRoot = new GameObject("battery_root");
        batteryRoot.transform.SetParent(obj.transform, false);
        ChildObjectIdentifier batteryIdentifier = batteryRoot.AddComponent<ChildObjectIdentifier>();
        batteryIdentifier.ClassId = variant.BatteryRootClassId;
        energy.storageRoot = batteryIdentifier;

        Plugin.Logger.LogInfo("Building " + variant.ClassId + ": borrowing sounds and effects");
        CoroutineTask<GameObject> seamothTask = CraftData.GetPrefabForTechTypeAsync(TechType.Seamoth, true);
        yield return seamothTask;
        SeaMoth seamoth = seamothTask.GetResult() != null ? seamothTask.GetResult().GetComponent<SeaMoth>() : null;

        CoroutineTask<GameObject> cannonTask = CraftData.GetPrefabForTechTypeAsync(TechType.RepulsionCannon, true);
        yield return cannonTask;
        RepulsionCannon cannon = cannonTask.GetResult() != null ? cannonTask.GetResult().GetComponent<RepulsionCannon>() : null;

        rifle.shootSound = cannon != null ? cannon.shootSound : null;
        rifle.chargeSound = obj.EnsureComponent<FMOD_CustomLoopingEmitter>();
        if (seamoth != null)
        {
            rifle.chargeSound.asset = seamoth.pulseChargeSound.asset;
        }

        rifle.chargeSound.followParent = true;

        CoroutineTask<GameObject> bladeTask = CraftData.GetPrefabForTechTypeAsync(TechType.HeatBlade, true);
        yield return bladeTask;
        HeatBlade heatBlade = bladeTask.GetResult() != null ? bladeTask.GetResult().GetComponent<HeatBlade>() : null;

        if (heatBlade != null && heatBlade.fxControl != null && heatBlade.fxControl.emitters.Length > 0
            && heatBlade.fxControl.emitters[0].fx != null)
        {
            Transform refract = heatBlade.fxControl.emitters[0].fx.transform.Find("xRefract");
            if (refract != null)
            {
                // Instantiate without a parent: during prefab registration the template lives in a
                // persistent context and Unity refuses to parent into it ("Cannot instantiate objects
                // with a parent which is persistent" in the upstream log).
                ParticleSystem heatEffect = Object.Instantiate(refract.gameObject).GetComponent<ParticleSystem>();
                heatEffect.transform.parent = rifleMeshT;
                heatEffect.transform.localPosition = rifle.chargeEffect.transform.localPosition;
                heatEffect.transform.localRotation = rifle.chargeEffect.transform.localRotation;

                ParticleSystem.MainModule heatMain = heatEffect.main;
                heatMain.loop = false;
                heatMain.duration = rifle.maxHeat;
                ParticleSystem.ShapeModule heatShape = heatEffect.shape;
                heatShape.scale = new Vector3(0.01f, 0.01f, 0.5f);
                ParticleSystem.EmissionModule heatEmission = heatEffect.emission;
                heatEmission.rateOverTimeMultiplier = 30f;
                rifle.heatEffect = heatEffect;
            }
        }

        if (rifle.heatEffect == null)
        {
            Plugin.Logger.LogWarning("Heat effect could not be borrowed from the heat blade; overheat VFX disabled.");
        }

        Plugin.Logger.LogInfo("Building " + variant.ClassId + ": initialising tool");
        // Initialise on the template as well. The template is inactive, so Unity will not call Awake
        // here, and an instance that gets deserialised before it is activated would otherwise reach
        // EnergyMixin.RestoreBattery with a null batteryModels array and abort the whole object tree.
        rifle.Awake();

        result.Set(obj);
    }

    /// <summary>
    /// Recolours a material for MK2/MK3. The relic material is orange; a multiplicative tint can
    /// never turn orange into cyan (orange has almost no blue to multiply), so the hue is replaced
    /// outright while the original brightness is kept, and the emission is set to the same colour so
    /// the body clearly reads as MK2/MK3 even if the texture itself carries some of the colour.
    /// </summary>
    private static void ApplyVariantLook(Material material, RifleVariant variant)
    {
        if (material == null)
        {
            return;
        }

        if (variant == RifleVariant.Base)
        {
            return;
        }

        if (material.HasProperty("_Color"))
        {
            Color baseColor = material.GetColor("_Color");
            float brightness = Mathf.Max(baseColor.r, Mathf.Max(baseColor.g, baseColor.b));
            if (brightness < 0.05f)
            {
                brightness = 1f;
            }

            material.SetColor("_Color", variant.BodyColor * brightness);
        }

        if (material.HasProperty("_GlowColor"))
        {
            material.SetColor("_GlowColor", variant.BodyColor);
            if (material.HasProperty("_GlowStrength"))
            {
                material.SetFloat("_GlowStrength", variant.BodyGlowStrength);
            }
        }

        if (material.HasProperty("_EmissionColor"))
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", variant.BodyColor * variant.BodyGlowStrength);
        }

        if (material.HasProperty("_SpecColor"))
        {
            material.SetColor("_SpecColor", variant.BodyColor);
        }

        Plugin.Logger.LogInfo(DescribeMaterial(material));
    }

    private static string DescribeMaterial(Material material)
    {
        try
        {
            Shader shader = material.shader;
            string text = shader != null ? shader.name : "<null shader>";
            if (material.HasProperty("_Color"))
            {
                Color c = material.GetColor("_Color");
                text += $" _Color=({c.r:F2},{c.g:F2},{c.b:F2})";
            }

            if (material.HasProperty("_MainTex") && material.GetTexture("_MainTex") != null)
            {
                text += $" _MainTex={material.GetTexture("_MainTex").name}";
            }

            text += material.HasProperty("_GlowColor") ? " +glow" : string.Empty;
            text += material.HasProperty("_EmissionColor") ? " +emission" : string.Empty;
            return text;
        }
        catch (Exception ex)
        {
            return "<material description failed: " + ex.Message + ">";
        }
    }
}
