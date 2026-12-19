# Cyclone（气旋）

为《深海迷航》4546B 星球表面添加持续演变的动态天气系统：气压、气温、湿度、风、降水随游戏日循环变化，包含晴天 / 雨天 / 风暴 / 雾四种天气，以及闪电、雷声延迟、水龙卷、红色精灵、热闪电、彩虹、水面涟漪、镜头雨滴、晨雾、流星雨与「气象扫描仪」芯片；按 `Delete` 可打开游戏内天气控制面板。
上游 Nexus 页面：<https://www.nexusmods.com/subnautica/mods/4272>。

> 来源：反编译自 `Cyclone0.1.7 4272 0.1.7 2026-11-21T14-10Z 5so0tksY7.zip` 中的 `Cyclone/Cyclone.dll`（v0.1.7，已是 BepInEx + Nautilus 插件），
> 按真实游戏程序集（`Assembly-CSharp` / `UnityEngine.*` / `BepInEx` / `Nautilus`）重新编译。程序集 `Cyclone.dll`，版本 `0.1.7`。
> 插件 GUID：`com.nexucfluxdev.cyclone`；作者：`nexucfluxdev`（取自 GUID；原程序集标题为 `Stormfront`）。

## 安装

解压到 `BepInEx/plugins/`，目录结构（上游包内容原样保留，另加简体中文语言包与 `LICENSE.txt`）：

```
BepInEx/plugins/Cyclone/
├── Cyclone.dll
├── rain.wav  wind.wav  thunder1.wav  thunder2.wav  thunder3.wav  thunder4.wav
├── language/
│   ├── English.json              （仅作键表，不注册给 Nautilus）
│   └── Chinese (Simplified).json
├── README.txt                    （上游原说明）
└── LICENSE.txt
```

前置：**BepInEx 5.4.23+**、**Nautilus**（`com.snmodding.nautilus`；上游声明为软依赖，只保证加载顺序，实际必须安装，否则插件无法注册物品/语言）。
音频（`rain.wav`、`wind.wav`、`thunder1~4.wav`）必须与 `Cyclone.dll` 同目录；插件运行时从 DLL 所在目录加载它们。

配置保存在 `BepInEx/config/com.nexucfluxdev.cyclone.cfg`（BepInEx `ConfigFile`）。插件目录里没有任何 `Configurations/*.json`。

## 玩法与机制

### 天气循环

- 每个游戏日开始抽取当天天气（`TodayWeather`）与明天天气（`TomorrowWeather`）；**天气只影响海面玩法**（水面以上）。
- 四种天气与强度（`CurrentIntensity`，平滑渐变，过渡速率 `0.15/s`）：
  | 天气 | 目标强度 | 降水 | 说明 |
  |---|---|---|---|
  | `Clear` 晴天 | 0 | 无 | 默认概率 55% |
  | `Fog` 雾 | 1 | **无**（纯雾） | 强度 1 的浓雾，独立第四种天气，默认概率 10% |
  | `Rain` 雨天 | 2 | 雨滴粒子 + 雨声 | 默认概率 25% |
  | `Storm` 风暴 | 3 | 暴雨 + 风 + 闪电 | 剩余概率（默认 10%） |
- 每日概率来自 `ProbClear / ProbRain / ProbFog`（面板显示剩余为风暴概率），随机值依次落入三档，其余为 `Storm`。
- 每种天气持续时长在该天气的 `Min*Minutes`–`Max*Minutes` 内随机（乘 60 换算秒，最低 30 秒）。
- 天气/预报/历史通过 `PlayerPrefs` 持久化（键 `Cyclone_Today`、`Cyclone_Tomorrow`、`Cyclone_DayTimer`、`Cyclone_Hist_0..4`），每 30 秒与退出时保存；不随存档槽位隔离。

### 大气物理与视觉效果

