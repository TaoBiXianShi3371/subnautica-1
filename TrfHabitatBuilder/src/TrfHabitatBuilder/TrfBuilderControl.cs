using System;
using System.Collections;
using System.Collections.Generic;
using UWE;
using UnityEngine;

namespace TrfHabitatBuilder;

/// <summary>
/// Drives the Terraformer-model builder: rotation loop animation, three construction beams and build sound.
/// BuilderTool.LateUpdate is redirected here by BuilderToolPatches.
/// </summary>
internal class TrfBuilderControl : MonoBehaviour
{
    private class ConstructionPoint
    {
        private float constructionTime;
        private float constructionInterval;

        public Vector3 constructionPoint { get; private set; } = Vector3.zero;

        public void update(float dt, Constructable constructable)
        {
            constructionTime += dt;
            if (constructionTime >= constructionInterval)
            {
                reset(constructable);
            }
        }

        public void reset(Constructable constructable)
        {
            if (constructable == null)
            {
                constructionTime = 0f;
                return;
            }

            constructionInterval = UnityEngine.Random.Range(pointSwitchTimeMin, pointSwitchTimeMax);
            constructionPoint = constructable.GetRandomConstructionPoint();
            constructionTime %= constructionInterval;
        }
    }

    private class ConstructionBeam
    {
        private readonly Transform beam;
        private readonly Transform port;

        public ConstructionBeam(GameObject rootToAdd, GameObject beamPrefab, string beamName, Vector3 position)
        {
            port = new GameObject("beamPort" + beamName).transform;
            port.SetParent(rootToAdd.transform, false);
            port.localPosition = position;

            beam = UnityEngine.Object.Instantiate(beamPrefab).transform;
            beam.gameObject.name = "beam" + beamName;
            beam.SetParent(port, false);
            beam.localPosition = Vector3.zero;
            beam.localEulerAngles = Vector3.zero;
        }

        public void setActive(bool state)
        {
            if (beam != null)
            {
                beam.gameObject.SetActive(state);
            }
        }

        public void update(float dt, ConstructionPoint cpoint)
        {
            if (beam == null || port == null || port.parent == null)
            {
                return;
            }

            Vector3 targetPoint = port.parent.InverseTransformPoint(cpoint.constructionPoint);
            Vector3 localScale = beam.localScale;
            localScale.z = targetPoint.magnitude;
            beam.localScale = localScale;

            if (targetPoint.sqrMagnitude > 0.000001f)
            {
                port.localRotation = Quaternion.Slerp(port.localRotation, Quaternion.LookRotation(targetPoint, Vector3.up), portRotationSpeed * dt);
            }
        }
    }

    private static class AnimationHelper
    {
        private struct Info
        {
            public int hash;
            public readonly float speed;

            public Info(float speed)
            {
                hash = 0;
                this.speed = speed;
            }
        }

        public enum Anim
        {
            terF_idle,
            terF_panels_up,
            terF_panels_down,
            terF_use_open_panel_start,
            terF_use_open_panel_end,
            terF_use_open_panel_loop
        }

        private static readonly Info[] animInfo =
        {
            new Info(1f), // terF_idle
            new Info(3f), // terF_panels_up
            new Info(3f), // terF_panels_down
            new Info(1f), // terF_use_open_panel_start
            new Info(1f), // terF_use_open_panel_end
            new Info(1f)  // terF_use_open_panel_loop (slowLoopAnim halves it in updateBeams)
        };

        private static Dictionary<int, float> animSpeeds;

        public static int getAnimHash(Anim anim)
        {
            return animInfo[(int)anim].hash;
        }

        public static float getAnimSpeed(int hash)
        {
            if (animSpeeds != null && animSpeeds.TryGetValue(hash, out float speed))
            {
                return speed;
            }
            return 1f;
        }

        public static void init()
        {
            if (animSpeeds != null)
            {
                return;
            }

            animSpeeds = new Dictionary<int, float>();
            foreach (Anim anim in Enum.GetValues(typeof(Anim)))
            {
                int hash = Animator.StringToHash("Base Layer." + anim);
                animSpeeds[hash] = animInfo[(int)anim].speed;
                animInfo[(int)anim].hash = hash;
            }
        }
    }

    private const int beamsCount = 3;
    private const int pointsCount = 3;
    private const float pointSwitchTimeMin = 0.5f;
    private const float pointSwitchTimeMax = 1.5f;
    private const float portRotationSpeed = 10f;

    private readonly ConstructionPoint[] cpoints = new ConstructionPoint[pointsCount];
    private readonly ConstructionBeam[] cbeams = new ConstructionBeam[beamsCount];

    private Animator animator;
    private BuilderTool builderTool;
    private bool inited;

    // Only one tool can be drawn at a time; set/cleared by BuilderToolPatches.OnDraw/OnHolster and OnDisable.
    private static TrfBuilderControl heldInstance;

    public static bool IsHeldByPlayer => heldInstance != null;

    public void NotifyDrawn()
    {
        heldInstance = this;
    }

