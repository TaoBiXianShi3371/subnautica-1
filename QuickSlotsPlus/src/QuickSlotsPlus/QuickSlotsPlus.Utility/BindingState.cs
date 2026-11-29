using System;
using System.Collections.Generic;
using static GameInput;

namespace QuickSlotsPlus.Utility
{
    /// <summary>
    /// Tracks which extended-slot buttons actually have a keyboard binding. Polled every frame by
    /// InputHandler, so the answer is cached and only rebuilt once the input system is up and
    /// whenever the player rebinds something.
    /// </summary>
    internal static class BindingState
    {
        private static readonly HashSet<Button> Bound = new HashSet<Button>();

        /// <summary>False until the first refresh after GameInput is initialised.</summary>
        public static bool Refreshed { get; private set; }

        public static bool HasBinding(Button button) => Bound.Contains(button);

        /// <summary>
        /// Must only run once GameInput.IsInitialized is true: GetBinding goes through the static
        /// GameInput.input, which is assigned at the very end of GameInput.Initialize. Calling it from
        /// a postfix on GameInputSystem.Initialize runs before that and throws, which aborts the
        /// platform-init coroutine and freezes the game on the photosensitivity screen.
        /// </summary>
        public static void RefreshIfReady()
        {
            if (Refreshed || !GameInput.IsInitialized)
            {
                return;
            }

            Refresh();
        }

        public static void Refresh()
        {
            if (!GameInput.IsInitialized)
            {
                return;
            }

            try
            {
                Bound.Clear();
                foreach (Button button in QuickSlotsPlus.ExtraSlotButtons)
                {
                    string binding = GameInput.GetBinding(Device.Keyboard, button, BindingSet.Primary);
                    if (!string.IsNullOrEmpty(binding) && binding != "None")
                    {
                        Bound.Add(button);
                    }
                }

                Refreshed = true;
                QuickSlotsPlus.logger.LogInfo("[input] extended keys with a binding: " + string.Join(", ", Bound));
            }
            catch (Exception ex)
            {
                // Never let a diagnostic take the game down.
                Refreshed = true;
                Bound.Clear();
                QuickSlotsPlus.logger.LogWarning($"[input] could not read key bindings: {ex.Message}");
            }
        }
    }
}
