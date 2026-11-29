using UnityEngine;

namespace SlotExtender
{
    /// <summary>
    /// Seated-vehicle hotkeys: T opens the upgrade console, R opens Prawn storage, the vanilla
    /// slot keys 1-5 open a Seamoth storage module like a hatch, and 6 7 8 9 0 / = fire the
    /// extra module slots.
    /// </summary>
    internal sealed class VehicleControl : MonoBehaviour
    {
        private const int VanillaSlotButtons = 5;

        private Vehicle _vehicle;
        private PDA _pda;
        private bool _mounted;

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

            bool mounted = Player.main.currentMountedVehicle == _vehicle;
            if (mounted != _mounted)
            {
                _mounted = mounted;
                if (mounted)
                {
                    SlotExtenderPlugin.Log.LogInfo($"[SlotExtender] hotkeys active for {_vehicle.GetName()}");
                }
            }

            if (!mounted || DevConsoleState.Active || IsTextInputOpen())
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

            for (int i = 0; i < VanillaSlotButtons; i++)
            {
                if (GameInput.GetButtonDown((GameInput.Button)((int)GameInput.Button.Slot1 + i)))
                {
                    if (TryOpenSeamothStorage(i))
                    {
                        return;
                    }
                }
            }

            for (int i = 0; i < SlotConfig.ExtraSlotKeys.Length; i++)
            {
                if (Input.GetKeyDown(SlotConfig.ExtraSlotKeys[i]))
                {
                    UseModuleSlot(SlotConfig.VanillaSlotButtons + i);
                    return;
                }
            }

            if (SlotConfig.SeamothArmSlots && _vehicle is SeaMoth)
            {
                for (int arm = 0; arm < SlotConfig.ArmKeys.Length; arm++)
                {
                    if (Input.GetKeyDown(SlotConfig.ArmKeys[arm]))
                    {
                        UseModuleSlot(SlotConfig.MaxModuleSlots + arm);
                        return;
                    }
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

        /// <summary>
        /// Vanilla ignores the slot key when a Seamoth slot holds a storage module; the hatch
        /// model has to be clicked from outside. Treat the key as "open that hatch" instead.
        /// Returns true when the key was consumed.
        /// </summary>
        private bool TryOpenSeamothStorage(int module)
        {
            var seamoth = _vehicle as SeaMoth;
            if (seamoth == null || seamoth.storageInputs == null)
            {
                return false;
            }

            if (module < 0 || seamoth.GetSlotBinding(module) != TechType.VehicleStorageModule)
            {
                return false;
            }

            ItemsContainer container = seamoth.GetStorageInSlot(module, TechType.VehicleStorageModule);
            if (container == null)
            {
                return false;
            }

            if (ClosePdaIfOpen())
            {
                return true;
            }

            // Open the container of *this* slot directly. Going through the hatch would
            // resolve to slot 1-4 first when both it and its mirrored extra slot hold storage.
            Inventory.main.SetUsedStorage(container);
            _pda.Open(PDATab.Inventory);
            return true;
        }

        /// <summary>module is the zero based module index (0 = slot 1).</summary>
        private void UseModuleSlot(int module)
        {
            if (ClosePdaIfOpen())
            {
                return;
            }

            if (TryOpenSeamothStorage(module))
            {
                return;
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

        /// <summary>
        /// uGUI_UserInput hides itself through a CanvasGroup, so its GameObject is always
        /// active in the hierarchy; interactable is the real "is the text box open" flag.
        /// </summary>
        private static bool IsTextInputOpen()
        {
            if (uGUI.main == null || uGUI.main.userInput == null)
            {
                return false;
            }

            var group = uGUI.main.userInput.GetComponent<CanvasGroup>();
            return group != null && group.interactable;
        }
    }

    internal static class DevConsoleState
    {
        internal static bool Active;
    }
}