- **气压 / 气温 / 湿度**：气温随强度在 25→15 °C 间移动；气压 1013→990 hPa、湿度 45→98%；每 5 秒计算气压趋势 `PressureTrend`，`|趋势| > 0.5` 时标记 `ForecastUnstable`。
- **风**：按强度取随机风速（晴天 1–5、多云 3–7、雨天 5–10、风暴 10–18 或 15% 概率 18–25 m/s）再乘 `WindStrength`；风向每 15–30 秒重选并缓慢旋转，输出 8 方位罗盘 `CompassHeading`；靠近水龙卷时风速最低按 30–50 m/s 计算。
- **雾**：`ApplyAtmosphere` 按强度插值 `FOG_DENS_ABOVE = {0.0002, 0.0008, 0.002, 0.0034}`；`Fog` 天气在 20 秒内淡入到 `FogDensity`（默认 0.012）并把雾色调向 `FOG_WEATHER_COLOR`；晨雾在晴天 05:00–09:30 额外加最多 `0.01 × MorningFogIntensity`（强度 ≤0.5 时生效）。
- **水下变暗**：强度 ≥0.5 且相机在水下时，按相机深度 0→2.5 m 渐变降低环境光/雾色/雾浓度/反射/环境光强度（`ApplyUnderwaterDarkness`）。
- **雨**：强度 >1 时生成跟随玩家的 `ParticleSystem`（半径 90、最大 8000 粒子、碰撞层排除 `Player`/`Water`、落到水面 y≤0.05 杀粒子）；雨声从 `rain.wav` 循环播放，水下/遮蔽处降低音量；雨天/风暴颜色区分昼夜。
- **风/雨声音**：`windSource` 在风暴 >2.5 时音量 0.55、雨天 >1.5 时 0.15（水下静音、遮蔽处 ×0.35）；`rainSource` 音量随强度和深度变化。
- **闪电**（强度 >2.7 的深度风暴）：每 `MinThunderDelay`–`MaxThunderDelay` 秒触发一次；距离玩家 100–1500 m；屏幕闪光 `LightningFlashIntensity * 4`（0.12 秒）；`ThunderWithDelay` 按声速 `331.3 + 0.606 × 气温` 计算延迟（`EnableThunderDelay` 开）或立即播放（关）， underwater 按深度衰减、遮蔽处 ×0.7；同时调用 `LightningStrikeSystem.TryStrikePlayer`。
- **雷击玩家**：每次落雷按 `LightningStrikeChance`（默认 0.5%）判定命中（水下/遮蔽处不可命中）；命中后 0.1 秒结算：`LightningSurviveChance`（默认 1.2%）生还 → 受到 35 点 `Electrical` 伤害并提示"你在雷击下生还了！"，否则 10000 点致命伤害并提示"你被闪电击中了！"。
- **空中闪电**：`SkyLightningRenderer` 用 `LineRenderer` 绘制折线闪电 + 分叉 + 地面冲击光；最多 6 道，寿命 0.28 秒；受 `EnableSkyLightning` 开关控制（见"修掉的 bug"）。
- **红色精灵**（风暴 >2.7、水面以上、未遮蔽）：每 4 秒检查，0.9% 概率触发；300 m 高度、700–1400 m 距离的红色线束 + 暖色点光，持续 0.35 秒。
- **热闪电**（`EnableHeatLightning`，晴天强度 ≤0.5 的夜晚）：6–18 秒间隔，在 1500–3000 m 外生成暖色闪光与低透明度闪电。
- **水龙卷**（风暴且强度 >2.7）：每 45 秒检查，7% 概率生成；距玩家 400–700 m，寿命 90–180 s，漏斗高 900 m（110 环 × 40 段程序化网格 + Perlin 纹理 + 喷雾/云帽粒子 + `wind.wav` 循环声）；水平牵引半径 300 m，对玩家刚体施加 18、对载具 27（加速度模式 5）的拉力；生成时提示"附近形成了水龙卷——请远离！"；离开风暴立即消散。
- **彩虹**：从雨天/风暴转为晴天时触发一次，位于玩家前方 1200 m、高 75 m，持续 180 秒（5 秒淡入、25 秒淡出，仅白昼强度 ≥0.25 且晴天可见，水下/遮蔽处隐藏）。
- **水面涟漪**（`EnableWaterRipples`，强度 >1 时）：跟随玩家的 70×70 环形粒子系统，发射率随强度 20→200。
- **镜头雨滴**（`EnableLensDrops`，强度 >1）：`OnGUI` 绘制 512×512 程序化雨滴纹理，随湿度（wetness）淡入淡出并缓慢下滑；`LensDropsIntensity` 调透明度。
- **流星雨**（`EnableMeteorShower`，晴夜、未遮蔽）：每 30 秒检查，`MeteorShowerChance`（默认 8%）触发；每次 `MeteorsPerShower` 颗（默认 20），下落间隔由 `MeteorSpawnGap` 决定（×0.6~1.6 随机），生成于 800–1200 m 高、2000–5000 m 外，速度 400 m/s，寿命 3 秒，同时最多 4 颗。
- **太阳能板**：`SolarPanelWeatherPatch` 给 `SolarPanel.GetRechargeScalar()` 加后置补丁，乘以 `Mathf.Lerp(1, SunDimFactor, intensity/3)`（默认风暴强度 3 时输出降为 35%）；找不到方法时回退包裹 `SolarPanel.Update` 的 `powerRate` 字段。
- **uSkyManager 兼容**（可选第三方天空插件）：若存在 `uSkyManager` 类型，则对其相关方法打后置补丁，按天气强度调整其天光/雾/云等字段（无该类型时静默跳过，Debug 级日志）。
- **天气控制面板**：游戏内随时按 **`Delete`** 开/关 IMGUI 窗口；打开时 `InputBlocker` 拦截除 `Delete` 与滚轮外的 `UnityEngine.Input` 键盘/鼠标/轴输入并释放鼠标。分为 6 个标签页：
  `天气`（各天气时长/概率/雾浓度/雨量/阳光衰减/晨雾）· `风暴`（闪电间隔/概率/闪光/风力/海浪/视觉开关/拟真开关/流星雨实时调节）· `预报`（扫描仪与 HUD 开关、配方说明）· `历史`（最近 5 个游戏日柱状图、当前日信息）· `调试`（强制四种天气、触发彩虹、生成空中闪电、强制雷击、生成红色精灵、生成/移除水龙卷、触发流星雨、给予气象扫描仪、当前状态信息）· `关于`。
  面板底部标注设置保存到 `BepInEx/config/`；滑块改动即时写入 CFG，所有参数实时生效（天气时长只影响下一次抽取）。

