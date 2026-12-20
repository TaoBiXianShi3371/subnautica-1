using BepInEx;
using BepInEx.Logging;

namespace AncientSword;

[BepInPlugin(GUID, MODNAME, VERSION)]
[BepInProcess("Subnautica.exe")]
[BepInDependency("com.snmodding.nautilus")]
internal class AncientSword : BaseUnityPlugin
{
	private const string GUID = "com.senna.ancientsword";

	private const string MODNAME = "AncientSword";

	private const string VERSION = "1.10";

	internal static ManualLogSource Log { get; private set; }

	internal void Awake()
	{
		Log = base.Logger;
		Localization.Register(Main.modFolder);
		new SwordPrefab().Patch();
		Log.LogInfo("Ancient Sword loaded.");
	}
}
