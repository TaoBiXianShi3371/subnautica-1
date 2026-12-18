using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx.Bootstrap;

namespace DrillTool;

public static class DeathrunRecipeChanges
{
    private static Dictionary<string, List<DeathrunRemade.Objects.SerialTechData>> RecipeJson => DeathrunRemade.DeathrunInit._recipeChanges._recipeJson;

    private static Dictionary<string, List<DeathrunRemade.Objects.SerialScanData>> FragmentJson => DeathrunRemade.DeathrunInit._recipeChanges._fragmentJson;

    public static void Register()
    {
        if (!Chainloader.PluginInfos.ContainsKey(Plugin.DeathrunGuid))
        {
            return;
        }

        RemoveBatteryFromNormalRecipe();
        PatchTheJsonLists();
        Plugin.Logger.LogInfo("Deathrun Remade compatibility enabled.");
    }

    private static void RemoveBatteryFromNormalRecipe()
    {
        List<SerialIngredient> ingredients = ConfigFileLoader.RecipeJson["Normal"].ingredients;
        SerialIngredient battery = ingredients.Find(p => p.techType == TechType.Battery);
        if (battery != null)
        {
            ingredients.Remove(battery);
        }
    }

    private static void PatchTheJsonLists()
    {
        foreach (KeyValuePair<string, SerialTechData> item in ConfigFileLoader.RecipeJson)
        {
            string key = ((item.Key == "Normal") ? "RemoveBatteries" : ("ToolCosts." + item.Key));
            if (RecipeJson.ContainsKey(key))
            {
                RecipeJson[key].Add(ToDeathrunVersion(item.Value));
            }
            else
            {
                Plugin.Logger.LogError("Deathrun Remade recipe list is missing key '" + key + "'");
            }
        }

        foreach (KeyValuePair<string, SerialScanData> item2 in ConfigFileLoader.ScansJson)
        {
            if (item2.Key == "Normal")
            {
                continue;
            }

            if (FragmentJson.ContainsKey(item2.Key))
            {
                FragmentJson[item2.Key].Add(ToDeathrunVersion(item2.Value));
            }
            else
            {
                Plugin.Logger.LogError("Deathrun Remade fragment list is missing key '" + item2.Key + "'");
            }
        }
    }

    private static DeathrunRemade.Objects.SerialScanData ToDeathrunVersion(SerialScanData data)
    {
        TechType techType = (TechType)Enum.Parse(typeof(TechType), data.techType);
        return new DeathrunRemade.Objects.SerialScanData(techType, data.amount);
    }

    private static DeathrunRemade.Objects.SerialTechData ToDeathrunVersion(SerialTechData data)
    {
        return new DeathrunRemade.Objects.SerialTechData
        {
            techType = data.techType,
            craftAmount = data.craftAmount,
            ingredients = data.ingredients.Select(ToDeathrunVersion).ToList()
        };
    }

    private static DeathrunRemade.Objects.SerialIngredient ToDeathrunVersion(SerialIngredient data)
    {
        return new DeathrunRemade.Objects.SerialIngredient(data.techType, data.amount);
    }
}
