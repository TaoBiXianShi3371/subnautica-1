using System;
using System.Reflection;
using UnityEngine;

/// <summary>
/// Self-heal for a player state that can get stuck after leaving the FCS
/// station: Player.UpdateIsUnderwater() uses waterPlaneOverride /
/// precursorOutOfWater / currentSub, and when any of those is stale deep
/// underwater the game switches to MotorMode.Run (gravity only, no buoyancy),
/// so the player sinks until Space is held. We only intervene when the player
/// is clearly below the ocean surface, not in a vehicle/base/cinematic, and the
/// bad state has persisted for a couple of seconds.
/// </summary>
public static class FcsBuoyancyGuard
{
    private static float _badTime;
    private static float _lastLog;
    private static int _fixCount;
    private static readonly FieldInfo WaterPlaneField = typeof(Player).GetField(
        "waterPlaneOverride", BindingFlags.Instance | BindingFlags.NonPublic);

    public static void Tick(Player player)
    {
        if (player == null || !FcsVisualTuning.BuoyancyGuardEnabled) return;
        try
        {
            float ocean = Ocean.GetOceanLevel();
            float y = player.transform.position.y;

            bool eligible = y < ocean - 5f
                            && !player.IsPiloting()
                            && player.GetCurrentSub() == null
                            && !player.cinematicModeActive;

            bool bad = eligible && (!player.IsUnderwater() || !player.IsUnderwaterForSwimming());
            if (!bad)
            {
                _badTime = 0f;
                return;
            }

            _badTime += Time.deltaTime;
            if (_badTime < 2f) return;

            bool hadOverride = false;
            object current = WaterPlaneField != null ? WaterPlaneField.GetValue(player) : null;
            hadOverride = current != null && !current.Equals(null);

            if (Time.time - _lastLog > 20f)
            {
                _lastLog = Time.time;
                FCSCommon.Utilities.QuickLogger.Info(string.Format(
                    "[FCS] Buoyancy diag: y={0:F1} ocean={1:F1} isUnderwater={2} swim={3} "
                    + "waterPlaneOverride={4} precursorOutOfWater={5} cine={6} sub={7}",
                    y, ocean, player.IsUnderwater(), player.IsUnderwaterForSwimming(),
                    hadOverride, player.precursorOutOfWater, player.cinematicModeActive,
                    player.GetCurrentSub() != null));
            }

            if (WaterPlaneField != null) WaterPlaneField.SetValue(player, null);
            // Do NOT clear precursorOutOfWater: it is the vanilla game's legitimate
            // "dry interior" flag for precursor facilities, not a stale FCS station
            // state. Clearing it here makes the game oscillate between underwater /
            // out-of-water inside precursor facilities, re-triggering the surfacing
            // splash effect every frame.
            player.UpdateIsUnderwater();
            _fixCount++;
            _badTime = 0f;

            if (_fixCount == 1)
            {
                FCSCommon.Utilities.QuickLogger.Info(
                    "[FCS] Buoyancy restored: cleared stale water plane / precursor state");
            }
        }
        catch (Exception ex)
        {
            FCSCommon.Utilities.QuickLogger.Warning("[FCS] Buoyancy guard failed: " + ex.Message);
        }
    }
}
