using UnityEngine;

namespace SlotExtender
{
    /// <summary>
    /// Slot coordinates inside the PDA equipment panel, copied from the classic Slot Extender
    /// layouts so the extra icons line up with the vanilla ones.
    /// </summary>
    internal static class SlotLayouts
    {
        private static readonly Vector2[] GridSlots =
        {
            new Vector2(-146.66667f, 200f),
            new Vector2(0f, 200f),
            new Vector2(146.66667f, 200f),
            new Vector2(-146.66667f, 53.33333f),
            new Vector2(0f, 53.33333f),
            new Vector2(146.66667f, 53.33333f),
            new Vector2(-146.66667f, -93.33334f),
            new Vector2(0f, -93.33334f),
            new Vector2(146.66667f, -93.33334f),
            new Vector2(-146.66667f, -240.00002f),
            new Vector2(0f, -240.00002f),
            new Vector2(146.66667f, -240.00002f)
        };

        private static readonly Vector2[] CircleSlots =
        {
            new Vector2(-220f, 126.666664f),
            new Vector2(-73.333336f, 200f),
            new Vector2(73.333336f, 200f),
            new Vector2(220f, 126.666664f),
            new Vector2(-220f, -166.66666f),
            new Vector2(-73.333336f, -240f),
            new Vector2(73.333336f, -240f),
            new Vector2(220f, -166.66666f),
            new Vector2(-220f, -382.26666f),
            new Vector2(-73.333336f, -382.26666f),
            new Vector2(73.333336f, -382.26666f),
            new Vector2(220f, -382.26666f)
        };

        private static readonly Vector2[] GridArms =
        {
            new Vector2(-146.66667f, -386.6667f),
            new Vector2(146.66667f, -386.6667f)
        };

        private static readonly Vector2[] CircleArms =
        {
            new Vector2(-220f, -20f),
            new Vector2(220f, -20f)
        };

        internal static Vector2[] Slots => SlotConfig.UseGridLayout ? GridSlots : CircleSlots;

        internal static Vector2[] Arms => SlotConfig.UseGridLayout ? GridArms : CircleArms;

        internal static Vector2 VehicleImage =>
            SlotConfig.UseGridLayout ? GridSlots[11] : new Vector2(220f, -126.666664f);

        /// <summary>Two chip sockets sit above the player doll.</summary>
        internal static readonly Vector2[] Chips =
        {
            new Vector2(-136.5f, 184f),
            new Vector2(136.5f, 184f)
        };
    }
}
