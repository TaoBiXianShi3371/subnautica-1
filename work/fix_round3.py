"""Round 3: remove DLR dependency from the F2 / PDA initialization path.

The game's Mono runtime lacks a complete DLR (Microsoft.CSharp + System.Dynamic).
Even with both facades shipped, dynamic conversions inside Player.Awake/Update and
PDAData.Initialize break those critical paths. Keep the dynamic API for the many
other call sites, but add object-based Raw/Typed helpers and use them on the
hot path.
"""
import shutil
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")
SRC = ROOT / "src"
INJECT = ROOT / "work" / "inject"

HELPERS = '''
    public static dynamic Get(object target, string name) => GetRaw(target, name);

    public static dynamic Invoke(object target, string name, params object[] args)
        => InvokeRaw(target, name, args);

    public static T GetAs<T>(object target, string name)
    {
        object value = GetRaw(target, name);
        return value is T typed ? typed : default(T);
    }

    public static T InvokeTyped<T>(object target, string name, params object[] args)
    {
        object value = InvokeRaw(target, name, args);
        return value is T typed ? typed : default(T);
    }
'''


def patch_legacy(path):
    text = path.read_text(encoding="utf-8", errors="replace")
    text = text.replace("    public static dynamic Get(object target, string name)\n",
                        "    public static object GetRaw(object target, string name)\n")
    text = text.replace("    public static dynamic Invoke(object target, string name, params object[] args)\n",
                        "    public static object InvokeRaw(object target, string name, params object[] args)\n")
    if "public static T GetAs<T>" not in text:
        marker = "    public static object TypeOf(string name)"
        text = text.replace(marker, HELPERS + "\n" + marker)
    path.write_text(text, encoding="utf-8")
    print("  patched FcsLegacy:", path.relative_to(ROOT))


ENCYCLOPEDIA_OLD = '''                        FcsLegacy.Get(typeof(PDAEncyclopedia), "mapping").Add(data.Key, new PDAEncyclopedia.EntryData
                        {
                            audio = fModAsset,
                            image = FCSAssetBundlesService.PublicAPI.GetEncyclopediaTexture2D(entryData.ImageName,FCSAssetBundlesService.PublicAPI.GetBundleByModID(entryData.ModPackID)),
                            key = data.Key,
                            nodes = FcsLegacy.Invoke(typeof(PDAEncyclopedia), "ParsePath", entryData.Path),
                            path = entryData.Path,
#if SUBNAUTICA
                                                        
#endif
                            unlocked = entryData.Unlocked
                        });'''
ENCYCLOPEDIA_NEW = '''                        var mapping = FcsLegacy.GetAs<System.Collections.IDictionary>(
                            typeof(PDAEncyclopedia), "mapping");
                        if (mapping != null)
                        {
                            mapping.Add(data.Key, new PDAEncyclopedia.EntryData
                            {
                                audio = fModAsset,
                                image = FCSAssetBundlesService.PublicAPI.GetEncyclopediaTexture2D(entryData.ImageName, FCSAssetBundlesService.PublicAPI.GetBundleByModID(entryData.ModPackID)),
                                key = data.Key,
                                nodes = FcsLegacy.InvokeTyped<string[]>(typeof(PDAEncyclopedia), "ParsePath", entryData.Path),
                                path = entryData.Path,
                                unlocked = entryData.Unlocked
                            });
                        }'''


def replace(path, old, new, label):
    text = path.read_text(encoding="utf-8", errors="replace")
    if old in text:
        path.write_text(text.replace(old, new), encoding="utf-8")
        print("  patched", label)
    elif new in text:
        print("  already patched", label)
    else:
        print("  NOT FOUND", label)


def main():
    for target in (SRC / "FCS_AlterraHub" / "Compat" / "FcsLegacy.cs",
                   INJECT / "FCS_AlterraHub" / "Compat" / "FcsLegacy.cs"):
        if target.exists():
            patch_legacy(target)

    service = SRC / "FCS_AlterraHub" / "Registration" / "FCSAlterraHubService.cs"
    replace(service, ENCYCLOPEDIA_OLD, ENCYCLOPEDIA_NEW, "RegisterEncyclopediaEntries")

    player = SRC / "FCS_AlterraHub" / "Patches" / "PlayerPatch.cs"
    text = player.read_text(encoding="utf-8", errors="replace")
    text = text.replace(
        'FCSPDA.AudioTrack.setVolume(FcsLegacy.Get(FcsLegacy.TypeOf("SoundSystem"), "voiceVolume"));',
        'FCSPDA.AudioTrack.setVolume(FcsLegacy.GetAs<float>(FcsLegacy.TypeOf("SoundSystem"), "voiceVolume"));')
    text = text.replace(
        '''            dynamic spawn = FcsLegacy.Get(player, "pdaSpawn");
            GameObject spawned = (spawn is FcsLegacy.FcsMissing)
                ? null : (FcsLegacy.Get(spawn, "spawnedObj") as GameObject);''',
        '''            object spawn = FcsLegacy.GetRaw(player, "pdaSpawn");
            GameObject spawned = (spawn is FcsLegacy.FcsMissing || spawn == null)
                ? null : FcsLegacy.GetAs<GameObject>(spawn, "spawnedObj");''')
    player.write_text(text, encoding="utf-8")
    print("  patched PlayerPatch dynamic sites")


if __name__ == "__main__":
    main()
