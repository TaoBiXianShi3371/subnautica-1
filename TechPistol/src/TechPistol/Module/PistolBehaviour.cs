using System;
using System.Collections.Generic;
using System.Linq;
using UWE;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using Math = System.Math;

namespace TechPistol.Module;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(EnergyMixin))]
internal class PistolBehaviour : PlayerTool, IProtoEventListener
{
    private FMODAsset repulsionCannonFireSound;

    private FMODAsset stasisRifleFireSound;

    private FMOD_StudioEventEmitter stasisRifleEvent;

    private FMODASRPlayer laserShootSound;

    private FMODAsset modeChangeSound;

    public ParticleSystem[] par = new ParticleSystem[7];

    public LineRenderer[] Line = new LineRenderer[3];

    public GameObject LaserParticles;

    [SerializeField]
    private TextMesh textName;

    [SerializeField]
    private TextMesh textHealth;

    [SerializeField]
    private TextMesh textMode;

    [SerializeField]
    private Rigidbody rigidbody;

    private ParticleSystem scaleParticleSystem;

    private ParticleSystem laserEndParticleSystem;

    private bool CannonCharging;

    private bool LaserFiring;

    private bool ScaleBig;

    private bool ScaleSmall;

    private float Charge;

    private int mode;

    private float currentDamage;

    private Transform muzzle;

    internal static float lastShotDamage;

    public const string GunMain = "HandGun/GunMain";

    public const string Point = "HandGun/GunMain/GunCylinder/Point";

    public const string CannonMode = "HandGun/GunMain/GunCylinder/Point/CannonMode";

    public const string LaserMode = "HandGun/GunMain/GunCylinder/Point/LaserMode";

    public const string ScaleMode = "HandGun/GunMain/GunCylinder/Point/ScaleMode";

    private bool PowerCheck => energyMixin.charge > 0f || !GameModeUtils.RequiresPower();

    private Vector3 CurrentMuzzlePosition
    {
        get
        {
            if (muzzle == null)
            {
                muzzle = transform.Find(Point);
            }
            return muzzle != null ? muzzle.position : transform.position;
        }
    }

    public override string animToolName => TechTypeExtensions.AsString(TechType.Scanner, true);

    private static void SetText(TextMesh target, string value)
    {
        if (target != null && target.text != value)
        {
            target.text = value;
        }
    }

    private void TargetLaser(float range, LineRenderer lineRenderer)
    {
        Transform camTransform = Player.main.camRoot.mainCam.transform;
        Vector3 forward = camTransform.forward;
        Vector3 position = camTransform.position;
        if (Targeting.GetTarget(Player.main.gameObject, range, out GameObject target, out float distance))
        {
            lineRenderer.enabled = true;
            lineRenderer.SetPosition(0, CurrentMuzzlePosition);
            lineRenderer.SetPosition(1, forward * distance + position);
            LaserParticles.transform.position = forward * distance + position;
        }
        else
        {
            lineRenderer.enabled = true;
            lineRenderer.SetPosition(0, CurrentMuzzlePosition);
            lineRenderer.SetPosition(1, forward * range + position);
            LaserParticles.transform.position = forward * range + position;
        }
    }

    public override void OnDraw(Player p)
    {
        rigidbody.detectCollisions = false;
        base.OnDraw(p);
    }

    public override void OnHolster()
    {
        rigidbody.detectCollisions = true;
        Reset();
        base.OnHolster();
    }

    public override void Awake()
    {
        rigidbody.detectCollisions = false;
        base.Awake();
    }

