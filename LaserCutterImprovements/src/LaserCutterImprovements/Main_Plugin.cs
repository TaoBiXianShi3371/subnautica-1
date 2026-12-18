using System;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace LaserCutterImprovements;

[BepInDependency("com.snmodding.nautilus")]
[BepInPlugin("FalseLight.LaserCutterImprovements", "Laser Cutter Improvements", "0.1.2b")]
public class Main_Plugin : BaseUnityPlugin
{
	private const string myGUID = "FalseLight.LaserCutterImprovements";

	private const string pluginName = "Laser Cutter Improvements";

	private const string versionString = "0.1.2b";

	private static readonly Harmony harmony = new Harmony("FalseLight.LaserCutterImprovements");

	internal static ManualLogSource Log { get; private set; }

	private void Awake()
	{
		Log = Logger;
		Localization.Register();

		// Register Mk2 first: Mk3's recipe needs the Mk2 TechType.
		try
		{
			LaserCutterMk2Prefab.Patch();
		}
		catch (Exception ex)
		{
			Logger.LogError("Laser Cutter Improvements: failed to register Laser Cutter Mk2. " + ex);
		}

		try
		{
			LaserCutterMk3Prefab.Patch();
		}
		catch (Exception ex)
		{
			Logger.LogError("Laser Cutter Improvements: failed to register Laser Cutter Mk3. " + ex);
		}

		PatchEachClass();

		Logger.LogInfo("Laser Cutter Improvements 0.1.2b Loaded.");
	}

	private void PatchEachClass()
	{
		Type[] types;
		try
		{
			types = GetType().Assembly.GetTypes();
		}
		catch (Exception ex)
		{
			Logger.LogError("Laser Cutter Improvements: could not enumerate patch classes. " + ex);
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
				Logger.LogError("Laser Cutter Improvements: patch class " + type.Name + " failed and was skipped. " + ex);
			}
		}
	}
}
