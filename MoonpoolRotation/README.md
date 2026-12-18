# Moonpool Rotation（月池旋转）

让**月池（Moonpool）在载具停靠时平滑旋转对准位置**，取代原版让载具在对接开始前自行瞬间转向的表现。适用于海蛾号（Seamoth）与海虾号（PRAWN Suit）。

> 来源：反编译自 Nexus 成品 DLL **v1.1.3**（`Moonpool_Rotation.dll`），按真实游戏程序集重新编译。作者 **Ungeziefi**（命名空间 / 插件 GUID）。
> 依赖 **BepInEx 5.4.23.x** + **Nautilus**（`com.snmodding.nautilus`，`BepInDependency` 硬依赖，用于配置 / Mods 选项页）。仅适用于 `Subnautica.exe`（初代《深海迷航》）。
> 插件 GUID：`Ungeziefi.Moonpool_Rotation`；程序集名：`Moonpool_Rotation`；版本：`1.1.3`。

## 安装

解压到 `BepInEx/plugins/`，目录名为 `Moonpool_Rotation`（与上游一致）：

```
BepInEx/plugins/Moonpool_Rotation/
├── Moonpool_Rotation.dll
├── DOTween.dll                  # 上游自带的 DOTween 运行库（原样保留）
├── language/
│   ├── Chinese (Simplified).json
│   └── English.json
└── LICENSE.txt
```

需要前置：**Nautilus**。无 Assets / bundle，无 `Configurations/` 目录。
若旧版本装在 `plugins/Tobey/...` 等其它子目录，请删除旧目录，否则同一插件可能被加载两次。

## 玩法与参数

- **触发时机**：`VehicleDockingBay.LateUpdate` 的 Harmony 前缀。当功能开启、当前没有月池正在旋转、且 `VehicleDockingBay` 正处于停靠插值状态（`interpolatingVehicle != null`，即载具已进入月池对接触发区、正在被吸入停靠点）时触发。
- **目标对象**：`VehicleDockingBay` 父物体下的 `moon_pool_anim` 子节点（首次使用时查找并按 `VehicleDockingBay` 缓存；找不到则直接放行原版逻辑）。
- **高级旋转（`UseAdvancedRotation`，默认开启）**：
  - 取载具 `transform.forward` 的水平分量（y 置 0 后归一化），让 `moon_pool_anim` 的**世界旋转**瞬间对准载具朝向（`Quaternion.LookRotation(水平朝向, Vector3.up)`），从而在视觉上让月池转过去对准载具；这一帧跳过原版 `LateUpdate`（返回 `false`）。
  - 等待 `WaitBeforeRotation` 秒后，用 DOTween 的 `DOLocalRotate` 以 `Ease.InOutQuad` 缓动把 `moon_pool_anim` 转回原来的本地欧拉角 `localEulerAngles`。
  - 复位时长 = `max(MinimumReturnRotationDuration, Lerp(0.2, MaximumReturnRotationDuration, 旋转角度 / 180°))`，旋转角度取「目标朝向与原世界朝向的夹角」（0°→下限，180°→上限，再由最小复位时长兜底，避免小幅旋转过快）。
  - 载具水平朝向为零向量（例如完全垂直）时不做旋转，直接交还原版逻辑，避免 `Quaternion.LookRotation(Vector3.zero)` 报错。
- **基础旋转（`UseAdvancedRotation` 关闭）**：仅当载具右方向与月池右方向点积 `< 0`（载具朝向与月池相反）时，让 `moon_pool_anim` 绕自身 Y 轴翻转 180°；等待 `WaitBeforeRotation` 秒后，用固定时长 `MaximumReturnRotationDuration` 缓动复位。其它情况放行原版。
- **旋转期间**：同一个时刻只允许一个月池在旋转（全局状态）；旋转期间其它月池以及本帧之后的 `LateUpdate` 都正常运行原版逻辑。
- **解锁条件**：无额外解锁 / 蓝图 / 科技需求，原版月池建成即可用，默认开启。不新增物品、不改存档。

### 选项（Mods 页：月池旋转 / Moonpool Rotation）

