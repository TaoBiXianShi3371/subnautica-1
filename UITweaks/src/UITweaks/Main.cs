using BepInEx;
using BepInEx.Logging;
using Common;
using Common.Harmony;

namespace UITweaks
{
	[BepInPlugin(ModInfo.GUID, ModInfo.Name, ModInfo.Version)]
	[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
	public class Main : BaseUnityPlugin
	{
		internal static Main Instance { get; private set; }

		private void Awake()
		{
			Instance = this;

			Log.logger = Logger;

			Settings.Initialize(Config);
			Localization.Initialize();
			LanguageHelper.init();
			Settings.RegisterOptions();

			HarmonyHelper.patchAll();
			PersistentConsoleCommands.register<ConsoleCommands>();
		}
	}
}
