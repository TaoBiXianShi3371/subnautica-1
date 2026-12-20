using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace DeveloperMenu;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public class BepInExPlugin : BaseUnityPlugin
{
    public const string PluginGuid = "aedenthorn.DeveloperMenu";
    public const string PluginName = "DeveloperMenu";
    public const string PluginVersion = "0.6.4";

    private const string SpawnTabInputName = "SpawnTabInput";

    private static readonly string[] CommandNames =
    {
        "explodeship",
        "kill",
        "bobthebuilder",
        "nocost",
        "nodamage",
        "oxygen",
        "fastbuild",
        "fastscan",
        "fasthatch",
        "fastgrow",
        "unlockdoors",
        "precursorkeys",
        "resetmotormode",
        "pdalog all",
        "ency all",
        "unlock all",
        "infect 50",
        "damagesub",
        "day",
        "destroycyclops",
        "filterfast",
        "flood",
        "fly",
        "fog",
        "fps",
        "freecam",
        "ghost",
        "instagib",
        "invisible",
        "night",
        "noenergy",
        "noshadows",
        "nosurvival",
        "nitrogen",
        "radiation",
        "restorecyclops",
        "schedule"
    };

    private static readonly FieldInfo TabsField = AccessTools.Field(typeof(uGUI_TabbedControlsPanel), "tabs");
    private static readonly Type TabEntryType = typeof(uGUI_TabbedControlsPanel).GetNestedType("Tab", BindingFlags.NonPublic);
    private static readonly FieldInfo TabField = TabEntryType != null ? AccessTools.Field(TabEntryType, "tab") : null;
    private static readonly FieldInfo PaneField = TabEntryType != null ? AccessTools.Field(TabEntryType, "pane") : null;
    private static readonly MethodInfo AddConsoleCommandButtonMethod =
        AccessTools.Method(typeof(uGUI_DeveloperPanel), "AddConsoleCommandButton");
    private static readonly MethodInfo AddGraphicsTabMethod =
        AccessTools.Method(typeof(uGUI_DeveloperPanel), "AddGraphicsTab");

    internal static ManualLogSource Log;

    public static ConfigEntry<bool> modEnabled;

    public static ConfigEntry<bool> developerModeEnabled;

    public static ConfigEntry<string> spawnTabLabel;

    public static ConfigEntry<KeyCode> toggleKey;

    public static ConfigEntry<KeyCode> toggleModKey;

    public static ConfigEntry<KeyCode> ingredientsModKey;

    private void Awake()
    {
        Log = Logger;

        modEnabled = Config.Bind("General", "Enabled", true, "Enable this mod");
        developerModeEnabled = Config.Bind("Options", "DeveloperModeEnabled", false, "Whether developer mode is enabled");
        toggleKey = Config.Bind("Options", "ToggleKeyCode", KeyCode.LeftControl, "KeyCode name to press to toggle dev menu. Legacy ToggleKey is ignored.");
        toggleModKey = Config.Bind("Options", "ToggleModKeyCode", KeyCode.Space, "KeyCode name to hold while pressing the toggle key. Legacy ToggleModKey is ignored.");
        ingredientsModKey = Config.Bind("Options", "IngredientsModKey", KeyCode.LeftShift, "Key to hold when pressing give button to give ingredients instead.");
        spawnTabLabel = Config.Bind("Options", "SpawnTabLabel", "Spawn", "Spawn tab label.");

        try
        {
            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), PluginGuid);
        }
        catch (Exception ex)
        {
            Logger.LogError("Harmony patching failed: " + ex);
        }

        Logger.LogInfo("Developer Menu loaded.");
    }

    private static bool IsEnabled()
    {
        return modEnabled != null && modEnabled.Value;
    }

    private static void LocalizeDeveloperButton(Button button)
    {
        try
        {
            if (button == null)
            {
                return;
            }

            TranslationLiveUpdate translation = button.GetComponentInChildren<TranslationLiveUpdate>(true);
            if (translation != null)
            {
                string key = translation.translationKey;
                if (string.IsNullOrEmpty(key) && translation.textComponent != null)
                {
                    key = translation.textComponent.text;
                }

                string translated = Localization.Translate(key);
                if (!string.IsNullOrEmpty(translated) && translated != key)
                {
                    translation.translationKey = translated;
                    if (translation.textComponent != null)
                    {
                        translation.textComponent.text = translated;
                    }
                }

                return;
            }

            TextMeshProUGUI label = button.GetComponentInChildren<TextMeshProUGUI>(true);
            if (label != null)
            {
                string translated = Localization.Translate(label.text);
                if (!string.IsNullOrEmpty(translated) && translated != label.text)
                {
                    label.text = translated;
                }
            }
        }
        catch (Exception ex)
        {
            Log.LogError("Failed to localize developer button: " + ex);
        }
    }

    private static void LocalizeSearchPlaceholder(TMP_InputField inputField)
    {
        try
        {
            Graphic placeholder = inputField != null ? inputField.placeholder : null;
            if (placeholder == null)
            {
                return;
            }

            string translated = Localization.Translate("Search items");
            if (string.IsNullOrEmpty(translated) || translated == "Search items")
            {
                return;
            }

            TextMeshProUGUI placeholderText = placeholder as TextMeshProUGUI;
            if (placeholderText == null)
            {
                placeholderText = placeholder.GetComponent<TextMeshProUGUI>();
            }

            if (placeholderText != null)
            {
                placeholderText.text = translated;
            }
        }
        catch (Exception ex)
        {
            Log.LogError("Failed to localize spawn search placeholder: " + ex);
        }
    }

    [HarmonyPatch(typeof(PlatformUtils), "GetDevToolsEnabled")]
    private static class PlatformUtils_GetDevToolsEnabled_Patch
    {
        private static bool Prefix(ref bool __result)
        {
            if (IsEnabled())
            {
                __result = true;
                return false;
            }

            return true;
        }
    }

    [HarmonyPatch(typeof(IngameMenu), "ActivateDeveloperMode")]
    private static class IngameMenu_ActivateDeveloperMode_Patch
    {
        private static bool Prefix(IngameMenu __instance, ref bool ___developerMode)
        {
            if (!IsEnabled())
            {
                return true;
            }

            ___developerMode = developerModeEnabled.Value;
            if (__instance.developerButton != null)
            {
                __instance.developerButton.gameObject.SetActive(___developerMode);
                if (___developerMode)
                {
                    LocalizeDeveloperButton(__instance.developerButton);
                }
            }

            return false;
        }
    }

    [HarmonyPatch(typeof(IngameMenu), "Update")]
    private static class IngameMenu_Update_Patch
    {
        private static void Postfix(IngameMenu __instance, ref bool ___developerMode)
        {
            if (!IsEnabled())
            {
                return;
            }

            if (toggleModKey != null && toggleKey != null && Input.GetKey(toggleModKey.Value) && Input.GetKeyDown(toggleKey.Value))
            {
                developerModeEnabled.Value = !developerModeEnabled.Value;
                Log.LogInfo(developerModeEnabled.Value ? "Developer mode enabled." : "Developer mode disabled.");
            }

            if (developerModeEnabled.Value != ___developerMode)
            {
                __instance.ActivateDeveloperMode();
            }
        }
    }

    [HarmonyPatch(typeof(InventoryConsoleCommands), "OnConsoleCommand_item")]
    private static class InventoryConsoleCommands_OnConsoleCommand_item_Patch
    {
        private static bool Prefix(NotificationCenter.Notification n)
        {
            if (!IsEnabled() || ingredientsModKey == null || !Input.GetKey(ingredientsModKey.Value))
            {
                return true;
            }

            if (n == null || n.data == null || n.data.Count == 0)
            {
                return true;
            }

            if (!(n.data[0] is string text) || !UWE.Utils.TryParseEnum<TechType>(text, out TechType techType))
            {
                return true;
            }

            var ingredients = TechData.GetIngredients(techType);
            if (ingredients == null || ingredients.Count == 0)
            {
                // Not a craftable item: let the original command spawn it normally.
                return true;
            }

            for (int i = 0; i < ingredients.Count; i++)
            {
                Ingredient ingredient = ingredients[i];
                CraftData.AddToInventory(ingredient.techType, ingredient.amount, false, false);
            }

            return false;
        }
    }

    [HarmonyPatch(typeof(uGUI_TabbedControlsPanel), "SetVisibleTab")]
    private static class uGUI_TabbedControlsPanel_SetVisibleTab_Patch
    {
        private static void Postfix(uGUI_TabbedControlsPanel __instance, int tabIndex)
        {
            if (!IsEnabled() || !(__instance is uGUI_DeveloperPanel))
            {
                return;
            }

            try
            {
                if (TabsField == null || TabField == null || PaneField == null)
                {
                    return;
                }

                var tabs = TabsField.GetValue(__instance) as ICollection;
                if (tabs == null)
                {
                    return;
                }

                string spawnLabel = Localization.Translate(spawnTabLabel.Value);
                int index = 0;
                foreach (object tabEntry in tabs)
                {
                    if (index == tabIndex)
                    {
                        if (tabEntry == null)
                        {
                            return;
                        }

                        GameObject tabObject = TabField.GetValue(tabEntry) as GameObject;
                        TranslationLiveUpdate translation = tabObject != null
                            ? tabObject.GetComponentInChildren<TranslationLiveUpdate>()
                            : null;
                        string translationKey = translation != null ? translation.translationKey : null;
                        if (translationKey != spawnLabel && translationKey != spawnTabLabel.Value)
                        {
                            return;
                        }

                        GameObject pane = PaneField.GetValue(tabEntry) as GameObject;
                        if (pane == null || pane.transform.Find(SpawnTabInputName) != null)
                        {
                            return;
                        }

                        uGUI ui = uGUI.main;
                        if (ui == null || ui.userInput == null || ui.userInput.inputField == null)
                        {
                            return;
                        }

                        GameObject inputObject = UnityEngine.Object.Instantiate(ui.userInput.inputField.gameObject, pane.transform);
                        inputObject.name = SpawnTabInputName;
                        TMP_InputField inputField = inputObject.GetComponentInChildren<TMP_InputField>();
                        if (inputField == null)
                        {
                            UnityEngine.Object.Destroy(inputObject);
                            return;
                        }

                        inputField.text = string.Empty;
                        inputField.onValueChanged = new TMP_InputField.OnChangeEvent();
                        inputField.onValueChanged.AddListener(value => FilterSpawnEntries(pane, value));
                        LocalizeSearchPlaceholder(inputField);

                        RectTransform rect = inputObject.GetComponent<RectTransform>();
                        if (rect != null)
                        {
                            rect.localPosition = new Vector3(200f, -50f, 0f);
                        }

                        return;
                    }

                    index++;
                }
            }
            catch (Exception ex)
            {
                Log.LogError("Failed to create spawn search box: " + ex);
            }
        }

        private static void FilterSpawnEntries(GameObject panelGO, string value)
        {
            string filter = value != null ? value.ToLowerInvariant() : string.Empty;
            bool showAll = filter.Length < 2;

            foreach (Button button in panelGO.GetComponentsInChildren<Button>(true))
            {
                if (button == null || button.GetComponentInParent<TMP_InputField>() != null)
                {
                    continue;
                }

                Transform parent = button.transform.parent;
                if (parent == null)
                {
                    continue;
                }

                bool visible = showAll;
                if (!visible)
                {
                    TextMeshProUGUI label = button.GetComponentInChildren<TextMeshProUGUI>(true);
                    visible = label != null && label.text.ToLowerInvariant().Contains(filter);
                }

                parent.gameObject.SetActive(visible);
            }
        }
    }

    [HarmonyPatch(typeof(uGUI_DeveloperPanel), "AddTabs")]
    private static class uGUI_DeveloperPanel_AddTabs_Patch
    {
        private static void Postfix(uGUI_DeveloperPanel __instance)
        {
            if (!IsEnabled())
            {
                return;
            }

            try
            {
                if (AddConsoleCommandButtonMethod == null)
                {
                    Log.LogError("uGUI_DeveloperPanel.AddConsoleCommandButton not found; spawn tab skipped.");
                    return;
                }

                int tabIndex = __instance.AddTab(Localization.Translate(spawnTabLabel.Value));
                var entries = new List<CommandData>();
                foreach (string techTypeName in Enum.GetNames(typeof(TechType)))
                {
                    if (techTypeName != "None")
                    {
                        entries.Add(new CommandData("item " + techTypeName, techTypeName, false));
                    }
                }

                Language language = Language.main;
                if (language != null)
                {
                    entries.Sort((a, b) => language.Get(a.label).CompareTo(language.Get(b.label)));
                }
                else
                {
                    entries.Sort((a, b) => string.CompareOrdinal(a.label, b.label));
                }

                object[] args = new object[4];
                foreach (CommandData entry in entries)
                {
                    args[0] = tabIndex;
                    args[1] = entry.command;
                    args[2] = entry.label;
                    args[3] = entry.close;
                    AddConsoleCommandButtonMethod.Invoke(__instance, args);
                }

                if (AddGraphicsTabMethod != null)
                {
                    AddGraphicsTabMethod.Invoke(__instance, null);
                }
            }
            catch (Exception ex)
            {
                Log.LogError("Failed to build spawn tab: " + ex);
            }
        }
    }

    [HarmonyPatch(typeof(uGUI_DeveloperPanel), "AddCommandsTab")]
    private static class uGUI_DeveloperPanel_AddCommandsTab_Patch
    {
        private static bool Prefix(uGUI_DeveloperPanel __instance)
        {
            if (!IsEnabled())
            {
                return true;
            }

            if (AddConsoleCommandButtonMethod == null)
            {
                Log.LogError("uGUI_DeveloperPanel.AddConsoleCommandButton not found; original commands tab used.");
                return true;
            }

            int tabIndex = __instance.AddTab(Localization.Translate("Commands"));
            try
            {
                var entries = new List<CommandData>(CommandNames.Length);
                foreach (string command in CommandNames)
                {
                    entries.Add(new CommandData(command, Localization.Translate(command), false));
                }

                entries.Sort((a, b) => a.command.CompareTo(b.command));

                object[] args = new object[4];
                foreach (CommandData entry in entries)
                {
                    args[0] = tabIndex;
                    args[1] = entry.command;
                    args[2] = entry.label;
                    args[3] = entry.close;
                    AddConsoleCommandButtonMethod.Invoke(__instance, args);
                }
            }
            catch (Exception ex)
            {
                Log.LogError("Failed to build commands tab: " + ex);
            }

            return false;
        }
    }

    [HarmonyPatch(typeof(uGUI_TabbedControlsPanel), "AddTab")]
    private static class uGUI_TabbedControlsPanel_AddTab_Patch
    {
        private static bool Prefix(uGUI_TabbedControlsPanel __instance, ref string label)
        {
            if (!IsEnabled() || !(__instance is uGUI_DeveloperPanel))
            {
                return true;
            }

            try
            {
                label = Localization.Translate(label);
            }
            catch (Exception ex)
            {
                Log.LogError("Failed to localize developer panel tab label: " + ex);
            }

            return true;
        }
    }

    [HarmonyPatch(typeof(uGUI_TabbedControlsPanel), "AddButton")]
    private static class uGUI_TabbedControlsPanel_AddButton_Patch
    {
        private static bool Prefix(uGUI_TabbedControlsPanel __instance, ref string label)
        {
            if (!IsEnabled() || !(__instance is uGUI_DeveloperPanel))
            {
                return true;
            }

            try
            {
                label = Localization.Translate(label);
            }
            catch (Exception ex)
            {
                Log.LogError("Failed to localize developer panel button label: " + ex);
            }

            return true;
        }
    }

    [HarmonyPatch(typeof(uGUI_TabbedControlsPanel), "AddToggleOption")]
    private static class uGUI_TabbedControlsPanel_AddToggleOption_Patch
    {
        private static bool Prefix(uGUI_TabbedControlsPanel __instance, ref string label)
        {
            if (!IsEnabled() || !(__instance is uGUI_DeveloperPanel))
            {
                return true;
            }

            try
            {
                label = Localization.Translate(label);
            }
            catch (Exception ex)
            {
                Log.LogError("Failed to localize developer panel toggle label: " + ex);
            }

            return true;
        }
    }

    [HarmonyPatch(typeof(uGUI_TabbedControlsPanel), "AddChoiceOption", new[] { typeof(int), typeof(string), typeof(string[]), typeof(int), typeof(UnityAction<int>), typeof(string) })]
    private static class uGUI_TabbedControlsPanel_AddChoiceOption_Patch
    {
        private static bool Prefix(uGUI_TabbedControlsPanel __instance, ref string label, ref string[] items)
        {
            if (!IsEnabled() || !(__instance is uGUI_DeveloperPanel))
            {
                return true;
            }

            try
            {
                label = Localization.Translate(label);
                if (items != null)
                {
                    string[] translatedItems = null;
                    for (int i = 0; i < items.Length; i++)
                    {
                        string item = items[i];
                        string translated = Localization.Translate(item);
                        if (!string.IsNullOrEmpty(translated) && translated != item)
                        {
                            if (translatedItems == null)
                            {
                                translatedItems = (string[])items.Clone();
                            }

                            translatedItems[i] = translated;
                        }
                    }

                    if (translatedItems != null)
                    {
                        items = translatedItems;
                    }
                }
            }
            catch (Exception ex)
            {
                Log.LogError("Failed to localize developer panel choice option: " + ex);
            }

            return true;
        }
    }
}
