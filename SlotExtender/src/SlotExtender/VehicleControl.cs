using UnityEngine;

namespace SlotExtender
{
    /// <summary>
    /// Seated-vehicle hotkeys: T opens the upgrade console, R opens Prawn storage and
    /// 6 7 8 9 0 / = fire the extra module slots (1-5 keep the vanilla buttons).
    /// </summary>
    internal sealed class VehicleControl : MonoBehaviour
    {
        private Vehicle _vehicle;
        private PDA _pda;

        private void Awake()
        {
            _vehicle = GetComponent<Vehicle>();
        }

        private void Update()
        {
            if (_vehicle == null || Player.main == null)
            {
                return;
            }

            if (Player.main.currentMountedVehicle != _vehicle)
            {
                return;
            }

            if (DevConsoleState.Active || IsTextInputOpen())
            {
                return;
            }

            if (_pda == null)
            {
                _pda = Player.main.GetPDA();
            }

            if (Input.GetKeyDown(SlotConfig.UpgradeKey))
            {
                ToggleUpgradeConsole();
                return;
            }

            if (_vehicle is Exosuit && Input.GetKeyDown(SlotConfig.StorageKey))
            {
                TogglePrawnStorage();
                return;
            }

            for (int i = 0; i < SlotConfig.ExtraSlotKeys.Length; i++)
            {
                if (Input.GetKeyDown(SlotConfig.ExtraSlotKeys[i]))
                {
                    UseModuleSlot(5 + i);
                    return;
                }
            }
        }

        private void ToggleUpgradeConsole()
        {
            if (ClosePdaIfOpen())
            {
                return;
            }

            if (_vehicle.upgradesInput != null)
            {
                _vehicle.upgradesInput.OpenFromExternal();
            }
        }

        private void TogglePrawnStorage()
        {
            if (ClosePdaIfOpen())
            {
                return;
            }

            var exosuit = _vehicle as Exosuit;
            if (exosuit != null && exosuit.storageContainer != null)
            {
                exosuit.storageContainer.Open();
            }
        }

        /// <summary>module is the zero based module index (0 = slot 1).</summary>
        private void UseModuleSlot(int module)
        {
            if (ClosePdaIfOpen())
            {
                return;
            }

            var seamoth = _vehicle as SeaMoth;
            if (seamoth != null
                && SlotConfig.SeamothStorageOffset > 0
                && seamoth.GetSlotBinding(module) == TechType.VehicleStorageModule)
            {
                int hatch = module % SlotConfig.SeamothStorageOffset;
                if (hatch >= 0 && hatch < seamoth.storageInputs.Length)
                {
                    seamoth.storageInputs[hatch].OpenFromExternal();
                    return;
                }
            }

            // SeaMoth indexes slotIDs directly, Exosuit adds its two arm slots internally.
            _vehicle.SlotKeyDown(module);
        }

        private bool ClosePdaIfOpen()
        {
            if (_pda != null && _pda.isOpen)
            {
                _pda.Close();
                return true;
            }

            return false;
        }

        private static bool IsTextInputOpen()
        {
            return uGUI.main != null
                   && uGUI.main.userInput != null
                   && uGUI.main.userInput.gameObject.activeInHierarchy;
        }
    }

    internal static class DevConsoleState
    {
        internal static bool Active;
    }
}
