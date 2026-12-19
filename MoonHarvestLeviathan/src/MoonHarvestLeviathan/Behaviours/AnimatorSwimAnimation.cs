using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace MoonHarvestLeviathan.Behaviours;

internal sealed class AnimatorSwimAnimation : MonoBehaviour
{
    private const float MaximumMovementSpeed = 14f;

    private static readonly int SwimStateHash = Animator.StringToHash("Base Layer.move_forward_clip_01");

    private static readonly int SpeedParameterHash = Animator.StringToHash("speed");

    private Animator animatorComponent;

    private Rigidbody rigidbodyComponent;

    private bool sourceClipLoops;

    private bool initialized;

    private void Awake()
    {
        animatorComponent = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        Animator animator = animatorComponent;
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
        if (animator == null)
        {
            DisableWithError("The swim behavior has no Animator component.");
            return;
        }
        animatorComponent = animator;
        RuntimeAnimatorController controller = animator.runtimeAnimatorController;
        if (controller == null)
        {
            DisableWithError("The swim Animator has no RuntimeAnimatorController.");
            return;
        }
        AnimationClip swimClip = FindSwimClip(controller);
        if (swimClip == null)
        {
            DisableWithError("Animator Controller '" + controller.name + "' does not reference 'move_forward_clip_01'.");
            return;
        }
        if (!animator.HasState(0, SwimStateHash))
        {
            DisableWithError("Animator Controller '" + controller.name + "' has no state 'Base Layer.move_forward_clip_01'.");
            return;
        }
        sourceClipLoops = swimClip.isLooping;
        animator.enabled = true;
        animator.speed = 1f;
        animator.Rebind();
        InitializeOptionalSpeedParameter(animator);
        animator.Play(SwimStateHash, 0, 0f);
        animator.Update(0f);
        if (!IsPlayingExpectedClip(animator, swimClip))
        {
            DisableWithError("Animator state 'Base Layer.move_forward_clip_01' did not evaluate clip '" + swimClip.name + "'.");
            return;
        }
        rigidbodyComponent = GetComponentInParent<Rigidbody>();
        initialized = true;
    }

    private void LateUpdate()
    {
        Animator animator = animatorComponent;
        if (!initialized || animator == null || !animator.enabled)
        {
            return;
        }
        Rigidbody rigidbody = rigidbodyComponent;
        if (rigidbody == null)
        {
            rigidbody = (rigidbodyComponent = GetComponentInParent<Rigidbody>());
        }
        float speed = 0f;
        if (rigidbody != null)
        {
            Vector3 velocity = rigidbody.velocity;
            speed = velocity.magnitude;
        }
        float speedFactor = Mathf.Clamp01(speed / MaximumMovementSpeed);
        animator.speed = Mathf.Lerp(0.45f, 1.35f, speedFactor);
        if (!animator.IsInTransition(0))
        {
            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            if (stateInfo.fullPathHash != SwimStateHash)
            {
                PlaySwimState(animator, 0f);
            }
            else if (!sourceClipLoops && stateInfo.normalizedTime >= 1f)
            {
                float normalizedTime = stateInfo.normalizedTime - Mathf.Floor(stateInfo.normalizedTime);
                PlaySwimState(animator, normalizedTime);
            }
        }
    }

    private void OnDisable()
    {
        if (animatorComponent != null)
        {
            animatorComponent.speed = 1f;
        }
        sourceClipLoops = false;
        initialized = false;
        rigidbodyComponent = null;
    }

    private static AnimationClip FindSwimClip(RuntimeAnimatorController controller)
    {
        AnimationClip[] animationClips = controller.animationClips;
        foreach (AnimationClip clip in animationClips)
        {
            if (clip != null && string.Equals(clip.name, "move_forward_clip_01", StringComparison.Ordinal))
            {
                return clip;
            }
        }
        return null;
    }

    private static bool IsPlayingExpectedClip(Animator animator, AnimationClip expectedClip)
    {
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        if (stateInfo.fullPathHash != SwimStateHash)
        {
            return false;
        }
        AnimatorClipInfo[] clipInfos = animator.GetCurrentAnimatorClipInfo(0);
        for (int i = 0; i < clipInfos.Length; i++)
        {
            if (clipInfos[i].clip == expectedClip && clipInfos[i].weight > 0f)
            {
                return true;
            }
        }
        return false;
    }

    private static void PlaySwimState(Animator animator, float normalizedTime)
    {
        animator.Play(SwimStateHash, 0, normalizedTime);
        animator.Update(0f);
    }

    private static void InitializeOptionalSpeedParameter(Animator animator)
    {
        AnimatorControllerParameter[] parameters = animator.parameters;
        foreach (AnimatorControllerParameter parameter in parameters)
        {
            if (parameter.nameHash == SpeedParameterHash && parameter.type == AnimatorControllerParameterType.Float)
            {
                animator.SetFloat(SpeedParameterHash, 1f);
                break;
            }
        }
    }

    private void DisableWithError(string message)
    {
        Debug.LogError("[Moon Harvest Leviathan] " + message);
        if (animatorComponent != null)
        {
            animatorComponent.enabled = false;
        }
        enabled = false;
    }
}
