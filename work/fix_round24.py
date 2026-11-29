"""Round 24: log spam, LED lights, wall TV placement, rug default pattern,
fountain water look, glass strength, teleporter power rounding and translations.

Idempotent: every step checks a marker before patching.
"""
import json
import re
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")
HUB = ROOT / "src/FCS_AlterraHub"
HOME = ROOT / "src/FCS_HomeSolutions"
TRANS = ROOT / "work/fcs_translations.py"


def patch(path, marker, old, new, label):
    if not path.exists():
        print("  MISSING", path)
        return False
    text = path.read_text(encoding="utf-8")
    if marker and marker in text:
        print("  already applied:", label)
        return False
    if old not in text:
        print("  PATTERN MISS:", label)
        return False
    path.write_text(text.replace(old, new, 1), encoding="utf-8")
    print("  patched:", label)
    return True


# ---------------------------------------------------------------- log: uGUI
def player_lounge_loading():
    p = HOME / "Mods/PeeperLoungeBar/Mono/PeeperLoungeBarController.cs"
    patch(p,
          "GameIsLoading()",
          "        private float _speed => QPatch.Configuration.PeeperLoungeBarTurnSpeed;",
          "        private float _speed => QPatch.Configuration.PeeperLoungeBarTurnSpeed;\n"
          "\n"
          "        /// <summary>\n"
          "        /// uGUI.isLoading does not exist in the current build (the flag moved to\n"
          "        /// SaveLoadManager). The reflected lookup returned FcsMissing and\n"
          "        /// `bool && FcsMissing` threw a RuntimeBinderException every single frame,\n"
          "        /// which produced 55k log lines in one session.\n"
          "        /// </summary>\n"
          "        private static bool GameIsLoading()\n"
          "        {\n"
          "            var manager = SaveLoadManager.main;\n"
          "            return manager != null && manager.isLoading;\n"
          "        }",
          "lounge loading helper")

    text = p.read_text(encoding="utf-8")
    if '!FcsLegacy.Get(typeof(uGUI), "isLoading")' in text:
        text = text.replace('!FcsLegacy.Get(typeof(uGUI), "isLoading")', "!GameIsLoading()")
        p.write_text(text, encoding="utf-8")
        print("  patched: lounge loading usages")
    else:
        print("  already applied: lounge loading usages")


# ------------------------------------------------------------- LED light stick
def led_lights():
    p = HOME / "Mods/LedLights/Mono/LedLightController.cs"

    patch(p,
          "A device that was already constructed",
          "        private void Update()\n        {\n            if (_nightSensor)",
          "        private void Update()\n"
          "        {\n"
          "            // Devices that were already constructed when the save loaded never\n"
          "            // receive OnConstructedChanged, so they stayed uninitialised: the\n"
          "            // light stayed off and clicking them threw a NullReferenceException.\n"
          "            if (!IsInitialized)\n"
          "            {\n"
          "                if (_buildable == null) _buildable = GetComponent<Constructable>();\n"
          "                if (_buildable == null || !_buildable.constructed) return;\n"
          "                IsConstructed = true;\n"
          "                Initialize();\n"
          "            }\n"
          "\n"
          "            if (_nightSensor)",
          "led self heal")

    patch(p,
          "_buildable == null || !_buildable.allowedOnWall",
          "        public void OnHandClick(GUIHand hand)\n        {\n            if (!_buildable.allowedOnWall || !IsConstructed) return;",
          "        public void OnHandClick(GUIHand hand)\n"
          "        {\n"
          "            if (_buildable == null) _buildable = GetComponent<Constructable>();\n"
          "            if (_buildable == null || !_buildable.allowedOnWall || !IsConstructed) return;",
          "led click guard")

    patch(p,
          "if (_savedData == null || _light.Count == 0)",
          "            _savedData.Intensity = _light[0].intensity;",
          "            if (_light.Count == 0) return;\n"
          "            _savedData.Intensity = _light[0].intensity;",
          "led save guard")

    # Guarantee a light source even when the prefab has none, and make sure the
    # emissive part really glows.
    patch(p,
          "FCS_LED_Light",
          "                _light = gameObject.GetComponentsInChildren<Light>(true).ToList();\n                foreach (Light light in _light)",
          "                _light = gameObject.GetComponentsInChildren<Light>(true).ToList();\n"
          "\n"
          "                if (_light.Count == 0)\n"
          "                {\n"
          "                    // Some LED prefabs ship without a Light component.\n"
          "                    var lightGo = new GameObject(\"FCS_LED_Light\");\n"
          "                    lightGo.transform.SetParent(transform, false);\n"
          "                    var created = lightGo.AddComponent<Light>();\n"
          "                    created.type = LightType.Point;\n"
          "                    created.range = 4f;\n"
          "                    created.intensity = 1.2f;\n"
          "                    created.color = Color.white;\n"
          "                    created.shadows = LightShadows.None;\n"
          "                    _light.Add(created);\n"
          "                    QuickLogger.Info(\"[FCS] LED: prefab had no light, generated one\");\n"
          "                }\n"
          "\n"
          "                foreach (Light light in _light)",
          "led fallback light")

    patch(p,
          "light.range < 0.6f",
          "                foreach (Light light in _light)\n                {\n                    var lsq = light.gameObject.EnsureComponent<LightShadowQuality>();",
          "                foreach (Light light in _light)\n"
          "                {\n"
          "                    if (light.range < 0.6f) light.range = 4f;\n"
          "                    if (light.intensity < 0.4f) light.intensity = 1.2f;\n"
          "                    var lsq = light.gameObject.EnsureComponent<LightShadowQuality>();",
          "led light sanity")

    patch(p,
          "EnsureEmissivePartGlow",
          "                MaterialHelpers.ChangeEmissionStrength(AlterraHub.BaseLightsEmissiveController, gameObject, _buildable.isInside ? 2.5f : 1.8f );",
          "                MaterialHelpers.ChangeEmissionStrength(AlterraHub.BaseLightsEmissiveController, gameObject, _buildable.isInside ? 2.5f : 1.8f );\n"
          "                MaterialHelpers.EnsureEmissivePartGlow(gameObject, _buildable.isInside ? 2.5f : 1.8f);",
          "led emission")

    patch(p,
          "EnsureEmissivePartGlow(gameObject, _buildable.isInside ? 2.5f : 1.8f);\n            }",
          "                //_fogCone?.SetActive(true);\n                MaterialHelpers.ChangeEmissionStrength(AlterraHub.BaseLightsEmissiveController, gameObject, _buildable.isInside ? 2.5f : 1.8f);",
          "                //_fogCone?.SetActive(true);\n"
          "                MaterialHelpers.ChangeEmissionStrength(AlterraHub.BaseLightsEmissiveController, gameObject, _buildable.isInside ? 2.5f : 1.8f);\n"
          "                MaterialHelpers.EnsureEmissivePartGlow(gameObject, _buildable.isInside ? 2.5f : 1.8f);",
          "led emission on")


