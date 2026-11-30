using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Random = UnityEngine.Random;

namespace AlienRifle.MonoBehaviours;

public class RifleTool : PlayerTool, IProtoEventListener
{
    /// <summary>Charge time of the base rifle. MK2 takes 70% of it, MK3 40%.</summary>
    public const float BaseChargeTime = 2f;

    /// <summary>Language key for the "press F to aim" hint shown next to the reticle.</summary>
    public const string AimHintKey = "AlienRifle_AimHint";

    /// <summary>Seconds the hint stays fully opaque after the rifle is drawn.</summary>
    private const float HintHoldSeconds = 1f;

    /// <summary>Seconds the hint takes to fade out after the hold (gone at 3s).</summary>
    private const float HintFadeSeconds = 2f;

    private const string LegacyDataFolder = "AlienRifleData";

    public ParticleSystem chargeEffect;
    public ParticleSystem shootEffect;
    public ParticleSystem heatEffect;
    public Transform chargeMeter;
    public GameObject bulletLinePrefab;
    public FMODAsset shootSound;
    public FMOD_CustomLoopingEmitter chargeSound;
    public Transform defaultPos;

    public Vector3 aimStartPos;
    public Quaternion aimStartRot;
    public Material overheat;

    public float maxHeat = 2f;
    public float aimTime = 0.2f;
    public float aimProgress;
    public float heatGlowStrength = 10f;
    public float chargeGlowStrength = 2f;
    public float recoilForce = 500f;
    public Transform meshTransform;

    public AnimatorOverrideController animOverride;
    public RuntimeAnimatorController mainAnim;
    public AnimationClip idleAnim;
    public AnimationClip shootAnim;
    public AnimationClip equipAnim;
    public AnimationClip holsterAnim;

    public List<Vector3> linePositions;
    public Vector3 aimOffset = new Vector3(0f, -0.1f, 0.32f);

    /// <summary>Resolved from the ClassId in Awake; the field itself does not survive Instantiate.</summary>
    public RifleVariant variant { get; private set; }

    private float charge;
    private float chargeTime = BaseChargeTime;
    private float heat;
    private float damage = Settings.DefaultDamage;
    private float shootEnergyCost = Settings.DefaultEnergyCost;
    private bool aiming;
    private int maxRicochet = 5;
    private float shakeIntensity = 0.003f;
    private Color chargeGlowColor = RifleVariant.Base.ChargeGlow;

    /// <summary>Set from the legacy file during OnProtoDeserialize, consumed in Start.</summary>
    private LegacyBattery legacyBattery;

    /// <summary>When the rifle was last drawn; the aim hint fades out relative to this.</summary>
    private float hintShownAt = -999f;

    private string hintText;

    public override string animToolName => "stasisrifle";

    private bool canShoot =>
        heat <= 0f &&
        energyMixin != null &&
        energyMixin.charge >= shootEnergyCost &&
        !Player.main.IsInBase() &&
        !Player.main.IsInSubmarine() &&
        Player.main.IsAlive() &&
        isDrawn;

    public override void Awake()
    {
        base.Awake();
        if (meshTransform != null)
        {
            aimStartPos = meshTransform.localPosition;
            aimStartRot = meshTransform.localRotation;
        }

        PrefabIdentifier identifier = GetComponent<PrefabIdentifier>();
        variant = (identifier != null ? RifleVariant.Find(identifier.ClassId) : null) ?? RifleVariant.Base;
        chargeGlowColor = variant.ChargeGlow;

        damage = Settings.Damage * variant.DamageScale;
        shootEnergyCost = Settings.EnergyCost(variant);
        chargeTime = Settings.ChargeTime(variant);

        if (energyMixin == null)
        {
            Plugin.Logger.LogWarning($"{variant.ClassId}: no EnergyMixin on the object; batteries disabled.");
            return;
        }

        List<TechType> compatible = Settings.ResolveBatteries();
        Transform batteryNode = transform.Find("RifleMesh/Battery");
        GameObject batteryModel = batteryNode != null ? batteryNode.gameObject : null;
        var models = new List<EnergyMixin.BatteryModels>(compatible.Count);
        foreach (TechType techType in compatible)
        {
            // One entry per accepted battery so the model shows whichever type is actually loaded.
            models.Add(new EnergyMixin.BatteryModels { model = batteryModel, techType = techType });
        }

        energyMixin.compatibleBatteries = compatible;
        energyMixin.batteryModels = models.ToArray();
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        RestorePlayerAnimator();
    }

