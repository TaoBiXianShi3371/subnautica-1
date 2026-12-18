using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using IncreasedChunkDrops.Configuration;
using Nautilus.Handlers;

namespace IncreasedChunkDrops;

[BepInPlugin("IncreasedChunkDrops", "Increased Chunk Drops", "2.0.1.1")]
[BepInDependency("com.snmodding.nautilus", "1.0.0.47")]
[BepInIncompatibility("com.ahk1221.smlhelper")]
[BepInProcess("Subnautica.exe")]
public class Main : BaseUnityPlugin
{
	internal static ManualLogSource logSource;

	internal static SMLConfig SMLConfig { get; } = OptionsPanelHandler.RegisterModOptions<SMLConfig>();

	private void Awake()
	{
		logSource = Logger;
		PatchEachClass();
		Logger.LogInfo("Increased Chunk Drops loaded.");
	}

	/// <summary>
	/// Apply Harmony patch classes one by one so a single unresolved target cannot stop the
	/// functional patch (or the optional options-localization patches) from being applied.
	/// </summary>
	private void PatchEachClass()
	{
		Harmony harmony = new Harmony("IncreasedChunkDrops");
		Type[] types;
		try
		{
			types = Assembly.GetExecutingAssembly().GetTypes();
		}
		catch (Exception ex)
		{
			Logger.LogError("Increased Chunk Drops: could not enumerate patch classes. " + ex);
			return;
		}

		for (int i = 0; i < types.Length; i++)
		{
			Type type = types[i];
			if (type.GetCustomAttributes(typeof(HarmonyPatch), true).Length == 0)
			{
				continue;
			}

			try
			{
				harmony.CreateClassProcessor(type).Patch();
			}
			catch (Exception ex)
			{
				Logger.LogError("Increased Chunk Drops: patch class " + type.Name + " failed and was skipped. " + ex);
			}
		}
	}
}
