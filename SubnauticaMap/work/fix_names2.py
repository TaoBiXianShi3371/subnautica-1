import pathlib

root = pathlib.Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1/SubnauticaMap/src/SubnauticaMap/SubnauticaMap")

edits = {
    "Controller.cs": [
        ("val2.module.eventCamera, ref val3)", "val2.module.eventCamera, out val3)"),
    ],
    "Map.cs": [
        ("""		Color32 val = default(Color32);
		val._002Ector((byte)inColor[0], (byte)inColor[1], (byte)inColor[2], byte.MaxValue);""",
         """		Color32 val = new Color32((byte)inColor[0], (byte)inColor[1], (byte)inColor[2], byte.MaxValue);"""),
        ("Color32.op_Implicit(val)", "val"),
    ],
    "Mod.cs": [
        ("Logger.Write(\"Found Nitrox\");", "base.Logger.LogInfo(\"Found Nitrox\");"),
        ("Logger.Write(\"Patched\");", "base.Logger.LogInfo(\"Patched\");"),
    ],
    "Options.cs": [
        ("if ((((int)val != 0) ?", "if ((val != null ?"),
    ],
    "PingMapIcon.cs": [
        ("GetValue(ping.pingType - 1)", "GetValue((int)ping.pingType - 1)"),
        ("SpriteManager.Get((Group)6, name, (Sprite)null)", "SpriteManager.Get(SpriteManager.Group.Pings, name, null)"),
    ],
    "Storage.cs": [
        ("LoadOperation val = userStorage.LoadFilesAsync", "UserStorageUtils.LoadOperation val = userStorage.LoadFilesAsync"),
        ("SaveOperation saveOp = userStorage.SaveFilesAsync", "UserStorageUtils.SaveOperation saveOp = userStorage.SaveFilesAsync"),
    ],
}

for name, reps in edits.items():
    p = root / name
    s = p.read_text(encoding="utf-8")
    for a, b in reps:
        if a not in s:
            print(f"MISS [{name}]: {a.splitlines()[0][:60]}")
        s = s.replace(a, b)
    p.write_text(s, encoding="utf-8")
print("done")