    public void OnDisable()
    {
        RestorePlayerAnimator();
    }

    /// <summary>
    /// Puts the player's arm controller back. Upstream wrote mainAnim unconditionally, which threw
    /// when the player was already gone (quitting to desktop) and cleared the controller when the
    /// rifle was destroyed before it had ever been drawn.
    /// </summary>
    private void RestorePlayerAnimator()
    {
        if (mainAnim == null || Player.main == null || Player.main.armsController == null)
        {
            return;
        }

        Player.main.playerAnimator.runtimeAnimatorController = mainAnim;
    }

    public void Update()
    {
        heat = Mathf.Max(heat - Time.deltaTime, 0f);

        // Sitting in a locker or backpack with nothing to animate: skip the rest of the frame.
        if (usingPlayer == null && charge <= 0f && heat <= 0f)
        {
            return;
        }

        chargeMeter.localScale = Vector3.Lerp(new Vector3(0f, 1f, 0.0002f), new Vector3(0.008f, 1f, 0.0002f), charge / chargeTime);

        ikAimLeftArm = !Player.main.IsInBase() && !Player.main.IsInSub();
        ikAimRightArm = !Player.main.IsInBase() && !Player.main.IsInSub();

        float aimT = aimProgress / aimTime;
        if (aiming)
        {
            meshTransform.localPosition = Vector3.Lerp(aimStartPos, aimOffset, aimT);
            meshTransform.localRotation = Quaternion.Lerp(aimStartRot, Quaternion.Euler(new Vector3(-90f, 0f, 0f)), aimT);
        }
        else
        {
            float shake = shakeIntensity * (charge / chargeTime);
            Vector3 offset = defaultPos.localPosition + new Vector3(
                Random.Range(-1f, 1f) * shake,
                Random.Range(-1f, 1f) * shake,
                Random.Range(-1f, 1f) * shake);
            meshTransform.localPosition = Vector3.Lerp(aimStartPos, offset, aimT);
            meshTransform.localRotation = Quaternion.Lerp(aimStartRot, defaultPos.localRotation, aimT);
        }

        aimProgress = Mathf.Min(aimProgress + Time.deltaTime, aimTime);

        if (charge >= chargeTime && canShoot)
        {
            Shoot();
        }

        if (canShoot)
        {
            overheat.SetColor("_GlowColor", Color.Lerp(Color.black, chargeGlowColor, charge / chargeTime));
            overheat.SetFloat("_GlowStrength", chargeGlowStrength);
        }
        else
        {
            overheat.SetColor("_GlowColor", Color.Lerp(Color.black, new Color(1f, 0.5f, 0f), heat / maxHeat));
            overheat.SetFloat("_GlowStrength", heatGlowStrength);
        }

        ParticleSystem.VelocityOverLifetimeModule velocity = chargeEffect.velocityOverLifetime;
        velocity.orbitalZ = 30f * (charge / chargeTime);

        ParticleSystem.ShapeModule shape = chargeEffect.shape;
        shape.scale = new Vector3(1.2f - charge / chargeTime, 1.2f - charge / chargeTime, 6f);

        if (heatEffect != null)
        {
            ParticleSystem.EmissionModule emission = heatEffect.emission;
            emission.rateOverTimeMultiplier = 100f * (heat / maxHeat);
        }

        ShowAimHint();
    }

