# Blueprints Improved UI（蓝图界面优化）

把 PDA「蓝图」标签页的配方图标压缩到 1×1 背包格大小，并缩小进度条与图钉，让一屏显示更多蓝图、少滚动。

## 使用方式

装上即生效。打开 PDA → 蓝图标签页即可看到更紧凑的配方列表。无配置、无选项、无依赖（仅 BepInEx + Harmony）。

## 与上游的差异

| 项 | 说明 |
|---|---|
| 基线 | 作者源码（`GreaterDane42/Subnautica-Mods`，`living-large-updates` 标签，v1.0.2），与成品 DLL 行为一致 |
| 删除死代码 | `BlueprintScreenResizer.cs` 顶部的 `using static VFXParticlesPool;`（从未被引用） |
| 加固 | `Main.Awake` 的 `harmony.PatchAll()` 包进 `try/catch`，单个补丁失败不会拖垮整个插件（失败让原版接手） |
| 未改动 | 三处 Harmony Postfix 的尺寸 / 偏移参数与逻辑原样保留 |

## 说明

- 纯 UI 模组，无 Nautilus 依赖、无配置、无玩家可见文本，因此没有语言包。
- 补丁目标 `uGUI_BlueprintEntry` / `uGUI_BlueprintProgress` / `uGUI_BlueprintsTab` 及其字段
  （`title` / `amount` 为 `TextMeshProUGUI`、`bar` 为 `Graphic`、`pinHover` 为 `RectTransform`）已按当前游戏程序集核对。
