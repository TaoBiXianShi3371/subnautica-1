using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;

namespace EquippableItemIcons;

[BepInPlugin("EldritchCarMaker.EquippableItemIcons", "Equippable Item Icons", "1.4.1")]
[BepInDependency("com.snmodding.nautilus")]
public class QMod : BaseUnityPlugin
{
	internal static Config config { get; } = OptionsPanelHandler.RegisterModOptions<Config>();

	internal static ManualLogSource Logger { get; private set; }

	public void Awake()
	{
		Logger = base.Logger;
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		string harmonyId = "EldritchCarMaker_" + executingAssembly.GetName().Name;
		try
		{
			new Harmony(harmonyId).PatchAll(executingAssembly);
		}
		catch (Exception ex)
		{
			Logger.LogError("Harmony patching failed: " + ex);
		}
		Logger.LogInfo("Equippable Item Icons loaded.");
	}
}
