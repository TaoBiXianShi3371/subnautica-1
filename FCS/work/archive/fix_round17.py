"""Round 17: subtle glass, single selection dot, depot room check across
managers, and in-game drone port renaming.

Idempotent: each step checks a marker before patching.
"""
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")
HUB = ROOT / "src/FCS_AlterraHub"
DIALOGS = HUB / "Mods/FCSPDA/Mono/Dialogs"
COMPAT = HUB / "Compat"
INJECT = ROOT / "work/inject/FCS_AlterraHub/Compat"
TRANSLATIONS = ROOT / "work/fcs_translations.py"
RELEASE_CFG = ROOT / "work/fcs_release/FCS_AlterraHub/Configurations/visual-tuning.json"
GAME_CFG = Path(r"D:/game/steam/steamapps/common/Subnautica/BepInEx/plugins/FCS_AlterraHub/Configurations/visual-tuning.json")


def patch(path, old, new, label):
    if not path.exists():
        print("  MISSING", path)
        return False
    text = path.read_text(encoding="utf-8")
    if new.strip() and new.strip() in text:
        print("  already applied:", label)
        return False
    if old not in text:
        print("  PATTERN MISS:", label)
        return False
    path.write_text(text.replace(old, new, 1), encoding="utf-8")
    print("  patched:", label)
    return True


# ---------------------------------------------------------------- 1. dictionary
R17 = {
    "Rename Drone Port": "重命名无人机停机坪",
    "Save": "保存",
    "Move closer to rename": "靠近一些才能重命名",
}


def dictionary():
    text = TRANSLATIONS.read_text(encoding="utf-8")
    if "R17_RENAME" not in text:
        lines = ["\n\n# Round 17: in-game drone port renaming.\n", "R17_RENAME = {\n"]
        for key, value in R17.items():
            lines.append("    %r: %r,\n" % (key, value))
        lines.append("}\nEXTRA.update(R17_RENAME)\n")
        TRANSLATIONS.write_text(text + "".join(lines), encoding="utf-8")
        print("  patched: round-17 translations")
    else:
        print("  already applied: round-17 translations")


# ---------------------------------------------------------------- 2. subtle glass
def glass():
    p = HUB / "Helpers/MaterialHelpers.cs"
    old = """                        // mode 1: clean low-reflection transparent material
                        Material fallback = CreateFallbackGlass();"""
    new = """                        // mode 1: clean low-reflection transparent material
                        // mode 4: subtle glass (very light tint + faint gloss)
                        Material fallback = CreateFallbackGlass(mode >= 4);"""
    patch(p, old, new, "glass: pass subtle flag")

    old2 = """        private static Material CreateFallbackGlass()
        {
            if (_fallbackGlass != null) return _fallbackGlass;
            // Standard on this Unity build still produces a bright mirror-like
            // panel under the flashlight; an unlit transparent shader has no
            // specular response at all and is the safest fallback.
            Shader shader = Shader.Find("Unlit/Transparent")
                            ?? Shader.Find("Unlit/Transparent Cutout")
                            ?? Shader.Find("Standard")
                            ?? Shader.Find("MarmosetUBER");
            if (shader == null) return null;
            try
            {
                var mat = new Material(shader);
                Color tint = new Color(0.62f, 0.82f, 0.90f, 0.12f);
                if (mat.HasProperty("_Color")) mat.color = tint;
                mat.SetOverrideTag("RenderType", "Transparent");
                if (mat.HasProperty("_Mode")) mat.SetFloat("_Mode", 3f);
                if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", 0f);
                if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", 0f);
                if (mat.HasProperty("_SpecularHighlights")) mat.SetFloat("_SpecularHighlights", 0f);
                if (mat.HasProperty("_Shininess")) mat.SetFloat("_Shininess", 0f);
                if (mat.HasProperty("_SpecInt")) mat.SetFloat("_SpecInt", 0f);
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.DisableKeyword("_ALPHATEST_ON");
                mat.DisableKeyword("_ALPHABLEND_ON");
                mat.EnableKeyword("_ALPHAPREMULTIPLY_ON");
                mat.renderQueue = 3000;
                _fallbackGlass = mat;
                return mat;"""
    new2 = """        private static Material _fallbackGlassSubtle;

        private static Material CreateFallbackGlass(bool subtle = false)
        {
            if (subtle && _fallbackGlassSubtle != null) return _fallbackGlassSubtle;
            if (!subtle && _fallbackGlass != null) return _fallbackGlass;
            // Subtle mode keeps a faint lit surface (light tint + a little
            // gloss) so the window still reads as glass; clean mode uses an
            // unlit shader because the flashlight used to blow out Standard.
            Shader shader = subtle
                ? (Shader.Find("Standard") ?? Shader.Find("MarmosetUBER"))
                : (Shader.Find("Unlit/Transparent")
                   ?? Shader.Find("Unlit/Transparent Cutout")
                   ?? Shader.Find("Standard"));
            if (shader == null) return null;
            try
            {
                var mat = new Material(shader);
                Color tint = subtle
                    ? new Color(0.58f, 0.76f, 0.84f, 0.24f)
                    : new Color(0.62f, 0.82f, 0.90f, 0.12f);
                if (mat.HasProperty("_Color")) mat.color = tint;
                mat.SetOverrideTag("RenderType", "Transparent");
                if (mat.HasProperty("_Mode")) mat.SetFloat("_Mode", 3f);
                if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", subtle ? 0.32f : 0f);
                if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", 0f);
                if (mat.HasProperty("_SpecularHighlights")) mat.SetFloat("_SpecularHighlights", subtle ? 1f : 0f);
                if (mat.HasProperty("_Shininess")) mat.SetFloat("_Shininess", subtle ? 2f : 0f);
                if (mat.HasProperty("_SpecInt")) mat.SetFloat("_SpecInt", subtle ? 0.35f : 0f);
                if (mat.HasProperty("_Fresnel")) mat.SetFloat("_Fresnel", subtle ? 0.35f : 0f);
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.DisableKeyword("_ALPHATEST_ON");
                mat.EnableKeyword("_ALPHABLEND_ON");
                mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
                mat.renderQueue = 3000;
                if (subtle) _fallbackGlassSubtle = mat;
                else _fallbackGlass = mat;
                return mat;"""
    patch(p, old2, new2, "glass: subtle material variant")

    for cfg in (RELEASE_CFG, GAME_CFG):
        if not cfg.exists():
            continue
        text = cfg.read_text(encoding="utf-8")
        text = text.replace('"GlassFixMode": 2.0', '"GlassFixMode": 4.0')
        if "4=轻微玻璃质感" not in text:
            text = text.replace(
                "GlassFixMode: 0=保留原材质, 1=低反射透明, 2=隐藏玻璃网格(默认), 3=隐藏整个玻璃物体。",
                "GlassFixMode: 0=保留原材质, 1=低反射透明, 2=隐藏玻璃网格, 3=隐藏整个玻璃物体, 4=轻微玻璃质感(默认)。")
        cfg.write_text(text, encoding="utf-8")
        print("  updated glass mode in", cfg.parent.parent.name)

    tuning = COMPAT / "FcsVisualTuning.cs"
    text = tuning.read_text(encoding="utf-8")
    if "= 2;" in text and "GlassFixMode" in text:
        text = text.replace("public static int GlassFixMode { get; private set; } = 2;",
                            "public static int GlassFixMode { get; private set; } = 4;")
        text = text.replace('GlassFixMode = (int)num("GlassFixMode", 2f);',
                            'GlassFixMode = (int)num("GlassFixMode", 4f);')
        tuning.write_text(text, encoding="utf-8")
        (INJECT / "FcsVisualTuning.cs").write_text(text, encoding="utf-8")
        print("  updated FcsVisualTuning default to 4")


