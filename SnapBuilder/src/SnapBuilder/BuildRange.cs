using Tobey.SnapBuilder.Patches;

namespace Tobey.SnapBuilder;

using static Config;

/// <summary>
/// Single place that turns the vanilla place distances of a <see cref="Constructable"/> into the
/// distances actually used in game.
/// </summary>
internal static class BuildRange
{
    /// <summary>
    /// Baseline multiplier applied to the vanilla place distances. The stock range is cramped while
    /// placing large multi-part pieces (the ghost ends up so close that it fills the screen), so every
    /// constructable starts 1.5x further out. The extended build range toggle multiplies on top of this
    /// baseline instead of replacing it.
    /// </summary>
    internal const float BaseScale = 1.5f;

    /// <summary>Effective scale applied to a vanilla distance right now.</summary>
    internal static float Scale => BaseScale * (Toggles.ExtendBuildRange.IsEnabled ? ExtendedBuildRange.Multiplier.Value : 1f);

    /// <summary>Recomputes the place distances of one constructable from its captured vanilla values.</summary>
    internal static void Apply(Constructable constructable)
    {
        if (constructable == null
            || !ConstructablePatch.constructableDistances.TryGetValue(constructable, out var vanilla))
        {
            return;
        }

        float scale = Scale;
        constructable.placeDefaultDistance = vanilla.Item1 * scale;
        constructable.placeMaxDistance = vanilla.Item2 * scale;
    }

    /// <summary>Recomputes every known constructable; used when the range settings change mid-session.</summary>
    internal static void ApplyAll()
    {
        foreach (var entry in ConstructablePatch.constructableDistances)
        {
            Apply(entry.Key);
        }
    }
}