由 Nautilus 属性生成，保存在 **`BepInEx/config/Moonpool_Rotation/config.json`**（字段名与上游完全一致，旧配置可直接复用）。

| 界面标签（英 / 中） | JSON 字段 | 默认 | 范围 / 步进 | 说明 |
|---|---|---|---|---|
| `Moonpool Rotation` / `月池旋转` | `[Menu]` 标题 | — | — | Mods 页分类标题 |
| `Enable feature` / `启用功能` | `EnableFeature` | `true` | bool | 总开关；关闭后完全走原版逻辑 |
| `Use advanced rotation` / `使用高级旋转` | `UseAdvancedRotation` | `true` | bool | 开：月池转向匹配载具水平朝向；关：只在朝向相反时翻转 180° |
| `Wait before rotation` / `旋转前等待时间` | `WaitBeforeRotation` | `1.8` 秒 | 0.5–5.0，步进 0.1，格式 `{0:0.0}s` | 对准载具后等待多久开始复位旋转 |
| `Maximum return rotation duration` / `最大复位旋转时长` | `MaxReturnRotationDuration` | `1.5` 秒 | 0.5–5.0，步进 0.1，格式 `{0:0.0}s` | 高级模式旋转角度 180° 时的复位时长；基础模式固定使用该时长 |
| `Minimum return rotation duration` / `最小复位旋转时长` | `MinReturnRotationDuration` | `1.2` 秒 | 0.2–2.0，步进 0.1，格式 `{0:0.0}s` | 最小复位时长下限，防止小幅旋转过快 |

Tooltip（由 `language/Chinese (Simplified).json` 汉化）：

- `When enabled, the moonpool will rotate to match the vehicle's direction instead of just flipping 180 degrees.` → 开启后，月池会旋转以匹配载具的朝向，而不是仅翻转 180 度。
- `Prevents small rotations from being too fast.` → 防止小幅旋转时速度过快。

选项即时生效（每次 `LateUpdate` 都读取当前配置值）；界面标签与 tooltip 通过前缀 / 后缀补丁按当前语言文件替换，英文环境显示原文。

## 与上游 1.1.3 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| **publicized 私有字段访问** | 上游用 publicized 程序集直接读取 `VehicleDockingBay.interpolatingVehicle`（真实程序集里是 `private`） | 改用缓存的 `AccessTools.FieldRefAccess<VehicleDockingBay, Vehicle>("interpolatingVehicle")`，编译期可验证、运行时无反射开销 |
| **`ConditionalWeakTable` 不接受 null** | 查找 `moon_pool_anim` 失败（或父物体为空）时仍执行 `animCache.Add(__instance, null)` → 每帧抛 `ArgumentNullException` 刷日志且功能失效 | 只在找到时写入缓存，找不到直接返回 `true` 放行原版；不再抛异常 |
| **旋转状态卡死** | `isRotatingAny` 只在 `OnComplete` 复位：月池被拆除 / 场景卸载 / 补间被自动 kill 时 `OnComplete` 不触发，标志永久为 `true`，之后所有月池旋转功能失效直到重启游戏 | 补间加 `.OnKill(ResetRotationState)` 与 `.SetLink(moonpoolAnim.gameObject)`（目标销毁自动 kill）；前缀里再用 `currentTween.IsActive()` 做兜底恢复；所有参数校验通过后才置 `isRotatingAny = true` |
| **复位时长角度算错** | `Quaternion.Angle(moonpoolAnim.rotation, Quaternion.Euler(localEulerAngles))` 把世界旋转与本地欧拉角直接比较；月池底座有旋转时角度错误 | 赋值前先记录原世界旋转 `originalRotation`，用 `Quaternion.Angle(targetRotation, originalRotation)` 计算；父物体无旋转时结果与原版一致 |
| **零向量 `LookRotation`** | 载具水平朝向为零向量时仍调用 `Quaternion.LookRotation`（Unity 报错并返回 identity），且该帧跳过原版逻辑 | 判断水平分量模长 `< 1e-6` 时放弃本次旋转并返回 `true`，交还原版处理 |
| **空引用保护** | `vehicleTransform`、补间目标未判空 | 校验 `vehicleTransform != null`、`moonpoolAnim != null` |
| **补丁异常隔离** | `Harmony.CreateAndPatchAll` 无 `try/catch`，任一打补丁失败会让 `Awake` 抛出 | 包进 `try/catch`，失败只记一条 `LogError`，未打上的补丁由原版行为兜底 |
| **日志 / 版本检测** | 反编译确认 DLL 内**没有**版本 / 更新 / 网络检测，也没有刷屏日志，仅 `Awake` 一行 `Plugin Ungeziefi.Moonpool_Rotation is loaded!` | 保留一行加载日志 `Moonpool Rotation 1.1.3 loaded`；无其它日志 |
| **本地化（新增）** | Mods 菜单标题、标签、tooltip 全英文 | 新增 `language/Chinese (Simplified).json` + `English.json`（8 个键一一对应；`English.json` 仅作键表，**不注册**进 Nautilus 的 English 行）；新增 `Localization.cs`（按当前语言懒加载并缓存）与 `OptionsLocalization.cs`（`AddHeading` / `AddToggleOption` / `AddSliderOption` 前缀改标签，`uGUI_Controls.AssignTooltip` 后缀改 `MenuTooltip.key`） |
| **DOTween 依赖** | 包内自带 `DOTween.dll` 并被代码实际使用（`DOTween.Sequence`、`DOLocalRotate`、`SetEase(Ease.InOutQuad)`、`OnComplete`） | 保留并原样分发同一份 `DOTween.dll`（二进制未改，MD5 一致），放在插件目录与 DLL 同级；`src/Moonpool_Rotation/lib/DOTween.dll` 供编译引用，`package.py` 打包进 zip |