# ---------------------------------------------------------------- 3. selection dot
def dot():
    p = DIALOGS / "AlterraHubDepotItemController.cs"
    old = """        private Text _label;
        private int _index = -1;"""
    new = """        private Text _label;
        private Image _dot;
        private int _index = -1;"""
    patch(p, old, new, "row stores selection dot")

    old2 = """                ApplySelectionTint(false);
                QuickLogger.Info("[FCS] Destination row " + index + ": toggle=" + (_toggle != null)"""
    new2 = """                _dot = FindSelectionDot();
                QuickLogger.Info("[FCS] Destination row " + index + " dot=" +
                    (_dot != null ? _dot.gameObject.name : "none"));
                ApplySelectionTint(false);
                QuickLogger.Info("[FCS] Destination row " + index + ": toggle=" + (_toggle != null)"""
    patch(p, old2, new2, "row finds selection dot")

    old3 = """        private void ApplySelectionTint(bool selected)
        {
            if (_label == null) return;
            _label.color = selected
                ? new Color(0.35f, 1f, 1f, 1f)
                : new Color(1f, 1f, 1f, 1f);
        }"""
    new3 = """        private Image FindSelectionDot()
        {
            // The blue dot in the bundle prefab is a plain Image, not the
            // Toggle's checkmark, so it never followed isOn. Find it by name
            // and tint it manually.
            foreach (var image in gameObject.GetComponentsInChildren<Image>(true))
            {
                string name = image.gameObject.name.ToLowerInvariant();
                if (name.Contains("check") || name.Contains("dot") || name.Contains("mark"))
                    return image;
            }
            if (_toggle != null)
            {
                var graphic = _toggle.graphic as Image;
                if (graphic != null) return graphic;
            }
            return null;
        }

        private void ApplySelectionTint(bool selected)
        {
            if (_label != null)
            {
                _label.color = selected
                    ? new Color(0.35f, 1f, 1f, 1f)
                    : new Color(1f, 1f, 1f, 1f);
            }
            if (_dot != null)
            {
                _dot.color = selected
                    ? new Color(0.05f, 0.55f, 1f, 1f)
                    : new Color(1f, 1f, 1f, 1f);
            }
        }"""
    patch(p, old3, new3, "tint selection dot")


