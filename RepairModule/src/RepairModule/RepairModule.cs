using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace RepairModule;

[BepInPlugin("com.senna.repairmodule", "RepairModule", "3.1")]
[BepInProcess("Subnautica.exe")]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
internal class RepairModule : BaseUnityPlugin
{
	private const string GUID = "com.senna.repairmodule";

	private const string MODNAME = "RepairModule";

	private const string VERSION = "3.1";

	internal static RepairModule Instance { get; private set; }

	internal static ManualLogSource Log { get; private set; }

	internal void Awake()
	{
		Instance = this;
		Log = Logger;
		Log.LogInfo("Awake");

		Localization.Register(Main.modFolder);

		new RepairModulePrefab().Patch();
		Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), GUID);
	}
}

internal static class Main
{
	internal static readonly string modFolder = System.IO.Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
}
