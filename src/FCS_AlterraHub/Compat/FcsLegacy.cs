using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Reflection;

/// <summary>
/// Bridge for game members that were renamed, made private or removed between
/// the 2019 build the FCS mods were written for and the current build.
/// All lookups are reflection based and case-insensitive, so private members
/// keep working and missing ones degrade to a harmless null-like object.
/// </summary>
public static class FcsLegacy
{
    private const BindingFlags Flags = BindingFlags.Public | BindingFlags.NonPublic |
                                       BindingFlags.Instance | BindingFlags.Static |
                                       BindingFlags.FlattenHierarchy;

    private static readonly Dictionary<string, string> Aliases =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "SetInteractText", "SetText" },
            { "SetInteractTextRaw", "SetTextRaw" },
            { "SetUseTextRaw", "SetTextRaw" },
            { "compatibleTech", "allowedTech" },
            { "screen", "prefabScreen" },
            { "pdaSpawn", "pdaSpawn" },
            { "classId", "ClassId" },
            { "id", "Id" },
            { "initialHealth", "health" },
            { "explodeOnDestroy", "destroyOnDeath" },
            { "positionOffset", "growingTransform" },
            { "secondsUntilScrollComplete", "phaseStartTime" },
        };

    private static readonly HashSet<string> KnownTypes = new HashSet<string>(StringComparer.Ordinal)
    {
        "CraftData", "PDA", "PDAEncyclopedia", "TooltipFactory", "EndCreditsManager",
        "Subtitles", "Ocean", "DeferredSpawner", "Player", "HandReticle",
        "BatteryCharger", "PowerCellCharger", "EnergyMixin", "SNCameraRoot",
    };

    public sealed class FcsMissing : DynamicObject
    {
        public override bool TryGetMember(GetMemberBinder binder, out object result)
        {
            result = this;
            return true;
        }

        public override bool TrySetMember(SetMemberBinder binder, object value) => true;

        public override bool TryInvokeMember(InvokeMemberBinder binder, object[] args, out object result)
        {
            result = this;
            return true;
        }

        public override bool TryConvert(ConvertBinder binder, out object result)
        {
            result = binder.Type.IsValueType ? Activator.CreateInstance(binder.Type) : null;
            return true;
        }

        public override bool TryBinaryOperation(BinaryOperationBinder binder, object arg, out object result)
        {
            result = this;
            return true;
        }

        public override bool TryUnaryOperation(UnaryOperationBinder binder, out object result)
        {
            result = this;
            return true;
        }

        public override string ToString() => string.Empty;
    }

    private static IEnumerable<string> Candidates(string name)
    {
        yield return name;
        if (Aliases.TryGetValue(name, out string alias) && alias != name) yield return alias;
        string capital = char.ToUpperInvariant(name[0]) + name.Substring(1);
        if (capital != name) yield return capital;
    }

    private static object ResolveTarget(object target)
    {
        return target is Type ? target : target;
    }

    private static Type TargetType(object target) => target as Type ?? target?.GetType();

    private static bool IsStaticTarget(object target) => target is Type;

    public static object GetRaw(object target, string name)
    {
        if (target == null) return new FcsMissing();
        Type type = TargetType(target);
        bool isStatic = IsStaticTarget(target);
        foreach (string candidate in Candidates(name))
        {
            foreach (Type t in SelfAndBases(type))
            {
                FieldInfo field = t.GetField(candidate, Flags);
                if (field != null && (isStatic ? field.IsStatic : true))
                    return field.GetValue(isStatic ? null : target);

                PropertyInfo prop = t.GetProperty(candidate, Flags);
                if (prop != null && prop.CanRead)
                {
                    MethodInfo getter = prop.GetGetMethod(true);
                    if (getter != null && (isStatic ? getter.IsStatic : true))
                    {
                        try { return getter.Invoke(isStatic ? null : target, null); }
                        catch { return new FcsMissing(); }
                    }
                }
            }
        }
        // Backing fields of read-only auto-properties.
        foreach (Type t in SelfAndBases(type))
        {
            FieldInfo backing = t.GetField($"<{name}>k__BackingField", Flags);
            if (backing != null) return backing.GetValue(isStatic ? null : target);
        }
        return new FcsMissing();
    }

    public static void Set(object target, string name, object value)
    {
        if (target == null) return;
        Type type = TargetType(target);
        bool isStatic = IsStaticTarget(target);
        foreach (string candidate in Candidates(name))
        {
            foreach (Type t in SelfAndBases(type))
            {
                FieldInfo field = t.GetField(candidate, Flags);
                if (field != null)
                {
                    try { field.SetValue(isStatic ? null : target, Coerce(value, field.FieldType)); }
                    catch { }
                    return;
                }
                PropertyInfo prop = t.GetProperty(candidate, Flags);
                if (prop != null)
                {
                    MethodInfo setter = prop.GetSetMethod(true);
                    if (setter != null)
                    {
                        try { setter.Invoke(isStatic ? null : target, new[] { Coerce(value, prop.PropertyType) }); }
                        catch { }
                        return;
                    }
                }
            }
        }
        foreach (Type t in SelfAndBases(type))
        {
            FieldInfo backing = t.GetField($"<{name}>k__BackingField", Flags);
            if (backing != null)
            {
                try { backing.SetValue(isStatic ? null : target, Coerce(value, backing.FieldType)); }
                catch { }
                return;
            }
        }
    }

    public static object InvokeRaw(object target, string name, params object[] args)
    {
        if (target == null) return new FcsMissing();
        Type type = TargetType(target);
        bool isStatic = IsStaticTarget(target);
        object instance = isStatic ? null : target;
        args = args ?? Array.Empty<object>();

        // HandReticle.SetInteractText / SetInteractTextRaw were replaced by
        // SetText(TextType, text, translate) in the current build. The alias table
        // below maps the name, but the parameter count no longer matches (2 strings
        // vs TextType+string+bool), so every single call silently failed - which is
        // why no FCS hover prompt (doors, welding, ladders, buttons) ever showed.
        // Translate the whole family here once instead of touching 20 call sites.
        if (TryHandReticleText(target, name, args)) return null;

        foreach (string candidate in Candidates(name))
        {
            foreach (Type t in SelfAndBases(type))
            {
                foreach (MethodInfo method in t.GetMethods(Flags).Where(m => m.Name == candidate))
                {
                    if (isStatic && !method.IsStatic) continue;
                    ParameterInfo[] parameters = method.GetParameters();
                    if (parameters.Length != args.Length) continue;
                    try
                    {
                        object[] callArgs = new object[args.Length];
                        bool ok = true;
                        for (int i = 0; i < args.Length; i++)
                        {
                            callArgs[i] = Coerce(args[i], parameters[i].ParameterType);
                            if (callArgs[i] == null && parameters[i].ParameterType.IsValueType) ok = false;
                        }
                        if (!ok) continue;
                        return method.Invoke(instance, callArgs);
                    }
                    catch
                    {
                        // try the next overload
                    }
                }
            }
        }
        return new FcsMissing();
    }


    public static dynamic Get(object target, string name) => GetRaw(target, name);

    public static dynamic Invoke(object target, string name, params object[] args)
        => InvokeRaw(target, name, args);

    public static T GetAs<T>(object target, string name)
    {
        object value = GetRaw(target, name);
        return value is T typed ? typed : default(T);
    }

    public static T InvokeTyped<T>(object target, string name, params object[] args)
    {
        object value = InvokeRaw(target, name, args);
        return value is T typed ? typed : default(T);
    }

    public static object TypeOf(string name)
    {
        if (KnownTypes.Contains(name))
        {
            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type found = assembly.GetType(name) ?? assembly.GetTypes()
                    .FirstOrDefault(t => t.Name == name);
                if (found != null) return found;
            }
        }
        return null;
    }

    /// <summary>
    /// Bridges the removed <c>SetInteractText</c> / <c>SetInteractTextRaw</c> hover
    /// API onto the current <c>SetText(TextType, string, bool)</c> pair.
    /// </summary>
    private static bool TryHandReticleText(object target, string name, object[] args)
    {
        bool interact = string.Equals(name, "SetInteractText", StringComparison.OrdinalIgnoreCase);
        bool interactRaw = string.Equals(name, "SetInteractTextRaw", StringComparison.OrdinalIgnoreCase);
        if (!interact && !interactRaw) return false;
        if (!(target is HandReticle reticle)) return false;

        string primary = args.Length > 0 ? args[0] as string ?? args[0]?.ToString() : null;
        string secondary = args.Length > 1 ? args[1] as string ?? args[1]?.ToString() : null;

        try
        {
            reticle.SetText(HandReticle.TextType.Hand,
                FcsLocalization.Localize(primary ?? string.Empty), false);
            reticle.SetText(HandReticle.TextType.HandSubscript,
                FcsLocalization.Localize(secondary ?? string.Empty), false);
        }
        catch
        {
            // Never fall through to the dead reflection path.
        }

        return true;
    }

    /// <summary>
    /// Replacement for the removed <c>HandReticle.SetInteractText</c> overloads
    /// (both the 3-arg and 5-arg forms) used throughout the older FCS mods.
    /// Writes the primary line to <c>Hand</c> and the optional hint to
    /// <c>HandSubscript</c>, which is what the current build's UI reads.
    /// </summary>
    public static void ShowHandText(string primary, string secondary = null)
    {
        var reticle = HandReticle.main;
        if (reticle == null) return;

        try
        {
            reticle.SetText(HandReticle.TextType.Hand, primary ?? string.Empty, false);
            reticle.SetText(HandReticle.TextType.HandSubscript, secondary ?? string.Empty, false);
        }
        catch
        {
            // Hand reticle not ready - never let a hover throw.
        }
    }

    private static object Coerce(object value, Type target)
    {
        if (value == null) return null;
        if (target.IsInstanceOfType(value)) return value;
        if (target == typeof(string)) return value.ToString();
        try
        {
            if (target.IsEnum) return Enum.Parse(target, value.ToString(), true);
            return Convert.ChangeType(value, target);
        }
        catch
        {
            return target.IsValueType ? Activator.CreateInstance(target) : null;
        }
    }

    private static IEnumerable<Type> SelfAndBases(Type type)
    {
        for (Type t = type; t != null && t != typeof(object); t = t.BaseType) yield return t;
    }
}
