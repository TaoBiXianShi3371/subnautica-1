using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using Common.Helpers;
using HarmonyLib;

namespace LaserCannon;

[BepInPlugin("com.senna.lasercannon", "LaserCannon", "2.4.0")]
[BepInProcess("Subnautica.exe")]
[BepInDependency("com.snmodding.nautilus")]
internal class LaserCannon : BaseUnityPlugin
{
	internal static ManualLogSource Log { get; private set; }

	internal void Awake()
	{
		Log = base.Logger;
		Log.LogInfo((object)"Awake");
		Settings.Bind(base.Config);
		Localization.Register(Main.modFolder);
		Main.objectHelper = new ObjectHelper();
		LaserCannonPrefab.RegisterAll();
		// PatchAll applies patch classes one by one and stops at the first failure; without the catch a
		// single bad patch class would take the whole plugin down after the prefab was registered.
		try
		{
			Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), "com.senna.lasercannon");
		}
		catch (Exception ex)
		{
			Log.LogError((object)("Harmony patch failed: " + ex.Message));
		}
	}
}
