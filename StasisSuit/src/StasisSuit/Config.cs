using Nautilus.Json;
using Nautilus.Options.Attributes;
using UnityEngine;

namespace StasisSuit;

[Menu("Stasis Suit")]
public class Config : ConfigFile
{
	[Keybind("Stasis Suit Key", Tooltip = "Press this key while you have a Stasis Suit equipped to use it")]
	public KeyCode StasisSuitKey = KeyCode.F;
}
