"""Round 11 follow-ups: localize voice subtitles / long UI sentences, and give
glass a deterministic, low-reflection fallback plus a user-tunable mode."""
import json
import re
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")
HUB = ROOT / "src/FCS_AlterraHub"
CFG = ROOT / "work/fcs_release/FCS_AlterraHub/Configurations/visual-tuning.json"


def patch(path, old, new, label):
    text = path.read_text(encoding="utf-8", errors="replace")
    if old not in text:
        if new.strip() and new.strip() in text:
            print("  already applied:", label)
            return
        print("  PATTERN NOT FOUND:", label)
        return
    path.write_text(text.replace(old, new, 1), encoding="utf-8")
    print("  patched:", label)


def add_translations():
    print("[1] voice subtitles + long UI sentences")
    tr = ROOT / "work/fcs_translations.py"
    s = tr.read_text(encoding="utf-8")
    if "VOICE" not in s:
        block = '''
# Voice-notification subtitles and long player-facing sentences.
VOICE = {
    "Hello! My name is Ava, I am your personal assistant embedded in your FCStudios PDA. I have established a connection to the nearest AlterraHub Fabricator Station. Alterra Universal Transponder is unable to establish a connection to an Authorized Alterra Network. AlterraHub now running in Autonomous Mode. Alternate instructions have been loaded to this PDA.":
        "你好！我是 Ava，FCStudios PDA 内置的个人助理。已连接到最近的 AlterraHub 制造站。Alterra 通用应答器无法连接授权网络，AlterraHub 现以自主模式运行，备用指令已载入本 PDA。",
    "Please create a temporary AlterraHub account. This temporary account is needed because the Alterra Universal Transponder is unable to establish a connection to an Authorized Alterra Network. This temporary account will let you accumulate Alterra Credits and order goods and services from AlterraHub. Don't worry, your temporary account will be merged with your official Alterra Account when in range of an Authorized Alterra Network.":
        "请创建一个临时 AlterraHub 账户。由于 Alterra 通用应答器无法连接授权网络，需要此临时账户来累积 Alterra 积分并订购商品与服务。别担心，进入授权网络范围后临时账户会与正式账户合并。",
    "Thank you for creating a temporary Alterra Account. You can now order goods and services from enabled AlterraHub Catalogs. Ores deposited in an Alterra Ore Consumer will add credits to your account. The Alterra Depot holds your deliveries for pickup so a convenient location is preferable. The Alterra Transport Drone Terminal recharges the Transport Drone while it delivers your order. Please route base traffic accordingly. Please contact your Project Supervisor if any of these items are not available. For more information on these devices, please see the AlterraHub Encyclopedia on the FCStudios PDA.":
        "感谢您创建临时 Alterra 账户。现在可以从已启用的 AlterraHub 目录订购商品与服务。投入矿石消耗机的矿石会转换为积分；Alterra 仓库用于存放送达的货物，请放在方便取用的位置；无人运输机终端会在送货时为运输机充电，请据此规划基地动线。若上述设备不可用，请联系项目主管。更多说明请查阅 FCStudios PDA 中的 AlterraHub 百科。",
    "An Alterra Transport Drone Terminal and Alterra Depot are necessary for orders to be delivered. Please notify your Project Supervisor.":
        "订单送达需要无人运输机终端和 Alterra 仓库，请通知您的项目主管。",
    "To complete your account creation, you need at least one slot to receive your debit card. Please try again once one inventory slot is available in your inventory.":
        "要完成账户创建，您至少需要一个背包空格来接收借记卡。请腾出空格后重试。",
}
EXTRA.update(VOICE)
'''
        s = s.replace("EXTRA = {}", "EXTRA = {}\n" + block, 1)
        tr.write_text(s, encoding="utf-8")

    # Route every voice subtitle through the external dictionary.
    mod = HUB / "Configuration/Mod.cs"
    lines = mod.read_text(encoding="utf-8").splitlines()
    out = []
    n = 0
    for line in lines:
        m = re.match(r'^(\s*)VoiceNotificationSystem\.RegisterVoice\((.+),\s*(@?"(?:[^"\\]|\\.)*"|string\.Empty|null)\s*\);\s*$', line)
        if m and m.group(3) not in ("string.Empty", "null") and "FcsLocalization" not in line:
            ind, path, sub = m.groups()
            line = f'{ind}VoiceNotificationSystem.RegisterVoice({path}, FcsLocalization.Localize({sub}));'
            n += 1
        out.append(line)
    mod.write_text("\n".join(out) + "\n", encoding="utf-8")
    print(f"  patched: {n} RegisterVoice subtitles localized")


