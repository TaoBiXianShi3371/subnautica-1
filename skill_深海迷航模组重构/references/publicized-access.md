# publicized 程序集访问 → AccessTools

## 什么情况会遇到

上游作者用 **publicized** 的 `Assembly-CSharp`（把所有成员改成 public）编译，所以源码里直接写
`Builder.ghostModel`、`quickSlots.binding`、`vehicle.collisionModel`。表现：

- 源码 csproj 的 `<HintPath>` 指向 `publicized\...-publicized.dll`
- 反编译产物里能直接访问 private/protected 成员

真实程序集编译时报 **CS0117（静态成员）/ CS0122（保护级别）/ CS1061（实例成员）**。
**不要**去找 publicized dll 来编译——运行时游戏加载的是真实程序集，Unity 的 Mono 运行时**不检查**访问权限，
所以 IL 直写能跑，但我们编译不出来。解法是 Harmony `AccessTools`。

## 先确认成员是否真的私有

很多"看起来私有"的其实有公开替代：

| 想访问 | 先查 | 结果 |
|---|---|---|
| `uGUI_CraftingMenu._client` | `public ITreeActionReceiver client => _client;` | **用公开属性** |
| `Builder.additiveRotation` | `public static float` | 直接用 |
| `Builder.isPlacing` | `public static bool => prefab != null` | 直接用 |
| `Inventory.quickSlots` | `{ get; private set; }` | setter 私有 → 走 backing field |
| `SubRoot.hullReinforcement` | 已 private | 反射 |

查法：`grep -nE "^\s*(public|private|internal|protected)[^=]*\b<成员>\b" <游戏源码对应类>.cs`，
游戏源码在 `<仓库内任意系列>/work/game_src/full/`（之前反编译过一份）。

## 访问器模板

一个模组一个静态类（`PrivateAccess` / `GameAccess` / `BuilderAccess`），**每个委托只创建一次**：

```csharp
using System.Reflection;
using HarmonyLib;
using UnityEngine;

internal static class BuilderAccess
{
    // ---- 静态字段：FieldRef<T> 可读可写，调用返回 ref T ----
    public static readonly AccessTools.FieldRef<GameObject> GhostModel =
        AccessTools.StaticFieldRefAccess<GameObject>(AccessTools.Field(typeof(Builder), "ghostModel"));

    // ---- 实例字段：FieldRef<TDeclaring, TField> ----
    public static readonly AccessTools.FieldRef<PlaceTool, GameObject> PlaceToolGhostModel =
        AccessTools.FieldRefAccess<PlaceTool, GameObject>("ghostModel");

    // ---- 自动属性的 backing field ----
    public static readonly AccessTools.FieldRef<Inventory, QuickSlots> InventoryQuickSlots =
        AccessTools.FieldRefAccess<Inventory, QuickSlots>("<quickSlots>k__BackingField");

    // ---- 私有方法：缓存 MethodInfo，调用处 Invoke ----
    private static readonly MethodInfo UpdateBehaviourMethod =
        AccessTools.Method(typeof(Creature), "UpdateBehaviour", new[] { typeof(float), typeof(float) });

    public static void UpdateBehaviour(Creature c, float time, float dt) =>
        UpdateBehaviourMethod?.Invoke(c, new object[] { time, dt });
}

// 用法
BuilderAccess.GhostModel() == null                 // 读
BuilderAccess.PlaceDefaultDistance() = 12f;        // 写：ref 返回值直接赋值
BuilderAccess.UsingPlayer(tool) == null           // 实例字段读
PrivateAccess.QuickSlotsBinding(slots) = array;   // 实例字段写
```

## AccessTools 的坑（每一个都踩过）

| 坑 | 现象 | 正解 |
|---|---|---|
| `StaticFieldRefAccess<T>(Type, string)` | **返回的是值本身不是 ref**，赋值报 CS0029"无法将 T 转换为 FieldRef\<T\>" | 用 `StaticFieldRefAccess<T>(FieldInfo)` 重载，或 `StaticFieldRefAccess<TDeclaring, T>(string)` |
| 声明类是 `static class` | `StaticFieldRefAccess<Builder, T>` 报 CS0718"静态类型不能用作类型参数" | 用 `StaticFieldRefAccess<T>(AccessTools.Field(typeof(Builder), "name"))` |
| 字段类型是 `List<T>` | 上面两种重载都解析到"读值版本"，CS0029 | 只读场景用普通反射：`FieldInfo.GetValue(null)`（`Builder.allowedSurfaceTypes`、`bounds`） |
| 自动属性 | 没有同名字段，`FieldRefAccess<T,F>("quickSlots")` 抛异常 | 名字用 `<Prop>k__BackingField` |
| 私有嵌套类当参数类型 | `uGUI_CraftingMenu.Node` 根本写不出类型 | 补丁参数用 `object`，`GetNestedType("Node", NonPublic)` 取类型后 `GetField` |
| `FcsLegacy.Invoke` 返回 `dynamic` | 直接塞 `List<Vector2int>.Add` 抛 `RuntimeBinderException` | 用 `InvokeRaw` + `is T` 判断；游戏 Mono 缺 DLR，分发 `Microsoft.CSharp.dll` + `System.Dynamic.dll` |

