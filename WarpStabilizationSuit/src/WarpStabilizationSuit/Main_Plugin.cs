using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Bootstrap;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Crafting;
using Nautilus.Handlers;
using Nautilus.Json.Converters;
using Nautilus.Utility;
using Newtonsoft.Json;
using SuitLib.API;
using UnityEngine;
using WarpStabilizationSuit.Items;

namespace WarpStabilizationSuit;

[BepInPlugin(myGUID, pluginName, versionString)]
[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]
[BepInDependency("Indigocoder.SuitLib", BepInDependency.DependencyFlags.HardDependency)]
[BepInDependency("com.github.tinyhoot.DeathrunRemade", BepInDependency.DependencyFlags.SoftDependency)]
public class Main_Plugin : BaseUnityPlugin
{
	private const string myGUID = "Indigocoder.WarpStabilizationSuit";

	private const string pluginName = "Warp Stabilization Suit";

	private const string versionString = "1.5.0";

	public static ManualLogSource logger;

	public static string AssetsFolderPath = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Assets");

	public static string RecipesFolderPath = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Recipes");

	public static RecipeData easySuitRecipe;

	public static RecipeData hardSuitRecipe;

	internal static Texture2D warpSuitMain;

	internal static Texture2D warpSuitSpec;

	internal static Texture2D warpArmsMain;

	internal static Texture2D warpArmsSpec;

	private static readonly Harmony harmony = new Harmony(myGUID);

	public static ConfigEntry<bool> UseHardRecipe;

	public static bool TabsNeeded;

	private void Awake()
	{
		logger = Logger;
		Localization.Register();
		ApplyHarmonyPatches();

		try
		{
			UseHardRecipe = Config.Bind("Warp Stabilization Suit", "Use harder recipe", false,
				new ConfigDescription("Use the harder recipe for the Warp Stabilization Suit."));
		}
		catch (Exception ex)
		{
			Logger.LogError("Failed to bind configuration: " + ex);
		}

		try
		{
			new Suit_ModOptions();
		}
		catch (Exception ex)
		{
			Logger.LogError("Failed to register Mods options: " + ex);
		}

		try
		{
			Gloves_Craftable.Patch();
		}
		catch (Exception ex)
		{
			Logger.LogError("Failed to register Warp Stabilization Gloves: " + ex);
		}

		easySuitRecipe = GetRecipeFromJson(Path.Combine(RecipesFolderPath, "EasySuitRecipe.json"));
		hardSuitRecipe = GetRecipeFromJson(Path.Combine(RecipesFolderPath, "HardSuitRecipe.json"));

		try
		{
			Suit_Craftable.Patch();
		}
		catch (Exception ex)
		{
			Logger.LogError("Failed to register Warp Stabilization Suit: " + ex);
		}

		try
		{
			List<TechType> unlockedByWarper = new List<TechType>();
			if (Suit_Craftable.techType != TechType.None)
			{
				unlockedByWarper.Add(Suit_Craftable.techType);
			}
			if (Gloves_Craftable.techType != TechType.None)
			{
				unlockedByWarper.Add(Gloves_Craftable.techType);
			}
			if (unlockedByWarper.Count > 0)
			{
				KnownTechHandler.SetAnalysisTechEntry(TechType.Warper, unlockedByWarper);
			}
		}
		catch (Exception ex)
		{
			Logger.LogError("Failed to bind suit unlock to the Warper analysis entry: " + ex);
		}

		try
		{
			InitializeSuits();
		}
		catch (Exception ex)
		{
			Logger.LogError("Failed to register suit textures with SuitLib: " + ex);
		}

		if (Chainloader.PluginInfos.ContainsKey("com.github.tinyhoot.DeathrunRemade"))
		{
			try
			{
				gameObject.AddComponent<DeathrunComponentAdder>();
			}
			catch (Exception ex)
			{
				Logger.LogWarning("Deathrun Remade integration unavailable: " + ex.Message);
			}
		}

		Logger.LogInfo("Warp Stabilization Suit loaded.");
	}

