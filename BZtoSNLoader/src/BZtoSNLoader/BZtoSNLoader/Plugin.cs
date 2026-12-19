using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;

namespace BZtoSNLoader;

[BepInPlugin("com.snmodding.BZtoSNLoader", "Below Zero to Subnautica Loader", "1.2.0")]
[BepInDependency("com.snmodding.nautilus", "1.0.0.57")]
internal sealed class Plugin : BaseUnityPlugin
{
	internal static ManualLogSource Logger { get; private set; }

	internal static ConfigFile Config { get; private set; }

	internal static Assembly Assembly { get; } = Assembly.GetExecutingAssembly();


	private void Awake()
	{
		Logger = base.Logger;
		Config = base.Config;
		LoadAllEmbeddedDlls();
		BZGameData.InitDependencyData();
		BZLocalizationLoader.Register();
		Harmony.CreateAndPatchAll(Assembly, "com.snmodding.BZtoSNLoader");
		ConsoleCommandsHandler.RegisterConsoleCommands(typeof(AudioCommands));
		ConsoleCommandsHandler.RegisterConsoleCommands(typeof(AssetCommands));
		BZAudioLoader.Register();
		Logger.LogInfo((object)"Finished Loading!");
	}

	internal static void LoadAllEmbeddedDlls()
	{
		string[] manifestResourceNames = Assembly.GetManifestResourceNames();
		string[] array = manifestResourceNames;
		foreach (string text in array)
		{
			if (!text.EndsWith(".dll"))
			{
				continue;
			}
			using Stream stream = Assembly.GetManifestResourceStream(text);
			using BinaryReader binaryReader = new BinaryReader(stream);
			byte[] rawAssembly = binaryReader.ReadBytes((int)stream.Length);
			Assembly.Load(rawAssembly);
		}
	}

	internal static string ReadTextResources(string assetName)
	{
		using Stream stream = Assembly.GetManifestResourceStream("BZtoSNLoader.Resources." + assetName);
		if (stream == null)
		{
			throw new FileNotFoundException("Embedded resource '" + assetName + "' not found!");
		}
		using TextReader textReader = new StreamReader(stream);
		return textReader.ReadToEnd();
	}

	internal static string GetFilePathNextToPlugin(string assetName)
	{
		return Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), assetName);
	}
}
