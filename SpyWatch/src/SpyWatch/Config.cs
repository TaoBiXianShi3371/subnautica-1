using Nautilus.Json;
using Nautilus.Options.Attributes;
using UnityEngine;

namespace SpyWatch;

[Menu("SpyWatch")]
public class Config : ConfigFile
{
    [Keybind("Spy Watch Key", Tooltip = "Press this key while you have a Spy Watch equipped to toggle it")]
    public KeyCode SpyWatchKey = KeyCode.Z;
}
