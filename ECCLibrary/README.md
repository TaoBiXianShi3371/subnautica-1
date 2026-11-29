# ECC Library

给其他模组用的**自定义生物框架**：提供 `CreatureAsset` / `SealedCreatureAsset` 两套 API，
几行代码就能注册一条会游、会吃、会逃、会攻击的鱼或利维坦，自动补齐动画、AI 组件、
可食用 / 可烹饪 / 可腌制数据、PDA 百科条目和生成规则。**本库自己不往游戏里加任何内容**，
所有生物都由依赖它的模组（如 De-Extinction 系列）定义。

> 本目录是从上游 **2.2.5** 的成品 DLL 反编译后重新编译的源码。public API 与上游完全一致，
> 依赖本库的模组无需重新编译。

## 安装

需要 BepInEx 5.4.23.x 与 Nautilus 1.0.0-pre.56。把 `ECCLibrary/` 目录解压到 `BepInEx/plugins/` 下：

```
BepInEx/plugins/ECCLibrary/
├── ECCLibrary.dll
├── ECCLibrary.xml          # 给其他模组开发者看的 API 文档，可删
├── ecc_example_bundle      # 示例生物资源包，仅在打开示例时读取
└── LICENSE.txt
```

## 示例生物与 "Earth shark" 开关

上游包里带了 **4 个示例生物**（给开发者照着写代码用的）：Example Creature（猎物鱼）、
Example Cloned Creature、Example Leviathan、**Example Shark**（评论区说的 "Earth shark" 就是它）。

上游 2.2.5 的行为：

| 生物 | 注册 | 生成 |
|---|---|---|
| Example Creature / Cloned Creature / Leviathan | **无条件注册**（每次启动） | 无生成点 |
| Example Shark | **无条件注册** + 加载 1.3 MB 资源包 | 由 `Example shark can spawn` 开关控制，默认关 |

也就是说前三个连开关都没有，`Example Shark` 的开关只管"会不会刷出来"，不管"要不要注册"。
玩家在 PDA 百科里能看到一条 "Example" 条目，就是这个原因。

本版新增一个**总开关 `Load example content`（默认关）**，控制整个示例模块：不注册任何示例生物、
不加载资源包、不加 PDA 条目。原来的 `Example shark can spawn` 保留，作为示例开启后的子开关。

两个开关都在 **选项 → Mods → ECCLibrary**，改完重启游戏生效。

## 性能：先说实话

这个库**运行时零开销**：没有任何 Harmony 补丁（上游 `PatchAll()` 实际是空跑）、没有 `Update()`
之类的每帧逻辑、没有全场景扫描。生物的 AI 全部走游戏自己的组件。

所以"优化"只发生在**启动阶段**，而且只在关闭示例内容后体现：

| 项 | 上游 | 本版（默认） |
|---|---|---|
| 加载 1.3 MB 示例资源包 | 每次启动 | 不加载 |
| 注册 4 个 TechType + 4 个 CustomPrefab | 每次启动 | 不注册 |
| 往 PDA 百科写 "Example" 条目 | 每次启动 | 不写 |
| 示例生物的 `DontDestroyOnLoad` 模型对象 | 首次构建 prefab 时创建 | 不创建 |
| `Harmony.PatchAll()` 空跑 | 每次启动 | 删除 |

依赖本库的其他生物模组（比如 De-Extinction）注册的生物**不受开关影响**，照常工作。

## 与上游 2.2.5 的代码差异

上游是针对 **publicized 程序集**（把游戏所有 private 成员改成 public 的版本）编译的，
IL 里直接写游戏的私有字段。Unity 的 Mono 运行时不做访问检查所以能跑，但拿真实程序集重新编译
会报 20 多处"私有成员不可访问"。

本版用 `PrivateAccess` 静态类 + Harmony `AccessTools.FieldRefAccess` 为每个私有字段生成
强类型委托（编译后等同直接字段读写），集中管理、启动时解析一次：

| 游戏类型 | 私有成员 | 用途 |
|---|---|---|
| `Creature` | `traitsAnimator` | 体型变化动画 |
| `CreatureDeath` | `respawnerPrefab` | 死亡后重生 |
| `CreatureData` | `behaviourTypeList`（静态） | 注册行为类型 |
| `BaseBioReactor` | `charge`（静态） | 生物反应堆充电量 |
| `TechData` | `defaultSoundPickup/Drop/Use`（静态） | 默认音效 |
| `AggressiveWhenSeeTarget` / `Scareable` / `FleeWhenScared` / `SwimInSchool` / `CreatureFlinch` / `AggressiveToPilotingVehicle` / `CreatureAction` / `WaterParkCreature` | 各 AI 组件的私有字段 | 行为参数 |

其他归一化：`CellLevel` 别名（它是 `LargeWorldEntity` 的嵌套枚举）、`OnTouch.OnTouchEvent`、
`KnownTechHandler.DefaultUnlockData`、`EntitySlot.Type.Creature`、`CraftTree.Type.Fabricator`。

示例注册加了 try/catch：示例生物注册失败只会打一条错误，不再可能拖垮整个库。

## 给依赖本库的模组开发者

API 没变。`ECCLibrary.xml` 是完整的 IntelliSense 文档。写一个新生物的最小示例：

```csharp
public class MyFish : CreatureAsset
{
    public MyFish(PrefabInfo info) : base(info) { }

    protected override CreatureTemplate CreateTemplate()
    {
        var template = new CreatureTemplate(GetModel, BehaviourType.SmallFish, EcoTargetType.SmallFish, 50f);
        CreatureTemplateUtils.SetCreatureDataEssentials(template, CellLevel.Medium, 10f);
        CreatureTemplateUtils.SetCreatureMotionEssentials(template,
            new SwimRandomData(0.2f, 3f, new Vector3(20f, 5f, 20f)),
            new StayAtLeashData(0.6f, 6f, 14f));
        CreatureTemplateUtils.SetPreyEssentials(template, 5f,
            new PickupableFishData(TechType.Peeper, "WM", "VM"),
            new EdibleData(69f, 1337f, decomposes: false, 2f));
        return template;
    }

    protected override IEnumerator ModifyPrefab(GameObject prefab, CreatureComponents components) { yield break; }
}
```

然后在你的插件 `Awake` 里 `new MyFish(PrefabInfo.WithTechType("MyFish", "My Fish", "...")).Register();`。

## 目录

- `src/ECCLibrary/`：源码、csproj、`assets/` 示例资源包
- `work/`：`package.py` 与三个归一化脚本（`fix_ref.py` / `fix_private.py` / `fix_misc.py`，可复现）；`original/` 是上游原包（不入库）
