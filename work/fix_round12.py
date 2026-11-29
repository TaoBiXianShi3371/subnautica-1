"""Round 12: storefront visibility, destination list, full screenshot localization,
glass rendering, and optional world-space sign overlays.

Idempotent: every step checks a marker before patching, so a replay from clean
sources produces the same result.
"""
import json
import re
import shutil
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")
HUB = ROOT / "src/FCS_AlterraHub"
HOME = ROOT / "src/FCS_HomeSolutions"
COMPAT = HUB / "Compat"
INJECT = ROOT / "work/inject/FCS_AlterraHub/Compat"
RELEASE_CFG = ROOT / "work/fcs_release/FCS_AlterraHub/Configurations/visual-tuning.json"
GAME_CFG = Path(r"D:/game/steam/steamapps/common/Subnautica/BepInEx/plugins/FCS_AlterraHub/Configurations/visual-tuning.json")
TRANSLATIONS = ROOT / "work/fcs_translations.py"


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
R12 = {
    # Checkout / cart / returns buttons baked into the PDA prefab.
    "PURCHASE": "购买",
    "PURCHASE & EXIT": "购买并退出",
    "BUY ALL": "全部购买",
    "TOTAL:": "总计：",
    "Returns": "退货",
    "RETURN": "退货",
    "RETURN ALL": "全部退货",
    "Select Destination": "选择目的地",
    "Destination:": "目的地：",
    "FCS_AlterraHub": "FCS 阿尔特拉中心",
    # World-space door signs (text is art-baked; these keys are also used by
    # the optional runtime overlay).
    "STAFF LOUNGE": "员工休息室",
    "GENERATOR ROOM": "发电机房",
    "FABRICATOR ROOM": "制造室",
    # Destination list rows.
    "Name:": "名称：",
    "Status:": "状态：",
    "Name: {0}\nStatus: {1}": "名称：{0}\n状态：{1}",
    "Full": "已满",
    "Empty": "空",
    "PICK AVAILABLE": "可领取",
    "EMPTY": "空",
    "Ready": "就绪",
    "Depot Not Built At Base": "本基地尚未建造提货站",
    "AlterraHub Depot": "AlterraHub 提货站",
    "AlterraHub Drone Port": "AlterraHub 无人机停机坪",
    # Item tooltip descriptions shown in the store and encyclopedia.
    "Turns your ores into credits to use at the Alterra Hub. The Ore Consumer is always very hungry; keep it well fed.":
        "将矿石兑换为可在 Alterra Hub 使用的积分。矿石消耗机总是很饿，请记得持续投喂。",
    "Turns your ores into credits to use at the Alterra Hub. The Ore Consumer is always very hungry: keep it well fed.":
        "将矿石兑换为可在 Alterra Hub 使用的积分。矿石消耗机总是很饿，请记得持续投喂。",
    "Energy source for away-from-base Quantum Teleportation via the FCStudios PDA. Holds enough energy for 2 personal or 1 vehicle Teleport.":
        "通过 FCStudios PDA 进行基地外量子传送的能源。所储能量足够进行 2 次个人传送或 1 次载具传送。",
    "Change the color of Primary and Secondary surfaces, and LED lights (requires Paint Can). Only suitable for Alterra FCStudios products.":
        "更改主色与副色表面以及 LED 灯的颜色（需要油漆罐）。仅适用于 Alterra FCStudios 产品。",
    "This card lets you access your Alterra Account. You must have this card with you to make Alterra Hub purchases.":
        "使用此卡访问您的 Alterra 账户。进行 Alterra Hub 购物时必须随身携带此卡。",
    "Plug into your Paint Tool to color FCStudios Appliances, Furniture, Machines, and LED Lights":
        "装入喷漆工具，为 FCStudios 家电、家具、机器与 LED 灯上色。",
    "Receives Transport Drones to transfer items to and from the AlterraHub Depot.":
        "接收无人运输机，在 AlterraHub 仓库之间运送物品。",
    "Holds delivered AlterraHub Orders for pickup.":
        "存放已送达的 AlterraHub 订单，供您领取。",
}