**没动的**：

- 配置字段名、默认值、滑块范围 / 步进 / 格式、`[Menu("Moonpool Rotation")]` 标题、cfg 路径与 JSON 结构、命名空间、插件 GUID、程序集名、版本号 `1.1.3`。
- 旋转核心表现：高级模式水平朝向 `LookRotation` 对准、基础模式 `dot(right, right) < 0` 才翻转 180°、`WaitBeforeRotation` 后 `DOLocalRotate(localEulerAngles, duration)` 以 `Ease.InOutQuad` 复位、时长公式 `Max(Min, Lerp(0.2, Max, angle / 180))`、高级模式触发当帧返回 `false` 跳过原版一次、旋转期间其它 `LateUpdate` 走原版。
- `PluginInfo` 静态类：上游遗留死代码（常量与 `Main` 不一致、无引用），保留以维持业务类型清单一一对应。
- 上游包内 `DOTween.dll` 二进制本身不做反编译修改。

## 依赖

- BepInEx 5.4.23.x（x64）
- **Nautilus**（`com.snmodding.nautilus`，硬依赖：配置 / Mods 选项页）
- 随包附带：**DOTween**（上游自带 `DOTween.dll`，未改动；放到插件目录根即可被 Mono 自动加载）
- 游戏内运行库：`Newtonsoft.Json`、`UnityEngine.*`、`Assembly-CSharp`（均由游戏 / BepInEx 提供，不随包分发）

## 目录

- `src/Moonpool_Rotation/`：源码 + csproj + `language/` + `lib/DOTween.dll`
  - `Main.cs`：插件入口（`BepInPlugin` / `BepInDependency`、`Harmony.CreateAndPatchAll` try/catch、单行加载日志）
  - `Config.cs`：Nautilus `ConfigFile` 选项定义（`[Menu]` / `[Toggle]` / `[Slider]`）
  - `MoonpoolRotation.cs`：`VehicleDockingBay.LateUpdate` 前缀、目标查找缓存、DOTween 旋转与生命周期保护
  - `Localization.cs`：按语言懒加载 `language/*.json`
  - `OptionsLocalization.cs`：Nautilus 选项界面标签 / tooltip 汉化补丁
  - `PluginInfo.cs` / `Properties/AssemblyInfo.cs`
- `work/original/`：上游原包解压（不入库）
- `work/decompiled/`：ilspycmd 反编译产物（不入库）
- `work/package.py`：打包 `月池旋转_Nautilus_v1.1.3.zip` 到 `release/`
