using System;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;
using SeamothAirBladder.Items;
using SeamothAirBladder.Utilities;

namespace SeamothAirBladder;

[BepInPlugin(GUID, Name, Version)]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
[BepInProcess("Subnautica.exe")]
public class Plugin : BaseUnityPlugin
{
	internal const string GUID = "com.visolar6.seamothairbladder";

	internal const string Name = "Seamoth Air Bladder";

	internal const string Version = "1.1.1";

	public static ManualLogSource? Log;

	private readonly Harmony _harmony = new Harmony(GUID);

	public static Options Options { get; } = OptionsPanelHandler.RegisterModOptions<Options>();

	public void Awake()
	{
		Log = Logger;
	}

	public void Start()
	{
		try
		{
			_harmony.PatchAll();
		}
		catch (Exception ex)
		{
			Log?.LogError("Failed to apply Harmony patches: " + ex);
		}

		try
		{
			LanguagesHandler.GlobalPatch();
			new SeamothAirBladderModule().Patch();
		}
		catch (Exception ex)
		{
			Log?.LogError("Failed to register Seamoth Air Bladder module: " + ex);
		}

		Log?.LogInfo("Seamoth Air Bladder loaded.");
	}
}