def glass_fallback():
    print("[2] deterministic glass fallback")
    p = HUB / "Helpers/MaterialHelpers.cs"
    text = p.read_text(encoding="utf-8")
    old = """                    if (_glassMaterial == null) continue;

                    render.material = new Material(_glassMaterial);"""
    new = """                    if (_glassMaterial == null)
                    {
                        int mode = FcsVisualTuning.GlassFixMode;
                        if (mode == 0) continue;                 // leave bundle material as-is
                        if (mode == 2)                          // hide glass mesh entirely
                        {
                            render.enabled = false;
                            continue;
                        }
                        // mode 1: a clean, low-reflection transparent material
                        // built on a shader the current game actually ships.
                        Material fallback = CreateFallbackGlass();
                        if (fallback == null) continue;
                        render.material = fallback;
                        continue;
                    }

                    render.material = new Material(_glassMaterial);"""
    if "int mode = FcsVisualTuning.GlassFixMode" not in text:
        patch(p, old, new, "glass mode handling")
    else:
        print("  already applied: glass mode handling")

    # insert helper before MakeGlassTransparent
    marker = """        /// <summary>
        /// Force a glass renderer into a see-through state using whatever
        /// shader the bundle shipped (Standard/MarmosetUBER compatible).
        /// </summary>"""
    helper = """        /// <summary>
        /// Build a soft, see-through glass material.  The bundle's own glass
        /// shader is compiled for an older Unity build and renders as a
        /// mirror-like panel in the current game; a plain transparent shader
        /// with low gloss avoids the flashlight hotspot.
        /// </summary>
        private static Material CreateFallbackGlass()
        {
            if (_fallbackGlass != null) return _fallbackGlass;
            Shader shader = Shader.Find("Standard") ?? Shader.Find("MarmosetUBER")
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
                mat.renderQueue = 3000;
                _fallbackGlass = mat;
                return mat;
            }
            catch (System.Exception ex)
            {
                QuickLogger.Warning("Fallback glass failed: " + ex.Message);
                return null;
            }
        }

"""
    text = p.read_text(encoding="utf-8")
    if "private static Material CreateFallbackGlass()" not in text:
        assert marker in text
        text = text.replace(marker, helper + marker, 1)
        p.write_text(text, encoding="utf-8")
        print("  patched: CreateFallbackGlass helper")
    patch(p,
          "        private static bool _glassWarned;",
          "        private static bool _glassWarned;\n        private static Material _fallbackGlass;",
          "fallback glass field")

    # expose GlassFixMode in the tuning config
    for src in (ROOT / "src/FCS_AlterraHub/Compat/FcsVisualTuning.cs",
                ROOT / "work/inject/FCS_AlterraHub/Compat/FcsVisualTuning.cs"):
        if not src.exists() or "GlassFixMode" in src.read_text(encoding="utf-8"):
            continue
        s = src.read_text(encoding="utf-8")
        s = s.replace("    public static bool EnableBuoyancyGuard { get; private set; } = true;",
                      "    public static bool EnableBuoyancyGuard { get; private set; } = true;\n"
                      "    public static int GlassFixMode { get; private set; } = 1;", 1)
        s = s.replace('            EnableBuoyancyGuard = num("EnableBuoyancyGuard", 1f) > 0.5f;',
                      '            EnableBuoyancyGuard = num("EnableBuoyancyGuard", 1f) > 0.5f;\n'
                      '            GlassFixMode = (int)num("GlassFixMode", 1f);', 1)
        src.write_text(s, encoding="utf-8")
        print("  patched: FcsVisualTuning GlassFixMode")

    for cfg in (CFG,):
        if not cfg.exists():
            continue
        d = json.loads(cfg.read_text(encoding="utf-8"))
        if "GlassFixMode" not in d:
            d["GlassFixMode"] = 1.0
            d["_readme"] = d["_readme"] + " GlassFixMode: 0=保留原材质, 1=低反射透明玻璃(默认), 2=隐藏玻璃网格(最通透)。"
            cfg.write_text(json.dumps(d, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
            print("  patched: visual-tuning.json GlassFixMode")


def main():
    add_translations()
    glass_fallback()
    print("round 11b patches applied")


if __name__ == "__main__":
    main()