    protected void Start()
    {
        if (repulsionCannonFireSound == null &&
            PrefabDatabase.TryGetPrefabFilename(CraftData.GetClassIdForTechType(TechType.RepulsionCannon), out string repulsionClassId))
        {
            AsyncOperationHandle<GameObject> handle = AddressablesUtility.LoadAsync<GameObject>(repulsionClassId);
            handle.Completed += delegate(AsyncOperationHandle<GameObject> x)
            {
                GameObject result = x.Result;
                repulsionCannonFireSound = result != null ? result.GetComponent<RepulsionCannon>()?.shootSound : null;
            };
        }

        if ((stasisRifleFireSound == null || stasisRifleEvent == null) &&
            PrefabDatabase.TryGetPrefabFilename(CraftData.GetClassIdForTechType(TechType.StasisRifle), out string stasisClassId))
        {
            AsyncOperationHandle<GameObject> handle = AddressablesUtility.LoadAsync<GameObject>(stasisClassId);
            handle.Completed += delegate(AsyncOperationHandle<GameObject> x)
            {
                GameObject result = x.Result;
                StasisRifle stasisRifle = result != null ? result.GetComponent<StasisRifle>() : null;
                stasisRifleFireSound = stasisRifle?.fireSound;
                stasisRifleEvent = stasisRifle?.chargeBegin;
            };
        }

        if (modeChangeSound == null &&
            PrefabDatabase.TryGetPrefabFilename(CraftData.GetClassIdForTechType(TechType.PropulsionCannon), out string propulsionClassId))
        {
            AsyncOperationHandle<GameObject> handle = AddressablesUtility.LoadAsync<GameObject>(propulsionClassId);
            handle.Completed += delegate(AsyncOperationHandle<GameObject> x)
            {
                GameObject result = x.Result;
                modeChangeSound = result != null ? result.GetComponent<PropulsionCannon>()?.shootSound : null;
            };
        }

        if (laserShootSound == null &&
            PrefabDatabase.TryGetPrefabFilename(CraftData.GetClassIdForTechType(TechType.Welder), out string welderClassId))
        {
            AsyncOperationHandle<GameObject> handle = AddressablesUtility.LoadAsync<GameObject>(welderClassId);
            handle.Completed += delegate(AsyncOperationHandle<GameObject> x)
            {
                GameObject result = x.Result;
                laserShootSound = result != null ? result.GetComponent<Welder>()?.weldSound : null;
            };
        }

        Transform laserEnd = LaserParticles.transform.Find("Laserend");
        if (laserEnd != null)
        {
            laserEndParticleSystem = laserEnd.gameObject.GetComponent<ParticleSystem>();
        }
        Transform scale = LaserParticles.transform.Find("scale");
        if (scale != null)
        {
            scaleParticleSystem = scale.GetComponent<ParticleSystem>();
        }
    }

    public override bool OnAltDown()
    {
        if (PowerCheck)
        {
            par[0].Play();
            Reset();
            mode++;
            FMODUWE.PlayOneShot(modeChangeSound, transform.position, 0.5f);
            switch (mode)
            {
                case 1:
                    SetText(textMode, Localization.Translate("TechPistol_ModeLaser"));
                    break;
                case 2:
                    SetText(textMode, Localization.Translate("TechPistol_ModeCannon"));
                    break;
                case 3:
                    SetText(textMode, Localization.Translate("TechPistol_ModeBig"));
                    break;
                case 4:
                    SetText(textMode, Localization.Translate("TechPistol_ModeSmall"));
                    break;
                case 5:
                    SetText(textMode, Localization.Translate("TechPistol_ModeStandby"));
                    mode = 0;
                    break;
            }
        }
        else
        {
            SetText(textMode, Localization.Translate("TechPistol_NoPower"));
            mode = 0;
        }
        return true;
    }

    protected void Update()
    {
        if (isDrawn && PowerCheck)
        {
            if (LaserFiring)
            {
                TargetLaser(Main.SMLConfig.TargetingRange, Line[0]);
            }
            else if (ScaleBig)
            {
                TargetLaser(Main.SMLConfig.TargetingRange, Line[1]);
            }
            else if (ScaleSmall)
            {
                TargetLaser(Main.SMLConfig.TargetingRange, Line[2]);
            }
        }
    }

    protected void LateUpdate()
    {
        if (!isDrawn)
        {
            return;
        }
        if (PowerCheck)
        {
            switch (mode)
            {
                case 0:
                    SetText(textMode, Localization.Translate("TechPistol_ModeStandby"));
                    break;
                case 1:
                case 2:
                    HarmMode();
                    break;
                case 3:
                case 4:
                    ResizeMode();
                    break;
            }
        }
        else
        {
            SetText(textMode, Localization.Translate("TechPistol_NoPower"));
            mode = 0;
            Reset();
        }
    }

