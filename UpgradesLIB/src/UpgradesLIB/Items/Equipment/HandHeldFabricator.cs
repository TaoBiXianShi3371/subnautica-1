using UWE;
using UnityEngine;

namespace UpgradesLIB.Items.Equipment;

public class HandHeldFabricator : PlayerTool
{
    public Fabricator fab;

    public PowerRelay relay;

    public HandHeldBatterySource battery;

    public override string animToolName => "seaglide";

    public override void Awake()
    {
        GameAccess.GhostCrafterPowerRelay(fab) = relay;
        GameAccess.BatterySourceConnectedRelay(battery) = relay;
        relay.AddInboundPower(battery);
        pickupable = gameObject.GetComponent<Pickupable>();
        pickupable.droppedEvent.AddHandler(this, parms =>
        {
            Radical.FindChild(parms.gameObject, "collision").SetActive(true);
        });
        pickupable.pickedUpEvent.AddHandler(this, parms =>
        {
            Radical.FindChild(parms.gameObject, "collision").SetActive(false);
        });
    }

    public void Start()
    {
        ikAimLeftArm = true;
        ikAimRightArm = true;
        GameAccess.SavedIkAimLeftArm(this) = true;
        GameAccess.SavedIkAimRightArm(this) = true;
    }

    public override bool OnRightHandDown()
    {
        GameAccess.GhostCrafter_SetOpened(fab, true);
        uGUI.main.craftingMenu.Open(Handheldprefab.HandheldfabTreeType, (ITreeActionReceiver)fab);
        return false;
    }

    public void Update()
    {
        gameObject.transform.localScale = Handheldprefab.PostScaleValue;
        if (uGUI.main.craftingMenu.isActiveAndEnabled)
        {
            fab.animator.SetBool(AnimatorHashID.open_fabricator, true);
        }
        if (fab.crafterLogic.inProgress)
        {
            fab.animator.SetBool(AnimatorHashID.open_fabricator, true);
        }
        if (Player.main.IsFreeToInteract() && GameInput.GetButtonDown(Plugin.TryPickUpButton))
        {
            fab.crafterLogic.TryPickup();
        }
    }

    public override void OnDraw(Player p)
    {
        base.OnDraw(p);
        if ((object)fab.animator != null)
        {
            fab.animator.SetBool(AnimatorHashID.open_fabricator, GameAccess.CrafterState(fab));
        }
    }

    public override string GetCustomUseText()
    {
        return Language.main.Get("OpenFabText") + " (" + GameInput.FormatButton(GameInput.Button.RightHand, false) + "), " + Language.main.Get("OptionUpgradesLIBTryPickUp") + " (" + GameInput.FormatButton(Plugin.TryPickUpButton, false) + ")";
    }
}