## 私有嵌套类的完整处理（RadialTabs 案例）

```csharp
internal static class NodeAccess
{
    private static readonly Type NodeType = typeof(uGUI_CraftingMenu).GetNestedType("Node", BindingFlags.NonPublic);
    private static readonly FieldInfo IconField = NodeType?.GetField("icon");
    private static readonly MethodInfo ActionAvailableMethod =
        typeof(uGUI_CraftingMenu).GetMethod("ActionAvailable", BindingFlags.Instance | BindingFlags.NonPublic);

    public static bool Ready => NodeType != null && IconField != null && ActionAvailableMethod != null;
    public static uGUI_ItemIcon GetIcon(object node) => (uGUI_ItemIcon)IconField.GetValue(node);
    public static bool ActionAvailable(uGUI_CraftingMenu menu, object node) =>
        (bool)ActionAvailableMethod.Invoke(menu, new[] { node });
}

[HarmonyPatch]
public static class uGUI_CraftingMenu_Patches
{
    [HarmonyPrepare] public static bool Prepare() => NodeAccess.Ready;   // 布局变了就整个不加载
    [HarmonyPatch(typeof(uGUI_CraftingMenu), "CreateIcon")]
    [HarmonyPostfix]
    public static void CreateIconPostfix(uGUI_CraftingMenu __instance, object node) { ... }   // 参数 object
}
```

反射只在打开菜单 / 点击时执行，**不进每帧**。每帧要用的字段一律 `FieldRef`。

## 已映射过的私有成员（直接抄）

| 类 | 成员 | 类型 | 访问方式 |
|---|---|---|---|
| `Builder` | `ghostModel` `prefab` `ghostStructureMaterial` | `GameObject` / `Material` | `StaticFieldRefAccess<T>(FieldInfo)` |
| `Builder` | `rotationEnabled` `forceUpright` | `bool` | 同上 |
| `Builder` | `placeMaxDistance` `placeDefaultDistance` | `float` | 同上（可写） |
| `Builder` | `placeLayerMask` | `LayerMask` | 同上 |
| `Builder` | `constructableTechType` | `TechType` | 同上 |
| `Builder` | `allowedSurfaceTypes` `bounds` | `List<SurfaceType>` `List<OrientedBounds>` | 普通 `FieldInfo.GetValue` |
| `PlaceTool` | `ghostModel` | `GameObject`（实例） | `FieldRefAccess<PlaceTool, GameObject>` |
| `PlayerTool` | `usingPlayer` | `Player`（protected 实例） | `FieldRefAccess<PlayerTool, Player>` |
| `Creature` | `lastUpdateTime` | `float` | `FieldRefAccess<Creature, float>` |
| `Creature` | `lastAction` | `CreatureAction` | 同上 |
| `Creature` | `UpdateBehaviour(float, float)` | private 方法 | `AccessTools.Method` + `Invoke` |
| `Vehicle` | `collisionModel` | `GameObject[]` | `FieldRefAccess<Vehicle, GameObject[]>` |
| `QuickSlots` | `binding` | `InventoryItem[]` | `FieldRefAccess<QuickSlots, InventoryItem[]>` |
| `Inventory` | `quickSlots`（setter 私有） | `QuickSlots` | `<quickSlots>k__BackingField` |
| `uGUI_QuickSlots` | `icons` | `uGUI_ItemIcon[]` | `FieldRefAccess<uGUI_QuickSlots, uGUI_ItemIcon[]>` |
| `uGUI_CraftingMenu` | `interactable` | `bool`（实例） | `FieldRefAccess<uGUI_CraftingMenu, bool>` |
| `SeaMoth`/`Exosuit` | `slotIDs` | protected 实例属性 | `get_slotIDs` **Harmony 前缀**返回加长数组（不要反射写） |
| `SubRoot` | `hullReinforcement` | 已 private | `StaticFieldRefAccess` 读一次缓存 |
| `PrefabTemplate` | `info` | protected | 状态机类加 `internal PrefabInfo Info => info;` |
| `Creature` | `Start()` | virtual | **绝不**反射调用，写 `base.Start()` |

## 游戏里已不存在的成员

写反射前先确认成员还在（`ilspycmd -t <类>` 看一眼）。已经消失的：
`CraftData.GetItemSize`（反射失败给 `Vector2int(0,0)` → `HasRoomFor` 恒 false）、
`uGUI.GetDisplayTextForBinding`、`uGUI.FormatButton`、`Nautilus.Options.ModKeybindOption`。
详见 `game-api-changes.md`。
