using System.Collections.Generic;
using Nautilus.Options;

namespace TrfHabitatBuilder;

/// <summary>
/// Nautilus Mods page. Items are rebuilt on every open so labels and tooltips follow the current language.
/// </summary>
internal sealed class HabitatBuilderOptions : ModOptions
{
    private const string MenuName = "Habitat Builder";

    private static readonly string[] OptionIds =
    {
        "HabitatBuilder_BigInInventory",
        "HabitatBuilder_RemoveVanillaBuilder",
        "HabitatBuilder_SlowLoopAnim",
        "HabitatBuilder_PowerConsumption",
        "HabitatBuilder_LimitBlueprints",
        "HabitatBuilder_TabLockFix"
    };

    public HabitatBuilderOptions() : base(MenuName)
    {
    }

    public override void BuildModOptions(uGUI_TabbedControlsPanel panel, int modsTabIndex, IReadOnlyCollection<OptionItem> options)
    {
        Name = Localization.Translate(MenuName);
        foreach (string id in OptionIds)
        {
            RemoveItem(id);
        }

        ModToggleOption bigInInventory = ModToggleOption.Create(OptionIds[0],
            Localization.Translate("Big in inventory"),
            ModConfig.BigInInventory.Value,
            Localization.Translate("If enabled, the new builder takes 2x2 slots in the inventory (requires restart)."));
        bigInInventory.OnChanged += (_, e) => ModConfig.BigInInventory.Value = e.Value;
        AddItem(bigInInventory);

        ModToggleOption removeVanilla = ModToggleOption.Create(OptionIds[1],
            Localization.Translate("Remove vanilla builder"),
            ModConfig.RemoveVanillaBuilder.Value,
            Localization.Translate("Hide the vanilla Habitat Builder from crafting menus; already crafted builders are not removed (requires restart)."));
        removeVanilla.OnChanged += (_, e) => ModConfig.RemoveVanillaBuilder.Value = e.Value;
        AddItem(removeVanilla);

        ModToggleOption slowLoop = ModToggleOption.Create(OptionIds[2],
            Localization.Translate("Slow loop animation"),
            ModConfig.SlowLoopAnim.Value,
            Localization.Translate("Slows down the builder's rotation loop animation."));
        slowLoop.OnChanged += (_, e) => ModConfig.SlowLoopAnim.Value = e.Value;
        AddItem(slowLoop);

        ModSliderOption power = ModSliderOption.Create(OptionIds[3],
            Localization.Translate("Power consumption"),
            0f, 5f,
            ModConfig.PowerConsumption.Value,
            0.5f,
            "{0:F1}",
            0.1f,
            Localization.Translate("Power consumed per second while constructing or deconstructing (vanilla: 0.5)."));
        power.OnChanged += (_, e) => ModConfig.PowerConsumption.Value = e.Value;
        AddItem(power);

        ModToggleOption limitBlueprints = ModToggleOption.Create(OptionIds[4],
            Localization.Translate("Limit blueprints"),
            ModConfig.LimitBlueprints.Value,
            Localization.Translate("Use lockedTabs* and lockedBlueprints* settings from the config file to limit tabs and blueprints for each builder."));
        limitBlueprints.OnChanged += (_, e) => ModConfig.LimitBlueprints.Value = e.Value;
        AddItem(limitBlueprints);

        ModToggleOption tabLockFix = ModToggleOption.Create(OptionIds[5],
            Localization.Translate("Tab lock fix"),
            ModConfig.TabLockFix.Value,
            Localization.Translate("Prevent switching to locked tabs with hotkeys or gamepad buttons (requires Limit blueprints)."));
        tabLockFix.OnChanged += (_, e) => ModConfig.TabLockFix.Value = e.Value;
        AddItem(tabLockFix);

        base.BuildModOptions(panel, modsTabIndex, options);
    }
}
