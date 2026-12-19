using System;
using System.Reflection;
using BepInEx;
using HarmonyLib;
using Nautilus.Handlers;

namespace MiniatureSuit;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
[BepInProcess("Subnautica.exe")]
public class QMod : BaseUnityPlugin
{
	public const string PluginGuid = "EldritchCarMaker.MiniatureSuit";
	public const string PluginName = "Miniature Suit";
	public const string PluginVersion = "1.0.0";

	internal static Config config { get; } = OptionsPanelHandler.RegisterModOptions<Config>();

	public void Awake()
	{
		Assembly assembly = Assembly.GetExecutingAssembly();
		Localization.Register();
		PatchEachClass(assembly);

		try
		{
			MiniSuitItem.Patch();
		}
		catch (Exception ex)
		{
			Logger.LogError("Miniature Suit: failed to register the item. " + ex);
		}

		Logger.LogInfo("Miniature Suit " + PluginVersion + " loaded.");
	}

	// Apply each Harmony class separately so one broken patch cannot stop the rest (or the plugin).
	private void PatchEachClass(Assembly assembly)
	{
		Harmony harmony = new Harmony("EldritchCarMaker_" + assembly.GetName().Name);
		Type[] types;
		try
		{
			types = assembly.GetTypes();
		}
		catch (Exception ex)
		{
			Logger.LogError("Miniature Suit: could not enumerate patch classes. " + ex);
			return;
		}

		for (int i = 0; i < types.Length; i++)
		{
			Type type = types[i];
			if (!type.IsDefined(typeof(HarmonyPatch), inherit: true))
			{
				continue;
			}

			try
			{
				harmony.CreateClassProcessor(type).Patch();
			}
			catch (Exception ex)
			{
				Logger.LogError("Miniature Suit: patch class " + type.Name + " failed and was skipped. " + ex);
			}
		}
	}
}
