using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BepInEx;
using HarmonyLib;
using Nautilus.Handlers;
using UnityEngine;

namespace PanoramicWindows;

[BepInPlugin(Id, "Large Room Panoramic Windows", "1.0.0")]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
[BepInProcess("Subnautica.exe")]
public sealed class Plugin : BaseUnityPlugin
{
	public const string Id = "xsall.subnautica.panoramicwindows";

	private readonly HashSet<Base> pending = new HashSet<Base>();

	private readonly List<Base> deferred = new List<Base>();

	private Harmony patches;

	private static Plugin instance;

	private void Awake()
	{
		Sections.Load();
		instance = this;

		try
		{
			string modFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty;
			Localization.Register(modFolder);
		}
		catch (Exception ex)
		{
			Logger.LogWarning("Could not register localization: " + ex.Message);
		}

		try
		{
			patches = new Harmony(Id);
			MethodBase target = AccessTools.Method(typeof(Base), nameof(Base.RebuildGeometry));
			if (target == null)
			{
				Logger.LogError("Could not find Base.RebuildGeometry; panoramic windows are disabled.");
			}
			else
			{
				patches.Patch(target, prefix: new HarmonyMethod(typeof(Plugin), nameof(BeforeRebuild)), postfix: new HarmonyMethod(typeof(Plugin), nameof(AfterRebuild)));
			}
		}
		catch (Exception ex)
		{
			Logger.LogError("Could not patch Base.RebuildGeometry: " + ex);
		}

		WaitScreenHandler.RegisterLateLoadTask("Large Room Panoramic Windows", delegate
		{
			Scan();
		}, "Checking base windows");
		Scan();
	}

	private static void BeforeRebuild(Base __instance)
	{
		if (!instance || !__instance || __instance.isGhost)
		{
			return;
		}
		WindowState component = __instance.GetComponent<WindowState>();
		if (!component)
		{
			return;
		}
		try
		{
			component.Restore();
		}
		catch (Exception ex)
		{
			instance.Logger.LogError(ex);
		}
	}

	private static void AfterRebuild(Base __instance)
	{
		if (instance && __instance && !__instance.isGhost)
		{
			instance.pending.Add(__instance);
		}
	}

	private void Scan()
	{
		Base[] array = UnityEngine.Object.FindObjectsOfType<Base>();
		foreach (Base item in array)
		{
			AfterRebuild(item);
		}
	}

	private void LateUpdate()
	{
		if (pending.Count == 0)
		{
			return;
		}
		deferred.Clear();
		foreach (Base item in pending)
		{
			if (!item)
			{
				continue;
			}
			if (!item.isActiveAndEnabled)
			{
				deferred.Add(item);
				continue;
			}
			WindowState windowState = item.GetComponent<WindowState>();
			if (!windowState)
			{
				windowState = item.gameObject.AddComponent<WindowState>();
			}
			try
			{
				windowState.Refresh(item);
			}
			catch (Exception ex)
			{
				windowState.Restore();
				Logger.LogError(ex);
			}
		}
		pending.Clear();
		for (int i = 0; i < deferred.Count; i++)
		{
			pending.Add(deferred[i]);
		}
		deferred.Clear();
	}

	private void OnDestroy()
	{
		pending.Clear();
		deferred.Clear();
		if (patches != null)
		{
			patches.UnpatchSelf();
		}
		WindowState[] array = UnityEngine.Object.FindObjectsOfType<WindowState>();
		foreach (WindowState windowState in array)
		{
			windowState.Restore();
		}
		instance = null;
	}
}
