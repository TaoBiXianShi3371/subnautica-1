using Nautilus.Json;
using Nautilus.Options.Attributes;
using UnityEngine;

namespace MiniatureSuit;

[Menu("Miniature Suit")]
public class Config : ConfigFile
{
	[Keybind("Miniature Suit Key", Tooltip = "Press this key while you have a Miniature Suit equipped to use it")]
	public KeyCode MiniSuitKey = KeyCode.F;
}