def dictionary():
    text = TRANSLATIONS.read_text(encoding="utf-8")
    if "R12_SCREENSHOTS" not in text:
        lines = ["\n\n# Round 12: storefront labels, destination rows, door signs and item\n",
                 "# descriptions reported in the tester's screenshots.\n",
                 "R12_SCREENSHOTS = {\n"]
        for key, value in R12.items():
            lines.append("    %r: %r,\n" % (key, value))
        lines.append("}\nEXTRA.update(R12_SCREENSHOTS)\n")
        # A few legacy keys carried stray whitespace, which silently broke
        # exact dictionary lookups at runtime.
        lines.append("\n# Normalize keys: exact lookups must not depend on stray whitespace.\n")
        lines.append("for _k in list(EXTRA):\n")
        lines.append("    _clean = _k.strip()\n")
        lines.append("    if _clean and _clean != _k:\n")
        lines.append("        EXTRA[_clean] = EXTRA.pop(_k)\n")
        TRANSLATIONS.write_text(text + "".join(lines), encoding="utf-8")
        print("  patched: 12th-round translations + key normalization")
    else:
        print("  already applied: 12th-round translations")


# ---------------------------------------------------------------- 2. localization helper
def localization():
    path = COMPAT / "FcsLocalization.cs"
    old = """    /// <summary>Localizes a format template and then applies string.Format.</summary>
    public static string LocalizeFormat(string english, params object[] args)
"""
    new = """    /// <summary>
    /// Replaces English phrases embedded inside a larger (possibly rich-text)
    /// string. TooltipFactory wraps captions in color tags, so an exact lookup
    /// on the whole string would fail while the plain English sentence inside
    /// it can still be translated. Only phrase-like keys are considered, which
    /// keeps short words such as "OK" from corrupting other text.
    /// </summary>
    private static List<KeyValuePair<string, string>> _embeddedPhrases;

    public static string LocalizeEmbedded(string text)
    {
        if (string.IsNullOrEmpty(text)) return text;
        if (_embeddedPhrases == null)
        {
            _embeddedPhrases = new List<KeyValuePair<string, string>>();
            if (AllLanguages.TryGetValue(CurrentLanguageName, out var lines))
            {
                foreach (var pair in lines)
                {
                    if (pair.Key.Length < 12 || pair.Key.IndexOf(' ') < 0) continue;
                    if (string.Equals(pair.Key, pair.Value, StringComparison.Ordinal)) continue;
                    _embeddedPhrases.Add(pair);
                }
                _embeddedPhrases.Sort((a, b) => b.Key.Length.CompareTo(a.Key.Length));
            }
        }
        foreach (var pair in _embeddedPhrases)
        {
            if (text.IndexOf(pair.Key, StringComparison.OrdinalIgnoreCase) < 0) continue;
            text = ReplaceIgnoreCase(text, pair.Key, pair.Value);
        }
        return text;
    }

    private static string ReplaceIgnoreCase(string source, string find, string replacement)
    {
        var sb = new System.Text.StringBuilder();
        int index = 0;
        while (index < source.Length)
        {
            int hit = source.IndexOf(find, index, StringComparison.OrdinalIgnoreCase);
            if (hit < 0) { sb.Append(source, index, source.Length - index); break; }
            sb.Append(source, index, hit - index);
            sb.Append(replacement);
            index = hit + find.Length;
        }
        return sb.ToString();
    }

    /// <summary>Localizes a format template and then applies string.Format.</summary>
    public static string LocalizeFormat(string english, params object[] args)
"""
    patch(path, old, new, "FcsLocalization.LocalizeEmbedded")


