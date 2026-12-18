using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Nautilus.Assets;
using Newtonsoft.Json;

namespace DrillTool;

public static class ConfigFileLoader
{
    public const string RecipesFileName = "DeathRunRecipes.json";

    public const string ScansFileName = "DeathRunScans.json";

    private static string _configDir;

    private const string FragmentName = "DrillToolFragment";

    public static Dictionary<string, SerialScanData> DefaultScans = new Dictionary<string, SerialScanData>
    {
        { "Normal", new SerialScanData(FragmentName, 2) },
        { "Hard", new SerialScanData(FragmentName, 4) },
        { "Deathrun", new SerialScanData(FragmentName, 6) },
        { "Kharaa", new SerialScanData(FragmentName, 6) }
    };

    public static Dictionary<string, List<SerialIngredient>> DefaultRecipes = new Dictionary<string, List<SerialIngredient>>
    {
        {
            "Normal",
            new List<SerialIngredient>
            {
                new SerialIngredient(TechType.Diamond, 3),
                new SerialIngredient(TechType.Titanium, 2),
                new SerialIngredient(TechType.WiringKit),
                new SerialIngredient(TechType.Battery)
            }
        },
        {
            "Hard",
            new List<SerialIngredient>
            {
                new SerialIngredient(TechType.Diamond, 3),
                new SerialIngredient(TechType.Magnetite),
                new SerialIngredient(TechType.WiringKit)
            }
        },
        {
            "Deathrun",
            new List<SerialIngredient>
            {
                new SerialIngredient(TechType.Diamond, 3),
                new SerialIngredient(TechType.Magnetite, 2),
                new SerialIngredient(TechType.AdvancedWiringKit)
            }
        },
        {
            "Kharaa",
            new List<SerialIngredient>
            {
                new SerialIngredient(TechType.Diamond, 3),
                new SerialIngredient(TechType.Magnetite, 3),
                new SerialIngredient(TechType.AdvancedWiringKit)
            }
        }
    };

    public static Dictionary<string, SerialTechData> RecipeJson;

    public static Dictionary<string, SerialScanData> ScansJson;

    public static void LoadConfigFolder(string configFolderName = "Config")
    {
        _configDir = Path.Combine(Plugin.ModPath, configFolderName);

        // The optional Config/ folder overrides the built-in recipe and scan tables.
        // Built-in defaults match the files that used to ship with the mod.
        if (!Directory.Exists(_configDir))
        {
            ScansJson = DefaultScans;
            RecipeJson = BuildRecipeJson(DefaultRecipes);
            return;
        }

        ScansJson = LoadConfigFile<Dictionary<string, SerialScanData>>(ScansFileName) ?? DefaultScans;

        Dictionary<string, List<SerialIngredient>> recipes =
            LoadConfigFile<Dictionary<string, List<SerialIngredient>>>(RecipesFileName) ?? DefaultRecipes;
        RecipeJson = BuildRecipeJson(recipes);
    }

    private static Dictionary<string, SerialTechData> BuildRecipeJson(Dictionary<string, List<SerialIngredient>> recipes)
    {
        TechType techType = DrillToolAuthoring.Info.TechType;
        return recipes.ToDictionary(pair => pair.Key, pair => new SerialTechData(techType, 1, pair.Value));
    }

    private static T LoadConfigFile<T>(string file) where T : class
    {
        string path = Path.Combine(_configDir, file);
        if (!File.Exists(path))
        {
            return null;
        }

        try
        {
            T value = JsonConvert.DeserializeObject<T>(File.ReadAllText(path));
            if (value == null)
            {
                Plugin.Logger.LogError("Config file '" + file + "' is empty; using built-in defaults");
            }

            return value;
        }
        catch (Exception ex)
        {
            Plugin.Logger.LogError("Could not read config file '" + path + "'; using built-in defaults: " + ex.Message);
            return null;
        }
    }

    public static List<Ingredient> NormalIngredients()
    {
        return RecipeJson["Normal"].ingredients.Select(p => p.ToIngredient()).ToList();
    }

    public static int NormalScans()
    {
        return ScansJson["Normal"].amount;
    }
}