### 物品：气象扫描仪芯片（Weather Scanner Chip）

- **ClassID / TechType 名**：`CycloneWeatherScanner`；显示名 `Weather Scanner Chip`（中文：`气象扫描仪芯片`）；描述 `Equip in chip slot to see weather forecast.`（中文：`装备到芯片槽后即可查看天气预报。`）。
- **类型 / 装配**：`EquipmentType.Chip`（芯片槽，`SetEquipment`），配方和装备类型通过 Nautilus 注册。
- **解锁条件**：**开局即解锁**，无前置 TechType、无需扫描碎片——注册时调用 `KnownTechHandler.UnlockOnStart(techType)`，并有 `KnownTech.Initialize` 后置补丁再次 `KnownTech.Add(techType, false)` 兜底（老存档同样直接解锁）。
- **制作地点与配方**：制造器（`CraftTree.Type.Fabricator`）→ `Personal` → `Equipment`（个人 → 装备）。产出 1 个：
  | 材料 | 数量 |
  |---|---|
  | 钛 `Titanium` (16) | 1 |
  | 接线盒 `WiringKit` (33) | 1 |
  | 铜 `Copper` (7) | 1 |
  | 玻璃 `Glass` (15) | 1 |
- **物品预制体**：`WeatherScanner_Prefab` 由程序生成（Cube 机身 + 屏幕，`Pickupable` + `Rigidbody` + `TechTag` + `PrefabIdentifier("CycloneWeatherScanner")`），无需 AssetBundle；图标优先读取 DLL 同目录的 `scanner_icon.png`，否则用程序生成的 256×256 闪电芯片图标。
- **效果**：装备到芯片槽后右侧显示天气扫描仪 HUD（天气图标、时间、今天/明天天气、气温、气压趋势、风向风速、湿度、最近 180 秒气压曲线、当日进度、警报）；未装备时只在 HUD 右侧显示天气图标 + 风速（`EnableHudIcon`）。调试面板"给予气象扫描仪芯片"可直接获得。