# ---------------------------------------------------------------- 3. storefront
def storefront():
    path = HUB / "Mods/FCSPDA/Mono/ScreenItems/StoreItem.cs"
    old = """        internal bool CheckIsUnlocked()
        {
            if (TechType == TechType.None) return false;
            bool isUnlocked = CrafterLogic.IsCraftRecipeUnlocked(TechType);
            QuickLogger.Debug($"Checking if {Language.main.Get(TechType)} is unlocked: {isUnlocked}");
            return isUnlocked;
        }"""
    new = """        internal bool CheckIsUnlocked()
        {
            if (TechType == TechType.None) return false;
            if (_forceUnlock) return true;
            // Nautilus-registered TechTypes are not present in CrafterLogic's
            // unlocked-recipe table on current game builds. Every entry in the
            // FCS catalogue is meant to be purchasable, so treat our own kits
            // as unlocked instead of hiding 50+ items from the store.
            try
            {
                if (FCS_AlterraHub.Registration.FCSAlterraHubService.PublicAPI
                    .GetRegisteredKits().ContainsKey(TechType)) return true;
            }
            catch (System.Exception ex)
            {
                QuickLogger.Debug("Store catalogue lookup failed: " + ex.Message);
            }
            bool isUnlocked = CrafterLogic.IsCraftRecipeUnlocked(TechType);
            QuickLogger.Debug($"Checking if {Language.main.Get(TechType)} is unlocked: {isUnlocked}");
            return isUnlocked;
        }"""
    patch(path, old, new, "StoreItem.CheckIsUnlocked (catalogue fallback)")

    old = """        private string ToolTipFormat(TechType techType,string objectName)
        {
            StringBuilder sb = new StringBuilder();
            FcsLegacy.Invoke(typeof(TooltipFactory), "WriteTitle", sb, objectName);
            FcsLegacy.Invoke(typeof(TooltipFactory), "WriteDescription", sb, Language.main.Get(TooltipFactory.techTypeTooltipStrings.Get(techType)));
            return sb.ToString();
        }"""
    new = """        private string ToolTipFormat(TechType techType,string objectName)
        {
            StringBuilder sb = new StringBuilder();
            string title = FcsLocalization.Localize(objectName ?? string.Empty);
            string description = string.Empty;
            try
            {
                string key = TooltipFactory.techTypeTooltipStrings.Get(techType);
                description = FcsLocalization.Localize(Language.main.Get(key));
            }
            catch (System.Exception ex)
            {
                QuickLogger.Debug("Tooltip description lookup failed: " + ex.Message);
            }
            FcsLegacy.Invoke(typeof(TooltipFactory), "WriteTitle", sb, title);
            FcsLegacy.Invoke(typeof(TooltipFactory), "WriteDescription", sb, description);
            // TooltipFactory adds rich-text tags; translate any remaining
            // English phrase inside the assembled caption as a final pass.
            return FcsLocalization.LocalizeEmbedded(sb.ToString());
        }"""
    patch(path, old, new, "StoreItem.ToolTipFormat localization")


