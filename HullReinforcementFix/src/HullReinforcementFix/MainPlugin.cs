using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using HullReinforcementFix.Craftables;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace HullReinforcementFix;

[BepInPlugin("Indigocoder.HullReinforcementFix", "Hull Reinforcement Fix", "1.2.7")]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
public class MainPlugin : BaseUnityPlugin
{
	internal const string Guid = "Indigocoder.HullReinforcementFix";

	internal static MainPlugin Instance { get; private set; }

	internal static ManualLogSource Log { get; private set; }

	internal static string ModFolder => Path.GetDirectoryName(typeof(MainPlugin).Assembly.Location);

	internal static ConfigEntry<bool> WriteLogs;

	internal static ConfigEntry<bool> EnableBetterUpgradeModules;

	internal static ConfigEntry<float> Mk1DamageReductionMultiplier;

	internal static ConfigEntry<float> Mk2DamageReductionMultiplier;

	internal static ConfigEntry<float> Mk3DamageReductionMultiplier;

	private void Awake()
	{
		Instance = this;
		Log = Logger;

		SetupConfigs();
		Localization.Register(ModFolder);

		UpgradedHullReinforcement.Patch(2);
		UpgradedHullReinforcement.Patch(3);

		Harmony.CreateAndPatchAll(typeof(MainPlugin).Assembly, Guid);
		OptionsPanelHandler.RegisterModOptions(new HullModOptions());

		Logger.LogInfo("Hull Reinforcement Fix 1.2.7 Loaded.");
	}

	private void SetupConfigs()
	{
		var reduction = new ConfigDescription("Multiplies how much damage the module absorbs; 1 is the default.",
			new AcceptableValueRange<float>(1f, 2.5f));

		WriteLogs = Config.Bind("Hull Reinforcement Fix", "Write Logs", false,
			"Log every damage calculation that the modules affect.");

		EnableBetterUpgradeModules = Config.Bind("Hull Reinforcement Fix", "Enable Mk 2 and 3 modules", true,
			"Adds the Mk 2 and Mk 3 modules to the vehicle upgrade console. Requires a game restart.");

		Mk1DamageReductionMultiplier = Config.Bind("Hull Reinforcement Fix", "MK1 Damage Reduction Multiplier", 1f, reduction);
		Mk2DamageReductionMultiplier = Config.Bind("Hull Reinforcement Fix", "MK2 Damage Reduction Multiplier", 1f, reduction);
		Mk3DamageReductionMultiplier = Config.Bind("Hull Reinforcement Fix", "MK3 Damage Reduction Multiplier", 1f, reduction);
	}
}

/// <summary>
/// Registers language/&lt;language&gt;.json with Nautilus. The English lines come from the prefabs, the option
/// labels and the source strings below, so English.json is only the identity list for translators.
/// </summary>
internal static class Localization
{
	private const string English = "English";

	public static void Register(string modFolder)
	{
		string folder = Path.Combine(modFolder, "language");
		if (!Directory.Exists(folder))
		{
			return;
		}

		foreach (string file in Directory.GetFiles(folder, "*.json"))
		{
			string language = Path.GetFileNameWithoutExtension(file);
			if (string.Equals(language, English, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}

			try
			{
				var lines = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file, Encoding.UTF8));
				if (lines == null || lines.Count == 0)
				{
					continue;
				}

				LanguageHandler.RegisterLocalization(language, lines);
			}
			catch (Exception ex)
			{
				MainPlugin.Log.LogError($"Could not register language file '{file}': {ex.Message}");
			}
		}
	}

	/// <summary>Returns the active-language text for an English string, or the string itself.</summary>
	public static string Translate(string text)
	{
		var language = Language.main;
		return language != null ? language.Get(text) : text;
	}
}
