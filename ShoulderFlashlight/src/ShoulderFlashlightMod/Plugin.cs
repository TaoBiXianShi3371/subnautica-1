using BepInEx;
using BepInEx.Logging;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Handlers;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ShoulderFlashlightMod;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
public sealed class Plugin : BaseUnityPlugin
{
	public const string PluginGuid = "com.lamod.subnautica.shoulderflashlight";

	public const string PluginName = "Shoulder Flashlight";

	public const string PluginVersion = "1.6.0";

	internal static TechType ShoulderFlashlightTechType { get; private set; }

	internal static GameInput.Button ToggleButton { get; private set; }

	internal static ManualLogSource Log { get; private set; }

	private void Awake()
	{
		Log = Logger;
		Localization.Register();
		RegisterToggleInput();
		RegisterShoulderFlashlight();
		gameObject.AddComponent<ShoulderFlashlightController>();
		Log.LogInfo($"Shoulder Flashlight {PluginVersion} loaded");
	}

	private static void RegisterToggleInput()
	{
		ToggleButton = EnumHandler.AddEntry<GameInput.Button>("ShoulderFlashlightToggle")
			.CreateInput("Toggle shoulder flashlight", "Toggles the shoulder flashlight while it is equipped in a chip slot.", "English", InputActionType.Button)
			.WithKeyboardBinding(GameInputHandler.Paths.Keyboard.L)
			.WithControllerBinding(GameInputHandler.Paths.Gamepad.ButtonNorth)
			.WithCategory("Shoulder Flashlight");
	}

	private static void RegisterShoulderFlashlight()
	{
		PrefabInfo prefabInfo = PrefabInfo.WithTechType("ShoulderFlashlight", "Shoulder flashlight", "A shoulder-mounted flashlight that frees your hands while equipped in a chip slot.", "English", false, null)
			.WithIcon(SpriteManager.Get(TechType.Flashlight));
		ShoulderFlashlightTechType = prefabInfo.TechType;

		CustomPrefab prefab = new CustomPrefab(prefabInfo);
		prefab.SetGameObject(new CloneTemplate(prefabInfo, TechType.Flashlight));
		prefab.SetRecipe(new RecipeData(new Ingredient(TechType.Flashlight, 1), new Ingredient(TechType.ComputerChip, 1)));
		prefab.SetEquipment(EquipmentType.Chip);
		prefab.SetPdaGroupCategory(TechGroup.Personal, TechCategory.Tools);
		prefab.Register();

		CraftDataHandler.SetItemSize(ShoulderFlashlightTechType, 1, 1);
		CraftTreeHandler.AddCraftingNode(CraftTree.Type.Fabricator, ShoulderFlashlightTechType, CraftTreeHandler.Paths.FabricatorTools);
		KnownTechHandler.UnlockOnStart(ShoulderFlashlightTechType);
		KnownTechHandler.AddRequirementForUnlock(ShoulderFlashlightTechType, TechType.Flashlight);
		KnownTechHandler.SetAnalysisTechEntry(TechType.Flashlight, new System.Collections.Generic.List<TechType> { ShoulderFlashlightTechType });
	}
}