def emissive_helper():
    p = HUB / "Helpers/MaterialHelpers.cs"
    patch(p,
          "EnsureEmissivePartGlow",
          "        public static void ChangeEmissionStrength(string materialName, GameObject gameObject, float value)",
          "        /// <summary>\n"
          "        /// Forces the FCS emissive-part materials (fcs01_BLEC / fcs01_BBLEC) to glow.\n"
          "        /// The bundle materials use the Standard shader, where _GlowStrength does not\n"
          "        /// exist, so setting it alone left LED sticks completely dark.\n"
          "        /// </summary>\n"
          "        public static void EnsureEmissivePartGlow(GameObject gameObject, float strength)\n"
          "        {\n"
          "            if (gameObject == null) return;\n"
          "            try\n"
          "            {\n"
          "                foreach (var renderer in gameObject.GetComponentsInChildren<Renderer>(true))\n"
          "                {\n"
          "                    if (renderer == null) continue;\n"
          "                    foreach (Material material in renderer.materials)\n"
          "                    {\n"
          "                        if (material == null) continue;\n"
          "                        string name = material.name.Replace(\" (Instance)\", string.Empty);\n"
          "                        if (name.IndexOf(\"BLEC\", StringComparison.OrdinalIgnoreCase) < 0) continue;\n"
          "\n"
          "                        if (material.HasProperty(\"_GlowStrength\")) material.SetFloat(\"_GlowStrength\", strength);\n"
          "                        if (material.HasProperty(\"_GlowStrengthNight\")) material.SetFloat(\"_GlowStrengthNight\", strength);\n"
          "                        if (material.HasProperty(\"_EmissionColor\"))\n"
          "                        {\n"
          "                            Color emission = material.GetColor(\"_EmissionColor\");\n"
          "                            if (emission.maxColorComponent < 0.05f) material.SetColor(\"_EmissionColor\", Color.white);\n"
          "                        }\n"
          "                        material.EnableKeyword(\"_EMISSION\");\n"
          "                    }\n"
          "                }\n"
          "            }\n"
          "            catch (Exception ex)\n"
          "            {\n"
          "                QuickLogger.Warning(\"Emissive glow skipped: \" + ex.Message);\n"
          "            }\n"
          "        }\n"
          "\n"
          "        public static void ChangeEmissionStrength(string materialName, GameObject gameObject, float value)",
          "emissive helper")