    public void NotifyHolstered()
    {
        if (heldInstance == this)
        {
            heldInstance = null;
        }
    }

    private void OnDisable()
    {
        NotifyHolstered();
    }

    private void Awake()
    {
        for (int i = 0; i < cpoints.Length; i++)
        {
            cpoints[i] = new ConstructionPoint();
        }

        builderTool = GetComponent<BuilderTool>();
        animator = builderTool != null ? builderTool.animator : null;
        AnimationHelper.init();
    }

    private IEnumerator Start()
    {
        yield return init();
    }

    private IEnumerator init()
    {
        if (inited)
        {
            yield break;
        }
        inited = true;

        AnimationHelper.init();

        Transform beamsRoot = transform.Find("terraformer_anim/Terraformer_Export_Skele/root_jnt/body_jnt/head_jnt");
        if (beamsRoot == null)
        {
            beamsRoot = GameAccess.FindChild(transform, "head_jnt");
        }
        if (beamsRoot == null)
        {
            Main.Log.LogWarning("TrfBuilderControl: beams root not found on the Terraformer prefab.");
            yield break;
        }

        CoroutineTask<GameObject> task = CraftData.GetPrefabForTechTypeAsync(TechType.Builder, false);
        yield return task;
        GameObject builderPrefab = task.GetResult();
        if (builderPrefab == null)
        {
            Main.Log.LogWarning("TrfBuilderControl: could not load the vanilla Builder prefab.");
            yield break;
        }

        Transform beamPrefab = builderPrefab.transform.Find("builder/builder_FP/Root/r_nozzle_root/r_nozzle/R_laser/beamRight");
        if (beamPrefab == null)
        {
            beamPrefab = GameAccess.FindChild(builderPrefab.transform, "beamRight");
        }
        if (beamPrefab == null)
        {
            Main.Log.LogWarning("TrfBuilderControl: beam prefab not found on the vanilla Builder prefab.");
            yield break;
        }

        cbeams[0] = new ConstructionBeam(beamsRoot.gameObject, beamPrefab.gameObject, "Left", new Vector3(-0.1813f, -0.007f, 0.06f));
        cbeams[1] = new ConstructionBeam(beamsRoot.gameObject, beamPrefab.gameObject, "Right", new Vector3(0.1813f, -0.007f, 0.06f));
        cbeams[2] = new ConstructionBeam(beamsRoot.gameObject, beamPrefab.gameObject, "Center1", new Vector3(0f, -0.007f, 0.06f));
        setBeamsActive(false);
    }

    private void setBeamsActive(bool state)
    {
        for (int i = 0; i < cbeams.Length; i++)
        {
            if (cbeams[i] != null)
            {
                cbeams[i].setActive(state);
            }
        }
    }

    private void setAnimationEnabled(bool state)
    {
        if (animator != null && animator.isActiveAndEnabled)
        {
            SafeAnimator.SetBool(animator, "use_loop", state);
            SafeAnimator.SetBool(animator, "terraformer_mode_on", state);
        }
    }

    public void updateBeams()
    {
        if (builderTool == null)
        {
            return;
        }

        builderTool.powerConsumptionConstruct = builderTool.powerConsumptionDeconstruct = ModConfig.PowerConsumption.Value;

        int animHash = 0;
        if (animator != null)
        {
            animHash = animator.GetCurrentAnimatorStateInfo(0).fullPathHash;
            float speed = AnimationHelper.getAnimSpeed(animHash);
            if (ModConfig.SlowLoopAnim.Value && animHash == AnimationHelper.getAnimHash(AnimationHelper.Anim.terF_use_open_panel_loop))
            {
                speed *= 0.5f;
            }
            animator.speed = speed;
        }

        Constructable constructable = GameAccess.GetConstructable(builderTool);
        bool isConstructing = constructable != null;
        if (GameAccess.GetIsConstructing(builderTool) != isConstructing)
        {
            GameAccess.SetIsConstructing(builderTool, isConstructing);
            for (int i = 0; i < cpoints.Length; i++)
            {
                cpoints[i].reset(constructable);
            }
        }

        setBeamsActive(isConstructing);
        setAnimationEnabled(isConstructing);

        if (isConstructing)
        {
            for (int i = 0; i < cpoints.Length; i++)
            {
                cpoints[i].update(Time.deltaTime, constructable);
            }

            bool rotating = animator != null &&
                            animHash == AnimationHelper.getAnimHash(AnimationHelper.Anim.terF_use_open_panel_loop);
            if (cbeams[0] != null)
            {
                cbeams[0].setActive(rotating);
            }
            if (cbeams[1] != null)
            {
                cbeams[1].setActive(rotating);
            }

            for (int i = 0; i < cbeams.Length; i++)
            {
                if (cbeams[i] != null)
                {
                    cbeams[i].update(Time.deltaTime, cpoints[i]);
                }
            }
        }

        if (builderTool.buildSound != null)
        {
            if (isConstructing)
            {
                builderTool.buildSound.Play();
            }
            else
            {
                builderTool.buildSound.Stop();
            }
        }

        GameAccess.SetConstructable(builderTool, null);
    }
}
