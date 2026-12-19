using Nautilus.Json;
using Nautilus.Options.Attributes;
using UnityEngine;

namespace WarpChip;

[Menu("Warp Chip")]
public class Config : ConfigFile
{
	[Keybind("Warp Key", Tooltip = "Press this key while you have a warp chip equipped to warp forward slightly")]
	public KeyCode ControlKey = KeyCode.J;

	[Toggle("Can Teleport To Lifepod", Tooltip = "Whether the chip can warp you to your lifepod if it can't find a valid base to warp to")]
	public bool CanTeleportToLifepod;

	[Toggle("Teleport To Main Lifepod", Tooltip = "By default, can only teleport to lifepod if you have already entered it this play session. If this config is true, you teleport to it regardless")]
	public bool TeleportToLifepodOnOldSave;

	// The four fields below have no Nautilus option attribute, so they are only editable by hand in
	// BepInEx/config/WarpChip/config.json (they are still serialized/deserialized by ConfigFile).
	public int MaxDistanceToTeleportToLifepod;

	public int DefaultWarpDistanceOutside = 15;

	public int DefaultWarpDistanceInside = 10;

	public float DefaultWarpCooldown = 5f;
}
