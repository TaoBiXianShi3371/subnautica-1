using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace WarpChip;

/// <summary>
/// Accessors for members that the upstream mod reached through a publicized Assembly-CSharp.
/// FieldRef delegates and the MethodInfo are created once and compile to direct accesses.
/// </summary>
internal static class GameAccess
{
	// ---- Player ----
	public static readonly AccessTools.FieldRef<Player, Player.Mode> PlayerMode =
		AccessTools.FieldRefAccess<Player, Player.Mode>("mode");

	public static readonly AccessTools.FieldRef<Player, SubRoot> PlayerLastValidSub =
		AccessTools.FieldRefAccess<Player, SubRoot>("lastValidSub");

	public static readonly AccessTools.FieldRef<Player, EscapePod> PlayerLastEscapePod =
		AccessTools.FieldRefAccess<Player, EscapePod>("lastEscapePod");

	private static readonly MethodInfo CheckSubValidMethod =
		AccessTools.Method(typeof(Player), "CheckSubValid", new[] { typeof(SubRoot) });

	public static bool CheckSubValid(Player player, SubRoot sub)
	{
		if (player == null || sub == null || CheckSubValidMethod == null)
		{
			return false;
		}

		try
		{
			return (bool)CheckSubValidMethod.Invoke(player, new object[] { sub });
		}
		catch
		{
			// Treat a failed validity check as "not safe to respawn at".
			return false;
		}
	}

	// ---- uGUI_Pings ----
	public static readonly AccessTools.FieldRef<uGUI_Pings, PrefabPool<uGUI_Ping>> PingsPool =
		AccessTools.FieldRefAccess<uGUI_Pings, PrefabPool<uGUI_Ping>>("poolPings");

	public static readonly AccessTools.FieldRef<uGUI_Pings, Dictionary<string, uGUI_Ping>> Pings =
		AccessTools.FieldRefAccess<uGUI_Pings, Dictionary<string, uGUI_Ping>>("pings");

	// ---- uGUI_Ping ----
	public static readonly AccessTools.FieldRef<uGUI_Ping, Color> PingIconColor =
		AccessTools.FieldRefAccess<uGUI_Ping, Color>("_iconColor");
}
