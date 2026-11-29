using BepInEx.Configuration;
using Nautilus.Handlers;
using Nautilus.Options;

namespace RadialTabs
{
    /// <summary>
    /// Settings live in BepInEx/config/RadialTabs.cfg and the common ones are exposed on the Mods
    /// page. Upstream kept them as static properties serialised with Newtonsoft, which skips static
    /// members, so its Config/RadialTabs.Config.json was always "{}" and nothing was adjustable.
    /// </summary>
    internal static class Settings
    {
        public static ConfigEntry<int> RootIconSize;
        public static ConfigEntry<int> MinIconSize;
        public static ConfigEntry<int> IconSizeReductionDelta;
        public static ConfigEntry<int> IconSizeShrinkPercent;
        public static ConfigEntry<float> AnimationSpeedMult;

        // Tunables left in the cfg file only.
        public static ConfigEntry<int> MaxRootIconCount;
        public static ConfigEntry<float> IconForegroundSizeMult;
        public static ConfigEntry<float> IconSizeReductionMult;
        public static ConfigEntry<float> AnimationFadeDistanceMult;
        public static ConfigEntry<float> AnimationFadePower;

        private sealed class RadialTabsOptions : ModOptions
        {
            public RadialTabsOptions() : base("RadialTabs")
            {
                AddItem(RootIconSize.ToModSliderOption());
                AddItem(MinIconSize.ToModSliderOption());
                AddItem(IconSizeShrinkPercent.ToModSliderOption());
                AddItem(AnimationSpeedMult.ToModSliderOption());
            }
        }

        public static void Load(ConfigFile config)
        {
            RootIconSize = config.Bind("Icons", "RootIconSize", 100, new ConfigDescription("Size of the icons on the first (outermost) ring.", new AcceptableValueRange<int>(64, 256)));
            MinIconSize = config.Bind("Icons", "MinIconSize", 40, new ConfigDescription("Icons never shrink below this size.", new AcceptableValueRange<int>(0, 200)));
            IconSizeReductionDelta = config.Bind("Icons", "IconSizeReductionDelta", 12, new ConfigDescription("Fixed number of pixels every ring below the first loses.", new AcceptableValueRange<int>(0, 33)));
            IconSizeShrinkPercent = config.Bind("Icons", "IconSizeShrinkPercent", 1, new ConfigDescription("Percentage every ring below the first shrinks by. Larger values shrink deeper rings faster so more mods' recipes fit.", new AcceptableValueRange<int>(1, 50)));
            AnimationSpeedMult = config.Bind("Animation", "AnimationSpeedMult", 1.5f, new ConfigDescription("How fast icons fly into place when a tab opens.", new AcceptableValueRange<float>(0.1f, 10f)));

            MaxRootIconCount = config.Bind("Icons", "MaxRootIconCount", 10, new ConfigDescription("Icons per ring before the outer ring starts shrinking them.", new AcceptableValueRange<int>(3, 24)));
            IconForegroundSizeMult = config.Bind("Icons", "IconForegroundSizeMult", 0.65f, new ConfigDescription("Foreground size as a fraction of the icon.", new AcceptableValueRange<float>(0.3f, 1f)));
            IconSizeReductionMult = config.Bind("Icons", "IconSizeReductionMult", 1.0f, new ConfigDescription("Multiplier applied to every ring's size.", new AcceptableValueRange<float>(0.5f, 1f)));
            AnimationFadeDistanceMult = config.Bind("Animation", "AnimationFadeDistanceMult", 1.0f, new ConfigDescription("Distance over which icons fade in.", new AcceptableValueRange<float>(0.1f, 10f)));
            AnimationFadePower = config.Bind("Animation", "AnimationFadePower", 1.0f, new ConfigDescription("Curve of the fade-in.", new AcceptableValueRange<float>(0.1f, 10f)));

            OptionsPanelHandler.RegisterModOptions(new RadialTabsOptions());
        }
    }
}