# ---------------------------------------------------------------- 4. depot room across managers
def room():
    p = HUB / "Mods/AlterraHubFabricatorBuilding/Mono/DroneSystem/AlterraDronePortController.cs"
    old = """        public bool HasRoomFor(List<Vector2int> sizes)
        {
            var devices = Manager.GetDevices(Mod.AlterraHubDepotTabID);

            //var totalsizeReq = sizes.Sum(x => x.x) + sizes.Sum(x => x.y);

            int total = 0;

            foreach (FcsDevice fcsDevice in devices)
            {
                if(fcsDevice == null || fcsDevice is not AlterraHubDepotController device) continue;
                total += device.GetFreeSlotsCount();
            }

            return total >= sizes.Count;
        }"""
    new = """        public bool HasRoomFor(List<Vector2int> sizes)
        {
            int total = CountDepotSlots();
            if (total == 0)
            {
                // The port and the depot can sit under different managers
                // (freestanding port vs. base-attached depot), which used to
                // report DepotFull even with an empty depot on the same base.
                try
                {
                    foreach (var pair in FCSAlterraHubService.PublicAPI
                                 .GetRegisteredDevicesOfId(Mod.AlterraHubDepotTabID))
                    {
                        if (pair.Value is AlterraHubDepotController device)
                            total += device.GetFreeSlotsCount();
                    }
                }
                catch (System.Exception ex)
                {
                    QuickLogger.Debug("Global depot lookup failed: " + ex.Message);
                }
            }
            QuickLogger.Info("[FCS] Depot room check: free=" + total + ", needed=" + sizes.Count);
            return total >= sizes.Count;
        }

        private int CountDepotSlots()
        {
            int total = 0;
            try
            {
                if (Manager == null) return 0;
                foreach (FcsDevice fcsDevice in Manager.GetDevices(Mod.AlterraHubDepotTabID))
                {
                    if (fcsDevice is AlterraHubDepotController device)
                        total += device.GetFreeSlotsCount();
                }
            }
            catch (System.Exception ex)
            {
                QuickLogger.Debug("Local depot lookup failed: " + ex.Message);
            }
            return total;
        }"""
    patch(p, old, new, "HasRoomFor global depot fallback")


# ---------------------------------------------------------------- 5. in-game rename
def rename():
    p = COMPAT / "FcsPortNames.cs"
    old = """    public static string Get(string unitId)"""
    new = """    public static void Set(string unitId, string name)
    {
        if (string.IsNullOrEmpty(unitId) || string.IsNullOrWhiteSpace(name)) return;
        if (_names == null) Load();
        _names[unitId] = name.Trim();
        Save(unitId, name.Trim());
    }

    private static void Save(string unitId, string name)
    {
        try
        {
            string path = System.IO.Path.Combine(
                FCS_AlterraHub.Configuration.Mod.GetModDirectory(), "Configurations", "port-names.json");
            Newtonsoft.Json.Linq.JObject root;
            if (System.IO.File.Exists(path))
                root = Newtonsoft.Json.Linq.JObject.Parse(System.IO.File.ReadAllText(path));
            else
                root = new Newtonsoft.Json.Linq.JObject();
            if (root["_readme"] == null)
                root["_readme"] = "Drone port names: key = UnitID shown in the destination list, value = display name.";
            root[unitId] = name;
            System.IO.File.WriteAllText(path, root.ToString());
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[FCS] port-names.json write failed: " + ex.Message);
        }
    }

    public static string Get(string unitId)"""
    patch(p, old, new, "FcsPortNames.Set")

    port = HUB / "Mods/AlterraHubFabricatorBuilding/Mono/DroneSystem/AlterraDronePortController.cs"
    old2 = """        public void OnHandClick(GUIHand hand)
        {
            
        }"""
    new2 = """        public void OnHandClick(GUIHand hand)
        {
            if (!IsInitialized || !IsConstructed) return;
            var player = Player.main;
            if (player == null) return;

            // Only within 2 m and while aiming at the pad; the game already
            // guarantees the crosshair points at this collider.
            if ((player.transform.position - transform.position).magnitude > 2f) return;

            if (uGUI.main == null || uGUI.main.userInput == null) return;
            string current = FcsPortNames.Get(UnitID) ?? string.Empty;
            uGUI.main.userInput.RequestString(
                FcsLocalization.Localize("Rename Drone Port"),
                FcsLocalization.Localize("Save"),
                current, 24, OnPortRenamed);
        }

        private void OnPortRenamed(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return;
            FcsPortNames.Set(UnitID, text);
            QuickLogger.Info("[FCS] Drone port renamed: " + UnitID + " -> " + text.Trim());
        }"""
    patch(port, old2, new2, "in-game rename on hand click")


def main():
    dictionary()
    glass()
    dot()
    room()
    rename()
    for name in ("FcsPortNames.cs", "FcsVisualTuning.cs"):
        s = COMPAT / name
        if s.exists():
            (INJECT / name).write_text(s.read_text(encoding="utf-8"), encoding="utf-8")
    print("round 17 patches applied")


if __name__ == "__main__":
    main()
