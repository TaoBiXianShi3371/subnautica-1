using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace CyclopsLaserCannonModule;

[BepInPlugin("com.senna.cyclopslasercannon", "CyclopsLaserCannon", "2.5.0")]
[BepInProcess("Subnautica.exe")]
[BepInDependency("com.snmodding.nautilus")]
internal class CyclopsLaserCannon : BaseUnityPlugin
{
	internal static ManualLogSource Log { get; private set; }

	internal void Awake()
	{
		Log = base.Logger;
		Log.LogInfo((object)"Awake");
		Settings.Bind(base.Config);
		Localization.Register(Main.modFolder);
		Main.cannonPrefab = new CannonPrefab();
		Main.cannonPrefab.Patch();
		// PatchAll applies patch classes one by one and stops at the first failure; without the catch
		// one bad class would take the whole plugin down after the prefab was already registered.
		try
		{
			Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), "com.senna.cyclopslasercannon");
		}
		catch (Exception ex)
		{
			Log.LogError((object)("Harmony patch failed: " + ex.Message));
		}
	}
}
