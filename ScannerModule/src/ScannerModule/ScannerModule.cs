using System.Reflection;
using BepInEx;
using Common.Helpers;
using HarmonyLib;

namespace ScannerModule;

[BepInPlugin("com.senna.scannermodule", "ScannerModule", "2.4")]
[BepInProcess("Subnautica.exe")]
[BepInDependency("com.snmodding.nautilus")]
internal class ScannerModule : BaseUnityPlugin
{
	private const string GUID = "com.senna.scannermodule";

	private const string MODNAME = "ScannerModule";

	private const string VERSION = "2.4";

	internal void Awake()
	{
		Logger.LogInfo("Awake");
		Main.objectHelper = new ObjectHelper();
		new ScannerModulePrefab().Patch();
		Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), "com.senna.scannermodule");
	}
}
