// 模板：BepInEx 配置 + Nautilus Mods 选项。
// 命名必须是 Settings（BaseUnityPlugin 已有 Config 属性，同名会冲突）。
// BepInEx 5.4.23 没有 Bind(section, key, default, AcceptableValue, desc) 重载 → 用 ConfigDescription。
using BepInEx.Configuration;
using Nautilus.Handlers;
using Nautilus.Options;

namespace <ROOTNS>
{
    internal static class Settings
    {
        public static ConfigEntry<bool> SomeToggle;
        public static ConfigEntry<int> SomeInt;
        public static ConfigEntry<float> SomeFloat;

        private sealed class <PLUGIN>Options : ModOptions
        {
            public <PLUGIN>Options() : base("<菜单名，英文 key，走汉化>")
            {
                AddItem(SomeToggle.ToModToggleOption());   // label = Key，tooltip = Description
                AddItem(SomeInt.ToModSliderOption());      // min/max 自动从 AcceptableValueRange 读
                AddItem(SomeFloat.ToModSliderOption());
            }

            // 菜单标题在构造时 Language.main 为 null → 构建时再翻译
            public override void BuildModOptions(uGUI_TabbedControlsPanel panel, int modsTabIndex,
                IReadOnlyCollection<OptionItem> options)
            {
                string name = Language.main != null ? Language.main.Get(Name) : Name;
                panel.AddHeading(modsTabIndex, name);
                foreach (var option in options)
                {
                    option.AddToPanel(panel, modsTabIndex);
                }
            }
        }

        public static void Load(ConfigFile config)
        {
            SomeToggle = config.Bind("General", "Some toggle", true, "What it does.");
            SomeInt = config.Bind("Numbers", "Some int", 10,
                new ConfigDescription("What it does.", new AcceptableValueRange<int>(0, 50)));
            SomeFloat = config.Bind("Numbers", "Some float", 1.5f,
                new ConfigDescription("What it does.", new AcceptableValueRange<float>(0.1f, 10f)));

            // 互斥开关：开一个关另外的
            // SomeToggle.SettingChanged += (_, __) => { if (SomeToggle.Value) Other.Value = false; };

            OptionsPanelHandler.RegisterModOptions(new <PLUGIN>Options());
        }
    }
}