### PDA 资料库

- 条目 key `CyclonePhysicsMechanics`，路径 `Databank/Cyclone`，标题 `Cyclone: Atmospheric Physics`（中文：`Cyclone 大气物理学`），英文正文由 `PhysicsEntry.BuildBody()` 生成（14 节大气模型参考）；简体中文正文见语言包 `EncyDesc_CyclonePhysicsMechanics`。
- 解锁方式：进入游戏后首次 `WeatherManager.Update` 时调用 `PhysicsEntry.TryUnlock()` 解锁（见"修掉的 bug"），并提示"资料库已更新：Cyclone 大气物理学"。

## 参数与配置项（CFG：`BepInEx/config/com.nexucfluxdev.cyclone.cfg`）

所有键均为 BepInEx `ConfigFile` 条目；"面板范围"是游戏内控制面板滑块/概率滑块的可调范围（CFG 文件本身不加 `AcceptableValueRange`，保持上游行为）。

| 段 | cfg 键 | 默认值 | 面板范围 / 类型 | 面板标签（中文） | 说明 |
|---|---|---|---|---|---|
| Weather | `MinClearMinutes` | 8 | 0.5–30 | 最短晴天时长（分钟） | 晴天最短持续分钟 |
| Weather | `MaxClearMinutes` | 15 | 0.5–60 | 最长晴天时长（分钟） | 晴天最长持续分钟 |
| Weather | `MinRainMinutes` | 3 | 0.5–20 | 最短雨天时长（分钟） | 雨天最短持续分钟 |
| Weather | `MaxRainMinutes` | 8 | 0.5–40 | 最长雨天时长（分钟） | 雨天最长持续分钟 |
| Weather | `MinStormMinutes` | 2 | 0.5–15 | 最短风暴时长（分钟） | 风暴最短持续分钟 |
| Weather | `MaxStormMinutes` | 5 | 0.5–30 | 最长风暴时长（分钟） | 风暴最长持续分钟 |
| Weather | `MinFogMinutes` | 2 | 0.5–20 | 最短雾天时长（分钟） | 雾最短持续分钟 |
| Weather | `MaxFogMinutes` | 6 | 0.5–40 | 最长雾天时长（分钟） | 雾最长持续分钟 |
| Weather | `ProbClear` | 0.55 | 0–1 | 晴天概率 | 每日抽到晴天的概率 |
| Weather | `ProbRain` | 0.25 | 0–1 | 雨天概率 | 每日抽到雨天的概率 |
| Weather | `ProbFog` | 0.1 | 0–0.5 | 雾天概率 | 每日抽到雾的概率；剩余概率归风暴 |
| Effects | `RainParticlesPerSec` | 2500 | 200–8000 步进 1 | 雨量密度（粒子/秒） | 雨粒子发射基准（实际发射率再乘强度系数，钳制 20–2000/s） |
| Effects | `FogDensity` | 0.012 | 0.002–0.03 | 雾浓度（雾天） | 雾天天气的目标雾浓度 |
| Effects | `SunDimFactor` | 0.35 | 0–1 | 阳光衰减系数（风暴） | 太阳能板在风暴强度的输出倍率；默认在风暴强度时剩余 35% 输出 |
| Effects | `EnableSkyLightning` | true | 开关 | 空中闪电（LineRenderer） | 是否绘制所有空中闪电（风暴/热闪电/强制雷击） |
| Storm | `MinThunderDelay` | 6 | 2–60 s | 闪电最短间隔（秒） | 两次落雷最短间隔 |
| Storm | `MaxThunderDelay` | 22 | 2–120 s | 闪电最长间隔（秒） | 两次落雷最长间隔 |
| Storm | `LightningStrikeChance` | 0.005 | 0–0.10（显示 0–10%） | 劈中玩家的概率 | 每次落雷命中玩家的概率 |
| Storm | `LightningSurviveChance` | 0.012 | 0–0.50（显示 0–50%） | 雷击生还概率 | 命中后生还（受 35 点电击伤害）的概率 |
| Storm | `LightningFlashIntensity` | 1 | 0.1–3 | 闪光亮度倍率 | `lightningLight.intensity = 4 × 该值` |
| Storm | `WaveAmplitude` | 1.6 | 1–5 | 海浪振幅倍率 | 原设计在风暴时乘到 `WaterSurface.GetHeight`（当前游戏已无此方法，见"已知限制"） |
| Storm | `WindStrength` | 1 | 0–5 | 风力倍率 | 风速/音量随机值倍率 |
| UI | `EnableHudIcon` | true | 开关 | 在 HUD 上显示天气图标 | 未装备扫描仪时显示天气图标与风速 |
| UI | `EnableWeatherPrediction` | true | 开关 | 启用天气预报物品 | 上游只保存/显示该开关，代码中没有实际读取点；本版保持原行为（不生效） |
| UI | `EnableLensDrops` | true | 开关 | 镜头上的雨滴 | 是否显示镜头雨滴 |
| UI | `LensDropsIntensity` | 1 | 0–2 | 镜头雨滴强度 | 镜头雨滴不透明度倍率 |
| Realism | `EnableThunderDelay` | true | 开关 | 真实雷声延迟（声速） | 开=按 `331.3+0.606T` 计算延迟；关=立即播放雷声 |
| Realism | `EnableHeatLightning` | true | 开关 | 夜间远方热闪电 | 晴夜远处无声热闪电 |
| Realism | `EnableWaterRipples` | true | 开关 | 水面雨滴涟漪 | 水面环形涟漪粒子 |
| Realism | `EnableMorningFog` | true | 开关 | 清晨海雾（05:00-09:30） | 晴天清晨海雾 |
| Realism | `MorningFogIntensity` | 1 | 0–2 | 晨雾强度 | 晨雾浓度倍率（最大 0.01 × 该值） |
| Realism | `EnableMeteorShower` | true | 开关 | 晴夜流星雨事件 | 晴夜流星雨 |
| Realism | `MeteorShowerChance` | 0.08 | 0–0.30（显示 0–30%） | 每 30 秒判定的自然触发概率 | 晴夜每次 30 秒检查触发流星雨的概率 |
| Realism | `MeteorsPerShower` | 20 | 3–40（整数） | 每次流星雨的流星数量 | 单次流星雨流星总数 |
| Realism | `MeteorSpawnGap` | 2.5 | 0.5–10 s | 流星下落间隔（秒） | 相邻流星的基准间隔（×0.6~1.6 随机） |

