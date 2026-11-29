using System;
using System.Collections.Generic;
using System.Linq;

using Nautilus.Handlers;

using UnityEngine;

namespace HabitatPlatform
{
	static class Commands
	{
		public static void register()
		{
			try
			{
				ConsoleCommandsHandler.RegisterConsoleCommand("hbpl_info", (Action)info);
				ConsoleCommandsHandler.RegisterConsoleCommand("hbpl_shift", (Action<float>)shift);
				ConsoleCommandsHandler.RegisterConsoleCommand("hbpl_align", (Action)align);
				ConsoleCommandsHandler.RegisterConsoleCommand("hbpl_panel", (Action)PlatformControlPanel.toggle);
			}
			catch (Exception e)
			{
				$"failed to register console commands: {e}".logError();
			}
		}

		public static HabitatPlatformTag nearestPlatform()
		{
			Player player = Player.main;

			if (!player)
				return null;

			Vector3 pos = player.transform.position;
			HabitatPlatformTag[] platforms = UnityEngine.Object.FindObjectsOfType<HabitatPlatformTag>();

			// prefer the platform the player is standing on
			HabitatPlatformTag standingOn = platforms
				.Where(tag => isInsidePlatform(tag, pos))
				.OrderBy(tag => (tag.transform.position - pos).sqrMagnitude)
				.FirstOrDefault();

			return standingOn ?? platforms
				.OrderBy(tag => (tag.transform.position - pos).sqrMagnitude)
				.FirstOrDefault();
		}

		static bool isInsidePlatform(HabitatPlatformTag platform, Vector3 pos)
		{
			Vector3 delta = pos - platform.transform.position;

			return Mathf.Abs(delta.x) < 24f && Mathf.Abs(delta.z) < 24f && Mathf.Abs(delta.y) < 12f;
		}

		public static Transform findFloor(HabitatPlatformTag platform)
		{
			foreach (Transform child in platform.transform)
			{
				if (child.name.StartsWith("floor", StringComparison.OrdinalIgnoreCase))
					return child;
			}

			return null;
		}

		static void info()
		{
			HabitatPlatformTag platform = nearestPlatform();

			if (!platform)
			{
				"hbpl_info: no platform found".logWarn();
				return;
			}

			Base baseComp = platform.GetComponentInChildren<Base>(true);
			Transform floor = findFloor(platform);

			string basePos = baseComp? baseComp.transform.position.ToString("F3"): "null";
			string baseLocal = baseComp? baseComp.transform.localPosition.ToString("F3"): "null";
			string baseBounds = baseComp? baseComp.Bounds.ToString(): "null";
			string floorPos = floor? floor.position.ToString("F3"): "not found";
			string playerPos = Player.main? Player.main.transform.position.ToString("F3"): "null";

			("platform pos=" + platform.transform.position.ToString("F3") +
			 $" rot={platform.transform.eulerAngles.ToString("F2")}\n" +
			 $"base pos={basePos} local={baseLocal}\n" +
			 $"base bounds={baseBounds}\n" +
			 $"floor pos={floorPos}\n" +
			 $"player pos={playerPos}").logInfo();
		}

		static void shift(float dy) => shiftPlatformBase(nearestPlatform(), dy);

		static void align() => alignPlatformBase(nearestPlatform());

		public static void shiftPlatformBase(HabitatPlatformTag platform, float dy)
		{
			Base baseComp = platform? platform.GetComponentInChildren<Base>(true): null;

			if (!baseComp)
			{
				"hbpl_shift: platform/Base not found".logWarn();
				return;
			}

			baseComp.transform.position += Vector3.up * dy;

			$"hbpl_shift: base local Y = {baseComp.transform.localPosition.y:F3} (world {baseComp.transform.position.y:F3})".logInfo();
		}

		// move the base so that the room layer (one cell above the foundations) sits on the floor plate
		public static void alignPlatformBase(HabitatPlatformTag platform)
		{			Base baseComp = platform? platform.GetComponentInChildren<Base>(true): null;

			if (!baseComp)
			{
				"hbpl_align: platform/Base not found".logWarn();
				return;
			}

			Transform floor = findFloor(platform);
			float deckY = floor? floor.position.y: platform.transform.position.y;
			float targetY = deckY - Base.CellSize[1].y * Base.cellSize.y - PlatformInitializer.roomLayerOffset;

			Vector3 pos = baseComp.transform.position;
			baseComp.transform.position = new Vector3(pos.x, targetY, pos.z);

			$"hbpl_align: deck Y = {deckY:F3}, base local Y = {baseComp.transform.localPosition.y:F3} (world {baseComp.transform.position.y:F3})".logInfo();
		}
			// the platform has a Rigidbody with buoyancy (WorldForces); moving a dynamic body
		// teleports it through the physics simulation and it flies away, so freeze it first
		public static void freezePlatform(HabitatPlatformTag platform)
		{
			Rigidbody rb = platform? platform.GetComponent<Rigidbody>(): null;

			if (!rb)
				return;

			if (!rb.isKinematic)
				rb.isKinematic = true;

			rb.velocity = Vector3.zero;
			rb.angularVelocity = Vector3.zero;
		}

		// removes the platform (and everything built on it) and refunds its crafting materials
		public static void removePlatform(HabitatPlatformTag platform)
		{
			if (!platform)
				return;

			Base baseComp = platform.GetComponentInChildren<Base>(true);

			try
			{
				if (baseComp)
					LargeWorld.main?.streamer.cellManager.UnregisterEntity(baseComp.gameObject);
			}
			catch (Exception e)
			{
				$"removePlatform: failed to unregister the base: {e}".logWarn();
			}

			try
			{
				CraftData.AddToInventory(TechType.TitaniumIngot, 2, true);
				CraftData.AddToInventory(TechType.ComputerChip, 1, true);
				CraftData.AddToInventory(TechType.Lead, 4, true);
			}
			catch (Exception e)
			{
				$"removePlatform: failed to refund materials: {e}".logError();
			}

			"control panel: platform removed".logInfo();

			// pieces built on the platform but not parented to it (e.g. exterior growbeds)
			int removed = 0;
			Bounds bounds = new(platform.transform.position + Vector3.up * 3f, new Vector3(50f, 18f, 50f));

			foreach (Constructable constructable in UnityEngine.Object.FindObjectsOfType<Constructable>())
			{
				if (!constructable || !bounds.Contains(constructable.transform.position))
					continue;

				HabitatPlatformTag parentTag = constructable.GetComponentInParent<HabitatPlatformTag>();

				if (parentTag && parentTag != platform)
					continue; // belongs to another platform, never touch it

				UnityEngine.Object.Destroy(constructable.gameObject);
				removed++;
			}

			$"removePlatform: destroyed {removed} constructables on the platform".logInfo();

			UnityEngine.Object.Destroy(platform.gameObject);
		}
	}
}
