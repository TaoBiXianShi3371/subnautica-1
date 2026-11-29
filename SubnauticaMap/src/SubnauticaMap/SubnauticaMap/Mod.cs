using System;
using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SubnauticaMap;

[BepInPlugin("sn.subnauticamap.mod", "SubnauticaMap", "1.5.13")]
public class Mod : BaseUnityPlugin
{
	private static int mNitrox = -1;

	private static bool initialized;

	public static string LocalStorageDir => Path.Combine(Environment.CurrentDirectory, "map");

	public static string Dir => Path.GetDirectoryName(typeof(Mod).Assembly.Location);

	public static string ModsDir => Path.GetDirectoryName(Dir);

	public static bool Nitrox
	{
		get
		{
			if (mNitrox == -1)
			{
				mNitrox = (AppDomain.CurrentDomain.GetAssemblies().Any((Assembly x) => x.ManifestModule.Name == "NitroxClient.dll") ? 1 : 0);
				if (mNitrox == 1)
				{
					SubnauticaMap.Logger.Write("Found Nitrox");
				}
			}
			return mNitrox == 1;
		}
	}

	public void Awake()
	{
		Load();
	}

	public static void Load()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (initialized)
		{
			return;
		}
		initialized = true;
		try
		{
			new Harmony("subnautica.subnauticamap.mod").PatchAll(Assembly.GetExecutingAssembly());
			SceneManager.sceneLoaded += OnSceneLoaded;
			SubnauticaMap.Logger.Write("Patched");
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
		}
	}

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		if (scene.name == "Main")
		{
			Controller.Load();
		}
	}
}
