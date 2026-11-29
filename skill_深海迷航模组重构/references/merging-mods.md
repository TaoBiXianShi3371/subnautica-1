# 合并两个模组（最小化改动）

用户要"仓库里少一个模组、配置集中管理"时的标准做法。核心是**搬运，不是重写**——
合并的风险来自改动量，不来自合并本身。

## 第一步：可行性判断（动手前必做）

| 检查项 | 方法 | 结论怎么用 |
|---|---|---|
| **补丁目标是否重叠** | `grep -h "HarmonyPatch(typeof" */Patches/*.cs` 两边各列一份 | 零重叠 → 直接搬；有重叠 → 看下一行 |
| **重叠处是不是都 Postfix** | 看补丁方法上的特性 | 都是 Postfix → Harmony 允许挂多个，互不覆盖，**不用合并逻辑**；有 Prefix `return false` 的 → 必须合并 |
| **是否共享同一框架** | `dnfile` 读 `AssemblyRef` | 都依赖 Nautilus → 配置系统可以合并；一个有 Nautilus 一个没有 → 要么加硬依赖要么砍 |
| **配置系统** | 看 `Settings : ConfigFile` 还是 BepInEx `ConfigFile` / Newtonsoft | 同一套 → 字段直接并；不同套 → 统一成 Nautilus `ConfigFile` 或 BepInEx |
| **资源** | 包里有没有 bundle / png | 跟着代码搬，`LoadAssets` 的路径逻辑通常相对程序集目录，不用改 |
| **死代码** | `grep -rn "<类名>"` 无引用 | 不搬，README 说明 |
| **作者源码** | Nexus → GitHub 搜 | 有同版本源码优先（本例两个都找不到） |

CustomizedStorage2 + AdvancedInventory 的判定结果：11 个补丁 1 处重叠（都是 Postfix）、
同框架、同配置系统 → 可行，搬运即可。

## 第二步：确定"谁是主体"

选**配置字段多、GUID 更可能被玩家 cfg 引用**的那个当主体（本例 CustomizedStorage2：24 个字段）：

- 保留它的 **GUID、Harmony ID、配置类名** → 老玩家的 cfg **零迁移**
- 另一个模组的设置作为**新字段**并入主体的 `Settings`
- 版本号升到 `2.0.0`（功能合并）

## 第三步：搬运清单

被吸收的一方，逐项处理：

| 它的组件 | 处理 | 为什么 |
|---|---|---|
| 业务代码（`Main.cs`、`Patches/`） | **原样复制**到子目录，命名空间**不变** | 零改动 |
| 对自己 `Plugin.XXX` 的引用 | 加一行 `using Plugin = <主体>.Plugin;` 别名 | 代码一行不改 |
| 它的 `Plugin.cs`（第二个 `BaseUnityPlugin`） | 删；初始化逻辑**按原顺序**搬进主体 `Awake` | 一个程序集只能有一个插件入口 |
| 它的 `Settings.cs`（第二个 `ConfigFile` / `[Menu]`） | 删；字段搬进主体 `Settings`，默认值不变 | 只能有一个 cfg |
| `PluginInfo.cs`、`AssemblyInfo.cs`、polyfill 目录 | 删 | 编译产物 |
| 无引用的类 | 删，README"没动的"段落注明 | 死代码 |
| 资源 bundle | 放 `assets/`，csproj `Link` 到输出根目录 | 保持 `LoadAssets` 的相对路径 |

**主体的改动只有三处**：`Awake`（并入初始化 + 分步 try/catch）、`Settings`（加字段）、选项面板（加选项 + 回调 case）。

## 第四步：必做的四个保护

1. **`Awake` 分步 try/catch**：资源加载失败不能拖垮尺寸补丁（ResourceMonitor 教训）。
2. **可选性补偿**：合并后失去"只装一个"的选择 → 加一个 `Enable<X>` 开关，默认开，在被吸收方的入口函数第一行 `if (!Settings.EnableX) return;`。
3. **旧目录说明**：README 写死"装过 `<被吸收方>` 的必须删掉旧目录"，否则同一逻辑加载两遍。
4. **类型清单对比**：合并后的业务类型 = 两边原有业务类 − 被吸收的入口类 − 死代码 + 辅助类。
   `comm -23` 的输出里**只允许**出现预期删除的那几个。

## 第五步：汉化

被吸收方的 label（如 `Maximum Visible Rows`）与主体原有的英文 label 一起进 `language/Chinese (Simplified).json`，
用 `AddHeading / AddSliderOption / AddToggleOption` 前缀替换。主体若已有别的语言硬编码
（如 CustomizedStorage2 的俄语 `if (Russian) return "…"`），**不要动它**——前缀查不到俄语 key 就原样保留，俄语玩家不受影响。

## 合并时不该做的事

- **不要重写任何一方的算法**——哪怕它看起来很屎（如 CS2 的硬编码位置表）。用户要的是"少一个模组"，重写是另一个任务，写进 README 的"已知限制"让用户决定。
- **不要改被吸收方的命名空间**——改了等于全文件 diff，失去了"搬运"的可审计性。
- **不要新建 GUID**——老玩家的 cfg 全丢。

## 本例的数字

- 代码：CS2 1139 行 + AI 776 行 = 1915 行；合并后删了 AI 的 3 个入口类 + 2 个死代码类
- 编译错误：`ref` 归一化 + `Object` 别名 + 2 处 publicized（`Inventory._container` 有公开 `container`；`BaseBioReactor._container` 走 FieldRef）+ `BepInDependency` 丢参数
- 新增：`MaxRows`、`EnableScrolling`、28 条汉化、`StorageAccess`
- 产物 4 文件 17KB（DLL + 3.4KB bundle + 语言 + LICENSE）
