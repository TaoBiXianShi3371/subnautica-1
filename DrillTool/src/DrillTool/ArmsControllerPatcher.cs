using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace DrillTool;

[HarmonyPatch(typeof(ArmsController))]
public class ArmsControllerPatcher
{
    private static AssetBundle ArmsControllerAnimationBundle;

    private static Dictionary<string, AnimationClip> ClipsToPatch;

    public static void Initialize()
    {
        ArmsControllerAnimationBundle = Plugin.LoadBundle("firstpersonanimations");
        if (ArmsControllerAnimationBundle == null)
        {
            ClipsToPatch = new Dictionary<string, AnimationClip>(StringComparer.Ordinal);
            return;
        }

        AnimationClip[] clips = ArmsControllerAnimationBundle.LoadAllAssets<AnimationClip>();
        ClipsToPatch = new Dictionary<string, AnimationClip>(clips.Length, StringComparer.Ordinal);
        foreach (AnimationClip clip in clips)
        {
            ClipsToPatch.Add(clip.name, clip);
        }
    }

    [HarmonyPatch("Start")]
    [HarmonyPostfix]
    public static void Start(ArmsController __instance)
    {
        Animator animator = PrivateAccess.GetAnimator(__instance);
        if (animator == null || animator.runtimeAnimatorController == null || ClipsToPatch == null || ClipsToPatch.Count == 0)
        {
            return;
        }

        animator.runtimeAnimatorController = CreateOverrideController(animator.runtimeAnimatorController);
    }

    private static AnimatorOverrideController CreateOverrideController(RuntimeAnimatorController controller)
    {
        AnimatorOverrideController overrideController = new AnimatorOverrideController(controller);
        overrideController.runtimeAnimatorController = controller;
        overrideController.name = "DrillToolOverride";
        List<KeyValuePair<AnimationClip, AnimationClip>> overrides = new List<KeyValuePair<AnimationClip, AnimationClip>>(overrideController.overridesCount);
        overrideController.GetOverrides(overrides);
        for (int i = 0; i < overrides.Count; i++)
        {
            TryReplace(i, "palyer_view_terraformer_idle", "drill_tool_idle");
            TryReplace(i, "palyer_view_terraformer_equip", "drill_tool_equip");
            TryReplace(i, "player_view_terraformer_unequip", "drill_tool_unequip");
            TryReplace(i, "player_view_terraformer_bash", "drill_tool_bash");
            TryReplace(i, "player_view_terraformer_panel_open_start", "drill_tool_use_start");
            TryReplace(i, "plalyer_view_terraformer_panel_open_loop", "drill_tool_use_loop");
            TryReplace(i, "player_view_terraformer_panel_open_end", "drill_tool_use_end");
        }
        overrideController.ApplyOverrides(overrides);
        return overrideController;

        void TryReplace(int index, string original, string replacement)
        {
            if (overrides[index].Key.name != original)
            {
                return;
            }

            if (ClipsToPatch.TryGetValue(replacement, out AnimationClip clip))
            {
                overrides[index] = new KeyValuePair<AnimationClip, AnimationClip>(overrides[index].Key, clip);
            }
            else
            {
                Plugin.Logger.LogError("Failed to set up animation replacement for \"" + original + "\" with \"" + replacement + "\"");
            }
        }
    }
}