    /// <summary>
    /// Shows "press F to aim" for <see cref="HintHoldSeconds"/> after the rifle is drawn, then fades it
    /// out over <see cref="HintFadeSeconds"/>. HandReticle.LateUpdate renders textHand and then clears
    /// it, so the text has to be set every frame from Update; not calling it (holstered, aiming, or
    /// after the fade) lets the hint disappear on its own.
    /// </summary>
    private void ShowAimHint()
    {
        if (aiming || usingPlayer == null)
        {
            return;
        }

        float elapsed = Time.time - hintShownAt;
        if (elapsed < 0f || elapsed >= HintHoldSeconds + HintFadeSeconds)
        {
            return;
        }

        HandReticle reticle = HandReticle.main;
        if (reticle == null)
        {
            return;
        }

        if (hintText == null)
        {
            hintText = Localization.Translate(AimHintKey);
        }

        reticle.SetTextRaw(HandReticle.TextType.Hand, hintText);
        if (reticle.compTextHand != null)
        {
            float alpha = elapsed <= HintHoldSeconds
                ? 1f
                : 1f - (elapsed - HintHoldSeconds) / HintFadeSeconds;
            reticle.compTextHand.alpha = alpha;
        }
    }

    public override bool OnRightHandDown()
    {
        return false;
    }

    public override bool OnRightHandHeld()
    {
        if (canShoot && charge < chargeTime)
        {
            charge += Time.deltaTime;
            if (!chargeEffect.isPlaying)
            {
                chargeEffect.Play();
            }

            chargeSound.Play();
            SafeAnimator.SetBool(Player.main.playerAnimator, "using_tool", false);
        }

        return true;
    }

    public void Shoot()
    {
        SafeAnimator.SetBool(Player.main.playerAnimator, "using_tool", false);
        SafeAnimator.SetBool(Player.main.playerAnimator, "charged_stasisrifle", true);
        charge = 0f;
        heat = maxHeat;
        if (heatEffect != null)
        {
            heatEffect.Play();
        }

        chargeEffect.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        shootEffect.Play(true);

        energyMixin.ConsumeEnergy(shootEnergyCost);

        chargeSound.Stop();
        Utils.PlayFMODAsset(shootSound, transform, 20f);

        linePositions = new List<Vector3> { bulletLinePrefab.transform.position };
        ReflectCast(bulletLinePrefab.transform.position, SNCameraRoot.main.GetAimingTransform().forward, 0);

        GameObject lineInstance = UnityEngine.Object.Instantiate(bulletLinePrefab, Vector3.zero, Quaternion.identity);
        lineInstance.SetActive(true);
        lineInstance.transform.parent = null;
        LineRenderer line = lineInstance.GetComponent<LineRenderer>();
        line.positionCount = linePositions.Count;
        line.SetPositions(linePositions.ToArray());

        Player.main.rigidBody.AddForce(-SNCameraRoot.main.GetAimingTransform().forward * recoilForce, ForceMode.Impulse);
    }

    public void ReflectCast(Vector3 start, Vector3 dir, int reflectCount)
    {
        if (reflectCount > maxRicochet)
        {
            return;
        }

        RaycastHit[] sphereCastData = Physics.SphereCastAll(start, 0.4f, dir, 100f);

        var mixinHits = new Dictionary<float, LiveMixin>();
        var resourceHits = new Dictionary<float, BreakableResource>();
        float shortestHitDist = Mathf.Infinity;
        Vector3 objectHitPoint = Vector3.zero;
        Vector3 objectHitNormal = Vector3.zero;
        bool bounce = false;

        foreach (RaycastHit hit in sphereCastData)
        {
            LiveMixin live = hit.collider.GetComponent<LiveMixin>();
            BreakableResource res = hit.collider.GetComponent<BreakableResource>();
            if (live != null)
            {
                if (live != Player.main.liveMixin || reflectCount >= 1)
                {
                    mixinHits[hit.distance] = live;
                }
            }
            else if (res != null)
            {
                resourceHits[hit.distance] = res;
            }
        }

        foreach (RaycastHit hit in Physics.RaycastAll(start, dir, 100f))
        {
            LiveMixin live = hit.collider.GetComponent<LiveMixin>();
            BreakableResource res = hit.collider.GetComponent<BreakableResource>();
            if (live == null && res == null && !hit.collider.isTrigger && hit.distance < shortestHitDist)
            {
                objectHitPoint = hit.point;
                objectHitNormal = hit.normal;
                shortestHitDist = hit.distance;
                bounce = true;
            }
        }

        if (bounce)
        {
            linePositions.Add(objectHitPoint);
            Vector3 reflectDir = Vector3.Reflect(dir, objectHitNormal);
            ReflectCast(objectHitPoint + reflectDir.normalized * 0.05f, reflectDir, reflectCount + 1);
        }
        else
        {
            linePositions.Add(start + dir * 100f);
        }

        // Only damage entities the beam reached before it bounced.
        foreach (KeyValuePair<float, LiveMixin> mixin in mixinHits)
        {
            if (mixin.Key < shortestHitDist)
            {
                mixin.Value.TakeDamage(damage);
            }
        }

        foreach (KeyValuePair<float, BreakableResource> res in resourceHits)
        {
            if (res.Key < shortestHitDist)
            {
                res.Value.BreakIntoResources();
            }
        }
    }

