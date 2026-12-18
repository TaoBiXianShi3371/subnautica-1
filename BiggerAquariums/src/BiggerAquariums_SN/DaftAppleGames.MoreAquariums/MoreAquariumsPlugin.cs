using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using DaftAppleGames.ModTools;
using HarmonyLib;
using Nautilus.Handlers;
using Nautilus.Utility;

namespace DaftAppleGames.MoreAquariums;

[BepInPlugin("com.mroshaw.biggeraquariumssn", "More Aquariums SN", "1.6.3")]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
public class MoreAquariumsPlugin : BaseUnityPlugin
{
	private const string PluginName = "More Aquariums SN";

	private const string VersionString = "1.6.3";

	private const string AssetBundleName = "biggeraquariumsassetbundle";

	private const string BubblesAudioClipName = "AquariumBubblesLoop2_Quiet";

	internal static FMODAsset BubblesFMODAsset;

	internal static ModAssetBundleUtils ModAssetUtils;

	private static readonly Harmony Harmony = new Harmony("com.mroshaw.biggeraquariumssn");

	internal static readonly ModConfigFile ConfigFile = OptionsPanelHandler.RegisterModOptions<ModConfigFile>();

	internal static ModLog ModDebugLog;

	internal static ManualLogSource Log { get; private set; }

	private void Awake()
	{
		Log = Logger;
		ModDebugLog = new ModLog(Logger);

		Step("localization", Localization.Register);
		Step("asset bundle", delegate
		{
			ModAssetUtils = new ModAssetBundleUtils(AssetBundleName, Assembly.GetExecutingAssembly(), loadImmediately: true, ModDebugLog);
		});
		Step("save data", BaseAquariumPersistence.Initialize);
		Step("sounds", RegisterCustomSounds);
		Step("DoubleAquarium", DoubleAquariumPrefab.Register);
		Step("CornerAquarium", CornerAquariumPrefab.Register);
		Step("DeskAquarium", DeskAquariumPrefab.Register);
		Step("SphericalAquarium", SphericalAquariumPrefab.Register);
		Step("ObservatoryAquarium", ObservatoryAquariumPrefab.Register);
		Step("harmony", delegate
		{
			Harmony.PatchAll();
		});
		Logger.LogInfo(PluginName + " " + VersionString + " loaded");
	}

	private static void Step(string what, Action action)
	{
		try
		{
			action();
		}
		catch (Exception ex)
		{
			Log.LogError(what + " failed: " + ex);
		}
	}

	private void RegisterCustomSounds()
	{
		ModAudioUtils.RegisterSound(BubblesAudioClipName, "bus:/master/SFX_for_pause/PDA_pause/all/SFX", ModAssetUtils, ModDebugLog, 0.1f, 8f, 0f, loop: true);
		BubblesFMODAsset = AudioUtils.GetFmodAsset(BubblesAudioClipName, (string)null);
		if (!(BubblesFMODAsset != null))
		{
			ModDebugLog.LogError("Could not retrieve registered FMOD asset '" + BubblesAudioClipName + "'.");
		}
	}
}
