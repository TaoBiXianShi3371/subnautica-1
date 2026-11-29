// 模板：私有成员访问器。上游用 publicized 程序集直接访问游戏私有成员，真实程序集要经 Harmony AccessTools。
// 每个委托只创建一次；每帧要用的字段一律 FieldRef，反射 Invoke 只放在非热路径。
//
// 四种形态（坑见 references/publicized-access.md）：
//   静态字段       StaticFieldRefAccess<T>(AccessTools.Field(typeof(Class), "name"))   ← 用 FieldInfo 重载
//   实例字段       FieldRefAccess<TDeclaring, TField>("name")
//   自动属性       FieldRefAccess<TDeclaring, T>("<Prop>k__BackingField")
//   List<T> 静态   普通 FieldInfo.GetValue(null)（Harmony 泛型重载解析不到 ref 版）
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace <ROOTNS>
{
    internal static class <PLUGIN>Access
    {
        // ---- 静态字段（可读可写：Ref() = value） ----
        public static readonly AccessTools.FieldRef<GameObject> GhostModel =
            AccessTools.StaticFieldRefAccess<GameObject>(AccessTools.Field(typeof(Builder), "ghostModel"));

        public static readonly AccessTools.FieldRef<bool> RotationEnabled =
            AccessTools.StaticFieldRefAccess<bool>(AccessTools.Field(typeof(Builder), "rotationEnabled"));

        public static readonly AccessTools.FieldRef<float> PlaceDefaultDistance =
            AccessTools.StaticFieldRefAccess<float>(AccessTools.Field(typeof(Builder), "placeDefaultDistance"));

        // ---- 实例字段 ----
        public static readonly AccessTools.FieldRef<PlaceTool, GameObject> PlaceToolGhostModel =
            AccessTools.FieldRefAccess<PlaceTool, GameObject>("ghostModel");

        public static readonly AccessTools.FieldRef<PlayerTool, Player> UsingPlayer =
            AccessTools.FieldRefAccess<PlayerTool, Player>("usingPlayer");

        // ---- 自动属性（setter 私有） ----
        public static readonly AccessTools.FieldRef<Inventory, QuickSlots> InventoryQuickSlots =
            AccessTools.FieldRefAccess<Inventory, QuickSlots>("<quickSlots>k__BackingField");

        // ---- List<T> 静态字段：只读 ----
        private static readonly FieldInfo BoundsField = AccessTools.Field(typeof(Builder), "bounds");
        public static List<OrientedBounds> Bounds() => (List<OrientedBounds>)BoundsField.GetValue(null);

        // ---- 私有方法 ----
        private static readonly MethodInfo UpdateBehaviourMethod =
            AccessTools.Method(typeof(Creature), "UpdateBehaviour", new[] { typeof(float), typeof(float) });

        public static void UpdateBehaviour(Creature c, float time, float dt) =>
            UpdateBehaviourMethod?.Invoke(c, new object[] { time, dt });
    }

    // ---- 私有嵌套类当补丁参数 ----
    internal static class NodeAccess
    {
        private static readonly Type NodeType =
            typeof(uGUI_CraftingMenu).GetNestedType("Node", BindingFlags.NonPublic);
        private static readonly FieldInfo IconField = NodeType?.GetField("icon");

        public static bool Ready => NodeType != null && IconField != null;
        public static uGUI_ItemIcon GetIcon(object node) => (uGUI_ItemIcon)IconField.GetValue(node);
        public static void SetIcon(object node, uGUI_ItemIcon icon) => IconField.SetValue(node, icon);
    }

    // 用法：
    //   <PLUGIN>Access.GhostModel() == null                  读
    //   <PLUGIN>Access.PlaceDefaultDistance() = 12f;         写
    //   <PLUGIN>Access.UsingPlayer(tool) == null            实例读
    //   NodeAccess.SetIcon(node, null)                      嵌套类
    //
    // 补丁侧：[HarmonyPrepare] public static bool Prepare() => NodeAccess.Ready;  布局变了整个不加载
}