    public override void OnToolAnimDraw()
    {
        charge = 0f;
        aiming = false;
        hintShownAt = Time.time;
        hintText = null;
        chargeEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        shootEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        if (animOverride == null)
        {
            animOverride = new AnimatorOverrideController(Player.main.playerAnimator.runtimeAnimatorController);
            animOverride["stasus gun idle"] = idleAnim;
            animOverride["stasus gun charging"] = idleAnim;
            animOverride["stasus gun deploy"] = equipAnim;
            animOverride["stasus gun fire"] = shootAnim;
            animOverride["Stasis_rifle_unequip"] = holsterAnim;
            mainAnim = Player.main.playerAnimator.runtimeAnimatorController;
        }

        Player.main.playerAnimator.runtimeAnimatorController = animOverride;

        meshTransform.parent = transform;
        meshTransform.localPosition = defaultPos.localPosition;
        meshTransform.localRotation = defaultPos.localRotation;

        base.OnToolAnimDraw();
    }

    public override void OnHolster()
    {
        charge = 0f;
        aiming = false;
        chargeEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        shootEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        Player.main.playerAnimator.runtimeAnimatorController = mainAnim;

        meshTransform.parent = transform;
        meshTransform.localPosition = defaultPos.localPosition;
        meshTransform.localRotation = defaultPos.localRotation;

        base.OnHolster();
    }

    public override bool OnRightHandUp()
    {
        chargeEffect.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        charge = 0f;
        chargeSound.Stop();
        SafeAnimator.SetBool(Player.main.playerAnimator, "using_tool", false);
        SafeAnimator.SetBool(Player.main.playerAnimator, "charged_stasisrifle", false);
        return true;
    }

    public override bool GetUsedToolThisFrame()
    {
        return charge > 0f;
    }

    public override bool OnAltDown()
    {
        aiming = !aiming;

        if (aiming)
        {
            aimStartPos = MainCamera.camera.transform.InverseTransformPoint(meshTransform.position);
            aimStartRot = Quaternion.Inverse(MainCamera.camera.transform.rotation) * meshTransform.rotation;
            meshTransform.parent = MainCamera.camera.transform;
        }
        else
        {
            aimStartPos = transform.InverseTransformPoint(meshTransform.position);
            aimStartRot = Quaternion.Inverse(transform.rotation) * meshTransform.rotation;
            meshTransform.parent = transform;
        }

        aimProgress = 0f;
        return true;
    }