# ---------------------------------------------------------------- 4. destinations
def destinations():
    path = HUB / "Mods/FCSPDA/Mono/Dialogs/AlterraHubDepotItemController.cs"
    old = """                if (depot?.Manager == null || toggleGroup == null || list == null) return false;


                Destination = depot;
                gameObject.FindChild("ItemName").GetComponent<Text>().text = $"Name: {depot.Manager.GetBaseName()}\\nStatus: {depot.GetStatus()}";
                _toggleGroup = toggleGroup;
                _toggle = gameObject.GetComponentInChildren<Toggle>();
                _toggle.group = toggleGroup;
                if (depot.IsFull)
                {
                    _toggle.enabled = false;
                    _toggle.isOn = false;
                }"""
    new = """                if (depot == null || toggleGroup == null || list == null) return false;

                Destination = depot;
                // Ports built outside a player base have no BaseManager. They
                // are still valid delivery targets, so fall back to a label.
                string baseName = depot.Manager != null
                    ? depot.Manager.GetBaseName()
                    : FcsLocalization.Localize("AlterraHub Drone Port");
                string status;
                try { status = depot.GetStatus(); }
                catch (System.Exception) { status = FcsLocalization.Localize("Ready"); }
                gameObject.FindChild("ItemName").GetComponent<Text>().text =
                    FcsLocalization.LocalizeFormat("Name: {0}\\nStatus: {1}", baseName, status);
                _toggleGroup = toggleGroup;
                _toggle = gameObject.GetComponentInChildren<Toggle>();
                _toggle.group = toggleGroup;
                bool isFull = false;
                try { isFull = depot.Manager != null && depot.IsFull; }
                catch (System.Exception) { isFull = false; }
                if (isFull)
                {
                    _toggle.enabled = false;
                    _toggle.isOn = false;
                }"""
    patch(path, old, new, "DepotItemController null-safe + localized")

    old2 = """        internal void Refresh()
        {
            gameObject.FindChild("ItemName").GetComponent<Text>().text = $"Name: {Destination.Manager.GetBaseName()}\\nStatus: {Destination.GetStatus()}";

        }"""
    new2 = """        internal void Refresh()
        {
            string baseName = Destination.Manager != null
                ? Destination.Manager.GetBaseName()
                : FcsLocalization.Localize("AlterraHub Drone Port");
            string status;
            try { status = Destination.GetStatus(); }
            catch (System.Exception) { status = FcsLocalization.Localize("Ready"); }
            gameObject.FindChild("ItemName").GetComponent<Text>().text =
                FcsLocalization.LocalizeFormat("Name: {0}\\nStatus: {1}", baseName, status);
        }"""
    patch(path, old2, new2, "DepotItemController.Refresh localized")

    dlg = HUB / "Mods/FCSPDA/Mono/Dialogs/DestinationDialogController.cs"
    dt = dlg.read_text(encoding="utf-8")
    if "using FCSCommon.Utilities;" not in dt:
        dt = dt.replace("using FCS_AlterraHub.Configuration;",
                        "using FCS_AlterraHub.Configuration;\nusing FCSCommon.Utilities;", 1)
        dlg.write_text(dt, encoding="utf-8")
    old3 = """            foreach (var fcsDevice in FCSAlterraHubService.PublicAPI.GetRegisteredDevicesOfId(Mod.DronePortPadHubNewTabID))
            {
                var depot = (AlterraDronePortController)fcsDevice.Value;
                if(!depot.IsOperational) continue;
                var depotPrefab = GameObject.Instantiate(Buildables.AlterraHub.AlterraHubDepotItemPrefab);
                var controller = depotPrefab.AddComponent<AlterraHubDepotItemController>();
                if (controller.Initialize(depot, _toggleGroup, _list))
                {
                    _toggles.Add(controller);
                }
                else
                {
                    Destroy(depotPrefab);
                }
            }
        }"""
    new3 = """            int candidates = 0;
            foreach (var fcsDevice in FCSAlterraHubService.PublicAPI.GetRegisteredDevicesOfId(Mod.DronePortPadHubNewTabID))
            {
                var depot = fcsDevice.Value as AlterraDronePortController;
                if (depot == null) continue;
                // IsOperational requires IsInitialized && IsConstructed; on a
                // restored save a port can be perfectly usable while one of
                // those flags is still false, which used to empty the list.
                if (depot.IsConstructed == false) continue;
                candidates++;
                var depotPrefab = GameObject.Instantiate(Buildables.AlterraHub.AlterraHubDepotItemPrefab);
                var controller = depotPrefab.AddComponent<AlterraHubDepotItemController>();
                if (controller.Initialize(depot, _toggleGroup, _list))
                {
                    _toggles.Add(controller);
                }
                else
                {
                    Destroy(depotPrefab);
                }
            }
            QuickLogger.Info("[FCS] Destinations: " + candidates
                + " usable port(s), " + _toggles.Count + " shown");
        }"""
    patch(dlg, old3, new3, "DestinationDialogController relaxed filter + diagnostics")

    checkout = HUB / "Mods/FCSPDA/Mono/Dialogs/CheckOutPopupDialogWindow.cs"
    old4 = """                _destinationText.text = $"Destination: {SelectedDestination?.Manager.GetBaseName()}";"""
    new4 = """                string name = SelectedDestination != null && SelectedDestination.Manager != null
                    ? SelectedDestination.Manager.GetBaseName()
                    : string.Empty;
                _destinationText.text = FcsLocalization.Localize("Destination:") + " " + name;"""
    patch(checkout, old4, new4, "Checkout destination caption localized")


