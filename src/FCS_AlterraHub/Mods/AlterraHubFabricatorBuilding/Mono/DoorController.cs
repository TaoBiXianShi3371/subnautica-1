using System;
using FCS_AlterraHub.Buildables;
using FCS_AlterraHub.Helpers;
using UnityEngine;

namespace FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono
{
    public class DoorController : HandTarget, IHandTarget
    {
        public virtual bool IsSwingDoor => false;

        private void OnEnable()
        {
            if(NoCostConsoleCommand.main != null)
                NoCostConsoleCommand.main.UnlockDoorsEvent += OnUnlockDoorsCheat;
        }

        private void OnDisable()
        {
            NoCostConsoleCommand.main.UnlockDoorsEvent -= OnUnlockDoorsCheat;
        }

        private void OnUnlockDoorsCheat()
        {
            if (NoCostConsoleCommand.main.unlockDoors)
            {
                UnlockDoor();
                return;
            }
            LockDoor();
        }

        private void Start()
        {
            openSound = FModHelpers.CreateCustomEmitter(gameObject, "keypad_door_open", "event:/env/keypad_door_open");

            if (!doorObject)
            {
                doorObject = gameObject;
            }

            sealedComponent = GetComponent<Sealed>();
            if (sealedComponent != null)
            {
                sealedComponent.openedEvent.AddHandler(gameObject, OnSealedDoorOpen);
            }

            // Positions must be stored in LOCAL space. On a reload the station is
            // restored by the streamer after this Start ran (the placement log
            // shows pos 0,0,0 -> real position), so world-space anchors captured
            // here pointed at the world origin and every door was lerped away from
            // its frame - the doors simply would not open after loading a save.
            closedPos = doorObject.transform.localPosition;
            openPos = closedPos + doorObject.transform.localRotation * new Vector3(-1.1f, 0f, 0f);
            
            //openRot = Quaternion.Euler(doorObject.transform.localEulerAngles.x, -90, doorObject.transform.localEulerAngles.y);
            closedRot = doorObject.transform.localRotation;

            if (startDoorOpen || doorOpen)
            {
                doorLocked = false;
                doorOpen = true;
                doorObject.transform.localPosition = openPos;
            }
            if (!doorLocked)
            {
                UnlockDoor();
            }
            if (NoCostConsoleCommand.main?.unlockDoors ?? false)
            {
                UnlockDoor();
            }
        }

        private void Update()
        {
            if (doorOpenMethod == StarshipDoor.OpenMethodEnum.Manual)
            {
                if (!IsSwingDoor)
                {
                    // Local space again: the station may still be repositioned by
                    // the streamer / placement config after this runs.
                    Vector3 vector = doorObject.transform.localPosition;
                    vector = Vector3.Lerp(vector, doorOpen ? openPos : closedPos, Time.deltaTime * 2f);
                    doorObject.transform.localPosition = vector;
                }
                else
                {
                    transform.localRotation = Quaternion.Lerp(transform.localRotation , doorOpen ? openRot : closedRot, Time.deltaTime * 5);
                }
            }
        }
        
