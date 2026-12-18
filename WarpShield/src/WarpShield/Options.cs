using System.Collections.Generic;
using Nautilus.Options;

namespace MAC.WarpShield;

public class Options : ModOptions
{
    private const string MenuTitle = "Warp Shield";
    private const string RequireKillId = "Require Kill";

    public Options(string name)
        : base(name)
    {
        OnChanged += OnOptionChanged;
    }

    public override void BuildModOptions(uGUI_TabbedControlsPanel panel, int modsTabIndex, IReadOnlyCollection<OptionItem> options)
    {
        Name = Localization.Translate(MenuTitle);

        RemoveItem(RequireKillId);
        AddItem(ModToggleOption.Create(
            RequireKillId,
            Localization.Translate(RequireKillId),
            WarpShieldConfig.RequireKillValue,
            Localization.Translate(WarpShieldConfig.RequireKillDescription)));

        base.BuildModOptions(panel, modsTabIndex, options);
    }

    private void OnOptionChanged(object sender, OptionEventArgs eventArgs)
    {
        if (eventArgs is ToggleChangedEventArgs toggle && toggle.Id == RequireKillId)
        {
            WarpShieldConfig.SetRequireKill(toggle.Value);
        }
    }
}
