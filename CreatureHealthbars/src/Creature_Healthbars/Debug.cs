using HarmonyLib;
using UnityEngine;

namespace Ungeziefi.Creature_Healthbars;

[HarmonyPatch]
public class Debug
{
	private static bool freezeActive;

	[HarmonyPatch(typeof(Player), "Update")]
	[HarmonyPostfix]
	public static void Player_Update()
	{
		if (!Main.Config.EnableFeature || !Main.Config.EnableFreezeCreaturesToggle || !GameInput.GetButtonDown(Main.FreezeCreaturesToggleButton))
		{
			return;
		}

		freezeActive = !freezeActive;
		SetCreaturesFrozen(freezeActive);
		ErrorMessage.AddMessage(Localization.Translate(freezeActive ? "Creatures frozen" : "Creatures unfrozen"));
	}

	private static void SetCreaturesFrozen(bool freeze)
	{
		Creature[] creatures = Object.FindObjectsOfType<Creature>();
		for (int i = 0; i < creatures.Length; i++)
		{
			Rigidbody rigidbody = creatures[i].GetComponent<Rigidbody>();
			if (rigidbody != null)
			{
				rigidbody.isKinematic = freeze;
				if (freeze)
				{
					rigidbody.velocity = Vector3.zero;
					rigidbody.angularVelocity = Vector3.zero;
				}
			}
		}
	}
}