# ------------------------------------------------- fire extinguisher refueler
def extinguisher_prefab():
    p = HOME / "Mods/FireExtinguisherRefueler/Buildable/FireExtinguisherRefuelerPatcher.cs"
    old = """                var feItemSize =
#if SUBNAUTICA
                    FcsLegacy.Get(typeof(CraftData), "GetItemSize")
#else
                    TechData.GetItemSize
#endif
                        (TechType.FireExtinguisher);

                UWEHelpers.CreateStorageContainer(prefab, prefab.FindChild("StorageRoot"), ClassID,
                    "Fire Extinguisher Receptacle", feItemSize.x, feItemSize.y);"""
    new = """                // CraftData.GetItemSize no longer exists; FcsLegacy.Get returned a
                // non-delegate and invoking it threw "Cannot invoke a non-delegate
                // type", so the whole prefab came back null and the blueprint could
                // not be built. A fire extinguisher occupies 1x2 slots.
                UWEHelpers.CreateStorageContainer(prefab, prefab.FindChild("StorageRoot"), ClassID,
                    "Fire Extinguisher Receptacle", 1, 2);"""
    patch(p, "A fire extinguisher occupies 1x2 slots", old, new, "extinguisher item size")


# ------------------------------------------------------------ teleporter power
def teleporter_power():
    p = HOME / "Mods/QuantumTeleporter/Mono/QTDisplayManager.cs"
    patch(p,
          "Mathf.RoundToInt(relay.GetPower())",
          '            return Language.main.GetFormat("HUDPowerStatus", relay.GetPower(), relay.GetMaxPower());',
          "            // Whole numbers only: the raw float flickered through two decimals\n"
          "            // every frame and looked like static.\n"
          "            return Language.main.GetFormat(\"HUDPowerStatus\",\n"
          "                Mathf.RoundToInt(relay.GetPower()), Mathf.RoundToInt(relay.GetMaxPower()));",
          "teleporter power rounding")


# ---------------------------------------------------------------- glass tuning
def glass_tuning():
    p = HUB / "Helpers/MaterialHelpers.cs"
    patch(p,
          "0.58f, 0.76f, 0.84f, 0.40f",
          "                Color tint = subtle\n                    ? new Color(0.58f, 0.76f, 0.84f, 0.24f)\n                    : new Color(0.62f, 0.82f, 0.90f, 0.12f);",
          "                // Slightly denser tint so windows read as glass instead of an\n"
          "                // open hole, with a visible highlight from the gloss setting.\n"
          "                Color tint = subtle\n                    ? new Color(0.58f, 0.76f, 0.84f, 0.40f)\n                    : new Color(0.62f, 0.82f, 0.90f, 0.12f);",
          "glass tint")
    patch(p,
          "subtle ? 0.55f : 0f",
          '                if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", subtle ? 0.32f : 0f);',
          '                if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", subtle ? 0.55f : 0f);',
          "glass glossiness")
    patch(p,
          "subtle ? 0.9f : 0f",
          '                if (mat.HasProperty("_SpecInt")) mat.SetFloat("_SpecInt", subtle ? 0.35f : 0f);\n'
          '                if (mat.HasProperty("_Fresnel")) mat.SetFloat("_Fresnel", subtle ? 0.35f : 0f);',
          '                if (mat.HasProperty("_SpecInt")) mat.SetFloat("_SpecInt", subtle ? 0.9f : 0f);\n'
          '                if (mat.HasProperty("_Fresnel")) mat.SetFloat("_Fresnel", subtle ? 0.6f : 0f);',
          "glass specular")
    patch(p,
          "subtle ? 5f : 0f",
          '                if (mat.HasProperty("_Shininess")) mat.SetFloat("_Shininess", subtle ? 2f : 0f);',
          '                if (mat.HasProperty("_Shininess")) mat.SetFloat("_Shininess", subtle ? 5f : 0f);',
          "glass shininess")
    patch(p,
          "float glossiness = 0.8f, float alpha = 0.45f",
          "            float glossiness = 0.68f, float alpha = 0.34f)",
          "            float glossiness = 0.8f, float alpha = 0.45f)",
          "glass helper defaults")


# ------------------------------------------------------------- rug default art
def rug_default():
    p = HOME / "Mods/Rug/Mono/RugController.cs"
    patch(p,
          "Apply the FCStudios rug artwork",
          "            MaterialHelpers.ChangeEmissionColor(AlterraHub.BaseLightsEmissiveController, gameObject, Color.cyan);\n\n\n            IsInitialized = true;",
          "            MaterialHelpers.ChangeEmissionColor(AlterraHub.BaseLightsEmissiveController, gameObject, Color.cyan);\n"
          "\n"
          "            // Apply the FCStudios rug artwork by default: the bare prefab is a\n"
          "            // blank white sheet, while the blueprint icon shows the branded\n"
          "            // design that lives in Assets/CustomImages.\n"
          "            if (_selectedImage == null && QPatch.Patterns.Count > 0)\n"
          "            {\n"
          "                var entry = QPatch.Patterns.FirstOrDefault(x =>\n"
          "                    x.Key.EndsWith(\"fcs_01.png\", StringComparison.OrdinalIgnoreCase));\n"
          "                if (entry.Value == null)\n"
          "                {\n"
          "                    entry = QPatch.Patterns.FirstOrDefault(x =>\n"
          "                        x.Key.IndexOf(\"fcs\", StringComparison.OrdinalIgnoreCase) >= 0);\n"
          "                }\n"
          "                if (entry.Value != null) LoadImage(entry.Value);\n"
          "            }\n"
          "\n"
          "            IsInitialized = true;",
          "rug default artwork")


