using Nautilus.Json;
using Nautilus.Options.Attributes;
using UnityEngine;

namespace SonarChip;

[Menu("Sonar Chip")]
public class Config : ConfigFile
{
	[Keybind("Sonar Key", Tooltip = "Press this key while you have a Sonar Chip equipped to let out a sonar ping")]
	public KeyCode ControlKey = KeyCode.J;
}
