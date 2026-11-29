# 简体中文本地化

硬约定：**C# 源码不允许中文字符串**，玩家可见文本一律英文 key 经语言文件解析；
游戏是中文就显示中文，查不到就回退英文原文。三套方案按场景选。

## 先判断文本从哪来

| 文本来源 | 方案 |
|---|---|
| 模组自带的 `Localization/*.json`（Nautilus `RegisterLocalizationFolder`） | **A：补一份 `Chinese (Simplified).json`** |
| Mods 选项的 label / tooltip / 菜单标题（Nautilus 从 cfg 的 Key/Description 生成） | **B：Harmony 前缀 + `AssignTooltip` Postfix**，或 **C：代码里 `Language.main.Get`** |
| 模组自己的"本地化配置项"（SnapBuilder `[Localisation]` 段） | **D：改默认值 + 迁移** |
| cfg 的 `Description`（BepInEx 写进 cfg 注释） | 不用管 |

## A. 补语言文件

上游 `Localization/English.json` 有 N 条，就写一份 **key 完全一致**的 `Chinese (Simplified).json`：

```python
import json
en = json.load(open('Localization/English.json', encoding='utf-8'))
zh = json.load(open('Localization/Chinese (Simplified).json', encoding='utf-8'))
missing = [k for k in en if k not in zh]   # 必须为 0
```

- 文件名必须是 `Chinese (Simplified).json`（`Language.main.GetCurrentLanguage()` 返回的就是这个字符串）。
- **`English.json` 绝不能注册进 Nautilus 的 English 行**——第二次 `RegisterFolder` 会把中文 TechType 名覆盖回 ClassID。
- 反编译归一化时上游中文包可能带错字（QuickSlotsPlus `快捷栁` → `快捷栏`，18 处），顺手修。
- PDA 百科长描述（`EncyDesc_*`）是 `\n\n` 分段，译文保持段落结构；`1. Jaws:` 这类编号保留。
- 生物/物品名用意译，在系列 README 里列原名对照表（DeExtinction：滤球虫、斧尾鱼、吞咽者利维坦……）。

## B. Mods 选项汉化：外置语言包 + Harmony

适用于用 Nautilus `ToModToggleOption` / `ToModSliderOption` 自动生成选项、源码不想大改的模组
（ECC、MoreChipSlots、RadialTabs）。

**原理**：Nautilus 把 `ConfigEntry.Key` 当 label、`Description` 当 tooltip 原样塞进
`uGUI_TabbedControlsPanel.AddHeading / AddToggleOption / AddSliderOption`。在这些方法**前缀**里把 label
换成译文；tooltip 因为 `ref` 写回不可靠，改在 `uGUI_Controls.AssignTooltip` 的**后缀**里直接写
`MenuTooltip.key`。**只替换语言文件里有的字符串**，其他模组不受影响。

```
<模组>/language/Chinese (Simplified).json      # key = 英文原句
```

```json
{
  "TooManySlots": "更多装备槽",
  "8 ChipSlots": "8 个芯片槽",
  "Adds 6 extra chip slots + bonus slots": "增加 6 个额外芯片槽（含身体 / 头部 / 手套 / 脚部的附加槽位）"
}
```

代码模板见 `templates/OptionsLocalization.cs` + `templates/Localization.cs`。要点：

- `Language.main` 在插件 `Awake` 时**还没就绪**，字典要**懒加载**（首次 `Translate` 时读文件）。
- `AddSliderOption` 有两个重载，补丁必须指定完整 12 参签名（`harmony-pitfalls.md` §1）。
- 多个模组都打这三个补丁时互不干扰（各查各的字典），只多几次字典查找。
- **label 的 `ref` 写回有效**（ECC / MoreChipSlots / RadialTabs 实机确认）；tooltip 走 Postfix。

## C. 代码里 `Language.main.Get`

适用于源码可控、文本本来就是硬编码字符串的地方（DeExtinction）：

```csharp
private static string Translate(string key) => Language.main != null ? Language.main.Get(key) : key;

var option = ModToggleOption.Create(id, name, isSpawningEnabled, Translate(Tooltip));   // key = 英文原文
ErrorMessage.AddMessage($"<color=#FFA000>{Translate("Restart required for settings changes to apply")}</color>");
```

key 就是英文原句，语言包里加对应条目；查不到 `Language.main.Get` 返回 key 本身，**降级正确**。

菜单标题在 `ModOptions` 构造函数里定，那时 `Language.main` 为 null → **override `BuildModOptions`**：

```csharp
public override void BuildModOptions(uGUI_TabbedControlsPanel panel, int modsTabIndex, IReadOnlyCollection<OptionItem> options)
{
    panel.AddHeading(modsTabIndex, Language.main != null ? Language.main.Get(Name) : Name);
    foreach (var option in options) option.AddToPanel(panel, modsTabIndex);
}
```

19 个生物开关的 label 本来就是 `Language.main.Get(techType)`，语言包补上就自动中文。

## D. 模组自己的本地化配置项：改默认值 + 迁移

SnapBuilder 的 `[Localisation]` 段是 11 个 `ConfigEntry<string>`，作者设计成玩家自改文案。
**BepInEx 对已存在的 cfg 不覆盖默认值**，所以光改 `defaultValue` 老用户看不到：

```csharp
public static void Initialise()       // 在 OnEnable 里调用
{
    Migrate(ToggleSnapping, "Snapping", "吸附");            // 值 == 旧英文默认 → 换中文
    Migrate(ToggleFineSnapping, "Fine snapping", "精细吸附");
    ...
}
private static void Migrate(ConfigEntry<string> entry, string englishDefault, string chinese)
{
    if (entry.Value == englishDefault) entry.Value = chinese;   // 玩家自定义过的不动
}
```

同时把 `defaultValue` 改成中文，新装直接中文。玩家想改回英文直接编辑 cfg。

## 原 FCS 系列的汉化（大词典方案）

FCS 三插件共享一份大词典但只放 FCS 内容；CNR / HabitatPlatform 各自维护 `language/`；MCU / CNU 的 DLL
不读 language，由 CNR 的 `Localization.LoadSiblingFolders()` 扫描注册（排除 FCS、跳过 `English.json`）。
`SmlAssets` prefab 工厂统一 `FcsLocalization.LocalizeChildText()`（uGUI Text / TextMesh / TMP 反射、trim、
忽略大小写）；动态弹窗 `Initialize` 时再跑一次；富文本 tooltip 用 `LocalizeEmbedded()` 做子串替换。

改写英文文案的铁律：**正则必须吃掉原句末尾标点**，否则 `LocalizeKit` 查不到词条静默回退英文。
`clean_language` 不可过滤单字中文（低/空/高），最小长度 1。

## 验证

- 日志里 `Loaded Chinese (Simplified) options text (N entries)` 要出现。
- 用户实机截图：菜单标题、每个 label、hover tooltip 都中文。
- Tooltip 方案（Postfix 改 `MenuTooltip.key`）**只有在用户打开选项页时才触发**，日志没出现 `[options] tooltip`
  不代表失败，要提醒用户看一眼。

## 翻译质量

PDA 百科用学术口吻：`Body Plan:` → `体型结构：`、`Behavior:` → `习性：`、`Assessment:` → `评估：`、
`1. Jaws:` → `1. 颚部：`。物品 tooltip 短句直译。保持原作的冷幽默（"How did you pick this up?"
→ "你到底是怎么把这玩意儿捡起来的？"）。
