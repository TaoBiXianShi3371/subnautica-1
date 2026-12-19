using UnityEngine;

namespace UpgradesLIB.Items.Equipment;

public class HandHeldRelay : PowerRelay
{
    public override void Start()
    {
        InvokeRepeating("UpdatePowerState", Random.value, 0.5f);
        GameAccess.PowerRelayLastCanConnect(this) = CanMakeConnection();
        var connection = GameAccess.PowerRelay_UpdateConnectionAsync(this);
        if (connection != null)
        {
            StartCoroutine(connection);
        }
        UpdatePowerState();
        if (WaitScreen.IsWaiting)
        {
            GameAccess.PowerRelayIsPowered(this) = true;
            GameAccess.PowerRelayLastPowered(this) = true;
            GameAccess.PowerRelayPowerStatus(this) = PowerSystem.Status.Normal;
        }
    }
}