- 面板标签与提示已全部中文化；CFG 的 `Description` 仍为上游英文注释（BepInEx 写入 cfg 文件注释用，不在游戏 UI 显示）。
- 配置项是静态字段，在插件 `Awake` 中 `BindConfig` 一次性绑定；修改后立即生效，无需重启；修改时长只影响之后新抽取的天气日。
- 面板滑块互斥约束：绘制时若 `Min > Max` 会把 `Min` 钳到 `Max`（仅 UI 绘制时）；概率总和可超过 1，超出部分按顺序落入前面的天气，剩余为风暴（`Pick<Clear,Rain,Fog>` 顺序判定）。

## 修掉的 bug / 性能 / 清理

| # | 问题 | 根因 | 改法 |
|---|---|---|---|
| 1 | **雨滴落到水面后不会消失**（`KillBelowWater` 无效） | 反编译/上游 IL 中 `ParticleSystem.Particle val = _pbuf[i];` 后只改了局部副本 `val.remainingLifetime = 0f`，从未写回 `_pbuf[i]`，`SetParticles(_pbuf, ...)` 写回的仍是原粒子 | 命中 `remainingLifetime > 0 && position.y <= 0.05f` 时补上 `_pbuf[i] = val;` 再 `SetParticles` |
| 2 | **关闭"空中闪电"后风暴/热闪电仍然画线** | `EnableSkyLightning` 只在 `SpawnRandomBolt` 与 `SpawnAtPosition` 检查，`SpawnAtDistance`（风暴落雷、热闪电）漏检 | `SkyLightningRenderer.SpawnAtDistance` 入口加 `ConfigManager.EnableSkyLightning.Value` 判断 |
| 3 | **PDA 资料库条目永远不解锁、提示也不出现** | `PhysicsEntry.Register` 在插件 `Awake` 调用 `PDAEncyclopedia.Add(key, false)`；此时 `PDAEncyclopedia` 尚未初始化（`mapping` 为空，`Add` 直接返回 `null`），条目 `unlocked` 保持 false | 拆成 `Register()`（只注册条目）与 `TryUnlock()`；`WeatherManager.Update` 每帧重试（成功后置标志），映射建好后 `PDAEncyclopedia.Add` 返回非空即解锁并显示本地化提示 |
| 4 | **uSky 兼容补丁在晴天每帧全量反射写回/清空** | `USkyWeatherPatch.Postfix` 在强度 <0.01 时每帧执行 `RestoreOriginals` + `ClearCache` | 增加 `_modified` 标志：只有实际修改过才恢复并清空一次；同时删除每次首次运行时的 `LogMembers` 全成员 dump 与 `Collected` 计数日志 |
| 5 | **每帧 GC 分配**：`UpdateAtmospherePhysics` 每帧 `new string[8]` 方位表 | 局部数组每次调用重建 | 提为 `private static readonly string[] CompassNames` |
| 6 | **每帧 GC 分配**：`ShelterHelper.GetCeilingDistance` 每帧 `Physics.RaycastAll` 分配命中数组 | 每帧一次数组分配 | 改为 `Physics.RaycastNonAlloc` + 静态 `RaycastHit[64]` 缓冲 |
| 7 | **每帧 native 调用**：`UpdateRain` 每帧 `rainObj.GetComponent<ParticleSystemRenderer>()` | 未缓存组件 | 新增 `rainRenderer` 字段，在 `StartRain` 缓存、`StopRain` 清空，`UpdateRain` 直接复用 |
| 8 | **非晴天每帧 `SetActive(false)`**：`WeatherManager.Update` 每帧调用 `RainbowController.Hide()` | `Hide()` 无状态判断，反复设置已隐藏对象 | `Hide()` 在 `timer <= 0 && !hasPosition` 时直接 return |
| 9 | **热路径反射**：`SolarPanelWeatherPatch` 备用 `Update` 路径每个面板每帧 `AccessTools.Field` | 反射查找未缓存 | 回退路径在 `TryApply` 时缓存 `_powerRateField`（当前游戏有 `GetRechargeScalar`，走无反射的 `ScalarPostfix`） |
| 10 | **启动/运行日志刷屏与信息 dump** | 上游在启动、每次天气事件、每次闪电/热闪电/红色精灵/流星雨/水龙卷/彩虹触发时打大量 `LogInfo/LogDebug/LogWarning`，`USkyWeatherPatch` 还会 dump `uSkyManager` 全部字段/属性 | 删除全部常规 `LogInfo/LogDebug` 与事件日志；只保留 2 行启动日志（`Cyclone loaded.`、`Cyclone core ready.`）、遗留对象清理警告、异常/致命路径错误与少量警告；可选 uSky/海浪 API 缺失降为 `LogDebug`。无任何"版本检测"逻辑（上游仅有启动横幅 `=== CYCLONE BOOT v0.1.7 ===`，已移除） |
| 11 | 硬编码英文 UI / 提示 / HUD / 资料库 | 上游全部英文字符串硬编码 | 新增 `Localization.cs`（懒加载 `language/*.json`，跳过 `English.json`，`Translate` 查表回退英文）；`language/English.json`（124 条键表，不注册）+ `Chinese (Simplified).json`（124 条全中文：物品名/提示、资料库标题与 14 节正文、控制面板 6 个标签页/滑块/按钮/关于、HUD 标签与警报、所有玩家提示）；C# 源码 0 个中文字符串 |