    /// <summary>
    /// The battery is persisted by EnergyMixin itself: it is parented under storageRoot (a
    /// ChildObjectIdentifier directly under the root) and written into the object tree, exactly like
    /// every vanilla battery tool. Upstream additionally wrote a copy to a file under the save folder
    /// and re-installed it from there during deserialization, because its storageRoot was misplaced
    /// and the object tree never kept the battery. That file is now only a fallback for saves made by
    /// those versions: read in <see cref="OnProtoDeserialize"/>, applied in <see cref="Start"/> if the
    /// object tree came back without a battery, and removed from the slot at the next save.
    /// </summary>
    public void OnProtoSerialize(ProtobufSerializer serializer)
    {
        PrefabIdentifier identifier = GetComponent<PrefabIdentifier>();
        if (identifier != null)
        {
            LegacyBattery.MarkForDeletion(identifier.Id);
        }
    }

    public void OnProtoDeserialize(ProtobufSerializer serializer)
    {
        PrefabIdentifier identifier = GetComponent<PrefabIdentifier>();
        if (identifier == null)
        {
            return;
        }

        try
        {
            legacyBattery = LegacyBattery.Read(identifier.Id);
        }
        catch (Exception ex)
        {
            Plugin.Logger.LogWarning($"Could not read legacy rifle data: {ex.Message}");
        }
    }

    private void Start()
    {
        if (legacyBattery != null)
        {
            StartCoroutine(ApplyLegacyBattery());
        }
    }

    private IEnumerator ApplyLegacyBattery()
    {
        LegacyBattery legacy = legacyBattery;
        legacyBattery = null;

        // Give the object tree (and EnergyMixin.Start) one frame to restore the battery.
        yield return null;

        if (energyMixin == null || energyMixin.HasItem())
        {
            yield break;
        }

        TaskResult<InventoryItem> result = new TaskResult<InventoryItem>();
        yield return energyMixin.SetBatteryAsync(legacy.batteryType, legacy.charge, result);

        if (result.Get() != null)
        {
            Plugin.Logger.LogInfo($"Restored {legacy.batteryType} at {legacy.charge:P0} from legacy save data.");
        }
        else
        {
            Plugin.Logger.LogWarning($"Could not restore the battery from legacy save data ({legacy.batteryType} may no longer be an allowed battery).");
        }
    }

    [Serializable]
    private sealed class SaveData
    {
        public TechType batteryType;
        public float charge;
    }

    /// <summary>
    /// Upstream's sidecar file. The game loads a save by copying the slot into a temporary directory
    /// and reading from there, so paths resolved through SaveLoadManager point at that copy; the
    /// slot itself is only touched through the save process.
    /// </summary>
    private sealed class LegacyBattery
    {
        public TechType batteryType;
        public float charge;

        public static LegacyBattery Read(string id)
        {
            string file = GetPath(id);
            if (string.IsNullOrEmpty(file) || !File.Exists(file))
            {
                return null;
            }

            SaveData data = JsonUtility.FromJson<SaveData>(File.ReadAllText(file));
            if (data == null || data.batteryType == TechType.None)
            {
                return null;
            }

            return new LegacyBattery
            {
                batteryType = data.batteryType,
                charge = data.charge,
            };
        }

        /// <summary>
        /// Removes the copy in the working directory and leaves a "&lt;file&gt;.deleted" marker. The
        /// game honours such markers only when they are newer than the save that is in progress, so
        /// this must be called from OnProtoSerialize; the slot copy is then dropped from the slot.
        /// </summary>
        public static void MarkForDeletion(string id)
        {
            try
            {
                string file = GetPath(id);
                if (string.IsNullOrEmpty(file) || !File.Exists(file))
                {
                    return;
                }

                File.Delete(file);
                string marker = SaveLoadManager.GetDeleteMetaFileName(file);
                File.WriteAllText(marker, string.Empty);
                Plugin.Logger.LogInfo($"Marked legacy rifle data for removal from the save slot: {Path.GetFileName(file)}");
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogWarning($"Could not mark legacy rifle data for removal: {ex.Message}");
            }
        }

        private static string GetPath(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return null;
            }

            string root = SaveLoadManager.GetTemporarySavePath();
            if (string.IsNullOrEmpty(root))
            {
                return null;
            }

            return Path.Combine(root, LegacyDataFolder, "rifle-" + id + ".dat");
        }
    }
}
