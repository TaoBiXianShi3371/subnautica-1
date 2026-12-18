using HarmonyLib;
using UnityEngine;

namespace Night_Vision_Update;

[HarmonyPatch(typeof(Player), "LateUpdate")]
internal class Player_Update_Patcher
{
	private static bool ambientApplied;

	[HarmonyPostfix]
	public static void ToggleNightVision()
	{
		Player player = Player.main;
		if (player == null)
		{
			// Left the world: the scene owns RenderSettings again, nothing to restore here.
			ambientApplied = false;
			NightVisionChipMain.nightVisionEnabled = false;
			return;
		}

		Inventory inventory = Inventory.main;
		Equipment equipment = inventory != null ? inventory.equipment : null;
		if (equipment == null)
		{
			return;
		}

		if (equipment.GetCount(NightVisionChip.Info.TechType) <= 0)
		{
			NightVisionChipMain.nightVisionEnabled = false;
			RestoreAmbient();
			return;
		}

		if (NightVisionChipMain.NightVisionTogglebutton != default && GameInput.GetButtonDown(NightVisionChipMain.NightVisionTogglebutton))
		{
			NightVisionChipMain.nightVisionEnabled = !NightVisionChipMain.nightVisionEnabled;
		}

		if (NightVisionChipMain.nightVisionEnabled)
		{
			ApplyNightVision();
		}
		else
		{
			RestoreAmbient();
		}
	}

	private static void ApplyNightVision()
	{
		if (!ambientApplied)
		{
			NightVisionChipMain.ambientIntensity = RenderSettings.ambientIntensity;
			NightVisionChipMain.ambientLight = RenderSettings.ambientLight;
			ambientApplied = true;
		}

		RenderSettings.ambientIntensity = 100f;
		RenderSettings.ambientLight = Color.green;
	}

	private static void RestoreAmbient()
	{
		if (!ambientApplied)
		{
			return;
		}

		ambientApplied = false;
		RenderSettings.ambientIntensity = NightVisionChipMain.ambientIntensity;
		RenderSettings.ambientLight = NightVisionChipMain.ambientLight;
	}
}
