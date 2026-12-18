using System;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using Nautilus.Handlers;

namespace Common
{
	using Common.Harmony;

	// Collects public static string fields of derived classes, registers them as English language lines
	// (key = "UITweaks.<fieldName>") and replaces the field value with the field name so it can be used as id.
	internal class LanguageHelper
	{
		static bool inited = false;

		static readonly string prefix = ModInfo.ID + ".";

		public static void init()
		{
			if (inited || !(inited = true))
				return;

			const BindingFlags bf = BindingFlags.Static | BindingFlags.Public | BindingFlags.DeclaredOnly;

			foreach (var type in ReflectionExtensions.definedTypes())
			{
				if (!type.IsSubclassOf(typeof(LanguageHelper)))
					continue;

				foreach (var field in type.GetFields(bf))
				{
					if (field.FieldType != typeof(string) || field.IsLiteral || field.GetValue(null) is not string str)
						continue;

					string fullID = prefix + field.Name;
					LanguageHandler.SetLanguageLine(fullID, str, "English");
					field.SetValue(null, field.Name);
				}
			}
		}

		static Language LanguageMain
		{
			get
			{
				try { return Language.main; }
				catch (Exception) { return null; }
			}
		}

		// get string by id from Language.main
		public static string str(string ids) =>
			(ids == null || LanguageMain == null) ? ids :
			(LanguageMain.TryGet(prefix + ids, out string result) ? result : ids);
	}
}