# ---------------------------------------------------------------- 5. glass
def glass():
    path = HUB / "Helpers/MaterialHelpers.cs"
    old = """                    if (_glassMaterial == null)
                    {
                        int mode = FcsVisualTuning.GlassFixMode;
                        if (mode == 0) continue;                 // keep the bundle material
                        if (mode == 2)                          // hide glass mesh entirely
                        {
                            render.enabled = false;
                            continue;
                        }
                        // mode 1: clean low-reflection transparent material
                        Material fallback = CreateFallbackGlass();
                        if (fallback == null) continue;
                        render.material = fallback;
                        continue;
                    }"""
    new = """                    if (_glassMaterial == null)
                    {
                        int mode = FcsVisualTuning.GlassFixMode;
                        if (mode == 0) continue;                 // keep the bundle material
                        if (mode >= 2)                           // hide glass meshes entirely
                        {
                            // A window can be split across several renderers;
                            // disabling only the matched one leaves an opaque
                            // panel behind. Turn off every renderer on the
                            // glass object (and its children).
                            foreach (var childRender in model.GetComponentsInChildren<Renderer>(true))
                            {
                                if (childRender != null) childRender.enabled = false;
                            }
                            if (mode >= 3) model.SetActive(false);
                            continue;
                        }
                        // mode 1: clean low-reflection transparent material
                        Material fallback = CreateFallbackGlass();
                        if (fallback == null) continue;
                        foreach (var childRender in model.GetComponentsInChildren<Renderer>(true))
                        {
                            if (childRender != null) childRender.material = fallback;
                        }
                        continue;
                    }"""
    patch(path, old, new, "glass: all child renderers / hide mode")

    old2 = """            Shader shader = Shader.Find("Standard") ?? Shader.Find("MarmosetUBER")
                            ?? Shader.Find("Unlit/Transparent");
            if (shader == null) return null;
            try
            {
                var mat = new Material(shader);
                Color tint = new Color(0.55f, 0.78f, 0.86f, 0.16f);
                if (mat.HasProperty("_Color")) mat.color = tint;
                if (mat.HasProperty("_Mode")) mat.SetFloat("_Mode", 3f);
                if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", 0.05f);
                if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", 0f);
                if (mat.HasProperty("_SpecularHighlights")) mat.SetFloat("_SpecularHighlights", 0f);
                if (mat.HasProperty("_Shininess")) mat.SetFloat("_Shininess", 1f);
                if (mat.HasProperty("_SpecInt")) mat.SetFloat("_SpecInt", 0f);
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.EnableKeyword("_ALPHAPREMULTIPLY_ON");
                mat.renderQueue = 3000;"""
    new2 = """            // Standard on this Unity build still produces a bright mirror-like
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
                mat.renderQueue = 3000;"""
    patch(path, old2, new2, "glass: unlit transparent fallback")

    for folder in (COMPAT, INJECT):
        f = folder / "FcsVisualTuning.cs"
        text = f.read_text(encoding="utf-8")
        if "TranslateWorldSigns" not in text:
            text = text.replace(
                "    public static int GlassFixMode { get; private set; } = 1;",
                "    public static int GlassFixMode { get; private set; } = 2;\n"
                "    public static bool TranslateWorldSigns { get; private set; } = true;")
            text = text.replace(
                '            GlassFixMode = (int)num("GlassFixMode", 1f);',
                '            GlassFixMode = (int)num("GlassFixMode", 2f);\n'
                '            TranslateWorldSigns = num("TranslateWorldSigns", 1f) > 0.5f;')
            # Load() is lazy; expose getters so callers always see the JSON values.
            text = text.replace(
                "    public static float GlowStrength { get { Load(); return EmissionGlowStrength; } }",
                "    public static int GlassMode { get { Load(); return GlassFixMode; } }\n"
                "    public static bool WorldSignsEnabled { get { Load(); return TranslateWorldSigns; } }\n"
                "    public static float GlowStrength { get { Load(); return EmissionGlowStrength; } }")
            f.write_text(text, encoding="utf-8")
            print("  patched: FcsVisualTuning defaults + loaded getters in", folder.name)

    mh = HUB / "Helpers/MaterialHelpers.cs"
    t = mh.read_text(encoding="utf-8")
    if "FcsVisualTuning.GlassMode" not in t:
        t = t.replace("int mode = FcsVisualTuning.GlassFixMode;",
                      "int mode = FcsVisualTuning.GlassMode;", 1)
        mh.write_text(t, encoding="utf-8")
        print("  patched: MaterialHelpers uses loaded GlassMode")


