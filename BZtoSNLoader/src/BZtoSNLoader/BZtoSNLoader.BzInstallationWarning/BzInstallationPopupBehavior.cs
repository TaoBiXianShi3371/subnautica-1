using System.IO;
using BepInEx;
using UnityEngine;

namespace BZtoSNLoader.BzInstallationWarning;

internal static class BzInstallationPopupBehavior
{
	internal static void OnButtonQuit()
	{
		Application.Quit();
	}

	internal static void OnButtonEditPath()
	{
		string text = Path.Combine(Paths.ConfigPath, "com.snmodding.BZtoSNLoader.cfg");
		Application.OpenURL(text);
	}

	internal static void OnButtonOpenPluginFolder()
	{
		Application.OpenURL(Path.GetDirectoryName(Plugin.Assembly.Location));
	}

	internal static void OnButtonPurchaseBelowZero()
	{
		Application.OpenURL("https://store.steampowered.com/app/848450/Subnautica_Below_Zero/");
	}
}
