using System.Collections.Generic;
using Nautilus.Options;

namespace DeExtinction;

public class CreatureSpawnsOptions : ModOptions
{
    public CreatureSpawnsOptions() : base("De-Extinction Creature Spawns")
    {
    }

    /// <summary>
    /// The heading is translated here rather than in the constructor: ModOptions is built during
    /// Awake, before Language.main exists, but this runs when the player opens the options screen.
    /// </summary>
    public override void BuildModOptions(uGUI_TabbedControlsPanel panel, int modsTabIndex, IReadOnlyCollection<OptionItem> options)
    {
        string name = Language.main != null ? Language.main.Get(Name) : Name;
        panel.AddHeading(modsTabIndex, name);
        foreach (var option in options)
        {
            option.AddToPanel(panel, modsTabIndex);
        }
    }
}