        public void OnHandHover(GUIHand hand)
        {
            // HandReticle.SetInteractText no longer exists in the current build; the
            // old reflective call silently did nothing, so the doors showed no
            // prompt at all and felt completely dead. Use the current API:
            // SetText(Hand) for the action line, SetText(HandSubscript) for the hint.
            var reticle = HandReticle.main;
            if (reticle == null) return;

            switch (doorOpenMethod)
            {
                case StarshipDoor.OpenMethodEnum.Manual:
                    if (!doorLocked)
                    {
                        reticle.SetText(HandReticle.TextType.Hand,
                            FcsLocalization.Localize(doorOpen ? closeText : openText), false);
                        reticle.SetText(HandReticle.TextType.HandSubscript, string.Empty, false);
                        reticle.SetIcon(HandReticle.IconType.Hand, 1f);
                        return;
                    }

                    // "No power, check the generator" must disappear once the
                    // station is powered - otherwise a locked door keeps telling the
                    // player there is no power right after they turned it on.
                    bool stationPowered = AlterraFabricatorStationController.Main != null &&
                                          AlterraFabricatorStationController.Main.IsBaseOn;
                    reticle.SetText(HandReticle.TextType.Hand,
                        Language.main.Get("Locked_Door"), false);
                    reticle.SetText(HandReticle.TextType.HandSubscript,
                        stationPowered ? string.Empty : (ManualHoverText2 ?? string.Empty), false);
                    reticle.SetIcon(HandReticle.IconType.Hand, 1f);
                    break;

                case StarshipDoor.OpenMethodEnum.Sealed:
                    reticle.SetText(HandReticle.TextType.Hand,
                        FcsLocalization.Localize("Sealed_Door"), false);
                    reticle.SetText(HandReticle.TextType.HandSubscript,
                        FcsLocalization.Localize("SealedInstructions"), false);
                    if (sealedComponent != null)
                    {
                        reticle.SetProgress(sealedComponent.GetSealedPercentNormalized());
                    }
                    reticle.SetIcon(HandReticle.IconType.Progress, 1f);
                    return;

                case StarshipDoor.OpenMethodEnum.Keycard:
                    reticle.SetText(HandReticle.TextType.Hand,
                        FcsLocalization.Localize("Locked_Door"), false);
                    reticle.SetText(HandReticle.TextType.HandSubscript,
                        FcsLocalization.Localize("DoorInstructions_Keycard"), false);
                    reticle.SetIcon(HandReticle.IconType.Hand, 1f);
                    return;

                case StarshipDoor.OpenMethodEnum.Powercell:
                    reticle.SetText(HandReticle.TextType.Hand,
                        FcsLocalization.Localize("Locked_Door"), false);
                    reticle.SetText(HandReticle.TextType.HandSubscript,
                        FcsLocalization.Localize("DoorInstructions_Powercell"), false);
                    reticle.SetIcon(HandReticle.IconType.Hand, 1f);
                    break;

                default:
                    return;
            }
        }

        public void OnHandClick(GUIHand guiHand)
        {
            if (requirePlayerInFrontToOpen && !Utils.CheckObjectInFront(transform, Player.main.transform, 90f))
            {
                return;
            }
            if (!doorLocked)
            {
                OnDoorToggle();
            }
        }

        public void UnlockDoor()
        {
            doorLocked = false;
        }

        public void LockDoor()
        {
            doorLocked = true;
        }

        private void OnDoorToggle()
        {
            if (doorOpenMethod == StarshipDoor.OpenMethodEnum.Manual)
            {
                doorOpen = !doorOpen;
            }
            if (openSound)
            {
                openSound.Play();
            }

            OnDoorStateChanged?.Invoke(this,doorOpen);
        }

        public void Open()
        {
            if (doorOpenMethod == StarshipDoor.OpenMethodEnum.Manual)
            {
                doorOpen = true;
            }
            if (openSound)
            {
                openSound.Play();
            }
        }

        public void Close()
        {
            if (doorOpenMethod == StarshipDoor.OpenMethodEnum.Manual)
            {
                doorOpen = false;
            }
            if (openSound)
            {
                openSound.Play();
            }
        }

        public bool IsUnlocked => !doorLocked;

        /// <summary>Current open state, used by the welded gate's own interaction.</summary>
        public bool IsOpen => doorOpen;

        /// <summary>Toggles the door when it is unlocked (used by SecurityGateController).</summary>
        public void ToggleDoor()
        {
            if (doorLocked) return;
            OnDoorToggle();
        }


        public Action<DoorController, bool> OnDoorStateChanged;
        private void OnSealedDoorOpen(Sealed sealedComponent)
        {
            OnDoorToggle();
        }

        public StarshipDoor.OpenMethodEnum doorOpenMethod;
        public string openText = "OpenDoor";
        public string closeText = "CloseDoor";
        public string ManualHoverText1 = "Locked_Door";
        public string ManualHoverText2 = AlterraHub.DoorInstructions();
        public bool doorOpen;
        public bool doorLocked = true;
        public bool startDoorOpen;
        public bool requirePlayerInFrontToOpen;
        public GameObject doorObject;
        public FMOD_CustomEmitter openSound;
        private Sealed sealedComponent;
        private Vector3 closedPos;
        private Vector3 openPos;
        public Quaternion closedRot;
        public Quaternion openRot;
        public enum OpenMethodEnum
        {
            Manual,
            Sealed,
            Keycard,
            Powercell
        }
    }
}
