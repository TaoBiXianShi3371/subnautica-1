namespace CyclopsNuclearReactor
{
    using System;
    using System.Reflection;
    using System.Text;
    using Common;
    using HarmonyLib;

    /// <summary>
    /// Nautilus writes the owning assembly name into modded item tooltips
    /// directly, bypassing the language system. This patch emits the caption
    /// from our external dictionaries instead (own folder plus every sibling
    /// mod's own language folder). Assemblies without a translation fall through
    /// to the original behaviour, so unrelated mods are unaffected.
    ///
    /// Applied manually instead of through PatchAll: a missing Nautilus helper
    /// must never abort the rest of the plugin's initialization.
    /// </summary>
    internal static class ModNameLocalizer
    {
        internal static void Apply(Harmony harmony)
        {
            try
            {
                MethodBase target = FindTarget();
                if (target == null)
                {
                    CnrLogger.Warning("Nautilus TooltipPatcher not found; tooltip captions stay untranslated");
                    return;
                }

                var prefix = new HarmonyMethod(typeof(ModNameLocalizer).GetMethod(
                    nameof(Prefix), BindingFlags.Static | BindingFlags.NonPublic));
                harmony.Patch(target, prefix: prefix);
                CnrLogger.Info("Tooltip caption localization applied");
            }
            catch (Exception ex)
            {
                CnrLogger.Warning("Tooltip caption localization skipped: " + ex.Message);
            }
        }

        private static MethodBase FindTarget()
        {
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                var type = asm.GetType("Nautilus.Patchers.TooltipPatcher");
                if (type == null)
                {
                    continue;
                }

                var method = type.GetMethod("WriteModNameFromAssembly",
                    BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                if (method != null)
                {
                    return method;
                }
            }
            return null;
        }

        private static bool Prefix(StringBuilder sb, Assembly assembly)
        {
            if (sb == null || assembly == null)
            {
                return true;
            }

            try
            {
                string name = assembly.GetName().Name;
                string label = Localization.Get(name);
                if (string.Equals(label, name, StringComparison.Ordinal))
                {
                    return true;
                }

                sb.AppendFormat("\n<size=23><color=#00ffffff>{0}</color></size>", label);
                return false;
            }
            catch
            {
                return true;
            }
        }
    }
}