# ---------------------------------------------------------------- 6. world signs
WORLD_SIGNS = r'''using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The station's door captions (STAFF LOUNGE / GENERATOR ROOM / FABRICATOR ROOM)
/// are baked into sign textures, so no uGUI/TextMesh localizer can reach them.
/// When enabled this class adds a Chinese TextMesh in front of a matched sign
/// and dims the original art-baked English. Everything is optional: if the OS
/// font or the sign objects cannot be found, the station is left untouched.
/// Captions are always read from the external language files.
/// </summary>
public static class FcsWorldSigns
{
    private static readonly string[] SignWords =
    {
        "STAFF LOUNGE", "GENERATOR ROOM", "FABRICATOR ROOM"
    };
    private static Font _font;
    private static bool _fontTried;

    public static int Apply(GameObject root)
    {
        if (root == null || !FcsVisualTuning.WorldSignsEnabled) return 0;
        Font font = GetFont();
        if (font == null) return 0;

        int changed = 0;
        try
        {
            foreach (Renderer render in root.GetComponentsInChildren<Renderer>(true))
            {
                if (render == null || !render.enabled) continue;
                string label = Match(render);
                if (string.IsNullOrEmpty(label)) continue;

                string caption = FcsLocalization.Localize(label);
                if (string.Equals(caption, label, StringComparison.Ordinal)) continue;

                Bounds bounds = render.bounds;
                var host = new GameObject("FCS_Sign_CN");
                host.transform.SetParent(render.transform, false);
                host.transform.position = bounds.center + render.transform.forward * 0.015f;
                host.transform.rotation = render.transform.rotation;

                var mesh = host.AddComponent<TextMesh>();
                mesh.font = font;
                mesh.text = caption;
                mesh.anchor = TextAnchor.MiddleCenter;
                mesh.alignment = TextAlignment.Center;
                mesh.color = new Color(0.35f, 1f, 1f, 1f);
                mesh.fontSize = 64;
                mesh.characterSize = Mathf.Max(0.012f, Mathf.Min(bounds.extents.y, bounds.extents.x) * 0.28f);
                var signRenderer = host.GetComponent<MeshRenderer>();
                if (signRenderer != null) signRenderer.sharedMaterial = font.material;

                // Dim the art-baked English so the Chinese caption reads cleanly.
                try
                {
                    var mat = render.material;
                    if (mat != null && mat.HasProperty("_Color"))
                        mat.color = new Color(mat.color.r * 0.22f, mat.color.g * 0.22f,
                                             mat.color.b * 0.22f, mat.color.a);
                }
                catch { /* custom sign shaders are left as-is */ }
                changed++;
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[FCS] World sign localization failed: " + ex.Message);
        }
        return changed;
    }

    private static string Match(Renderer render)
    {
        string name = render.gameObject.name ?? string.Empty;
        string mat = render.sharedMaterial != null ? render.sharedMaterial.name : string.Empty;
        string tex = render.sharedMaterial != null && render.sharedMaterial.mainTexture != null
            ? render.sharedMaterial.mainTexture.name : string.Empty;
        string all = (name + " " + mat + " " + tex).ToUpperInvariant();
        // Only treat an object as a caption plate when it is explicitly a
        // sign/label or carries a baked sign texture. Generator machinery and
        // room modules must never be decorated with a floating caption.
        bool isSign = all.Contains("SIGN") || all.Contains("LABEL")
                   || all.Contains("DOORPLATE") || all.Contains(".JPEG")
                   || all.Contains(".PNG");
        if (!isSign) return null;
        if (all.Contains("STAFF") || all.Contains("LOUNGE")) return SignWords[0];
        if (all.Contains("GENERATOR")) return SignWords[1];
        if (all.Contains("FABRICATOR")) return SignWords[2];
        return null;
    }

    private static Font GetFont()
    {
        if (_fontTried) return _font;
        _fontTried = true;
        try
        {
            _font = Font.CreateDynamicFontFromOSFont(
                new[] { "Microsoft YaHei", "SimHei", "SimSun", "Arial Unicode MS" }, 64);
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[FCS] Chinese sign font unavailable: " + ex.Message);
        }
        return _font;
    }
}
'''


