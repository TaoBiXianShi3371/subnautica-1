using System.Collections.Generic;
using HarmonyLib;
using static GameInput;

namespace QuickSlotsPlus.Utility
{
    /// <summary>
    /// Tracks which extended-slot buttons actually have a keyboard binding. Polled every frame by
    /// InputHandler, so the answer is cached and only rebuilt when the input system initialises or
    /// the player rebinds something.
    /// </summary>
    internal static class BindingState
    {
        private static readonly HashSet<Button> Bound = new HashSet<Button>();

        public static bool HasBinding(Button button) => Bound.Contains(button);

        public static void Refresh()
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

            QuickSlotsPlus.logger.LogInfo("[input] extended keys with a binding: " + string.Join(", ", Bound));
        }
    }

    [HarmonyPatch(typeof(GameInputSystem), "Initialize")]
    internal static class GameInputSystem_Initialize_BindingState
    {
        [HarmonyPostfix]
        private static void Postfix()
        {
            // GetBinding reads the static binding table Nautilus fills at registration time,
            // so this does not depend on postfix order.
            BindingState.Refresh();
        }
    }
}
