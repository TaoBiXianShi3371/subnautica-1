using System;
using System.Collections;
using FCS_AlterraHub.Systems;
using FCSCommon.Utilities;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;


namespace FCS_AlterraHub.Patches
{
    [HarmonyPatch(typeof(EndCreditsManager), "Start")]
    public class EndCreditsManager_Start_Patch
    {
        [HarmonyPrefix]
        public static bool Prefix(EndCreditsManager __instance)
        {
#if SUBNAUTICA

            try
            {
                if (PlatformUtils.isPS4Platform)
                {
                    FcsLegacy.Get(__instance, "leftText").text = FcsLegacy.Get(__instance, "ps4CreditsLeft");
                    FcsLegacy.Get(__instance, "centerText").text = FcsLegacy.Get(__instance, "ps4CreditsCenter");
                    FcsLegacy.Get(__instance, "rightText").text = FcsLegacy.Get(__instance, "ps4CreditsRight");
                }

                FcsLegacy.Set(__instance, "fadeLogo", true);
                FcsLegacy.Set(__instance, "startFadeTime", Time.time);
                __instance.Invoke("PlayMusic", 0.5f);
#if SUBNAUTICA_STABLE
                FcsLegacy.Set(__instance, "goToPos", new Vector3(0f, (float)FcsLegacy.Get(__instance, "scrollMaxValue"), 0f));
#else
                __instance.goToPos = new Vector3(0f,
                    __instance.centerText.preferredHeight +
                    __instance.creditsText.parent.GetComponent<RectTransform>().rect.height, 0f);
#endif

                if (CardSystem.main.IsDebitPaid())
                {
                    __instance.StartCoroutine(ReturnToMainMenu(FcsLegacy.Get(__instance, "secondsUntilScrollComplete"), "Play_DebtPaid"));
                    //QPatch.MissionManagerGM.NotifyTechTypeConstructed(__instance.techType);
                }
                else if (CardSystem.main.HasPaymentBeenMadeToDebit())
                {
                    __instance.StartCoroutine(ReturnToMainMenu(FcsLegacy.Get(__instance, "secondsUntilScrollComplete"),
                        "Play_NotDebtPaid"));
                }
                else
                {
                    return true;
                }

                return false;
            }
            catch (Exception e)
            {
                QuickLogger.Error(e.Message);
                QuickLogger.Error(e.StackTrace);
                QuickLogger.Info("Failed to patch EndCreditManager returning to origin");
                // Give back execution to origin function.
                return true;
            }
#else
            return true;
#endif
        }

        public static IEnumerator ReturnToMainMenu(float seconds, string key)
        {
            yield return new WaitForSeconds(seconds - 3f);
            QuickLogger.Debug("Debt has been paid Skipping", true);
            VoiceNotificationSystem.main.Play($"{key}_key");
            yield return new WaitForSeconds(10.5f);
            yield return SceneManager.LoadSceneAsync("Cleaner", LoadSceneMode.Single);
            yield break;
        }
    }
}
