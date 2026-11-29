using FCS_AlterraHub.Helpers;
using FCS_LifeSupportSolutions.Buildable;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace FCS_LifeSupportSolutions.Patches
{
    [HarmonyPatch(typeof(uGUI_PowerIndicator))]
    [HarmonyPatch("Initialize")]
    internal class uGUI_PowerIndicator_Initialize_Patch
    {
        [HarmonyPostfix]
        private static void Postfix(uGUI_PowerIndicator __instance)
        {
            if (IndicatorInstance != null) return;

            if (Inventory.main == null) return;
            if (ModelPrefab.PillHudPrefab == null) return;

            var prefab = GameObject.Instantiate(ModelPrefab.PillHudPrefab);
            var screenCanvas = GameObject.Find("ScreenCanvas");
            var hudTransform = screenCanvas != null
                ? screenCanvas.transform.Find("HUD")?.Find("Content")?.Find("BarsPanel")
                : null;
            if (hudTransform == null)
            {
                UnityEngine.Debug.LogWarning("[FCS] Life Support HUD anchor missing; adrenaline bar disabled");
                UnityEngine.Object.Destroy(prefab);
                return;
            }

            prefab.transform.SetParent(hudTransform, false);
            prefab.transform.localPosition = new Vector3(-24.90f, 128.10f, 0f);
            prefab.transform.localEulerAngles = new Vector3(0f, 0f, 34.90f);
            prefab.transform.localScale = Vector3.one;
            prefab.transform.SetSiblingIndex(0);
            LifeSupportHUD = prefab.AddComponent<LifeSupportHUD>();
            IndicatorInstance = __instance;
        }

        public static LifeSupportHUD LifeSupportHUD { get; private set; }
        public static uGUI_PowerIndicator IndicatorInstance { get; set; }
    }

    internal class LifeSupportHUD : MonoBehaviour
    {
        private Image _percentage;
        private int _lastVisibility = -1;

        private void Start()
        {
            _percentage = GameObjectHelpers.FindGameObject(gameObject, "Percentage")?.GetComponent<Image>();
        }

        // Only runs while the object is active, i.e. while a pill is in effect.
        private void Update()
        {
            if (_percentage != null)
            {
                _percentage.fillAmount = Survival_GetWeaknessSpeedScalar.PlayerAdrenaline?.Percentage ?? 0;
            }
        }

        /// <summary>
        /// Called from a Player.Update prefix every frame; only touch SetActive
        /// when the desired state actually changes.
        /// </summary>
        public void ToggleVisibility()
        {
            var adrenaline = Survival_GetWeaknessSpeedScalar.PlayerAdrenaline;
            bool visible = adrenaline != null && GameModeUtils.RequiresSurvival() && adrenaline.HasAdrenaline;
            int state = visible ? 1 : 0;
            if (state == _lastVisibility) return;
            _lastVisibility = state;
            gameObject.SetActive(visible);
        }
    }
}
