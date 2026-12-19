using System;
using System.Collections;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;
using Nautilus.Utility.ModMessages;
using Ramune.RamunesWorkbench.Patches;
using UWE;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Ramune.RamunesWorkbench;

[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
[BepInPlugin(GUID, Name, Version)]
[BepInProcess("Subnautica.exe")]
public class RamunesWorkbench : BaseUnityPlugin
{
	public class WorkbenchMessage
	{
		public bool IsTab { get; set; }

		public string Id { get; set; }

		public string TabName { get; set; }

		public Sprite Sprite { get; set; }

		public string TechTypeString { get; set; }

		public TechType? TechType { get; set; }

		public string[] StepsToTab { get; set; } = Array.Empty<string>();
	}

	public const string GUID = "com.ramune.RamunesWorkbench";

	public const string Name = "RamunesWorkbench";

	public const string Version = "5.0.1";

	public static RamunesWorkbench Instance;

	public static readonly Harmony harmony = new Harmony("com.ramune.RamunesWorkbench");

	public static int craftNodesAdded = 0;

	public static Config config { get; } = OptionsPanelHandler.RegisterModOptions<Config>();

	public static ManualLogSource logger => Instance != null ? Instance.Logger : null;

	private static bool noCompatibleModsCraftAdded;

	public void Awake()
	{
		Instance = this;

		// The option is only read at startup, as its tooltip says; a restart is required to re-enable.
		if (!config.EnableThisMod)
		{
			Logger.LogWarning("RamunesWorkbench is disabled in the config and will not be loaded");
			return;
		}

		try
		{
			Localization.Register();
		}
		catch (Exception ex)
		{
			Logger.LogWarning("Failed to register localization: " + ex);
		}

		try
		{
			harmony.PatchAll();
		}
		catch (Exception ex)
		{
			Logger.LogError("Failed to apply Harmony patches: " + ex);
		}

		try
		{
			Prefabs.Buildables.RamunesWorkbench.Register();

			ModInbox inbox = new ModInbox("RamunesWorkbench", true, true);
			inbox.AddMessageReader(new BasicModMessageReader("RamunesWorkbench", OnWorkbenchMessage));
			ModMessageSystem.RegisterInbox(inbox);
			// Deliver messages that other mods sent before this plugin's Awake ran.
			inbox.ReadAnyHeldMessages();

			Prefabs.Miscellaneous.NoCompatibleMods.Register();
			SceneManager.sceneLoaded += OnSceneLoaded;
			Logger.LogInfo($"RamunesWorkbench {Version} loaded");
		}
		catch (Exception ex)
		{
			Logger.LogError("Failed to initialize RamunesWorkbench: " + ex);
		}
	}

	private static void OnWorkbenchMessage(object[] args)
	{
		CoroutineHost.StartCoroutine(Validate(args));
	}

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		if (scene.name != "Main" || craftNodesAdded > 0 || noCompatibleModsCraftAdded)
		{
			return;
		}

		noCompatibleModsCraftAdded = true;
		CraftHandler.AddCraft(Prefabs.Miscellaneous.NoCompatibleMods.Prefab.Info.TechType);
	}

	public static IEnumerator Validate(object[] args)
	{
		while (!CraftHandler.IsInitialized)
		{
			yield return null;
		}

		if (args == null || args.Length != 7)
		{
			yield break;
		}

		WorkbenchMessage message;
		try
		{
			message = new WorkbenchMessage
			{
				IsTab = (bool)args[0],
				Id = args[1] as string,
				TabName = args[2] as string,
				Sprite = args[3] as Sprite,
				TechTypeString = args[4] as string,
				TechType = args[5] is TechType techType ? techType : (TechType?)null,
				StepsToTab = (args[6] as string[]) ?? Array.Empty<string>()
			};
		}
		catch (Exception ex)
		{
			logger?.LogError("Received malformed RamunesWorkbench message: " + ex.Message);
			yield break;
		}

		if (message.IsTab)
		{
			if (string.IsNullOrEmpty(message.TabName) || message.Sprite == null)
			{
				logger?.LogError("Received invalid AddTabNode message (missing TabName or Sprite)");
				yield break;
			}

			string id = message.Id ?? message.TabName;
			CraftHandler.AddTab(id, message.TabName, message.Sprite, message.StepsToTab);
			logger?.LogDebug("Added tab '" + id + "'");
		}
		else
		{
			string steps = message.StepsToTab == null || message.StepsToTab.Length == 0 ? string.Empty : " to: " + string.Join(" -> ", message.StepsToTab);
			if (message.TechType.HasValue)
			{
				TechType techType = message.TechType.Value;
				CraftHandler.AddCraft(techType, message.StepsToTab);
				string name = TechTypeExtensions.AsString(techType, false);
				if (!KnownTechPatch.ModdedTechTypeStrings.Contains(name))
				{
					KnownTechPatch.ModdedTechTypeStrings.Add(name);
				}
				logger?.LogDebug($"Added craft '{techType}'{steps}");
				craftNodesAdded++;
			}
			else if (!string.IsNullOrEmpty(message.TechTypeString))
			{
				CraftHandler.AddCraft(message.TechTypeString, message.StepsToTab);
				if (!KnownTechPatch.ModdedTechTypeStrings.Contains(message.TechTypeString))
				{
					KnownTechPatch.ModdedTechTypeStrings.Add(message.TechTypeString);
				}
				logger?.LogDebug("Added craft '" + message.TechTypeString + "'" + steps);
				craftNodesAdded++;
			}
			else
			{
				logger?.LogError("Received invalid AddCraftNode message (missing TechType)");
			}
		}
	}
}