    private void ResizeMode()
    {
        try
        {
            if (Targeting.GetTarget(Player.main.gameObject, Main.SMLConfig.TargetingRange, out GameObject target, out float distance))
            {
                GameObject root = UWE.Utils.GetEntityRoot(target) ?? target;
                TechType techType = CraftData.GetTechType(root);
                string techName = techType != TechType.None ? TechTypeExtensions.AsString(techType, false) : "";
                string displayName = techName != ""
                    ? Language.main.GetOrFallback(techName, techName) + Localization.Translate("TechPistol_SizeSuffix")
                    : "";
                string scaleText = displayName != "" ? Math.Round(root.transform.localScale.x, 2).ToString() : "";
                SetText(textName, displayName);
                SetText(textHealth, scaleText);
                if (GameInput.GetButtonDown(GameInput.Button.Deconstruct))
                {
                    root.transform.localScale = Vector3.one;
                }
                else if (GameInput.GetButtonHeld(GameInput.Button.RightHand) && ScaleBig &&
                    (energyMixin.ConsumeEnergy(1f * Main.SMLConfig.ScaleUpspeed) || !GameModeUtils.RequiresPower()))
                {
                    par[5].gameObject.transform.Rotate(Vector3.forward * 5f);
                    float speed = Main.SMLConfig.ScaleUpspeed;
                    Vector3 localScale = root.transform.localScale;
                    Vector3 newScale = new Vector3(localScale.x + speed, localScale.y + speed, localScale.z + speed);
                    root.transform.localScale = newScale;
                    if (!Main.SMLConfig.LethalResizing ||
                        (!(newScale.x >= Main.SMLConfig.ScaleKillSize) &&
                         !(newScale.y >= Main.SMLConfig.ScaleKillSize) &&
                         !(newScale.z >= Main.SMLConfig.ScaleKillSize)))
                    {
                        return;
                    }

                    LiveMixin liveMixin = root.GetComponentInChildren<LiveMixin>();
                    if (liveMixin != null)
                    {
                        liveMixin.invincible = false;
                        liveMixin.Kill(DamageType.Normal);
                    }
                    BreakableResource breakable = root.GetComponentInChildren<BreakableResource>();
                    if (breakable != null)
                    {
                        breakable.HitResource();
                    }
                    Drillable drillable = root.GetComponent<Drillable>();
                    if (drillable != null)
                    {
                        while (drillable.health.Sum() > 0f)
                        {
                            drillable.OnDrill(root.transform.position, null, out GameObject hitObject);
                        }
                    }
                }
                else if (GameInput.GetButtonHeld(GameInput.Button.RightHand) && ScaleSmall &&
                    (energyMixin.ConsumeEnergy(1f * Main.SMLConfig.ScaleDownspeed) || !GameModeUtils.RequiresPower()))
                {
                    par[6].gameObject.transform.Rotate(-Vector3.forward * 5f);
                    float speed = Main.SMLConfig.ScaleDownspeed;
                    Vector3 localScale = root.transform.localScale;
                    Vector3 newScale = new Vector3(localScale.x - speed, localScale.y - speed, localScale.z - speed);
                    root.transform.localScale = newScale.x > speed ? newScale : new Vector3(0.01f, 0.01f, 0.01f);
                }
            }
            else
            {
                SetText(textName, "");
                SetText(textHealth, "");
            }
        }
        catch
        {
            SetText(textName, "");
            SetText(textHealth, "");
        }
    }

    private void HarmMode()
    {
        if (Targeting.GetTarget(Player.main.gameObject, Main.SMLConfig.TargetingRange, out GameObject target, out float distance) &&
            UWE.Utils.GetEntityRoot(target) != null)
        {
            if (UWE.Utils.GetEntityRoot(target).TryGetComponent(out LiveMixin liveMixin))
            {
                string techName = TechTypeExtensions.AsString(CraftData.GetTechType(liveMixin.gameObject), false);
                string displayName = Language.main.GetOrFallback(techName, techName);
                if (displayName.ToLower().Contains("school") && liveMixin.health == 0f)
                {
                    Destroy(liveMixin.gameObject);
                }
                SetText(textName, displayName);
                SetText(textHealth, liveMixin.health.ToString());
            }
            else
            {
                SetText(textName, "");
                SetText(textHealth, "");
            }
        }
        else
        {
            SetText(textName, "");
            SetText(textHealth, "");
        }

        if (GameInput.GetButtonHeld(GameInput.Button.RightHand) && CannonCharging)
        {
            Charge += Time.deltaTime * Main.SMLConfig.CannonChargeSpeed;
            currentDamage = Main.SMLConfig.CannonDamage / Main.SMLConfig.CannonExplosionSize * Charge;
            SetText(textName, Localization.Translate("TechPistol_CannonCost"));
            SetText(textHealth, Math.Round(Charge * 10f, 2).ToString());
            par[3].transform.rotation = Player.main.camRoot.mainCam.transform.rotation;
        }
        else if (!GameInput.GetButtonHeld(GameInput.Button.RightHand) && CannonCharging)
        {
            OnRightHandUp();
        }
        else
        {
            if (!GameInput.GetButtonHeld(GameInput.Button.RightHand) || !LaserFiring ||
                (!energyMixin.ConsumeEnergy(Main.SMLConfig.LaserDamage * Time.deltaTime) && GameModeUtils.RequiresPower()))
            {
                return;
            }
            par[4].gameObject.transform.Rotate(Vector3.forward * 5f);
            if (!Targeting.GetTarget(Player.main.gameObject, Main.SMLConfig.TargetingRange, out GameObject hit, out distance))
            {
                return;
            }
            GameObject root = UWE.Utils.GetEntityRoot(hit) ?? hit;
            if (root != null)
            {
                LiveMixin liveMixin = root.GetComponentInChildren<LiveMixin>();
                if (liveMixin != null)
                {
                    liveMixin.TakeDamage(Main.SMLConfig.LaserDamage, hit.transform.position, DamageType.Heat, null);
                }
            }
            if (root != null)
            {
                BreakableResource breakable = root.GetComponentInChildren<BreakableResource>();
                if (breakable != null)
                {
                    breakable.HitResource();
                }
            }
            if (root != null)
            {
                Drillable drillable = root.GetComponentInChildren<Drillable>();
                if (drillable != null)
                {
                    drillable.OnDrill(root.transform.position, null, out GameObject hitObject);
                }
            }
        }
    }

