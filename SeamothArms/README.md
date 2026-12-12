# Seamoth Arms（海蛾号机械臂）

把海蛾号（Seamoth）升级成可以装**机械臂**：爪臂、钻臂、抓钩臂、推进臂、鱼雷臂，共五种。
每条手臂都有可扫描的残骸碎片与对应蓝图，在载具升级控制台制造，插进海蛾号的升级槽后驾驶时可用。

需要 **Nautilus** + **SlotExtender**（`com.senna.slotextender`）。

## 本版：合并了 Modded Arms Helper

上游是**两个模组**：`SeamothArms`（手臂本身）+ `ModdedArmsHelper`（被它依赖的公共库，提供
`ModdedArmsHelper.API`）。本版把后者**合并进前者**，成为一个模组、一个 DLL、一个 GUID：

- 保留 `com.senna.seamotharms` 作为唯一入口，删除了 `ModdedArmsHelper` 那个 `BaseUnityPlugin`，
  它的初始化（`Harmony.CreateAndPatchAll`）按原顺序并进 `SeamothArms_Main.Awake`。
- `ModdedArmsHelper.API` / `Common` / `NautilusExpander` 的代码**原样搬运**（命名空间不变），
  砍掉了与激光炮两作相同的死代码（`Common.ConfigurationParser`、`Common.GUIHelper`、
  `CommandRoot`、`ConsoleCommand` 和 12 个零引用 helper）。
- **装过旧版两个目录的**（`plugins/ModdedArmsHelper`、`plugins/SeamothArms`），请删掉旧目录，
  否则同一套补丁会加载两遍。

## 安装

```
BepInEx/plugins/SeamothArms/
├── SeamothArms.dll
├── language/                   # English / Chinese (Simplified)
└── LICENSE.txt
```

## 说明

- 以上游成品 DLL（SeamothArms 2.1 + ModdedArmsHelper 1.6）为基线反编译重建，**0 错误 0 警告**。
- 生活大更新（Living Large）删掉了一批底层 API（`Utils.RaycastIntoSharedBuffer` / `GetEntityRoot` /
  `GetEncapsulatedAABB` / `TraceFPSTargetPosition` / `SetIsKinematicAndUpdateInterpolation` /
  `LerpVector` / `InstantiateDeactivated`），在 `ApiShims.cs` 里用等价实现补齐，**没有重写算法**。
- 修补了 publicized 访问（`Vehicle.quickSlotTimeUsed/Cooldown/Charge` 走 `FieldRefAccess`）、
  `[SetsRequiredMembers]` 继承链、`ref`→`out`、ILSpy 强转乱码等机械问题。
- **自初始化修复**：本仓库的 SlotExtender 直接 patch `get_slotIDs`（槽位即时可用），不会发送原作者
  SlotExtender 用来唤醒手臂管理器的 `"WakeUp"` 消息——所以 `SeamothArmManager` 现在在 `Start()` 里
  自行调用 `WakeUp()`（幂等），否则装完手臂既不显示模型、按左键也没反应。
- 中文玩家可见文本（手臂名 / 描述 / 碎片名 / 提示）已外置 `language/Chinese (Simplified).json`。

## v2.2.1 修复

- 修复「驾驶移动 + 使用电钻手臂会让海蛾号掉船体耐久」的问题。根因：钻臂的瞄准射线（`InternalDrillArmHandler.OnHit`
  走 `ApiShims.TraceFPSTargetPosition`）会命中海蛾号自身的碰撞球（`collision/sphere`），因为 `ApiShims.IsPartOf`
  里 `Transform.IsAncestorOf` 的参数顺序写反了（游戏里 `X.IsAncestorOf(Y)` 语义是「Y 是 X 的祖先」），
  导致海蛾号自己没被排除，射线把海蛾号当成钻矿目标并对自身 `TakeDamage(8, Drill)`。
- 修复：纠正 `IsPartOf` 参数顺序，并在 `OnHit` 里加「目标属于海蛾号（`GetComponentInParent<SeaMoth>()`）就跳过」的防御，
  电钻不再误伤自身；正常钻矿不受影响。

## 重建

```
work/normalize.py     # ILSpy 归一化
work/fix_pass1.py     # 共享库限定名 + PrefabUtils
work/fix_pass2.py     # 别名 / 已删 API 替换 / publicized / SetsRequiredMembers
work/fix_pass3.py     # 剩余嵌套类型限定 + ref→out
work/package.py       # 打包
```
