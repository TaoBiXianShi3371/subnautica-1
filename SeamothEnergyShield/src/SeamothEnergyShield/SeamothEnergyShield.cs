using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace SeamothEnergyShield;

[BepInPlugin("com.senna.seamothenergyshield", "SeamothEnergyShield", "1.7")]
[BepInProcess("Subnautica.exe")]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
internal class SeamothEnergyShield : BaseUnityPlugin
{
	private const string GUID = "com.senna.seamothenergyshield";

	private const string MODNAME = "SeamothEnergyShield";

	private const string VERSION = "1.7";

	internal static SeamothEnergyShield Instance { get; private set; }

	internal static ManualLogSource Log { get; private set; }

	internal void Awake()
	{
		Instance = this;
		Log = Logger;
		Logger.LogInfo((object)"Awake");
		new SeamothShieldPrefab().Patch();
		Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), "com.senna.seamothenergyshield");
	}
}
