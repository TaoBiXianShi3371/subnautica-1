// 模板：Nautilus 自动生成的 Mods 选项汉化（label 前缀 + tooltip 后缀）。
// 只替换语言文件里有的字符串，其他模组不受影响。多个模组都打这三个补丁互不干扰。
using HarmonyLib;
using UnityEngine;
using UnityEngine.Events;

namespace <ROOTNS>.Patches
{
    [HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddHeading))]
    internal static class AddHeading_Localize
    {
        [HarmonyPrefix]
        private static void Prefix(ref string label)
        {
            label = Localization.Translate(label);   // label 的 ref 写回有效（实机确认）
        }
    }

    [HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddToggleOption))]
    internal static class AddToggleOption_Localize
    {
        [HarmonyPrefix]
        private static void Prefix(ref string label)
        {
            label = Localization.Translate(label);
        }
    }

    // AddSliderOption 有两个重载，必须指定完整 12 参签名，否则 AmbiguousMatchException 逃出 PatchAll
    [HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddSliderOption),
        new[] { typeof(int), typeof(string), typeof(float), typeof(float), typeof(float), typeof(float), typeof(float),
                typeof(UnityAction<float>), typeof(SliderLabelMode), typeof(string), typeof(string) })]
    internal static class AddSliderOption_Localize
    {
        [HarmonyPrefix]
        private static void Prefix(ref string label)
        {
            label = Localization.Translate(label);
        }
    }

    // tooltip 的 ref 参数在这个 Mono 上写回不可靠 → 后缀直接改 MenuTooltip.key
    [HarmonyPatch(typeof(uGUI_Controls), nameof(uGUI_Controls.AssignTooltip))]
    internal static class AssignTooltip_Localize
    {
        [HarmonyPostfix]
        private static void Postfix(GameObject instance, string value)
        {
            if (instance == null || string.IsNullOrEmpty(value))
            {
                return;
            }

            string translated = Localization.Translate(value);
            if (ReferenceEquals(translated, value))
            {
                return;
            }

            MenuTooltip tip = instance.GetComponentInChildren<MenuTooltip>();
            if (tip != null)
            {
                tip.key = translated;
            }
        }
    }
}