# ------------------------------------------------------------- fountain water
def fountain_water():
    p = HOME / "ModManagers/WaterFlowAnimator.cs"
    new_source = '''using System;
using UnityEngine;

namespace FCS_HomeSolutions.ModManagers
{
    /// <summary>
    /// The fountain has no water mesh: its "stream" is a particle system
    /// (xBubbles / xBubbleColumn) that shipped as large, pure-white sprites with a
    /// black-to-white lifetime gradient, which reads as a stack of white lights.
    /// Shrink, slow and tint those particles so the column looks like falling
    /// water instead.
    /// </summary>
    internal class WaterFlowAnimator : MonoBehaviour
    {
        private static readonly Color WaterTint = new Color(0.52f, 0.78f, 0.95f, 0.45f);

        private void Start()
        {
            try
            {
                int tuned = 0;
                foreach (var system in GetComponentsInChildren<ParticleSystem>(true))
                {
                    if (system == null) continue;

                    var main = system.main;
                    main.startColor = new ParticleSystem.MinMaxGradient(WaterTint);
                    main.startSizeMultiplier = Mathf.Max(0.05f, main.startSizeMultiplier * 0.45f);
                    main.startSpeedMultiplier = Mathf.Max(0.05f, main.startSpeedMultiplier * 0.5f);

                    var emission = system.emission;
                    emission.rateOverTimeMultiplier = Mathf.Max(1f, emission.rateOverTimeMultiplier * 0.65f);

                    // The baked gradient starts near-black and ends transparent,
                    // which is what produced the hard white blobs.
                    var colorOverLifetime = system.colorOverLifetime;
                    colorOverLifetime.enabled = false;

                    var renderer = system.GetComponent<ParticleSystemRenderer>();
                    if (renderer != null && renderer.material != null)
                    {
                        Material material = renderer.material;
                        if (material.HasProperty("_Color")) material.SetColor("_Color", WaterTint);
                        if (material.HasProperty("_TintColor")) material.SetColor("_TintColor", WaterTint);
                    }

                    tuned++;
                }

                if (tuned > 0)
                {
                    FCSCommon.Utilities.QuickLogger.Info("[FCS] Fountain water tuned on " + tuned + " particle system(s)");
                }
            }
            catch (Exception ex)
            {
                FCSCommon.Utilities.QuickLogger.Warning("[FCS] Fountain water tuning skipped: " + ex.Message);
            }
        }
    }
}
'''
    if p.exists() and "Fountain water tuned" in p.read_text(encoding="utf-8"):
        print("  already applied: fountain water")
    else:
        p.write_text(new_source, encoding="utf-8")
        print("  patched: fountain water")


# --------------------------------------------------------- wall mounted items
def wall_items():
    p = HOME / "Patches/Builder_Patches.cs"
    if p.exists() and "using FCS_AlterraHub.Extensions;" not in p.read_text(encoding="utf-8"):
        text = p.read_text(encoding="utf-8").replace(
            "using FCS_HomeSolutions.Configuration;",
            "using FCS_AlterraHub.Extensions;\nusing FCS_HomeSolutions.Configuration;", 1)
        p.write_text(text, encoding="utf-8")
        print("  patched: builder using")

    patch(p,
          "IsWallMountedFcsItem",
          "        [HarmonyPatch(typeof(Builder), \"CheckTag\")]",
          "        /// <summary>\n"
          "        /// Wall mounted FCS items (curtains, the wall TV) are thin and their\n"
          "        /// bounds sit slightly outside the wall plane. On some walls the builder\n"
          "        /// rejected the surface and never even showed a ghost, so the item could\n"
          "        /// only be placed on one side of a room.\n"
          "        /// </summary>\n"
          "        private static bool IsWallMountedFcsItem()\n"
          "        {\n"
          "            TechType techType = FcsLegacy.GetAs<TechType>(typeof(Builder), \"constructableTechType\");\n"
          "            return techType == Mod.CurtainTechType || techType == \"mountSmartTV\".ToTechType();\n"
          "        }\n"
          "\n"
          "        private static bool IsBaseWall(Collider collider)\n"
          "        {\n"
          "            if (collider == null) return false;\n"
          "            return collider.gameObject.GetComponentInParent<BaseCell>() != null\n"
          "                   || collider.gameObject.GetComponentInParent<BaseDeconstructable>() != null;\n"
          "        }\n"
          "\n"
          "        [HarmonyPatch(typeof(Builder), \"CheckTag\")]",
          "wall item helpers")

    patch(p,
          "IsBaseWall(c) && __result == false",
          "            public static void Postfix(Collider c, ref bool __result)\n            {\n                if (FcsLegacy.GetAs<TechType>(typeof(Builder), \"constructableTechType\") == Mod.CurtainTechType",
          "            public static void Postfix(Collider c, ref bool __result)\n"
          "            {\n"
          "                if (!__result && IsWallMountedFcsItem() && IsBaseWall(c))\n"
          "                {\n"
          "                    __result = true;\n"
          "                    return;\n"
          "                }\n"
          "\n"
          "                if (FcsLegacy.GetAs<TechType>(typeof(Builder), \"constructableTechType\") == Mod.CurtainTechType",
          "wall item tag")

    patch(p,
          "IsWallMountedFcsItem() && IsBaseWall(allowedCollider)",
          "            public static void Postfix(List<OrientedBounds> localBounds, Collider allowedCollider, ref bool __result)\n            {\n                if (__result ||",
          "            public static void Postfix(List<OrientedBounds> localBounds, Collider allowedCollider, ref bool __result)\n"
          "            {\n"
          "                if (!__result && IsWallMountedFcsItem() && IsBaseWall(allowedCollider))\n"
          "                {\n"
          "                    __result = true;\n"
          "                    return;\n"
          "                }\n"
          "\n"
          "                if (__result ||",
          "wall item space")


