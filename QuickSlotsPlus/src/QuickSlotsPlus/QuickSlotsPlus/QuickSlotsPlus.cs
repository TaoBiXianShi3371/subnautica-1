using static GameInput;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;
using Newtonsoft.Json;
using QuickSlotsPlus.Patches;
using UnityEngine;
using UnityEngine.InputSystem;
using Object = UnityEngine.Object;

namespace QuickSlotsPlus;

[BepInPlugin("com.celvro.subnautica.quickslotsplus", "Quick Slots Plus", "3.2.1")]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
public class QuickSlotsPlus : BaseUnityPlugin
{
	private const string myGUID = "com.celvro.subnautica.quickslotsplus";

	private const string pluginName = "Quick Slots Plus";

	private const string versionString = "3.2.1";

	private Harmony harmony;

	public static ManualLogSource logger;

	public static Button Slot6 = (EnumExtensions.AvoidConflicts(EnumExtensions.WithKeyboardBinding(EnumExtensions.SetBindable(EnumExtensions.CreateInput(EnumHandler.AddEntry<Button>("Slot6"), "", "", "English", (InputActionType)1)), "<Keyboard>/6", (string)null), (Device)0));

	public static Button Slot7 = (EnumExtensions.AvoidConflicts(EnumExtensions.WithKeyboardBinding(EnumExtensions.SetBindable(EnumExtensions.CreateInput(EnumHandler.AddEntry<Button>("Slot7"), "", "", "English", (InputActionType)1)), "<Keyboard>/7", (string)null), (Device)0));

	public static Button Slot8 = (EnumExtensions.AvoidConflicts(EnumExtensions.WithKeyboardBinding(EnumExtensions.SetBindable(EnumExtensions.CreateInput(EnumHandler.AddEntry<Button>("Slot8"), "", "", "English", (InputActionType)1)), "<Keyboard>/8", (string)null), (Device)0));

	public static Button Slot9 = (EnumExtensions.AvoidConflicts(EnumExtensions.WithKeyboardBinding(EnumExtensions.SetBindable(EnumExtensions.CreateInput(EnumHandler.AddEntry<Button>("Slot9"), "", "", "English", (InputActionType)1)), "<Keyboard>/9", (string)null), (Device)0));

	public static Button Slot10 = (EnumExtensions.AvoidConflicts(EnumExtensions.WithKeyboardBinding(EnumExtensions.SetBindable(EnumExtensions.CreateInput(EnumHandler.AddEntry<Button>("Slot10"), "", "", "English", (InputActionType)1)), "<Keyboard>/0", (string)null), (Device)0));

	public static Button Slot11 = (EnumExtensions.AvoidConflicts(EnumExtensions.WithKeyboardBinding(EnumExtensions.SetBindable(EnumExtensions.CreateInput(EnumHandler.AddEntry<Button>("Slot11"), "", "", "English", (InputActionType)1)), "<Keyboard>/minus", (string)null), (Device)0));

	public static Button Slot12 = (EnumExtensions.AvoidConflicts(EnumExtensions.WithKeyboardBinding(EnumExtensions.SetBindable(EnumExtensions.CreateInput(EnumHandler.AddEntry<Button>("Slot12"), "", "", "English", (InputActionType)1)), "<Keyboard>/equals", (string)null), (Device)0));

	public static Button Slot13 = (EnumExtensions.AvoidConflicts(EnumExtensions.WithKeyboardBinding(EnumExtensions.SetBindable(EnumExtensions.CreateInput(EnumHandler.AddEntry<Button>("Slot13"), "", "", "English", (InputActionType)1)), "None", (string)null), (Device)0));

	public static Button Slot14 = (EnumExtensions.AvoidConflicts(EnumExtensions.WithKeyboardBinding(EnumExtensions.SetBindable(EnumExtensions.CreateInput(EnumHandler.AddEntry<Button>("Slot14"), "", "", "English", (InputActionType)1)), "None", (string)null), (Device)0));

	public static Button Slot15 = (EnumExtensions.AvoidConflicts(EnumExtensions.WithKeyboardBinding(EnumExtensions.SetBindable(EnumExtensions.CreateInput(EnumHandler.AddEntry<Button>("Slot15"), "", "", "English", (InputActionType)1)), "None", (string)null), (Device)0));