### 工程归一化（反编译 → 编译通过）

- ILSpy 产物归一化：`((Type)(ref x))._002Ector(args)` → `x = new Type(args)`；`((Type)(ref x)).member` → `(x).member`；`((Type)(object)x)` → `(x)`；`MinMaxCurve/MinMaxGradient/LayerMask.op_Implicit(expr)` → `(expr)`；删除全部 `//IL_xxxx` 注释。
- 补齐真实程序集/嵌套类型：`Particle` → `ParticleSystem.Particle`、`MainModule/EmissionModule/ShapeModule/CollisionModule/...` → `ParticleSystem.*`、`MinMaxCurve/MinMaxGradient` → `ParticleSystem.*`、`WindowFunction` → `GUI.WindowFunction`、`CameraCallback` → `Camera.CameraCallback`。
- 语义修正：`using Object = UnityEngine.Object;` / `using Random = UnityEngine.Random;` 消除 `Object`/`Random` 歧义；`WithFabricatorType((Type)1)` → `WithFabricatorType(CraftTree.Type.Fabricator)`；`Log = ((BaseUnityPlugin)this).Logger` → `base.Logger`。
- `[BepInDependency(/*Could not decode attribute arguments.*/)]` 由原 DLL 特性 blob 还原为 `[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.SoftDependency)]`（GUID `com.snmodding.nautilus`，flags=2 SoftDependency）。
- 编译结果：**0 错误 / 0 警告**（net472，Release）。
- 类型清单对比（`ilspycmd -l c` 旧 vs 新）：29 个业务类型（含 2 个嵌套类；另有枚举 `WeatherState`）一一对应；仅差异为协程状态机/闭包类的编译器命名（`<StrikeRoutine>d__6` → `_003CStrikeRoutine_003Ed__6` 等）、编译器生成的 `EmbeddedAttribute`/`RefSafetyRulesAttribute`，以及新增的辅助类 `Cyclone.Localization`。