# ----------------------------------------------------------------- translations
DESCRIPTIONS = {
    "MrSpicy Chips": "从咬下第一口麻辣先生薯片开始，你的味蕾就会欢呼雀跃。无论是为重大工程补充能量、在外星上逃命，还是庆祝你完成了最平凡的小事，麻辣先生薯片都是最佳伙伴：每一袋都是一场冒险。",
    "Z1 Snacks": "Z1 零食带你倒数，进入风味与冒险的世界，唤醒你内心的探险家。无论你正奔向冒险，还是因为发现了冒险而掉头就跑，Z1 零食都是完美搭档。Z3……Z2……Z1，美味倒数！",
    "Alterra Nutrient Pouch": "营养含量比袋鼠妈妈的育儿袋还丰富。（连包装袋都比它更好吃！）",
    "MrSpicy Pop": "唤醒味蕾，也唤醒你自己。作为麻辣先生薯片的绝佳搭档——前提是你够胆——麻辣汽水每一瓶都装满风味。零咖啡因配方，毕竟满嘴都是味道，谁还睡得着？",
    "Extra Hot Coffee": "无论你是被极寒风冻到骨头里、命悬一线，还是只是被同事不停打断，Alterra 特浓热咖啡都能用浓郁的口感和深厚的风味让你继续前进——奶油、糖、盐、辣酱、培根，或者任何让咖啡更棒的东西，分量总是刚刚好：Alterra 懂你，Alterra 送到。",
    "FCS Orange Soda": "啊，纯天然合成橙子加上一点点二氧化碳，就是这份简单快乐的味道。一瓶清爽好喝的汽水，让舌尖冒泡，也让青春的回忆重现。",
    "Peeper Whiskey": "风味始终独特：这款特制威士忌只用当地特有原料酿造，只为还原你远方家乡的味道。专为大眼睛鱼的酒精效果调制；请勿让未成年大眼睛鱼饮用。",
    "Alterra Scotch": "由单一蒸馏厂只用发芽大麦和水陈酿而成的威士忌，风味复杂而醇厚，最适合在艰难的一天后放松一下。（为你的舒适与方便已去除酒精，并降低宿醉概率。）",
    "Coffee Package": "新鲜烘焙并研磨的咖啡豆，充入氩气，三层铝箔包装。当你吸入完美烘焙咖啡豆的浓郁香气时，一定会以为自己就站在烘焙机旁。",
    "Carolina Peeper Balls": "卡罗莱纳风味大眼睛鱼丸。配料：糖、胶基、卡罗莱纳死神辣椒、大眼睛鱼丸（怎么做的随你想）、巴西棕榈蜡、玉米淀粉、人工香料与色素。斯科维尔辣度单位：数值溢出。",
    "Alterra Coffee (Mug)": "咖啡……美味又奢华的咖啡。这是 Alterra 公司爱我们、希望我们快乐的明证。",
    "FCS Coffee (Mug)": "咖啡……美味又奢华的咖啡。这是 FCStudios 爱我们、希望我们快乐的明证。",
    "MrSpicy Coffee (Mug)": "咖啡……美味又奢华的咖啡。这是麻辣先生爱我们、希望我们快乐的明证。",
    "Z1 Gaming Coffee (Mug)": "咖啡……美味又奢华的咖啡。这是 Z1 Gaming 爱我们、希望我们快乐的明证。",
    "Monika C.R. Coffee (Mug)": "咖啡……美味又奢华的咖啡。这是 Monika CinnyRoll 爱我们、希望我们快乐的明证。",
    "Alterra Coffee (Mug) 2": "美味又奢华的咖啡。这是 Alterra 公司爱我们、希望我们快乐的明证。",
    "Peeper Coffee (Mug)": "美味又奢华的咖啡。这是 Alterra omniLounge 人工智能爱我们、希望我们快乐的明证。",
}

