using FMOD.Studio;
using UWE;
using UnityEngine;

namespace DrillTool;

public class DrillTool : PlayerTool
{
    private static readonly int UseTool = Animator.StringToHash("drill");

    public Animator DrillAnimator;

    public Transform fxSpawnPoint;

    public VFXController fxControl;

    public FMOD_CustomLoopingEmitter Loop;

    public FMOD_CustomLoopingEmitter LoopHit;

    private bool isUsing;

    private GameObject activeHitObj;

    private Vector3 activeHitSpot;

    private Drillable activeDrillable;

    private LiveMixin activeLiveMixin;

    private float timeLastHit;

    private float timeUsed;

    private VFXSurfaceTypes prevSurfaceType = VFXSurfaceTypes.fallback;

    private AimIKTarget playerIKTarget;

    private ParticleSystem surfaceFxInstance;

    private GameObject lastHitObj;

    private float lostObjCooldown;

    public override string animToolName => TechTypeExtensions.AsString(TechType.Terraformer, true);

    public override bool GetUsedToolThisFrame()
    {
        return isUsing;
    }

    private void Start()
    {
        playerIKTarget = Player.main.armsController.lookTargetTransform.GetComponent<AimIKTarget>();
    }

    private void OnDisable()
    {
        TryDestroySurfaceVfx();
        TryDrillableFx(enable: false);
        Loop.Stop(STOP_MODE.IMMEDIATE);
        LoopHit.Stop(STOP_MODE.IMMEDIATE);
        lostObjCooldown = 0f;
        timeUsed = 0f;
    }

    private void Update()
    {
        isUsing = false;
        if (!isDrawn || usingPlayer == null)
        {
            return;
        }

        if (AvatarInputHandler.main.IsEnabled() && usingPlayer.IsAlive() && GameInput.GetButtonHeld(GameInput.Button.RightHand) && !usingPlayer.IsBleederAttached() && !energyMixin.IsDepleted())
        {
            isUsing = true;
        }

        if (DrillAnimator != null)
        {
            DrillAnimator.SetBool(UseTool, isUsing);
        }

        if (isUsing)
        {
            Loop.Play();
            timeUsed += Time.deltaTime;
        }
        else
        {
            Loop.Stop(STOP_MODE.IMMEDIATE);
            timeUsed = 0f;
        }

        UpdateHitObj();
        if (isUsing && activeHitObj != null && timeUsed > 0.45f)
        {
            UpdateHitBehaviorRefs();
            LoopHit.Play();
            TryHit();
            if (activeDrillable == null)
            {
                ManageSurfaceVfx();
                TryDrillableFx(enable: false);
            }
            else
            {
                TryDestroySurfaceVfx();
            }
        }
        else
        {
            TryDestroySurfaceVfx();
            TryDrillableFx(enable: false);
            LoopHit.Stop(STOP_MODE.IMMEDIATE);
        }
    }

    private void TryHit()
    {
        if (!(Time.time <= timeLastHit + Plugin.ModConfig.DrillToolHitInterval))
        {
            timeLastHit = Time.time;
            energyMixin.ConsumeEnergy(Plugin.ModConfig.DrillToolEnergyCost);
            if (activeDrillable != null)
            {
                GameObject hitObject = null;
                activeDrillable.OnDrill(activeHitSpot, null, out hitObject);
                TryDrillableFx(enable: true);
            }
            else if (activeLiveMixin != null)
            {
                activeLiveMixin.TakeDamage(Plugin.ModConfig.DrillToolCreatureDamage, activeHitSpot, DamageType.Drill, null);
            }
            else
            {
                activeHitObj.SendMessage("BashHit", this, SendMessageOptions.DontRequireReceiver);
                TryDrillableFx(enable: true);
            }
        }
    }

    public void SetTargetToClosest()
    {
        Player.main.armsController.lookTargetTransform.position = activeHitSpot;
        playerIKTarget.enabled = true;
    }

    private void UpdateHitBehaviorRefs()
    {
        activeDrillable = activeHitObj.FindAncestor<Drillable>();
        if (activeDrillable == null)
        {
            activeLiveMixin = activeHitObj.FindAncestor<LiveMixin>();
        }
    }

    private void TryDrillableFx(bool enable)
    {
        ParticleSystem fxPS = fxControl.emitters[0].fxPS;
        if (fxPS == null)
        {
            return;
        }

        if (enable)
        {
            ParticleSystem.EmissionModule emission = fxPS.emission;
            if (!emission.enabled)
            {
                fxControl.Play(0);
                ParticleSystem.MainModule main = fxPS.main;
                if ((int)main.scalingMode > 0)
                {
                    fxPS.transform.localScale = Vector3.one * 0.4f;
                    ParticleSystem[] componentsInChildren = fxPS.GetComponentsInChildren<ParticleSystem>();
                    foreach (ParticleSystem child in componentsInChildren)
                    {
                        ParticleSystem.MainModule childMain = child.main;
                        childMain.gravityModifierMultiplier = 0.4f;
                        childMain.scalingMode = ParticleSystemScalingMode.Hierarchy;
                    }
                }
            }
        }

        if (!enable)
        {
            ParticleSystem.EmissionModule emission = fxPS.emission;
            if (emission.enabled)
            {
                fxControl.Stop(0);
            }
        }
    }

    private void ManageSurfaceVfx()
    {
        VFXSurface component = activeHitObj.GetComponent<VFXSurface>();
        if (surfaceFxInstance == null)
        {
            CreateSurfaceVfx(component);
        }
        else if (component != null && prevSurfaceType != component.surfaceType)
        {
            TryDestroySurfaceVfx();
            CreateSurfaceVfx(component);
            prevSurfaceType = component.surfaceType;
        }
    }

    private void UpdateHitObj()
    {
        activeHitObj = null;
        activeDrillable = null;
        activeLiveMixin = null;
        UWE.Utils.TraceFPSTargetPosition(Player.main.gameObject, 2.5f, ref activeHitObj, ref activeHitSpot, true);
        if (activeHitObj == null)
        {
            InteractionVolumeUser component = Player.main.gameObject.GetComponent<InteractionVolumeUser>();
            if (component != null && component.GetMostRecent() != null)
            {
                activeHitObj = component.GetMostRecent().gameObject;
            }
        }

        if (activeHitObj != null)
        {
            lastHitObj = activeHitObj;
            lostObjCooldown = 0.1f;
            return;
        }

        lostObjCooldown -= Time.deltaTime;
        if (lastHitObj != null && lostObjCooldown > 0f)
        {
            activeHitObj = lastHitObj;
        }
    }

    private void CreateSurfaceVfx(VFXSurface surface)
    {
        if (surfaceFxInstance != null)
        {
            Plugin.Logger.LogWarning("Tried to create a surface VFX while one already exists");
        }

        surfaceFxInstance = VFXSurfaceTypeManager.main.Play(surface, VFXEventTypes.exoDrill, fxSpawnPoint.position, fxSpawnPoint.rotation, fxSpawnPoint);
    }

    private void TryDestroySurfaceVfx()
    {
        if (surfaceFxInstance != null)
        {
            surfaceFxInstance.GetComponent<VFXLateTimeParticles>().Stop();
            Object.Destroy(surfaceFxInstance.gameObject, 1.6f);
            surfaceFxInstance = null;
        }
    }
}