	private static void ApplyHarmonyPatches()
	{
		foreach (Type type in Assembly.GetExecutingAssembly().GetTypes())
		{
			if (type.GetCustomAttributes(typeof(HarmonyPatch), true).Length == 0)
			{
				continue;
			}

			MethodInfo[] methods = type.GetMethods(BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
			if (methods.Length == 0)
			{
				// Marker classes with no patch methods (e.g. Player_Patches) have nothing to apply.
				continue;
			}

			try
			{
				harmony.CreateClassProcessor(type).Patch();
			}
			catch (Exception ex)
			{
				logger?.LogWarning("Failed to apply Harmony patch " + type.FullName + ": " + ex.Message);
			}
		}
	}

	private void InitializeSuits()
	{
		if (Suit_Craftable.techType == TechType.None || Gloves_Craftable.techType == TechType.None)
		{
			logger?.LogWarning("Suit items are not registered; skipping SuitLib visuals.");
			return;
		}

		warpSuitMain = ImageUtils.LoadTextureFromFile(Path.Combine(AssetsFolderPath, "Textures", "player_02_reinforced_suit_01_body_WARP.png"), TextureFormat.BC7);
		warpSuitSpec = ImageUtils.LoadTextureFromFile(Path.Combine(AssetsFolderPath, "Textures", "player_02_reinforced_suit_01_body_spec_WARP.png"), TextureFormat.BC7);
		warpArmsMain = ImageUtils.LoadTextureFromFile(Path.Combine(AssetsFolderPath, "Textures", "player_02_reinforced_suit_01_arms_WARP.png"), TextureFormat.BC7);
		warpArmsSpec = ImageUtils.LoadTextureFromFile(Path.Combine(AssetsFolderPath, "Textures", "player_02_reinforced_suit_01_arms_spec_WARP.png"), TextureFormat.BC7);

		Dictionary<string, Texture2D> suitTextures = new Dictionary<string, Texture2D>
		{
			{ "_MainTex", warpSuitMain },
			{ "_SpecTex", warpSuitSpec }
		};
		Dictionary<string, Texture2D> armTextures = new Dictionary<string, Texture2D>
		{
			{ "_MainTex", warpArmsMain },
			{ "_SpecTex", warpArmsSpec }
		};

		ModdedSuit warpSuit = new ModdedSuit(suitTextures, armTextures, ModdedSuitsManager.VanillaModel.Reinforced, Suit_Craftable.techType,
			ModdedSuitsManager.Modifications.Reinforced, null, 15f);
		ModdedGloves warpGloves = new ModdedGloves(armTextures, ModdedSuitsManager.VanillaModel.Reinforced, Gloves_Craftable.techType,
			ModdedSuitsManager.Modifications.Reinforced, null, 6f);

		ModdedSuitsManager.AddModdedSuit(warpSuit);
		ModdedSuitsManager.AddModdedGloves(warpGloves);
	}

	private static RecipeData GetRecipeFromJson(string path)
	{
		try
		{
			if (!File.Exists(path))
			{
				logger?.LogError("Recipe file not found: " + path);
				return null;
			}
			string content = File.ReadAllText(path);
			RecipeData recipe = JsonConvert.DeserializeObject<RecipeData>(content, new CustomEnumConverter());
			if (recipe == null)
			{
				logger?.LogError("Recipe file is not valid: " + path);
			}
			return recipe;
		}
		catch (Exception ex)
		{
			logger?.LogError("Failed to load recipe " + path + ": " + ex.Message);
			return null;
		}
	}
}

internal class DeathrunComponentAdder : MonoBehaviour
{
	private void Start()
	{
		try
		{
			Type deathrunApi = AccessTools.TypeByName("DeathrunRemade.DeathrunAPI");
			MethodInfo addSuitCrushDepth = deathrunApi?.GetMethod("AddSuitCrushDepth", new Type[] { typeof(TechType), typeof(IEnumerable<float>) });
			if (addSuitCrushDepth != null && Suit_Craftable.techType != TechType.None)
			{
				addSuitCrushDepth.Invoke(null, new object[] { Suit_Craftable.techType, new float[] { 1700f, 1600f } });
			}
		}
		catch (Exception ex)
		{
			Main_Plugin.logger?.LogWarning("Could not register Deathrun Remade crush depth: " + ex.Message);
		}
		Destroy(this);
	}
}
