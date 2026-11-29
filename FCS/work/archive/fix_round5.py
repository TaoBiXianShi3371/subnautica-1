"""Round 5: FCSDataBox prefab resolution + real custom PingType (station beacon)."""
import shutil
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")
SRC = ROOT / "src" / "FCS_AlterraHub" / "Compat"
INJECT = ROOT / "work" / "inject" / "FCS_AlterraHub" / "Compat"

PING_OLD = '''    public static class PingHandler
    {
        /// <summary>
        /// Nautilus has no direct ping-type builder. The sprite is still registered
        /// so the icon appears, while the enum value falls back to a harmless default.
        /// </summary>
        public static PingType RegisterNewPingType(string id, Sprite sprite)
        {
            try
            {
                Nautilus.Handlers.SpriteHandler.RegisterSprite(SpriteManager.Group.Pings, id, sprite);
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogWarning("[FCS] Ping sprite failed (" + id + "): " + ex.Message);
            }
            return PingType.None;
        }
    }'''
PING_NEW = '''    public static class PingHandler
    {
        /// <summary>
        /// Create a real custom PingType through Nautilus so the Alterra Hub
        /// station beacon is actually available in the ping manager.
        /// </summary>
        public static PingType RegisterNewPingType(string id, Sprite sprite)
        {
            try
            {
                var builder = Nautilus.Handlers.EnumHandler.AddEntry<PingType>(
                    id, Assembly.GetExecutingAssembly());
                if (builder == null) return PingType.None;
                if (sprite != null)
                {
                    try { builder.WithIcon(sprite); }
                    catch (Exception ex)
                    {
                        UnityEngine.Debug.LogWarning("[FCS] Ping icon failed (" + id + "): " + ex.Message);
                    }
                }
                PingType result = builder;
                return result;
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogWarning("[FCS] Ping type registration failed (" + id + "): " + ex.Message);
                return PingType.None;
            }
        }
    }'''

COMPAT_OLD = '''    public static GameObject GetPrefabForTechType(TechType techType, bool verbose = false)
    {
        try
        {
            string classId = CraftData.GetClassIdForTechType(techType);
            if (string.IsNullOrEmpty(classId)) return null;

            object request = UWE.PrefabDatabase.GetPrefabAsync(classId);
            if (request == null) return null;
            var method = request.GetType().GetMethod("TryGetPrefab");
            if (method == null) return null;
            object[] args = { null };
            bool ok = (bool)method.Invoke(request, args);
            return ok ? args[0] as GameObject : null;
        }
        catch
        {
            return null;
        }
    }'''
COMPAT_NEW = '''    public static GameObject GetPrefabForTechType(TechType techType, bool verbose = false)
    {
        GameObject registered = FcsPrefabRegistry.Create(techType);
        if (registered != null) return registered;

        try
        {
            string classId = CraftData.GetClassIdForTechType(techType);
            if (!string.IsNullOrEmpty(classId))
            {
                GameObject byClassId = FcsPrefabRegistry.Create(classId);
                if (byClassId != null) return byClassId;
            }
            if (string.IsNullOrEmpty(classId)) return null;

            object request = UWE.PrefabDatabase.GetPrefabAsync(classId);
            if (request == null) return null;
            var method = request.GetType().GetMethod("TryGetPrefab");
            if (method == null) return null;
            object[] args = { null };
            bool ok = (bool)method.Invoke(request, args);
            return ok ? args[0] as GameObject : null;
        }
        catch
        {
            return null;
        }
    }'''


def patch(path, old, new, label):
    text = path.read_text(encoding="utf-8", errors="replace")
    if old in text:
        path.write_text(text.replace(old, new), encoding="utf-8")
        print("  patched", label, "->", path.parent.name)
    elif new in text:
        print("  already patched", label)
    else:
        print("  NOT FOUND", label, "in", path.name)


def main():
    shutil.copy2(INJECT / "FcsPrefabRegistry.cs", SRC / "FcsPrefabRegistry.cs")

    for base in (SRC, INJECT):
        assets = base / "SmlAssets.cs"
        patch(assets,
              "                prefab.Register();\n",
              "                prefab.Register();\n"
              "                FcsPrefabRegistry.Register(ClassID, TechType, () => GetGameObject());\n",
              "Spawnable registration")
        patch(base / "SmlTypes.cs", COMPAT_OLD, COMPAT_NEW, "FCSCompat")
        patch(base / "SmlHandlers.cs", PING_OLD, PING_NEW, "PingHandler")


if __name__ == "__main__":
    main()
