using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Utility;
using Nautilus.Utility.ModMessages;
using SuitLib.API;
using SuitLib.API.JSON;
using SuitLib.Patches;
using SuitLib.TextureManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SuitLib;

[BepInPlugin(Guid, PluginName, VersionString)]
[BepInDependency("com.snmodding.nautilus")]
internal class Main : BaseUnityPlugin
{
    private const string Guid = "Indigocoder.SuitLib";
    private const string PluginName = "SuitLib";
    private const string VersionString = "2.1.0";

    public static ManualLogSource logger;

    private static readonly Harmony Harmony = new Harmony(Guid);

    private static readonly string JsonFolder = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Json Files");

    private static readonly string JsonTexturesFolder = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Json Textures");

    private static readonly ModInbox ModInbox = new ModInbox("SuitLibrary", false, true);

    internal static Eatable WaterPrefab;

    private IEnumerator Start()
    {
        logger = Logger;

        // Patch each patch class separately so one failing patch cannot take down the other.
        try
        {
            Harmony.PatchAll(typeof(Player_Patches));
        }
        catch (Exception ex)
        {
            logger.LogError("Failed to apply Player patches: " + ex);
        }

        try
        {
            Harmony.PatchAll(typeof(Stillsuit_Patches));
        }
        catch (Exception ex)
        {
            logger.LogError("Failed to apply Stillsuit patches: " + ex);
        }

        ModInbox.AddMessageReader(new BasicModMessageReader("RequestCacheHold", CacheHoldManager.OnHoldRequested));
        ModInbox.AddMessageReader(new BasicModMessageReader("FreeCacheHold", CacheHoldManager.OnHoldFreed));
        ModInbox.AddMessageReader(new BasicModMessageReader("RequestCacheReset", _ => TextureCacheManager.RequestTextureCacheReset()));
        ModInbox.AddMessageReader(new BasicModMessageReader("ForceCacheReset", _ => TextureCacheManager.ForceTextureCacheReset()));
        SceneManager.sceneLoaded += SceneLoadManager.OnSceneLoaded;
        ModMessageSystem.RegisterInbox(ModInbox);
        ModInbox.ReadAnyHeldMessages();

        CoroutineTask<GameObject> stillsuitTask = CraftData.GetPrefabForTechTypeAsync(TechType.WaterFiltrationSuit, true);
        yield return stillsuitTask;
        WaterPrefab = stillsuitTask.GetResult().GetComponent<Stillsuit>().waterPrefab;

        LoadJsons();
        logger.LogInfo($"{PluginName} {VersionString} loaded.");
    }

    private void LoadJsons()
    {
        if (!Directory.Exists(JsonFolder))
        {
            Directory.CreateDirectory(JsonFolder);
        }
        if (!Directory.Exists(JsonTexturesFolder))
        {
            Directory.CreateDirectory(JsonTexturesFolder);
        }

        int suits = AddModdedSuits();
        int gloves = AddModdedGloves();
        logger.LogInfo($"Loaded {suits} JSON suit(s) and {gloves} JSON glove(s).");
    }

    private int AddModdedSuits()
    {
        int added = 0;
        List<JsonSuit> list = JsonLoader<JsonSuit>.LoadJsons(JsonFolder);
        foreach (JsonSuit item in list)
        {
            if (item == null)
            {
                continue;
            }
            if (item.suitFileNamePairs == null || item.armFileNamePairs == null)
            {
                continue;
            }
            if (!ModdedSuitsManager.suitModelTechTypes.TryGetValue(item.vanillaModel, out TechType techType))
            {
                logger.LogWarning($"Skipping a JSON suit with unknown vanillaModel '{item.vanillaModel}'.");
                continue;
            }

            Dictionary<string, Texture2D> suitTextures = new Dictionary<string, Texture2D>();
            Dictionary<string, Texture2D> armTextures = new Dictionary<string, Texture2D>();
            bool isExample = false;
            foreach (string key in item.suitFileNamePairs.Keys)
            {
                string fileName = item.suitFileNamePairs[key];
                if (fileName == null || fileName.ToLower().Contains("example"))
                {
                    isExample = true;
                    break;
                }
                string path = Path.Combine(JsonTexturesFolder, fileName);
                suitTextures.Add(key, ImageUtils.LoadTextureFromFile(path, TextureFormat.BC7));
            }
            if (isExample)
            {
                logger.LogWarning("Skipping a JSON suit because it's example data.");
                continue;
            }
            foreach (string key in item.armFileNamePairs.Keys)
            {
                string fileName = item.armFileNamePairs[key];
                if (fileName == null)
                {
                    continue;
                }
                string path = Path.Combine(JsonTexturesFolder, fileName);
                armTextures.Add(key, ImageUtils.LoadTextureFromFile(path, TextureFormat.BC7));
            }

            ModdedSuit moddedSuit = new ModdedSuit(suitTextures, armTextures, item.vanillaModel, techType, item.modifications, item.stillsuitValues);
            moddedSuit.jsonSuit = true;
            ModdedSuitsManager.AddModdedSuit(moddedSuit);
            added++;
        }
        return added;
    }

    private int AddModdedGloves()
    {
        int added = 0;
        List<JsonGloves> list = JsonLoader<JsonGloves>.LoadJsons(JsonFolder);
        foreach (JsonGloves item in list)
        {
            if (item == null || item.gloveTexturePairs == null)
            {
                continue;
            }
            if (!ModdedSuitsManager.gloveModelTechTypes.TryGetValue(item.vanillaModel, out TechType techType))
            {
                logger.LogWarning($"Skipping JSON gloves with unknown vanillaModel '{item.vanillaModel}'.");
                continue;
            }

            Dictionary<string, Texture2D> gloveTextures = new Dictionary<string, Texture2D>();
            bool isExample = false;
            foreach (string key in item.gloveTexturePairs.Keys)
            {
                string fileName = item.gloveTexturePairs[key];
                if (fileName == null || fileName.ToLower().Contains("example"))
                {
                    isExample = true;
                    break;
                }
                string path = Path.Combine(JsonTexturesFolder, fileName);
                gloveTextures.Add(key, ImageUtils.LoadTextureFromFile(path, TextureFormat.BC7));
            }
            if (isExample)
            {
                logger.LogWarning("Skipping JSON gloves because it's example data.");
                continue;
            }

            ModdedGloves moddedGloves = new ModdedGloves(gloveTextures, item.vanillaModel, techType, item.modifications, item.stillsuitValues);
            moddedGloves.jsonGloves = true;
            ModdedSuitsManager.AddModdedGloves(moddedGloves);
            added++;
        }
        return added;
    }
}
