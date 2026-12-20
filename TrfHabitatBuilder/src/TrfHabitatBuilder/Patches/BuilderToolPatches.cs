using HarmonyLib;

namespace TrfHabitatBuilder;

[HarmonyPatch]
internal static class BuilderToolPatches
{
    private const string TrfBuilderToolName = "trfbuilder";

    // The TrfBuilder prefab is based on the Terraformer prefab: BuilderTool.bar is null there,
    // so vanilla Start (bar.materials[barMaterialID]) must be skipped.
    [HarmonyPatch(typeof(BuilderTool), "Start")]
    [HarmonyPrefix]
    private static bool BuilderTool_Start_Prefix(BuilderTool __instance)
    {
        return __instance.GetComponent<TrfBuilderControl>() == null;
    }

    // Vanilla OnDisable only stops the looping build sound. Skipping it (as upstream did) could leave
    // the sound playing when the tool is holstered mid-construction, so let it run unless buildSound is missing.
    [HarmonyPatch(typeof(BuilderTool), "OnDisable")]
    [HarmonyPrefix]
    private static bool BuilderTool_OnDisable_Prefix(BuilderTool __instance)
    {
        return __instance.buildSound != null;
    }

    [HarmonyPatch(typeof(BuilderTool), "LateUpdate")]
    [HarmonyPrefix]
    private static bool BuilderTool_LateUpdate_Prefix(BuilderTool __instance)
    {
        TrfBuilderControl control = __instance.GetComponent<TrfBuilderControl>();
        if (control == null)
        {
            return true;
        }

        control.updateBeams();
        return false;
    }

    [HarmonyPatch(typeof(QuickSlots), "SetAnimationState")]
    [HarmonyPrefix]
    private static void QuickSlots_SetAnimationState_Prefix(ref string toolName)
    {
        if (toolName == TrfBuilderToolName)
        {
            toolName = "terraformer";
        }
    }

    // Track whether the held builder is the TrfBuilder so Constructable speed patches stay at vanilla
    // speed for the vanilla Builder. OnDraw/OnHolster fire once per equip/holster (no per-frame cost).
    [HarmonyPatch(typeof(BuilderTool), "OnDraw")]
    [HarmonyPostfix]
    private static void BuilderTool_OnDraw_Postfix(BuilderTool __instance)
    {
        TrfBuilderControl control = __instance.GetComponent<TrfBuilderControl>();
        if (control != null)
        {
            control.NotifyDrawn();
        }
    }

    [HarmonyPatch(typeof(BuilderTool), "OnHolster")]
    [HarmonyPostfix]
    private static void BuilderTool_OnHolster_Postfix(BuilderTool __instance)
    {
        TrfBuilderControl control = __instance.GetComponent<TrfBuilderControl>();
        if (control != null)
        {
            control.NotifyHolstered();
        }
    }
}
