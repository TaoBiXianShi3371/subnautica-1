using System.Collections.Generic;
using Nautilus.Options;

namespace BloopAndBlaza;

/// <summary>
/// Spawn toggles for the three leviathans. Option ids are the config keys, so an existing cfg keeps
/// working and the values still land in the same entries.
/// </summary>
public class BloopBlazaOptions : ModOptions
{
    private const string BlazaSpawnsId = "Enable blaza spawns";

    private const string ShallowBloopSpawnsId = "Enable shallow bloop spawns";

    private const string DeepBloopSpawnsId = "Enable deep bloop spawns";

    public BloopBlazaOptions() : base(Localization.OptionsTitle)
    {
        OnChanged += OnOptionChanged;
    }

    // Labels are English keys translated through language/*.json, and Nautilus only hands those lines to
    // the game once the language is loaded, long after plugins awake. OptionItem.Label is read-only, so
    // the items are rebuilt here, each time the Mods tab is drawn, from the current config values.
    public override void BuildModOptions(uGUI_TabbedControlsPanel panel, int modsTabIndex,
        IReadOnlyCollection<OptionItem> options)
    {
        Name = Localization.Translate(Localization.OptionsTitle);

        RemoveItem(BlazaSpawnsId);
        RemoveItem(ShallowBloopSpawnsId);
        RemoveItem(DeepBloopSpawnsId);

        AddItem(ModToggleOption.Create(BlazaSpawnsId,
            Localization.Translate(Localization.OptionBlazaSpawns), Plugin.registerBlazaSpawns.Value));
        AddItem(ModToggleOption.Create(ShallowBloopSpawnsId,
            Localization.Translate(Localization.OptionShallowBloopSpawns), Plugin.registerShallowBloopSpawns.Value));
        AddItem(ModToggleOption.Create(DeepBloopSpawnsId,
            Localization.Translate(Localization.OptionDeepBloopSpawns), Plugin.registerDeepBloopSpawns.Value));

        panel.AddHeading(modsTabIndex, Localization.Translate(Localization.OptionsRestartNote));

        base.BuildModOptions(panel, modsTabIndex, options);
    }

    private void OnOptionChanged(object sender, OptionEventArgs eventArgs)
    {
        if (eventArgs is not ToggleChangedEventArgs toggle)
        {
            return;
        }

        switch (toggle.Id)
        {
            case BlazaSpawnsId:
                Plugin.registerBlazaSpawns.Value = toggle.Value;
                break;
            case ShallowBloopSpawnsId:
                Plugin.registerShallowBloopSpawns.Value = toggle.Value;
                break;
            case DeepBloopSpawnsId:
                Plugin.registerDeepBloopSpawns.Value = toggle.Value;
                break;
            default:
                return;
        }

        ErrorMessage.AddMessage("<color=#FF0000>" + Localization.Translate(Localization.RestartRequired) + "</color>");
    }
}
