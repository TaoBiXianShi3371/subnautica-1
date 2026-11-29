using System;
using System.Collections;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace EasyCraft
{
    /// <summary>Adds an "EasyCraft" section to the in-game Options screen (under the shared "Mods" tab).</summary>
    public class Options : MonoBehaviour
    {
        private uGUI_OptionsPanel _optionsPanel;

        private void Awake()
        {
            _optionsPanel = GetComponent<uGUI_OptionsPanel>();
        }

        private void OnEnable()
        {
            AddTab();
        }

        private void OnDisable()
        {
            Main.Settings.Save();
        }

        private void AddTab()
        {
            if (_optionsPanel == null)
            {
                return;
            }

            int tabIndex = 0;
            IEnumerable tabs = Traverse.Create(_optionsPanel).Field("tabs").GetValue<IEnumerable>();
            if (tabs != null)
            {
                int index = 0;
                foreach (object tab in tabs)
                {
                    GameObject go = (GameObject)tab.GetType().GetField("tab")?.GetValue(tab);
                    TextMeshProUGUI label = go != null ? go.GetComponentInChildren<TextMeshProUGUI>() : null;
                    if (label != null && label.text == "Mods")
                    {
                        tabIndex = index;
                        break;
                    }

                    index++;
                }
            }

            var panel = (uGUI_TabbedControlsPanel)_optionsPanel;
            if (tabIndex == 0)
            {
                tabIndex = panel.AddTab("Mods");
            }

            panel.AddHeading(tabIndex, "EasyCraft");
            panel.AddToggleOption(tabIndex, "Auto Craft", Main.Settings.autoCraft, OnAutoCraftChanged, null);
            panel.AddChoiceOption(tabIndex, "Use Lockers At Distance", Enum.GetNames(typeof(NeighboringStorage)), (int)Main.Settings.useStorage, OnNeighboringStorageChanged, null);
            panel.AddChoiceOption(tabIndex, "Return Surplus To", Enum.GetNames(typeof(ReturnSurplus)), (int)Main.Settings.returnSurplus, OnReturnSurplusChanged, null);
        }

        private void OnAutoCraftChanged(bool value)
        {
            Main.Settings.autoCraft = value;
        }

        private void OnNeighboringStorageChanged(int index)
        {
            Main.Settings.useStorage = (NeighboringStorage)index;
        }

        private void OnReturnSurplusChanged(int index)
        {
            Main.Settings.returnSurplus = (ReturnSurplus)index;
        }
    }
}
