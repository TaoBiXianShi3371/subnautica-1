# SeamothArms 手臂掉耐久度 — 排查决策记录

> 主题：装了钻臂后海蛾号掉耐久度（驾驶移动 + 使用钻臂时掉，静止使用不掉）。强度：拷打（5）。

## 最终结论（v4，真根因）

- **根因：电钻手臂的 `InternalDrillArmHandler.OnHit` 把瞄准射线打到了海蛾号自己的碰撞球，然后误伤海蛾号自身。**
- 证据（`LiveMixin.TakeDamage` 前缀 + 调用栈）：
  ```
  LiveMixin DIAG: target='SeaMoth(Clone)' dmg=8.00 type=Drill(9) health=104→96→…→16
    at SeamothArms.InternalArmHandlers.InternalDrillArmHandler.OnHit()
  DurabilityDiag OnHit target path: Landscape/.../SeaMoth(Clone)/collision/sphere
  ```
- 机制：`OnHit` 调 `ApiShims.TraceFPSTargetPosition`，从驾驶舱相机向前射一条射线。本应通过 `IsPartOf` 排除海蛾号自身的碰撞体，
  但 `IsPartOf` 里 `Transform.IsAncestorOf` 的**参数写反了**，导致 `collision/sphere` 没被排除 → 射线命中自己 →
  `FindAncestor<LiveMixin>(sphere)` 找到海蛾号自己的 LiveMixin → `TakeDamage(8, Drill)` 打自己。
- **为什么「静止不移动就没事、移动才掉血」**：射线是否命中自己的碰撞球取决于相机姿态。静止悬停时相机在舱内稳定位置，
  向前射线切不到船体碰撞球（射线起点在凸碰撞体内部，物理射线会跳过）→ `OnHit` 返回 `target='null'`，不打自己；
  移动时海蛾号俯仰/侧倾，相机姿态变，向前射线开始切到 `collision/sphere` → 每切到一次就是 8 点 Drill 自伤。
- 日志里掉血时海蛾号速度 7~12 m/s（`DealDamageOnImpact DIAG: self='SeaMoth(Clone)' vel=... |speed|=12.24`），
  全程只有 `Drill(9)` 自伤，没有任何 `Collide` 伤害（撞到的小鱼质量 <0.5，不触发碰撞自伤），证明掉血 100% 来自电钻打自己。

## 修复（已编译并验证）

1. `ApiShims.IsPartOf`：纠正 `hitTransform.IsAncestorOf(sourceTransform)`（游戏里 `Transform.IsAncestorOf(this child, ancestor)` 语义是「ancestor 是 child 的祖先」，即 `X.IsAncestorOf(Y)` ==「Y 是 X 的祖先」，原代码参数反了）。
2. `InternalDrillArmHandler.OnHit`：加防御——`val.GetComponentInParent<SeaMoth>() != null` 时直接 return，绝不打自己载具（也覆盖 `InteractionVolumeUser` 兜底路径）。
3. 验证：修复后日志 0 次 `OnHit target='sphere'`、0 次 `Drill(9)` 自伤，全程 `target='null'`；仅剩一条 `Collide(4)` 是原版碰撞（海蛾号撞 RabbitRay），与手臂无关。

## 排查过程中的误判（记录，避免重蹈）

- v1「手臂碰撞体刮地形」：错误——手臂（钻臂 0、抓钩臂 1 个禁用钩子）根本没有可用碰撞体。
- v2「海蛾号本体撞地形/鱼/矿石」：错误——旧诊断用 `collision.collider`（只取对方）且没打印「本车」是谁，把野生 `Gasopod` 撞地形误当成了海蛾号。v3 用 `ContactPoint.thisCollider/otherCollider` 才发现「本车」是 `Gasopod(Clone)` 而非 `SeaMoth(Clone)`。
- v3「掉耐久的是 Gasopod，海蛾号零碰撞，SeamothArms 无 bug」：**也不对**——v3 只看 `DealDamageOnImpact`（碰撞），
  而真凶是 `OnHit` 的 `TakeDamage`（非碰撞）路径，v3 的碰撞诊断根本看不到。最终靠 `LiveMixin.TakeDamage` 前缀 + 调用栈才抓到。
- 教训：**碰撞诊断（DealDamageOnImpact）看不到非碰撞伤害；要抓「到底谁在扣血」必须 hook `LiveMixin.TakeDamage`。**

## 已查明的事实（仅证据）

- `SeamothArms 2.2.0`（`com.senna.seamotharms`），合并了原依赖 `ModdedArmsHelper`，6 条手臂（爪/钻/钻MK2/抓钩/推进/鱼雷）。
- 手臂从海虾号手臂 prefab 克隆（`ArmsCacheManager.InitArmPrefabsCacheAsync`）。
- `DealDamageOnImpact` 是原版组件：`OnCollisionEnter` 里 `speedMinimumForSelfDamage=1.6`、`mirroredSelfDamageFraction=0.5`；`minimumMassForDamage=0.5`（撞小鱼不触发自伤）。
- 野生 `Gasopod` 生物也带 `DealDamageOnImpact`，游动撞地形会触发自伤（碰撞诊断的主噪声来源，与手臂无关）。
- 日志中 SeamothArms 无任何 `Exception` / `NullReferenceException`。
- `Indigocoder.HullReinforcementFix`（另一个模组）patch 了 `DealDamageOnImpact.OnCollisionEnter`（重算 self damage fraction）。

## 代码改动（最终保留）

- `ApiShims.IsPartOf`：纠正 `IsAncestorOf` 参数顺序（本次真修复之一）。
- `InternalDrillArmHandler.OnHit`：加「目标属于海蛾号就 return」的防御（本次真修复之二）。
- `SeamothArmManager.DisableArmPhysicsColliders(arm)`：把手臂非 trigger 碰撞体设为 trigger（跳过抓钩臂钩子）。实测手臂几乎无碰撞体，属防御性、无害，保留。
- `UpdateColliders()` 只对 `!isTrigger` 碰撞体做停靠切换（对齐海虾号），保留。
- 临时诊断（`DealDamageOnImpact_Diag_Patch.cs`、`LiveMixin_TakeDamage_Diag_Patch.cs`、`DurabilityDiag`、各处 `DumpColliders/LogOnHit` 调用）已全部删除。