def world_signs():
    for folder in (COMPAT, INJECT):
        f = folder / "FcsWorldSigns.cs"
        if not f.exists() or "FCS_Sign_CN" not in f.read_text(encoding="utf-8"):
            f.write_text(WORLD_SIGNS, encoding="utf-8")
            print("  wrote FcsWorldSigns.cs in", folder.name)

    station = HUB / "Mods/AlterraHubFabricatorBuilding/Mono/AlterraFabricatorStationController.cs"
    old = """            int changed = FcsLocalization.LocalizeChildText(gameObject);
            if (changed > 0) QuickLogger.Info("[FCS] Localized " + changed + " station screen labels");"""
    new = """            int changed = FcsLocalization.LocalizeChildText(gameObject);
            if (changed > 0) QuickLogger.Info("[FCS] Localized " + changed + " station screen labels");
            int signs = FcsWorldSigns.Apply(gameObject);
            if (signs > 0) QuickLogger.Info("[FCS] Localized " + signs + " world-space door signs");"""
    patch(station, old, new, "station world-sign overlay hook")


# ---------------------------------------------------------------- 7. configs
def configs():
    for cfg in (RELEASE_CFG, GAME_CFG):
        if not cfg.parent.exists():
            continue
        data = json.loads(cfg.read_text(encoding="utf-8"))
        data["GlassFixMode"] = 2.0
        data.setdefault("TranslateWorldSigns", 1.0)
        note = " GlassFixMode: 0=原材质, 1=低反射透明, 2=隐藏玻璃网格(默认), 3=隐藏整个玻璃物体。 TranslateWorldSigns=1 给贴图美术字门牌叠加中文。"
        if "TranslateWorldSigns" not in data.get("_readme", ""):
            data["_readme"] = data.get("_readme", "") + note
        cfg.write_text(json.dumps(data, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
        print("  updated", cfg.parent.parent.name, cfg.name)


def main():
    dictionary()
    localization()
    storefront()
    destinations()
    glass()
    world_signs()
    configs()
    # keep the inject backup in sync for reproducible clean rebuilds
    for name in ("FcsLocalization.cs", "FcsVisualTuning.cs", "FcsWorldSigns.cs"):
        src = COMPAT / name
        if src.exists():
            shutil.copy2(src, INJECT / name)
    print("round 12 patches applied")


if __name__ == "__main__":
    main()
