using System;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using HarmonyLib;
using HarmonyInstance = HarmonyLib.Harmony;

namespace Common.Harmony
{
	[AttributeUsage(AttributeTargets.Class)]
	internal class PatchClassAttribute : Attribute {}

	[AttributeUsage(AttributeTargets.Class)]
	internal class OptionalPatchAttribute : Attribute {}

	// target method descriptor (supports assembly-qualified type names for optional compatibility patches)
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
	internal class PatchAttribute : Attribute
	{
		readonly Type type;
		readonly string typeName;
		readonly string methodName;
		readonly Type[] argTypes;
		public readonly bool canBeAbsent;

		public PatchAttribute(Type type, string methodName, bool canBeAbsent = false)
		{
			this.type = type;
			this.methodName = methodName;
			this.canBeAbsent = canBeAbsent;
		}

		public PatchAttribute(string typeName, string methodName, bool canBeAbsent = true)
		{
			this.typeName = typeName;
			this.methodName = methodName;
			this.canBeAbsent = canBeAbsent;
		}

		public PatchAttribute(string typeName, string methodName, Type[] argTypes, bool canBeAbsent = true)
		{
			this.typeName = typeName;
			this.methodName = methodName;
			this.argTypes = argTypes;
			this.canBeAbsent = canBeAbsent;
		}

		public MethodInfo resolve()
		{
			var targetType = type ?? Type.GetType(typeName);
			if (targetType == null)
				return null;

			const BindingFlags bf = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
			const BindingFlags declared = bf | BindingFlags.DeclaredOnly;
			if (argTypes != null)
				return targetType.GetMethod(methodName, declared, null, argTypes, null) ??
					targetType.GetMethod(methodName, bf, null, argTypes, null);

			return targetType.GetMethods(declared).FirstOrDefault(m => m.Name == methodName) ??
				targetType.GetMethods(bf).FirstOrDefault(m => m.Name == methodName);
		}
	}

	internal static class ReflectionExtensions
	{
		public static T getAttr<T>(this MemberInfo member, bool inherit = false) where T : Attribute =>
			member?.GetCustomAttributes(typeof(T), inherit).OfType<T>().FirstOrDefault();

		public static T[] getAttrs<T>(this MemberInfo member, bool inherit = false) where T : Attribute =>
			member?.GetCustomAttributes(typeof(T), inherit).OfType<T>().ToArray() ?? Array.Empty<T>();

		public static bool checkAttr<T>(this MemberInfo member, bool inherit = false) where T : Attribute =>
			member?.IsDefined(typeof(T), inherit) == true;

		public static List<Type> definedTypes() =>
			Assembly.GetExecutingAssembly().GetTypes().ToList();
	}

	internal static class PatchManager
	{
		public static readonly HarmonyInstance harmony = new(ModInfo.GUID);

		class AppliedPatch
		{
			public MethodInfo target;
			public MethodInfo patch;
			public bool prefix, postfix, transpiler;
		}

		static readonly Dictionary<Type, List<AppliedPatch>> applied = new();
		static readonly Dictionary<Type, bool> states = new();

		public static void patchAll()
		{
			foreach (var type in ReflectionExtensions.definedTypes())
			{
				if (!type.checkAttr<PatchClassAttribute>())
					continue;

				apply(type, invokePrepare(type));
			}
		}

		public static void updateOptional()
		{
			var types = ReflectionExtensions.definedTypes().Where(t => t.checkAttr<OptionalPatchAttribute>()).ToList();

			foreach (var type in types)
			{
				if (!type.checkAttr<PatchClassAttribute>())
					continue;

				bool enabled = invokePrepare(type);
				if (states.TryGetValue(type, out bool current) && current == enabled)
					continue;

				apply(type, enabled);
			}
		}

		static bool invokePrepare(Type type)
		{
			const BindingFlags bf = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
			var prepare = type.GetMethods(bf).FirstOrDefault(m =>
				(m.Name == "prepare" || m.Name == "Prepare") && m.GetParameters().Length == 0 && m.ReturnType == typeof(bool));

			if (prepare == null)
				return true;

			try { return (bool)prepare.Invoke(null, null); }
			catch (Exception e)
			{
				Log.msg(e, $"OptionalPatches: prepare failed for {type.FullName}");
				return false;
			}
		}

		static void apply(Type type, bool enabled)
		{
			bool current = states.TryGetValue(type, out bool value) && value;

			if (enabled == current)
				return;

			if (enabled)
			{
				if (addPatches(type))
					states[type] = true;
			}
			else
			{
				removePatches(type);
				states[type] = false;
			}
		}

		static bool addPatches(Type type)
		{
			var list = new List<AppliedPatch>();
			const BindingFlags bf = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

			foreach (var method in type.GetMethods(bf))
			{
				var patchAttrs = method.getAttrs<PatchAttribute>();
				if (patchAttrs.Length == 0)
					continue;

				bool prefix = method.checkAttr<HarmonyPrefix>();
				bool postfix = method.checkAttr<HarmonyPostfix>();
				bool transpiler = method.checkAttr<HarmonyTranspiler>();

				if (!prefix && !postfix && !transpiler)
					continue;

				foreach (var attr in patchAttrs)
				{
					var target = attr.resolve();
					if (target == null)
					{
						if (!attr.canBeAbsent)
							Log.msg($"Patch target not found for {type.FullName}.{method.Name}", Log.MsgType.ERROR);
						continue;
					}

					try
					{
						var hm = new HarmonyMethod(method);
						harmony.Patch(target,
							prefix ? hm : null,
							postfix ? hm : null,
							transpiler ? hm : null);

						list.Add(new AppliedPatch { target = target, patch = method, prefix = prefix, postfix = postfix, transpiler = transpiler });
					}
					catch (Exception e)
					{
						Log.msg(e, $"Patching {type.FullName}.{method.Name} -> {target.DeclaringType?.Name}.{target.Name}");
					}
				}
			}

			applied[type] = list;
			return true;
		}

		static void removePatches(Type type)
		{
			if (!applied.TryGetValue(type, out var list))
				return;

			foreach (var p in list)
			{
				try { harmony.Unpatch(p.target, p.patch); }
				catch (Exception e) { Log.msg(e, $"Unpatching {type.FullName}.{p.patch.Name}"); }
			}

			applied.Remove(type);
		}
	}

	internal static class HarmonyHelper
	{
		public static void patchAll(bool searchForPatchClasses = true) => PatchManager.patchAll();
		public static void updateOptionalPatches() => PatchManager.updateOptional();
	}
}
