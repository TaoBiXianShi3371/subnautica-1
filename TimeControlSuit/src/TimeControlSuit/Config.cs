using Nautilus.Json;
using Nautilus.Options.Attributes;
using UnityEngine;

namespace TimeControlSuit;

[Menu("Time Control Suit")]
public class Config : ConfigFile
{
	[Keybind("Shield Suit Key", Tooltip = "Press this key while you have a Time Suit equipped to activate it")]
	public KeyCode TimeSuitKey = KeyCode.F;

	public float drainRate = 2f;
}
