using System;
using System.IO;
using System.Reflection;

using BepInEx;
using BepInEx.Logging;

namespace HabitatPlatform
{
	[BepInPlugin(Guid, "Habitat Platform", Version)]
	[BepInDependency("com.snmodding.nautilus")]
	public class Plugin: BaseUnityPlugin
	{
		public const string Guid = "com.zorgesho.habitatplatform";
		public const string Version = "2.1.0";

		internal static ManualLogSource Log { get; private set; }
		internal static string ModFolder { get; private set; }

		void Awake()
		{
			Log = Logger;
			ModFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

			Log.LogInfo($"Habitat Platform {Version} is loading (folder: {ModFolder})");

			try
			{
				Localization.load();
			}
			catch (Exception e)
			{
				Log.LogError($"failed to load localization: {e}");
			}

			try
			{
				Patches.apply();
			}
			catch (Exception e)
			{
				Log.LogError($"failed to apply patches: {e}");
			}

			try
			{
				ModPrefab.register();
			}
			catch (Exception e)
			{
				Log.LogError($"failed to register prefab: {e}");
			}

			Commands.register();

			PlatformControlPanel.create(gameObject);
		}
	}
}
