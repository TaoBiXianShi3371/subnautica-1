using System;
using System.IO;
using System.Linq;
using MoonHarvestLeviathan.Behaviours;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MoonHarvestLeviathan.Assets;

internal static class RuntimeCreaturePrefabFactory
{
    private const float ModelScale = 500f;

    private const float MinimumLength = 40f;

    private const float MaximumLength = 48f;

    private static readonly Vector3 MouthOffsetFromJaw = new Vector3(-0.56f, -0.07f, -1f);

    public static void ValidateSource(GameObject sourceModel, RuntimeAnimatorController animatorController, AnimationClip sourceSwimClip, Texture2D albedo, Texture2D emission, Texture2D metallicSmoothness, Texture2D normal)
    {
        if (sourceModel == null || animatorController == null || sourceSwimClip == null || albedo == null || emission == null || metallicSmoothness == null || normal == null)
        {
            throw new InvalidDataException("The creature source asset set is incomplete.");
        }
        Renderer[] renderers = sourceModel.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length != 5 || renderers.Any(renderer => !(renderer is SkinnedMeshRenderer)))
        {
            throw new InvalidDataException($"The supplied model requires five skinned mesh renderers, but found {renderers.Length} renderers.");
        }
        string[] bones = new string[9] { "head", "jaw_top", "neck", "chest", "hips", "tail2", "tail4", "tail6", "tail7" };
        for (int i = 0; i < bones.Length; i++)
        {
            TransformSearch.FindRequired(sourceModel.transform, bones[i]);
        }
        if (sourceSwimClip.length < 1f)
        {
            throw new InvalidDataException($"Animation clip '{sourceSwimClip.name}' is only {sourceSwimClip.length:F3} seconds long.");
        }
        if (sourceSwimClip.empty)
        {
            throw new InvalidDataException("Animation clip '" + sourceSwimClip.name + "' contains no animation curves.");
        }
        if (sourceSwimClip.legacy)
        {
            throw new InvalidDataException("Animation clip '" + sourceSwimClip.name + "' is marked Legacy and cannot run through Mecanim.");
        }
        ValidateAnimatorController(animatorController, sourceSwimClip);
        ValidateTextureDimensions(albedo, emission, "emission");
        ValidateTextureDimensions(albedo, metallicSmoothness, "metallic/smoothness");
        ValidateTextureDimensions(albedo, normal, "normal");
    }

    public static GameObject Create(GameObject sourceModel, RuntimeAnimatorController animatorController, AnimationClip sourceSwimClip, Texture2D albedo, Texture2D emission, Texture2D metallicSmoothness, Texture2D normal)
    {
        ValidateSource(sourceModel, animatorController, sourceSwimClip, albedo, emission, metallicSmoothness, normal);
        GameObject root = new GameObject("MoonHarvestLeviathanModel");
        root.SetActive(false);
        Material material = null;
        try
        {
            GameObject modelPlacement = new GameObject("ModelPlacement");
            modelPlacement.transform.SetParent(root.transform, false);
            modelPlacement.transform.localScale = Vector3.one * ModelScale;
            GameObject animatedModel = Object.Instantiate(sourceModel, modelPlacement.transform, false);
            animatedModel.name = "AnimatedModel";
            animatedModel.transform.localPosition = Vector3.zero;
            animatedModel.transform.localRotation = Quaternion.identity;
            animatedModel.transform.localScale = Vector3.one;
            RemoveComponents<Animator>(root);
            RemoveComponents<Animation>(root);
            RemoveComponents<Collider>(root);
            AlignModelForward(root.transform, modelPlacement.transform);
            NormalizeGameplayPivot(root.transform, modelPlacement.transform);
            material = CreateRuntimeMaterial(albedo, emission, metallicSmoothness, normal);
            AssignMaterial(root, material);
            AddEccAnimatorCompatibilityStub(root);
            AddSwimAnimator(animatedModel, animatorController);
            AddCompoundColliders(root);
            ValidatePrefab(root, animatorController, sourceSwimClip);
            CalculateRendererBounds(root);
            return root;
        }
        catch
        {
            Texture metallicGlossMap = material != null ? material.GetTexture("_MetallicGlossMap") : null;
            Object.DestroyImmediate(root);
            if (material != null)
            {
                Object.DestroyImmediate(material);
            }
            if (metallicGlossMap != null)
            {
                Object.DestroyImmediate(metallicGlossMap);
            }
            throw;
        }
    }

    private static void AlignModelForward(Transform root, Transform modelPlacement)
    {
        Transform head = TransformSearch.FindRequired(root, "head");
        Transform tail = TransformSearch.FindRequired(root, "tail7");
        Vector3 forward = root.InverseTransformPoint(head.position) - root.InverseTransformPoint(tail.position);
        if (forward.sqrMagnitude < 0.01f)
        {
            throw new InvalidDataException("The head and tail bones do not define a usable forward direction.");
        }
        Quaternion rotation = Quaternion.FromToRotation(forward.normalized, Vector3.forward);
        modelPlacement.localRotation = rotation * modelPlacement.localRotation;
    }

    private static void NormalizeGameplayPivot(Transform root, Transform modelPlacement)
    {
        Transform chest = TransformSearch.FindRequired(root, "chest");
        Transform hips = TransformSearch.FindRequired(root, "hips");
        Vector3 pivot = (root.InverseTransformPoint(chest.position) + root.InverseTransformPoint(hips.position)) * 0.5f;
        modelPlacement.localPosition -= pivot;
    }

    private static Material CreateRuntimeMaterial(Texture2D albedo, Texture2D emission, Texture2D metallicSmoothness, Texture2D normal)
    {
        Shader shader = Shader.Find("Standard");
        if (shader == null)
        {
            throw new InvalidOperationException("The Standard shader embedded in the asset bundle is unavailable.");
        }
        Texture2D specularSmoothness = CreateSpecularSmoothness(albedo, metallicSmoothness);
        try
        {
            Material material = new Material(shader)
            {
                name = "MoonHarvestLeviathanMaterial",
                enableInstancing = true,
                globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive
            };
            material.SetTexture("_MainTex", albedo);
            material.SetTexture("_EmissionMap", emission);
            material.SetTexture("_MetallicGlossMap", specularSmoothness);
            material.SetTexture("_BumpMap", normal);
            material.SetColor("_Color", Color.white);
            material.SetColor("_EmissionColor", Color.white * 1.15f);
            material.SetFloat("_Metallic", 1f);
            material.SetFloat("_GlossMapScale", 1f);
            material.SetFloat("_BumpScale", 1f);
            material.EnableKeyword("_EMISSION");
            material.EnableKeyword("_METALLICGLOSSMAP");
            material.EnableKeyword("_NORMALMAP");
            return material;
        }
        catch
        {
            Object.DestroyImmediate(specularSmoothness);
            throw;
        }
    }

    private static void ValidateTextureDimensions(Texture2D reference, Texture2D candidate, string description)
    {
        if (candidate.width != reference.width || candidate.height != reference.height)
        {
            throw new InvalidDataException($"The {description} texture is {candidate.width}x{candidate.height}; expected " + $"{reference.width}x{reference.height} to match the albedo map.");
        }
    }

    private static Texture2D CreateSpecularSmoothness(Texture2D albedo, Texture2D metallicSmoothness)
    {
        if (albedo.width != metallicSmoothness.width || albedo.height != metallicSmoothness.height)
        {
            throw new InvalidDataException("Albedo and metallic/smoothness textures must have matching dimensions.");
        }
        Texture2D readableAlbedo = null;
        Texture2D readableMetallic = null;
        try
        {
            readableAlbedo = CopyToReadableTexture(albedo);
            readableMetallic = CopyToReadableTexture(metallicSmoothness);
            Color32[] pixels = readableAlbedo.GetPixels32();
            Color32[] metallicPixels = readableMetallic.GetPixels32();
            Color32[] result = new Color32[pixels.Length];
            for (int i = 0; i < result.Length; i++)
            {
                float metallic = metallicPixels[i].r / 255f;
                float r = Mathf.Lerp(0.04f, Mathf.GammaToLinearSpace(pixels[i].r / 255f), metallic);
                float g = Mathf.Lerp(0.04f, Mathf.GammaToLinearSpace(pixels[i].g / 255f), metallic);
                float b = Mathf.Lerp(0.04f, Mathf.GammaToLinearSpace(pixels[i].b / 255f), metallic);
                result[i] = new Color32(ToGammaByte(r), ToGammaByte(g), ToGammaByte(b), metallicPixels[i].a);
            }
            Texture2D texture = new Texture2D(albedo.width, albedo.height, TextureFormat.RGBA32, true, false)
            {
                name = "MoonHarvestLeviathanSpecularSmoothness",
                wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear,
                anisoLevel = 2
            };
            texture.SetPixels32(result);
            texture.Apply(true, true);
            return texture;
        }
        finally
        {
            if (readableAlbedo != null)
            {
                Object.DestroyImmediate(readableAlbedo);
            }
            if (readableMetallic != null)
            {
                Object.DestroyImmediate(readableMetallic);
            }
        }
    }

    private static Texture2D CopyToReadableTexture(Texture2D source)
    {
        RenderTexture previous = RenderTexture.active;
        RenderTexture temporary = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        Texture2D copy = null;
        try
        {
            Graphics.Blit(source, temporary);
            RenderTexture.active = temporary;
            copy = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false, false);
            copy.ReadPixels(new Rect(0f, 0f, source.width, source.height), 0, 0, false);
            copy.Apply(false, false);
            return copy;
        }
        catch
        {
            if (copy != null)
            {
                Object.DestroyImmediate(copy);
            }
            throw;
        }
        finally
        {
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(temporary);
        }
    }

    private static byte ToGammaByte(float linearValue)
    {
        return (byte)Mathf.Clamp(Mathf.RoundToInt(Mathf.LinearToGammaSpace(Mathf.Clamp01(linearValue)) * 255f), 0, 255);
    }

    private static void AssignMaterial(GameObject root, Material material)
    {
        Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length != 5)
        {
            throw new InvalidDataException($"Expected five skinned mesh renderers in the supplied model, but found {renderers.Length}.");
        }
        foreach (Renderer renderer in renderers)
        {
            SkinnedMeshRenderer skinnedRenderer = renderer as SkinnedMeshRenderer;
            if (skinnedRenderer == null)
            {
                throw new InvalidDataException("Renderer '" + renderer.name + "' is '" + renderer.GetType().Name + "', not a SkinnedMeshRenderer.");
            }
            Material[] materials = renderer.sharedMaterials;
            if (materials.Length == 0)
            {
                materials = new Material[1];
            }
            for (int j = 0; j < materials.Length; j++)
            {
                materials[j] = material;
            }
            renderer.sharedMaterials = materials;
            renderer.receiveShadows = true;
            skinnedRenderer.updateWhenOffscreen = false;
            skinnedRenderer.skinnedMotionVectors = false;
        }
    }

    private static void AddSwimAnimator(GameObject animatedModel, RuntimeAnimatorController animatorController)
    {
        Animator animator = animatedModel.AddComponent<Animator>();
        animator.runtimeAnimatorController = animatorController;
        animator.applyRootMotion = false;
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        animator.updateMode = AnimatorUpdateMode.Normal;
        animator.logWarnings = false;
        animator.enabled = true;
        animatedModel.AddComponent<AnimatorSwimAnimation>();
    }

    private static void AddEccAnimatorCompatibilityStub(GameObject root)
    {
        Animator animator = root.AddComponent<Animator>();
        animator.runtimeAnimatorController = null;
        animator.applyRootMotion = false;
        animator.cullingMode = AnimatorCullingMode.CullCompletely;
        animator.updateMode = AnimatorUpdateMode.Normal;
        animator.logWarnings = false;
        animator.enabled = false;
    }

    private static void ValidateAnimatorController(RuntimeAnimatorController animatorController, AnimationClip sourceSwimClip)
    {
        AnimationClip expectedClip = sourceSwimClip;
        if (!animatorController.animationClips.Any(clip => clip != null && clip == expectedClip && string.Equals(clip.name, "move_forward_clip_01", StringComparison.Ordinal)))
        {
            throw new InvalidDataException("Animator Controller '" + animatorController.name + "' does not reference the required clip 'move_forward_clip_01'.");
        }
    }

    private static void AddCompoundColliders(GameObject root)
    {
        Transform chest = TransformSearch.FindRequired(root.transform, "chest");
        Transform hips = TransformSearch.FindRequired(root.transform, "hips");
        Vector3 chestPosition = root.transform.InverseTransformPoint(chest.position);
        Vector3 hipsPosition = root.transform.InverseTransformPoint(hips.position);
        CapsuleCollider capsule = root.AddComponent<CapsuleCollider>();
        capsule.direction = 2;
        capsule.center = (chestPosition + hipsPosition) * 0.5f;
        capsule.radius = 3.9f;
        capsule.height = Mathf.Max(Mathf.Abs(chestPosition.z - hipsPosition.z) + capsule.radius * 2f, 11f);
        capsule.isTrigger = false;
        AddBoneSphere(root.transform, "head", "HeadCollision", 3.2f, false);
        AddBoneSphere(root.transform, "neck", "NeckCollision", 3.5f, false);
        AddBoneSphere(root.transform, "tail2", "Tail2Collision", 3f, false);
        AddBoneSphere(root.transform, "tail4", "Tail4Collision", 2.2f, false);
        AddBoneSphere(root.transform, "tail6", "Tail6Collision", 1.3f, false);
        AddBoneSphere(root.transform, "jaw_top", "Mouth", 2.1f, true, MouthOffsetFromJaw);
    }

    private static void AddBoneSphere(Transform root, string boneName, string colliderName, float worldRadius, bool isTrigger, Vector3? rootSpaceOffset = null)
    {
        Transform bone = TransformSearch.FindRequired(root, boneName);
        GameObject colliderObject = new GameObject(colliderName);
        colliderObject.transform.SetParent(bone, false);
        colliderObject.transform.position = bone.position + root.TransformVector(rootSpaceOffset ?? Vector3.zero);
        colliderObject.transform.localRotation = Quaternion.identity;
        Vector3 lossyScale = bone.lossyScale;
        colliderObject.transform.localScale = new Vector3(SafeInverse(lossyScale.x), SafeInverse(lossyScale.y), SafeInverse(lossyScale.z));
        SphereCollider collider = colliderObject.AddComponent<SphereCollider>();
        collider.radius = worldRadius;
        collider.isTrigger = isTrigger;
    }

    private static float SafeInverse(float value)
    {
        if (Mathf.Abs(value) < 0.0001f)
        {
            throw new InvalidDataException("A required bone has a zero transform scale.");
        }
        return 1f / Mathf.Abs(value);
    }

    private static void ValidatePrefab(GameObject root, RuntimeAnimatorController expectedController, AnimationClip sourceSwimClip)
    {
        Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length != 5 || renderers.Any(renderer => renderer.sharedMaterials.Length == 0 || renderer.sharedMaterials.Any(material => material == null)))
        {
            throw new InvalidDataException("The normalized prefab requires five renderers with assigned materials.");
        }
        Bounds bounds = CalculateRendererBounds(root);
        float length = Mathf.Max(bounds.size.x, Mathf.Max(bounds.size.y, bounds.size.z));
        if (length < MinimumLength || length > MaximumLength)
        {
            throw new InvalidDataException($"Normalized model length is {length:F2} m; expected {MinimumLength:F0}-{MaximumLength:F0} m.");
        }
        if (bounds.size.z < bounds.size.x || bounds.size.z < bounds.size.y)
        {
            throw new InvalidDataException($"The normalized model is not aligned to Unity +Z. Renderer bounds are {bounds.size}.");
        }
        Transform head = TransformSearch.FindRequired(root.transform, "head");
        Transform tail = TransformSearch.FindRequired(root.transform, "tail7");
        Vector3 headPosition = root.transform.InverseTransformPoint(head.position);
        Vector3 tailPosition = root.transform.InverseTransformPoint(tail.position);
        if (headPosition.z <= tailPosition.z || headPosition.z - tailPosition.z < 30f)
        {
            throw new InvalidDataException($"The normalized bone chain does not face Unity +Z. head={headPosition}, tail7={tailPosition}.");
        }
        Vector3 pivot = (root.transform.InverseTransformPoint(TransformSearch.FindRequired(root.transform, "chest").position) + root.transform.InverseTransformPoint(TransformSearch.FindRequired(root.transform, "hips").position)) * 0.5f;
        if (pivot.sqrMagnitude > 0.0001f)
        {
            throw new InvalidDataException($"The normalized gameplay pivot is offset by {pivot}.");
        }
        Collider[] colliders = root.GetComponentsInChildren<Collider>(true);
        if (colliders.Count(collider => !collider.isTrigger) != 6 || colliders.Count(collider => collider.isTrigger) != 1)
        {
            throw new InvalidDataException("The normalized prefab requires six physical colliders and one trigger.");
        }
        Collider mouthCollider = TransformSearch.FindRequired(root.transform, "Mouth").GetComponent<Collider>();
        if (mouthCollider == null || !mouthCollider.isTrigger)
        {
            throw new InvalidDataException("The normalized Mouth transform requires a trigger collider.");
        }
        Animator[] animators = root.GetComponentsInChildren<Animator>(true);
        if (animators.Length != 2)
        {
            throw new InvalidDataException("The normalized model requires one ECC compatibility Animator and one model Animator, " + $"but found {animators.Length}.");
        }
        Animator rootAnimator = root.GetComponent<Animator>();
        AnimatorSwimAnimation swimAnimation = root.GetComponentInChildren<AnimatorSwimAnimation>(true);
        Animator modelAnimator = swimAnimation != null ? swimAnimation.GetComponent<Animator>() : null;
        if (rootAnimator == null || rootAnimator.enabled || rootAnimator.logWarnings || rootAnimator.runtimeAnimatorController != null)
        {
            throw new InvalidDataException("The root ECC compatibility Animator is not configured safely.");
        }
        if (swimAnimation == null || modelAnimator == null || modelAnimator == rootAnimator || !modelAnimator.enabled || modelAnimator.logWarnings || modelAnimator.cullingMode != AnimatorCullingMode.AlwaysAnimate || modelAnimator.runtimeAnimatorController != expectedController || !swimAnimation.enabled)
        {
            throw new InvalidDataException("The normalized model's controller-driven swim Animator is not configured safely.");
        }
        if (root.GetComponentsInChildren<Animation>(true).Length != 0)
        {
            throw new InvalidDataException("The normalized model must not contain a Legacy Animation component.");
        }
        ValidateAnimatorController(expectedController, sourceSwimClip);
    }

    private static Bounds CalculateRendererBounds(GameObject root)
    {
        Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
        {
            throw new InvalidDataException("The supplied creature prefab contains no renderers.");
        }
        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
        {
            bounds.Encapsulate(renderers[i].bounds);
        }
        return bounds;
    }

    private static void RemoveComponents<T>(GameObject root) where T : Component
    {
        T[] components = root.GetComponentsInChildren<T>(true);
        for (int i = 0; i < components.Length; i++)
        {
            Object.DestroyImmediate(components[i]);
        }
    }
}
