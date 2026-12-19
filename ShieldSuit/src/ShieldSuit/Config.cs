using Nautilus.Json;
using Nautilus.Options.Attributes;
using UnityEngine;

namespace ShieldSuit;

[Menu("Shield Suit")]
public class Config : ConfigFile
{
	[Keybind("Shield Suit Key", Tooltip = "Press this key while you have a Shield Suit equipped to toggle it")]
	public KeyCode ShieldSuitKey = KeyCode.F;
}
