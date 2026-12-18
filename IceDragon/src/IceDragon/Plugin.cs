using System;
using System.Collections;
using System.Reflection;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Logging;
using HarmonyLib;
using IceDragon.Registration;
using Nautilus.Handlers;

namespace IceDragon;

[BepInPlugin("com.trp.icedragon", "Ice Dragon Mod", "1.2.0")]
[BepInDependency("com.snmodding.nautilus", "1.0.0.56")]
[BepInDependency("com.lee23.kalliesproppack", "1.3.6")]
[BepInDependency("com.lee23.ecclibrary", "2.2.5")]
public class Plugin : BaseUnityPlugin
{
	public static ManualLogSource Logger { get; private set; }

	public static Assembly Assembly { get; } = Assembly.GetExecutingAssembly();

	internal static bool RedPlagueInstalled { get; private set; }

	private void Awake()
	{
		Logger = base.Logger;
		LanguageHandler.RegisterLocalizationFolder("Localization");
		RedPlagueInstalled = Chainloader.PluginInfos.ContainsKey("com.lee23.theredplague");
		try
		{
			Harmony.CreateAndPatchAll(Assembly, "com.trp.icedragon");
		}
		catch (Exception ex)
		{
			Logger.LogError("Failed to apply Harmony patches: " + ex);
		}
		Logger.LogInfo("Plugin com.trp.icedragon is loaded!");
		WaitScreenHandler.RegisterEarlyAsyncLoadTask("Ice Dragon Mod", ModRegistration.LoadModAsync, "LoadMainBundleAsync");
	}
}