## 与上游 0.1.7 的差异

| 类别 | 上游 0.1.7 | 本版 |
|---|---|---|
| 加载框架 | BepInEx 5 + Nautilus（`[BepInPlugin("com.nexucfluxdev.cyclone", "Cyclone", "0.1.7")]`，软依赖 Nautilus） | 相同 GUID / 名称 / 版本 / 依赖类型；程序集用真实游戏程序集重编译 |
| 包内容 | `Cyclone/Cyclone.dll` + 6 个 wav + `README.txt` | 相同 DLL 与 wav 音频（保持上游字节不变）、`README.txt`，另加 `language/English.json`、`language/Chinese (Simplified).json`、`LICENSE.txt` |
| 物品 | `CycloneWeatherScanner`，芯片，制造器 Personal/Equipment，钛/接线盒/铜/玻璃各 1，开局解锁 | 相同 ClassID、配方、位置、`EquipmentType.Chip` 与开局解锁；仅补上中文名/tooltip 与日志清理 |
| 天气逻辑 | 四天气循环、强度渐变、气压/气温/湿度/风、雾、水下变暗、雨、雷声延迟、落雷、红色精灵、热闪电、水龙卷、彩虹、涟漪、镜头雨滴、流星雨、晨雾 | 数值、公式、随机范围、事件间隔全部原样保留 |
| Bug | 水面粒子不消失；关闭空中闪电气仍画线；PDA 条目不解锁；uSky 恢复每帧反射；每帧数组/组件分配 | 见上节 1–9：全部修复/优化，其余行为不变 |
| 日志 | 启动横幅 + 约 20 类 `LogInfo/LogDebug/LogWarning`，uSky 成员 dump | 仅 2 行启动日志 + 错误/警告；无事件刷屏、无成员 dump、无版本横幅 |
| 本地化 | 全英文硬编码 | 124 条中英文语言包；面板/HUD/提示/物品/资料库中文；英文回退正确；`English.json` 不注册进 Nautilus |
| 配置 | `BepInEx/config/com.nexucfluxdev.cyclone.cfg`，35 个键，自定义 `Delete` 面板 | 相同段/键/默认值/面板范围；面板文案汉化；未新增 Nautilus Mods 页 |

