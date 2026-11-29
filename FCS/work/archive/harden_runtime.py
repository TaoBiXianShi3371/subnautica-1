"""Make plugin initialization resilient to removed Harmony targets and config paths."""
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")

HUB_OLD = 'var harmony = Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), "com.alterrahub.fcstudios");'
HUB_NEW = '''Harmony harmony;
            try
            {
                harmony = Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), "com.alterrahub.fcstudios");
            }
            catch (Exception ex)
            {
                QuickLogger.Error("Some Harmony patches could not be applied", ex);
                harmony = new Harmony("com.alterrahub.fcstudios");
            }'''

HOME_OLD = 'harmony.PatchAll(Assembly.GetExecutingAssembly());'
HOME_NEW = '''try { harmony.PatchAll(Assembly.GetExecutingAssembly()); }
            catch (Exception ex) { QuickLogger.Error("Some Harmony patches could not be applied", ex); }'''

CFG_OLD = '''            Assembly caller = Assembly.GetCallingAssembly() ?? Assembly.GetExecutingAssembly();
            JsonPath = Path.Combine(Path.GetDirectoryName(caller.Location), subfolder);
            Load();'''
CFG_NEW = '''            Assembly caller = Assembly.GetCallingAssembly() ?? Assembly.GetExecutingAssembly();
            JsonPath = Path.Combine(Path.GetDirectoryName(caller.Location), subfolder);
            if (!File.Exists(JsonFilePath))
            {
                try
                {
                    foreach (string dir in Directory.GetDirectories(BepInEx.Paths.PluginPath))
                    {
                        string candidate = Path.Combine(dir, subfolder, JsonFilename + ".json");
                        if (File.Exists(candidate))
                        {
                            JsonPath = Path.Combine(dir, subfolder);
                            break;
                        }
                    }
                }
                catch { }
            }
            Load();'''


def patch(path, old, new, label):
    for target in (ROOT / "src" / path, ROOT / "work" / "inject" / path):
        if not target.exists():
            continue
        text = target.read_text(encoding="utf-8", errors="replace")
        if old in text:
            target.write_text(text.replace(old, new), encoding="utf-8")
            print("patched", label, "->", target.relative_to(ROOT))
        elif new in text:
            print("already patched", label)
        else:
            print("NOT FOUND", label, "in", target.relative_to(ROOT))


def main():
    patch("FCS_AlterraHub/QPatch.cs", HUB_OLD, HUB_NEW, "Hub Harmony")
    patch("FCS_HomeSolutions/QPatch.cs", HOME_OLD, HOME_NEW, "Home Harmony")
    patch("FCS_AlterraHub/Compat/SmlTypes.cs", CFG_OLD, CFG_NEW, "ConfigFile fallback")


if __name__ == "__main__":
    main()
