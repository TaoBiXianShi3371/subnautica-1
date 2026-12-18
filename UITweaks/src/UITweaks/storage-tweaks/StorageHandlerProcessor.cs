using System;
using System.Linq;
using System.Collections.Generic;

using HarmonyLib;
using UnityEngine;

namespace UITweaks.StorageTweaks
{
	using Common;
	using Common.Harmony;

	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
	internal class StorageHandlerAttribute : Attribute
	{
		readonly TechType techType;
		public string classId => CraftData.GetClassIdForTechType(techType);

		public StorageHandlerAttribute(TechType techType) => this.techType = techType;
	}

	internal static class StorageHandlerProcessor
	{
		static ILookup<string, Type> handlersByClassId;

		static ILookup<string, Type> getHandlersByClassId()
		{
			if (handlersByClassId != null)
				return handlersByClassId;

			var pairs = new List<(string classId, Type type)>();

			foreach (var type in System.Reflection.Assembly.GetExecutingAssembly().GetTypes())
			{
				if (type.Namespace != $"{nameof(UITweaks)}.{nameof(StorageTweaks)}")
					continue;

				foreach (var attr in type.getAttrs<StorageHandlerAttribute>())
				{
					string classId = attr.classId;
					if (!string.IsNullOrEmpty(classId))
						pairs.Add((classId, type));
				}
			}

			handlersByClassId = pairs.ToLookup(p => p.classId, p => p.type);
			return handlersByClassId;
		}

		public static bool hasHandlers(string classId) => !string.IsNullOrEmpty(classId) && getHandlersByClassId().Contains(classId);

		public static void ensureHandlers(StorageContainer container)
		{
			if (container == null)
				return;

			foreach (var handler in getHandlersByClassId()[Utils.getPrefabClassId(container)])
				container.gameObject.ensureComponent(handler);
		}

		[OptionalPatch, PatchClass]
		static class Patches
		{
			static bool prepare() => Settings.StorageEnabled.Value;

			[HarmonyPostfix, Patch(typeof(StorageContainer), "Awake")]
			static void StorageContainer_Awake_Postfix(StorageContainer __instance) => ensureHandlers(__instance);
		}
	}
}
