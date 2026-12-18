using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using IncreasedChunkDrops.Configuration;
using Nautilus.Handlers;

namespace IncreasedChunkDrops;

[BepInPlugin("IncreasedChunkDrops", "Increased Chunk Drops", "2.0.1.1")]
[BepInDependency("com.snmodding.nautilus", "1.0.0.47")]
[BepInIncompatibility("com.ahk1221.smlhelper")]
[BepInProcess("Subnautica.exe")]
public class Main : BaseUnityPlugin
{
	internal static ManualLogSource logSource;

	internal static SMLConfig SMLConfig { get; } = OptionsPanelHandler.RegisterModOptions<SMLConfig>();


	private void Awake()
	{
		logSource = ((BaseUnityPlugin)this).Logger;
		PatchEachClass();
		((BaseUnityPlugin)this).Logger.LogInfo((object)"Increased Chunk Drops loaded.");
	}

	private void PatchEachClass()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		Harmony val = new Harmony("IncreasedChunkDrops");
		Type[] types;
		try
		{
			types = Assembly.GetExecutingAssembly().GetTypes();
		}
		catch (Exception ex)
		{
			((BaseUnityPlugin)this).Logger.LogError((object)("Increased Chunk Drops: could not enumerate patch classes. " + ex));
			return;
		}
		foreach (Type type in types)
		{
			if (type.GetCustomAttributes(typeof(HarmonyPatch), inherit: true).Length != 0)
			{
				try
				{
					val.CreateClassProcessor(type).Patch();
				}
				catch (Exception ex2)
				{
					((BaseUnityPlugin)this).Logger.LogError((object)("Increased Chunk Drops: patch class " + type.Name + " failed and was skipped. " + ex2));
				}
			}
		}
	}
}
