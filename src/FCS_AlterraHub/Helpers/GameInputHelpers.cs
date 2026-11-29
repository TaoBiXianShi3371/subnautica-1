using System;

namespace FCS_AlterraHub.Helpers
{
    /// <summary>
    /// GameInput.GetBindingName was removed from the current build; the binding
    /// text now comes from GetBinding(Device, Button, BindingSet). The old
    /// reflected call returned FcsMissing, which threw a RuntimeBinderException
    /// every frame the player looked at an LED stick.
    /// </summary>
    public static class GameInputHelpers
    {
        public static string GetBindingName(GameInput.Button button)
        {
            return GetBindingName(button, GameInput.BindingSet.Primary);
        }

        public static string GetBindingName(GameInput.Button button, GameInput.BindingSet set)
        {
            try
            {
                string value = GameInput.GetBinding(GameInput.Device.Keyboard, button, set);
                if (!string.IsNullOrEmpty(value)) return value;
            }
            catch (Exception)
            {
                // Fall through to the enum name.
            }

            return button.ToString();
        }
    }
}