	public static Button Slot16 = (EnumExtensions.AvoidConflicts(EnumExtensions.WithKeyboardBinding(EnumExtensions.SetBindable(EnumExtensions.CreateInput(EnumHandler.AddEntry<Button>("Slot16"), "", "", "English", (InputActionType)1)), "None", (string)null), (Device)0));

	public static Button Slot17 = (EnumExtensions.AvoidConflicts(EnumExtensions.WithKeyboardBinding(EnumExtensions.SetBindable(EnumExtensions.CreateInput(EnumHandler.AddEntry<Button>("Slot17"), "", "", "English", (InputActionType)1)), "None", (string)null), (Device)0));

	public static Button Slot18 = (EnumExtensions.AvoidConflicts(EnumExtensions.WithKeyboardBinding(EnumExtensions.SetBindable(EnumExtensions.CreateInput(EnumHandler.AddEntry<Button>("Slot18"), "", "", "English", (InputActionType)1)), "None", (string)null), (Device)0));

	public static Button Slot19 = (EnumExtensions.AvoidConflicts(EnumExtensions.WithKeyboardBinding(EnumExtensions.SetBindable(EnumExtensions.CreateInput(EnumHandler.AddEntry<Button>("Slot19"), "", "", "English", (InputActionType)1)), "None", (string)null), (Device)0));

	public static Button Slot20 = (EnumExtensions.AvoidConflicts(EnumExtensions.WithKeyboardBinding(EnumExtensions.SetBindable(EnumExtensions.CreateInput(EnumHandler.AddEntry<Button>("Slot20"), "", "", "English", (InputActionType)1)), "None", (string)null), (Device)0));

	internal static readonly Button[] ExtraSlotButtons = (Button[])(object)new Button[15]
	{
		(Button)(int)Slot6,
		(Button)(int)Slot7,
		(Button)(int)Slot8,
		(Button)(int)Slot9,
		(Button)(int)Slot10,
		(Button)(int)Slot11,
		(Button)(int)Slot12,
		(Button)(int)Slot13,
		(Button)(int)Slot14,
		(Button)(int)Slot15,
		(Button)(int)Slot16,
		(Button)(int)Slot17,
		(Button)(int)Slot18,
		(Button)(int)Slot19,
		(Button)(int)Slot20
	};

	internal static StandardConfig Options { get; } = OptionsPanelHandler.RegisterModOptions<StandardConfig>();


	public void Awake()
	{
		logger = base.Logger;
		RegisterLocalization();
		harmony = new Harmony("com.celvro.subnautica.quickslotsplus");
		harmony.PatchAll();
	}

	private static void RegisterLocalization()
	{
		//IL_00a0: Expected O, but got Unknown
		string text = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Localization");
		if (!Directory.Exists(text))
		{
			logger.LogWarning((object)("No Localization folder at " + text + ". Option labels will show their field names."));
			return;
		}
		string[] files = Directory.GetFiles(text, "*.json");
		foreach (string path in files)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
			try
			{
				Dictionary<string, string> dictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(path));
				if (dictionary == null || dictionary.Count == 0)
				{
					logger.LogWarning((object)("Localization file " + fileNameWithoutExtension + ".json is empty. Skipping."));
				}
				else
				{
					LanguageHandler.RegisterLocalization(fileNameWithoutExtension, dictionary);
				}
			}
			catch (JsonReaderException val)
			{
				JsonReaderException val2 = val;
				ErrorMessage.AddError("Error reading Localization/" + fileNameWithoutExtension + ".json\n" + ((Exception)(object)val2).Message);
				logger.LogError((object)("Error reading Localization/" + fileNameWithoutExtension + ".json\n" + ((Exception)(object)val2).Message));
			}
		}
	}

	public void OnDestroy()
	{
	}

	public static void RedrawQuickSlots()
	{
		if (!((Object)(object)Inventory.main == (Object)null))
		{
			QuickSlots quickSlots = Inventory.main.quickSlots;
			InventoryItem[] binding = PrivateAccess.QuickSlotsBinding(quickSlots);
			quickSlots.DeselectImmediate();
			Inventory_Awake_Patch.Postfix(Inventory.main);
			InventoryItem[] array = (InventoryItem[])(object)new InventoryItem[Options.slotCount];
			for (int i = 0; i < binding.Length && i < Options.slotCount; i++)
			{
				array[i] = binding[i];
			}
			PrivateAccess.QuickSlotsBinding(Inventory.main.quickSlots) = array;
		}
	}
}