    public override bool OnRightHandUp()
    {
        if (CannonCharging)
        {
            lastShotDamage = (int)currentDamage;
            currentDamage = 0f;
            if ((Math.Round(Charge * 10f, 2) >= 20.0 && energyMixin.ConsumeEnergy(Charge * 10f)) ||
                !GameModeUtils.RequiresPower())
            {
                Charge = 0f;
                Vector3 position = transform.position;
                FMODUWE.PlayOneShot(repulsionCannonFireSound, position, 1f);
                FMODUWE.PlayOneShot(stasisRifleFireSound, position, 1f);
                par[1].Stop();
                par[1].Clear();
                par[2].Stop();
                par[3].Play();
                CannonCharging = false;
            }
            else if (Math.Round(Charge * 10f, 2) < 20.0)
            {
                ErrorMessage.AddMessage(Localization.Translate("TechPistol_MinCannonCharge"));
                SetText(textName, "");
                SetText(textHealth, "");
            }
            else
            {
                ErrorMessage.AddMessage(Localization.Translate("TechPistol_InsufficientPower"));
                SetText(textName, "");
                SetText(textHealth, "");
            }
        }
        Reset();
        return true;
    }

    public override bool OnRightHandDown()
    {
        if (!PowerCheck)
        {
            return true;
        }
        switch (mode)
        {
            case 1:
                if (laserEndParticleSystem != null)
                {
                    laserEndParticleSystem.Play();
                }
                FMODUWE.PlayOneShot(repulsionCannonFireSound, transform.position, 1f);
                if (laserShootSound != null)
                {
                    laserShootSound.Play();
                }
                par[4].Play();
                LaserFiring = true;
                break;
            case 2:
                CannonCharging = true;
                par[1].Play();
                par[2].Play();
                Charge = 0f;
                if (stasisRifleEvent != null)
                {
                    stasisRifleEvent.StartEvent();
                }
                break;
            case 3:
                if (scaleParticleSystem != null)
                {
                    scaleParticleSystem.Play();
                }
                FMODUWE.PlayOneShot(repulsionCannonFireSound, transform.position, 1f);
                par[5].Play();
                ScaleBig = true;
                break;
            case 4:
                if (scaleParticleSystem != null)
                {
                    scaleParticleSystem.Play();
                }
                FMODUWE.PlayOneShot(repulsionCannonFireSound, transform.position, 1f);
                par[6].Play();
                ScaleSmall = true;
                break;
        }
        return true;
    }

    public void Reset()
    {
        if (LaserFiring || CannonCharging || ScaleBig || ScaleSmall)
        {
            if (scaleParticleSystem != null)
            {
                scaleParticleSystem.Stop();
            }
            if (laserEndParticleSystem != null)
            {
                laserEndParticleSystem.Stop();
            }
            if (laserShootSound != null)
            {
                laserShootSound.Stop();
            }
            if (stasisRifleEvent != null)
            {
                stasisRifleEvent.Stop(true);
            }
            LaserFiring = false;
            CannonCharging = false;
            ScaleBig = false;
            ScaleSmall = false;
            if (par != null)
            {
                foreach (ParticleSystem ps in par)
                {
                    if (ps != null && ps.isPlaying)
                    {
                        ps.Stop();
                    }
                }
            }
            if (Line != null)
            {
                foreach (LineRenderer line in Line)
                {
                    if (line == null)
                    {
                        continue;
                    }
                    line.SetPosition(0, new Vector3(0f, 0f, 0f));
                    line.SetPosition(1, new Vector3(0f, 0f, 0f));
                    line.enabled = false;
                }
            }
        }
        SetText(textName, "");
        SetText(textHealth, "");
    }

    public void OnProtoSerialize(ProtobufSerializer serializer)
    {
    }

    public void OnProtoDeserialize(ProtobufSerializer serializer)
    {
    }
}