BIOMES = {
    "CragField": "峭壁原野",
    "SafeShallows": "安全浅滩",
    "KelpForest": "海藻林",
    "GrassyPlateaus": "草甸高原",
    "MushroomForest": "蘑菇森林",
    "JellyShroomCaves": "水母洞穴",
    "JellyShroomCave": "水母洞穴",
    "UnderwaterIslands": "水下群岛",
    "Mountains": "山脉",
    "Dunes": "沙丘",
    "BloodKelp": "血藻区",
    "BloodKelpNorth": "血藻区北部",
    "BloodKelpSouth": "血藻区南部",
    "SeaTreaderPath": "海踏者之路",
    "SparseReef": "稀疏礁区",
    "BulbZone": "灯泡灌木区",
    "GrandReef": "大礁",
    "LostRiver": "失落之河",
    "LavaZone": "熔岩区",
    "LavaLakes": "熔岩湖",
    "TreeCove": "树湾",
    "FloatingIslands": "浮岛",
    "CrashZone": "坠毁区",
    "CrashZoneMesas": "坠毁区台地",
    "Aurora": "极光号",
    "Precursor": "先驱者设施",
}

UI_STRINGS = {
    "TIME": "时间",
    "HULL STRENGTH": "基地强度",
    "TEMPERATURE": "温度",
    "BIOME": "地区",
    "CUSTOM TEXT": "自定义文字",
    "LOADING": "载入中",
    "<Unknown>": "未知",
    "AI-driven specialty food and drinks kiosk with small aquarium.":
        "由 AI 经营的特调餐饮吧台，附带小型水族箱。",
}


def translations():
    text = TRANS.read_text(encoding="utf-8")
    if "R24_FOOD" in text:
        print("  already applied: translations")
        return

    # Reuse the exact description strings from the source so the dictionary keys
    # match byte for byte (the originals contain curly apostrophes).
    src = (HOME / "Mods/PeeperLoungeBar/Buildable/PeeperLoungeBarPatch.cs").read_text(encoding="utf-8")
    pairs = re.findall(r'Friendly\s*=\s*"((?:[^"\\]|\\.)*)"\s*,\s*\n\s*Description\s*=\s*\n?\s*"((?:[^"\\]|\\.)*)"', src)
    food = {}
    for friendly, description in pairs:
        chinese = DESCRIPTIONS.get(friendly)
        if chinese:
            food[description.encode().decode("unicode_escape") if False else description] = chinese

    block = [
        "",
        "",
        "# Round 24: Peeper Lounge Bar food descriptions, display board labels,",
        "# biome names and the wall TV / fountain strings.",
        "R24_FOOD = {",
    ]
    for key, value in food.items():
        block.append("    %r: %r," % (key, value))
    block.append("}")
    block.append("EXTRA.update(R24_FOOD)")
    block.append("")
    block.append("R24_UI = {")
    for key, value in list(UI_STRINGS.items()) + list(BIOMES.items()):
        block.append("    %r: %r," % (key, value))
    block.append("}")
    block.append("EXTRA.update(R24_UI)")
    block.append("")

    TRANS.write_text(text + "\n".join(block), encoding="utf-8")
    print("  patched: translations (%d food, %d ui)" % (len(food), len(UI_STRINGS) + len(BIOMES)))


