using System;
using System.Collections;
using System.Reflection;
using BelowZeroCreatures.BzCreatureAudio;
using BepInEx;
using BepInEx.Logging;
using ComponentPortFramework;
using HarmonyLib;
using Nautilus.Handlers;
using WaitScreenTask = Nautilus.Handlers.WaitScreenHandler.WaitScreenTask;

namespace BelowZeroCreatures;

[BepInPlugin("com.kallie23.BelowZeroCreatures", "Below Zero Creatures", "1.1.3")]
[BepInDependency("com.snmodding.nautilus", "1.0.0.57")]
[BepInDependency("com.snmodding.BZtoSNLoader", "1.2.0")]
public class Plugin : BaseUnityPlugin
{
	public static ManualLogSource Logger { get; private set; }

	internal static Assembly Assembly { get; } = Assembly.GetExecutingAssembly();


	private static ILogger ComponentSerializerLogger { get; } = new ComponentSerializerLogger();


	internal static PrefabComponentSerializer ComponentSerializer { get; } = new PrefabComponentSerializer(ComponentSerializerLogger, new PrefabComponentSerializerSettings
	{
		EnableCreatureFixes = true,
		EnableAllComponents = true
	});


	private void Awake()
	{
		Logger = base.Logger;
		Sn1TypeDatabase.Initialize(ComponentSerializerLogger);
		Localization.Register();
		WaitScreenHandler.RegisterEarlyAsyncLoadTask("Below Zero Creatures", (Func<WaitScreenTask, IEnumerator>)BzCreatureRegistration.LoadMod, "Registering Below Zero creatures");
		BzCreaturesAudio.RegisterAudio();
		Harmony.CreateAndPatchAll(Assembly, "com.kallie23.BelowZeroCreatures");
		Logger.LogInfo((object)"Plugin com.kallie23.BelowZeroCreatures is loaded!");
	}
}
