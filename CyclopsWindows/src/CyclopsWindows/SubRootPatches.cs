using System.IO;
using System.Reflection;
using CyclopsWindows.MonoBehaviours;
using HarmonyLib;
using Nautilus.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace CyclopsWindows;

[HarmonyPatch(typeof(SubRoot))]
internal class SubRootPatches
{
	private static readonly string AssetsFolder = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Assets");
	private static Sprite windowSprite;
	private static bool windowSpriteLoadFailed;

	[HarmonyPatch("Awake")]
	[HarmonyPostfix]
	private static void Postfix(SubRoot __instance)
	{
		if (__instance == null || !__instance.isCyclops)
		{
			return;
		}

		if (__instance.GetComponent<SubRootMarker>() != null)
		{
			return;
		}

		__instance.gameObject.AddComponent<SubRootMarker>();

		CyclopsVehicleStorageTerminalManager terminal = __instance.GetComponentInChildren<CyclopsVehicleStorageTerminalManager>();
		if (terminal == null)
		{
			return;
		}

		Transform guiScreen = terminal.transform.Find("GUIScreen");
		if (guiScreen == null)
		{
			return;
		}

		Transform seamoth = guiScreen.Find("Seamoth");
		if (seamoth == null)
		{
			return;
		}

		Transform modules = seamoth.Find("Modules");
		if (modules == null)
		{
			return;
		}

		CyclopsVehicleStorageTerminalButton template = modules.GetComponent<CyclopsVehicleStorageTerminalButton>();
		if (template == null)
		{
			return;
		}

		GameObject buttonObject = Object.Instantiate(template.gameObject, guiScreen);
		if (buttonObject == null)
		{
			return;
		}

		Transform buttonTransform = buttonObject.transform;
		buttonTransform.position += 12.265f * buttonTransform.right;
		buttonTransform.position -= 6.3f * buttonTransform.up;
		buttonTransform.position -= 0.127f * buttonTransform.forward;

		buttonObject.AddComponent<WindowButton>();

		CyclopsVehicleStorageTerminalButton terminalButton = buttonObject.GetComponent<CyclopsVehicleStorageTerminalButton>();
		if (terminalButton != null)
		{
			Object.Destroy(terminalButton);
		}

		Image rootImage = buttonObject.GetComponent<Image>();
		if (rootImage != null)
		{
			Object.Destroy(rootImage);
		}

		buttonObject.name = "WindowButton";

		Sprite sprite = GetWindowSprite();
		if (sprite == null)
		{
			return;
		}

		if (buttonObject.transform.childCount > 0)
		{
			Transform child = buttonObject.transform.GetChild(0);
			if (child != null)
			{
				Image icon = child.GetComponent<Image>();
				if (icon != null)
				{
					icon.sprite = sprite;
				}
			}
		}
	}

	private static Sprite GetWindowSprite()
	{
		if (windowSprite != null || windowSpriteLoadFailed)
		{
			return windowSprite;
		}

		windowSprite = ImageUtils.LoadSpriteFromFile(Path.Combine(AssetsFolder, "window_toggle_full_alt.png"));
		if (windowSprite == null)
		{
			windowSpriteLoadFailed = true;
		}

		return windowSprite;
	}
}
