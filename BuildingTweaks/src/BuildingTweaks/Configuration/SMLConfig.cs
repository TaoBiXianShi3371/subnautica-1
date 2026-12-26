using Nautilus.Json;
using Nautilus.Options.Attributes;
using UnityEngine;

namespace BuildingTweaks.Configuration;

[Menu("BuildingTweaks")]
public class SMLConfig : ConfigFile
{
	[Toggle("AttachToTarget")]
	public bool AttachToTarget = false;

	[Toggle("FullOverride")]
	public bool FullOverride = false;

	[Keybind("Attach to Target Toggle Key")]
	public KeyCode AttachToTargetToggle = KeyCode.T;

	[Keybind("Full Override Toggle Key")]
	public KeyCode FullOverrideToggle = KeyCode.G;
}
