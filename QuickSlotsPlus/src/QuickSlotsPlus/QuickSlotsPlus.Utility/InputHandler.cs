using System.Collections.Generic;
using UnityEngine;
using static GameInput;

namespace QuickSlotsPlus.Utility
{
    /// <summary>
    /// Handles the hotkeys of the extended slots. Vanilla's uGUI_QuickSlots.HandleInput only walks its
    /// fixed five-entry array, so everything past slot 5 is polled here.
    /// </summary>
    public class InputHandler : MonoBehaviour
    {
        // Default keys, mirroring what the buttons are registered with. Used only when the Nautilus
        // button ended up without any binding at all (see GetKeyDownForSlot).
        private static readonly Dictionary<int, KeyCode> DefaultKeys = new Dictionary<int, KeyCode>
        {
            { 6, KeyCode.Alpha6 }, { 7, KeyCode.Alpha7 }, { 8, KeyCode.Alpha8 }, { 9, KeyCode.Alpha9 },
            { 10, KeyCode.Alpha0 }, { 11, KeyCode.Minus }, { 12, KeyCode.Equals }
        };

        public void Update()
        {
            if (Inventory.main == null || !GameInput.IsInitialized)
            {
                return;
            }

            // Safe point to read key bindings: GameInput is up by now.
            BindingState.RefreshIfReady();

            QuickSlots quickSlots = Inventory.main.quickSlots;
            if (quickSlots == null || Player.main == null || !Player.main.GetCanItemBeUsed())
            {
                return;
            }

            if (uGUI.isIntro || IntroLifepodDirector.IsActive)
            {
                return;
            }

            for (int slot = 6; slot <= QuickSlotsPlus.Options.slotCount && slot - 6 < QuickSlotsPlus.ExtraSlotButtons.Length; slot++)
            {
                if (GetKeyDownForSlot(slot))
                {
                    quickSlots.SlotKeyDown(slot - 1);
                }
            }
        }

        public bool GetKeyDownForSlot(int slotId)
        {
            Button button = QuickSlotsPlus.ExtraSlotButtons[slotId - 6];
            if (GameInput.GetButtonDown(button))
            {
                return true;
            }

            // The button has no binding (another mod took the key and the player never rebound it, or
            // the binding simply did not reach GameInput): fall back to the default key so the slot
            // stays reachable. When a binding exists it is the only thing that counts, so remapping works.
            if (!BindingState.HasBinding(button) && DefaultKeys.TryGetValue(slotId, out KeyCode key))
            {
                return Input.GetKeyDown(key);
            }

            return false;
        }
    }
}