**没动的**：
- 天气数值/概率/时长/风、雨、湿度、气压、雾浓度常量与公式（含 `FOG_DENS_ABOVE`、雷声音量/音高、水下变暗参数、光照颜色）。
- 水龙卷几何/粒子/纹理、流星雨、红色精灵、热闪电、彩虹、涟漪、镜头雨滴的渲染参数与生成算法。
- 音频文件（`rain.wav`/`wind.wav`/`thunder1~4.wav`）字节内容与加载方式（`UnityWebRequestMultimedia.GetAudioClip`）。
- 物品 ClassID/TechType、配方、装备槽、解锁逻辑（`UnlockOnStart` + `KnownTech.Initialize` 后缀）、图标程序化绘制、`scanner_icon.png` 可选加载。
- 资料库 key/路径/正文内容（英文原文保留在代码中，中文仅作为语言行）。
- `ConfigManager` 的 35 个 cfg 键、默认值、分段、面板滑块范围、`Delete` 键开关与输入拦截逻辑、`OnGUI` 布局。
- `WeatherManager` 的 `PlayerPrefs` 键名与保存节奏、天气抽取顺序。

## 已知限制 / 未解决

- **海浪振幅倍率 `WaveAmplitude` 在当前游戏版本不生效**：`WaveAmplitudePatch` 尝试反射 `WaterSurface.GetHeight(Vector3)`，但当前 `Assembly-CSharp` 的 `WaterSurface` 已没有该方法（海浪改由位移贴图/着色器处理）；补丁找不到目标后仅打一条 `LogDebug` 并跳过，风暴不会改变原版海浪高度。这是上游在当前游戏版本上的既有失效，未重写海浪系统。
- **资料库正文与代码数值不一致（上游文档遗留）**：`EncyDesc` 英文/中文正文写"气压目标 1025/1005/985、晴天风暴太阳能 10%"等，而实际代码为 `1013→990 hPa`、`SunDimFactor` 默认 0.35（风暴 35% 输出）；为保持上游行为与文案原意，未改代码或数字，这里按原文翻译。
- **`EnableWeatherPrediction` 是上游空开关**：该 cfg 项只在面板中绑定与显示，代码里没有任何读取它的地方（气象扫描仪始终可用）。按"最小改动"保持原状，未把它接到物品注册上。
- **PDA 解锁时机**：改为 `WeatherManager.Update` 首次满足条件时解锁（每帧一次轻量检查直到成功）；若 `PDAEncyclopedia` 初始化异常则 `TryUnlock` 捕获一次错误并停止重试。
- **uSky 兼容**：仅当存在第三方 `uSkyManager` 时启用；字段按名称子串反射匹配（沿用上游规则），未在真实 uSky 环境验证。
- **输入拦截**：`InputBlocker` 仅拦截旧版 `UnityEngine.Input`；若其他模组绕过它直接读取输入（新输入系统），面板打开时仍可能响应，属上游既有设计。
- **存档隔离**：天气状态用 `PlayerPrefs` 全局保存（不随存档槽），为上游设计。
- **未加 Nautilus Mods 选项页**：上游以 `Delete` 自绘面板为唯一调节 UI，其条目不是 `ConfigEntry` 生成的 Mods 项，故未另建选项页（避免重复 UI）；所有选项已在自绘面板汉化。

## 目录

- `src/Cyclone/`：重建源码（26 个业务类源文件 + `Localization.cs`（共 27 个 `.cs`））、`Cyclone.csproj`、`language/English.json`、`language/Chinese (Simplified).json`
- `work/package.py`：从 `work/original/Cyclone/` 取 6 个 wav（不进入 `src/`）+ 编译产物 DLL + 语言包 + `README.txt` + `LICENSE.txt`，打包为 `Cyclone/` 目录结构的 zip，输出到 `release/气旋_Nautilus_v0.1.7.zip`
- `work/original/`（不入库）：上游原包解压（DLL、wav、README.txt）
- `work/decompiled/`（不入库）：ILSpy 反编译参考
- `work/t1.txt` / `work/t2.txt`：旧/新 DLL 类型清单对比