def biome_lookup():
    p = HUB / "Compat/FcsLocalization.cs"
    patch(p,
          "TranslateBiome",
          "    private static string ReplaceIgnoreCase(string source, string find, string replacement)",
          "    /// <summary>\n"
          "    /// Biome names come straight from the world data (\"CragField\"), which is not\n"
          "    /// a language key. Try the raw name, then a capitalised variant.\n"
          "    /// </summary>\n"
          "    public static string TranslateBiome(string raw)\n"
          "    {\n"
          "        if (string.IsNullOrEmpty(raw)) return raw;\n"
          "\n"
          "        string hit = Translate(DefaultLanguage, raw);\n"
          "        if (!string.IsNullOrEmpty(hit) && !string.Equals(hit, raw, StringComparison.Ordinal))\n"
          "        {\n"
          "            return hit;\n"
          "        }\n"
          "\n"
          "        string capitalised = char.ToUpperInvariant(raw[0]) + raw.Substring(1);\n"
          "        if (!string.Equals(capitalised, raw, StringComparison.Ordinal))\n"
          "        {\n"
          "            hit = Translate(DefaultLanguage, capitalised);\n"
          "            if (!string.IsNullOrEmpty(hit) && !string.Equals(hit, capitalised, StringComparison.Ordinal))\n"
          "            {\n"
          "                return hit;\n"
          "            }\n"
          "        }\n"
          "\n"
          "        return raw;\n"
          "    }\n"
          "\n"
          "    private static string ReplaceIgnoreCase(string source, string find, string replacement)",
          "biome lookup")

    p = HOME / "Mods/DisplayBoard/Mono/DisplayScreenController.cs"
    patch(p,
          "FcsLocalization.TranslateBiome",
          "        private string CalculateBiome()\n        {\n            return LargeWorld.main ? LargeWorld.main.GetBiome(base.transform.position) : \"<Unknown>\";\n        }",
          "        private string CalculateBiome()\n"
          "        {\n"
          "            if (!LargeWorld.main) return FcsLocalization.Localize(\"<Unknown>\");\n"
          "            return FcsLocalization.TranslateBiome(LargeWorld.main.GetBiome(base.transform.position));\n"
          "        }",
          "display board biome")


# ------------------------------------------------- optional platform pad strip
PLATFORM_CLEANER = r'''using System;
using System.Collections.Generic;
using FCSCommon.Utilities;
using UnityEngine;

/// <summary>
/// Optional (off by default) removal of the HabitatPlatform rocket constructor pad.
///
/// The platform is assembled from the vanilla rocket-platform prefab:
///   Base/rocketship_platform/...        -> the deck the player stands on
///   Base/RocketConstructorPlatform      -> the raised launch pad on top of it
///
/// Only the second path is touched - matching "rocketship_platform*" by name (an
/// earlier attempt) also removed the deck, which is why the platform lost its
/// model and the generated floor showed through.
/// </summary>
public static class FcsPlatformCleaner
{
    private const float CheckInterval = 5f;
    private const int MaxIdleChecks = 8;

    private static float _nextCheck;
    private static int _idleChecks;
    private static bool _done;

    public static void Tick()
    {
        if (_done) return;
        if (Time.time < _nextCheck) return;
        _nextCheck = Time.time + CheckInterval;

        try
        {
            FcsVisualTuning.EnsureLoaded();
            if (!FcsVisualTuning.HidePlatformRocket)
            {
                _done = true;
                return;
            }

            if (LargeWorldStreamer.main == null || !LargeWorldStreamer.main.IsWorldSettled()) return;

            int removed = 0;
            foreach (Component platform in FindPlatforms())
            {
                if (platform == null) continue;
                removed += Strip(platform.transform);
            }

            if (removed > 0)
            {
                QuickLogger.Info("[FCS] HabitatPlatform: hid " + removed + " rocket constructor pad(s)");
                _done = true;
                return;
            }

            if (++_idleChecks >= MaxIdleChecks)
            {
                _done = true;
                QuickLogger.Info("[FCS] HabitatPlatform: no rocket constructor pad found");
            }
        }
        catch (Exception ex)
        {
            _done = true;
            QuickLogger.Warning("[FCS] Platform cleanup skipped: " + ex.Message);
        }
    }

    private static IEnumerable<Component> FindPlatforms()
    {
        var found = new List<Component>();

        Type tagType = null;
        foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            string name = assembly.GetName().Name;
            if (name.IndexOf("HabitatPlatform", StringComparison.OrdinalIgnoreCase) < 0) continue;
            tagType = assembly.GetType("HabitatPlatform.HabitatPlatformTag", false);
            if (tagType != null) break;
        }

        if (tagType != null)
        {
            try
            {
                foreach (UnityEngine.Object obj in Resources.FindObjectsOfTypeAll(tagType))
                {
                    if (obj is Component component)
                    {
                        found.Add(component);
                    }
                }
            }
            catch (Exception ex)
            {
                QuickLogger.Warning("[FCS] Platform tag lookup failed: " + ex.Message);
            }
        }

        if (found.Count == 0)
        {
            foreach (GameObject root in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (root != null && root.name.StartsWith("HabitatPlatform", StringComparison.OrdinalIgnoreCase))
                {
                    found.Add(root.transform);
                }
            }
        }

        return found;
    }

    private static int Strip(Transform root)
    {
        if (root == null) return 0;

        Transform pad = root.Find("Base/RocketConstructorPlatform");
        if (pad == null || !pad.gameObject.activeSelf) return 0;

        pad.gameObject.SetActive(false);
        return 1;
    }
}
'''


