# 配置系统与 Mods 选项

## 选哪套

| 模组依赖 | 配置 | 选项页 |
|---|---|---|
| Nautilus（硬依赖） | BepInEx `ConfigFile`（`BaseUnityPlugin.Config`） | Nautilus `ModOptions` + `ConfigEntryExtensions.ToMod*Option` |
| 只依赖 BepInEx + Harmony | BepInEx `ConfigFile` 或代码内常量 | 不进 Mods 页；或硬依赖 Nautilus（RadialTabs 就是从软依赖改硬依赖） |
| 上游用 Newtonsoft JSON 文件 | **检查文件内容是不是 `{}`** | 见下方"Newtonsoft 不序列化 static" |
| FCS（交付约定禁止 `Configurations/*.json`） | 代码内常量（`FcsVisualTuning` / 各 Config），`ConfigFile` 是纯内存 shim | — |

## Newtonsoft 不序列化 static 属性（真 bug，RadialTabs）

反编译看到配置类**全是 `static` 属性 + `Config/*.json`**，先 `cat` 文件内容：

```
$ cat plugins/RadialTabs/Config/RadialTabs.Config.json
{}
```

是 `{}` 就说明上游配置系统根本没生效（Newtonsoft 默认跳过静态成员，写出来是空的，读也读不回）。
**改用 BepInEx `ConfigFile`** + Mods 选项页，旧 JSON 删掉（永远是空的，留着只会误导玩家）。

## BepInEx ConfigFile（5.4.23）

```csharp
// 没有 (section, key, default, AcceptableValue, desc) 这个重载！
RootIconSize = config.Bind("Icons", "RootIconSize", 100,
    new ConfigDescription("Size of the icons on the first (outermost) ring.", new AcceptableValueRange<int>(64, 256)));
```

- 配置类**命名 `Settings`**——`BaseUnityPlugin` 已经有 `Config` 属性，同名会让 `Config.Load(Config)` 解析成错的那个。
- 自定义配置类 `Cfg => SnapBuilder.Instance.Config` 这种写法很脆：所有 `ConfigEntry` 是静态字段初始化器，
  首次访问时用 `Instance`；那一刻 `Instance` 为 null → 静态构造抛异常 → **.NET 永久缓存该失败** →
  整个配置类不可用（重启才好）。正常时序 `Awake` 先设 `Instance`、`OnEnable` 才首次访问是安全的，
  但别在 `Awake` 之前的任何路径碰它。
- 已存在的 cfg **不会被新默认值覆盖**（BepInEx 只在 key 不存在时写）。要让老用户拿到新默认值：
  直接改用户的 cfg（部署时），或代码里做"值 == 旧默认 → 换新默认"的迁移（SnapBuilder）。
- 改默认值时在 README 写明"上游默认 X，本版默认 Y，已有 cfg 保留原值"（MoreChipSlots）。

## Nautilus ModOptions

```csharp
private sealed class MyOptions : ModOptions
{
    public MyOptions() : base("菜单名")          // 中文环境要翻译 → override BuildModOptions
    {
        AddItem(FlagEntry.ToModToggleOption());   // label = Key，tooltip = Description，自动写回 ConfigEntry
        AddItem(SliderEntry.ToModSliderOption()); // min/max 自动从 AcceptableValueRange 读
    }
}
OptionsPanelHandler.RegisterModOptions(new MyOptions());
```

手动建（需要自定义 label 时）——**`Create` 参数顺序别记错**：

```csharp
var option = ModSliderOption.Create("EggSpawnMultiplier", Translate("Egg spawn rate (%)"),
    0f, 300f, entry.Value, 100f, "{0:F0}", 1f, Translate("...tooltip..."));
//                   id,              label,                 min,  max, value,  default, format, step, tooltip
option.OnChanged += (_, args) => entry.Value = (int)args.Value;
options.AddItem(option);
```

互斥开关（三个芯片槽选项只能开一个）：每个 `SettingChanged` 里把另外两个置 `false`。

## 配置项如何真正生效

| 场景 | 注意 |
|---|---|
| 生成点 / 槽位注册在 `Awake` 一次性完成 | 改配置要**重启游戏**才生效，toggle 回调里 `ErrorMessage.AddMessage("Restart required ...")` 提示 |
| 构建距离等运行时可变 | `SettingChanged` 事件里遍历已注册对象改字段（`ConstructablePatch.constructableDistances`） |
| 新参数作用在生成数据上 | `RegisterEggSpawns` 里把每个 `BiomeData.probability` 乘系数；0 直接跳过注册 |
| 同一个 `BiomeData` 列表既给生物又给蛋 | 只改蛋的那条路径，别动生物本身的生成 |

## 新增参数的流程（用户给语义 + 范围 + 默认值时）

1. `Settings` 里 `Bind`，`AcceptableValueRange` 按范围，Description 用英文（会显示在选项页，走汉化）。
2. 加进 `ModOptions`。
3. 找到真正消费这个值的地方，按用户给的语义实现（DeExtinction 蛋速率：`probability *= mult`；
   RadialTabs 缩小比例：`size = max((parent*(1-pct/100) - Delta) * Mult, Min)`）。
4. 默认值要**不改变上游手感**（1% / 100%），README 里写清各档位效果。
5. cfg 里已有该 key 的话用户看不到新默认——部署时直接改用户的 cfg，或做迁移。