def platform_pad():
    target = HUB / "Compat/FcsPlatformCleaner.cs"
    if not target.exists():
        target.write_text(PLATFORM_CLEANER, encoding="utf-8")
        print("  created: FcsPlatformCleaner.cs")

    p = HUB / "Compat/FcsVisualTuning.cs"
    if "HidePlatformRocket" not in p.read_text(encoding="utf-8"):
        text = p.read_text(encoding="utf-8")
        text = text.replace(
            "    public static bool PortalProximityDimming { get; private set; } = true;",
            "    public static bool PortalProximityDimming { get; private set; } = true;\n"
            "    /// <summary>Opt-in: hide only HabitatPlatform's rocket constructor pad.</summary>\n"
            "    public static bool HidePlatformRocket { get; private set; }", 1)
        text = text.replace(
            '            PortalProximityDimming = num("PortalProximityDimming", 1f) > 0.5f;',
            '            PortalProximityDimming = num("PortalProximityDimming", 1f) > 0.5f;\n'
            '            HidePlatformRocket = num("HidePlatformRocket", 0f) > 0.5f;', 1)
        p.write_text(text, encoding="utf-8")
        print("  patched: platform tuning")

    p = HUB / "Patches/PlayerPatch.cs"
    if "FcsPlatformCleaner" not in p.read_text(encoding="utf-8"):
        text = p.read_text(encoding="utf-8").replace(
            "            FcsBuoyancyGuard.Tick(__instance);",
            "            FcsBuoyancyGuard.Tick(__instance);\n            FcsPlatformCleaner.Tick();", 1)
        p.write_text(text, encoding="utf-8")
        print("  patched: platform tick")


# ----------------------------------------------------------- trash receptacle
def trash_receptacle():
    p = HOME / "Mods/TrashReceptacle/Mono/TrashReceptacleController.cs"
    patch(p,
          "_dumpContainer?.OpenStorage()",
          """        public void OnHandClick(GUIHand hand)
        {
            if (!IsInitialized || Manager == null) return;

            if (Manager.IsDeviceBuilt(TrashReceptaclePatch.TrashReceptacleTabID))
            {
                _dumpContainer.OpenStorage();
            }
        }""",
          """        public void OnHandClick(GUIHand hand)
        {
            if (!IsInitialized) return;

            // The receptacle owns its own dump container; gating the click on
            // Manager.IsDeviceBuilt() meant devices registered to the fallback
            // manager (built on a modded platform) could never be opened.
            _dumpContainer?.OpenStorage();
        }""",
          "trash receptacle click")

    p = HOME / "Mods/TrashReceptacle/Mono/TrashStorage.cs"
    patch(p,
          "if (_mono?.Manager == null) yield break;",
          """        private IEnumerable<TrashRecyclerController> GetRecyclers()
        {
            var recyclers = _mono.Manager.GetDevices(TrashRecyclerPatch.RecyclerTabID).ToArray();""",
          """        private IEnumerable<TrashRecyclerController> GetRecyclers()
        {
            if (_mono?.Manager == null) yield break;

            var recyclers = _mono.Manager.GetDevices(TrashRecyclerPatch.RecyclerTabID).ToArray();""",
          "trash storage manager guard")


# ----------------------------------------------------------- trash receptacle
def trash_receptacle():
    p = HOME / "Mods/TrashReceptacle/Mono/TrashReceptacleController.cs"
    patch(p,
          "_dumpContainer?.OpenStorage()",
          """        public void OnHandClick(GUIHand hand)
        {
            if (!IsInitialized || Manager == null) return;

            if (Manager.IsDeviceBuilt(TrashReceptaclePatch.TrashReceptacleTabID))
            {
                _dumpContainer.OpenStorage();
            }
        }""",
          """        public void OnHandClick(GUIHand hand)
        {
            if (!IsInitialized) return;

            // The receptacle owns its own dump container; gating the click on
            // Manager.IsDeviceBuilt() meant devices registered to the fallback
            // manager (built on a modded platform) could never be opened.
            _dumpContainer?.OpenStorage();
        }""",
          "trash receptacle click")

    p = HOME / "Mods/TrashReceptacle/Mono/TrashStorage.cs"
    patch(p,
          "if (_mono?.Manager == null) yield break;",
          """        private IEnumerable<TrashRecyclerController> GetRecyclers()
        {
            var recyclers = _mono.Manager.GetDevices(TrashRecyclerPatch.RecyclerTabID).ToArray();""",
          """        private IEnumerable<TrashRecyclerController> GetRecyclers()
        {
            if (_mono?.Manager == null) yield break;

            var recyclers = _mono.Manager.GetDevices(TrashRecyclerPatch.RecyclerTabID).ToArray();""",
          "trash storage manager guard")


def main():
    player_lounge_loading()
    led_lights()
    emissive_helper()
    extinguisher_prefab()
    teleporter_power()
    glass_tuning()
    rug_default()
    fountain_water()
    wall_items()
    translations()
    biome_lookup()
    platform_pad()
    trash_receptacle()
    print("round 24 patches applied")


if __name__ == "__main__":
    main()
