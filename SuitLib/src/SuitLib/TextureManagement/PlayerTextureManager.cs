using System;
using System.Collections;
using System.Collections.Generic;
using SuitLib.API;
using SuitLib.Patches;
using UWE;
using UnityEngine;

namespace SuitLib.TextureManagement;

internal static class PlayerTextureManager
{
    private static SuitTextureInfo _diveSuitInfo;

    private static SuitTextureInfo _radiationSuitInfo;

    private static SuitTextureInfo _reinforcedSuitInfo;

    private static SuitTextureInfo _filtrationSuitInfo;

    private static Coroutine _textureHoldCoroutine;

    private static bool _textureHoldRunning;

    private static bool _sceneEventRegistered;

    internal static void InitializeAllSuitInfosAsync()
    {
        if (Player.main == null)
        {
            Main.logger.LogError("Attempting to initialize texture cache when Player.main is null! Doing nothing.");
            return;
        }
        if (_textureHoldRunning)
        {
            Main.logger.LogWarning("Attempting to initialize texture cache while it's already being initialized. If you meant to reset/force the initialization, use TextureCacheManager.ForceTextureCacheReset");
            return;
        }
        if (!_sceneEventRegistered)
        {
            SceneLoadManager.OnReturnToMainMenu += () =>
            {
                CancelAsyncTextureSetup();
            };
            _sceneEventRegistered = true;
        }

        _diveSuitInfo = new SuitTextureInfo(ModdedSuitsManager.VanillaModel.Dive);
        _radiationSuitInfo = new SuitTextureInfo(ModdedSuitsManager.VanillaModel.Radiation);
        _reinforcedSuitInfo = new SuitTextureInfo(ModdedSuitsManager.VanillaModel.Reinforced);
        _filtrationSuitInfo = new SuitTextureInfo(ModdedSuitsManager.VanillaModel.WaterFiltration);
        InitializeModelGOs();

        _textureHoldRunning = true;
        Coroutine routine = CoroutineHost.StartCoroutine(SetupTexturesAfterHolds());
        // If the coroutine finished synchronously (no holds), do not keep a stale handle.
        if (_textureHoldRunning)
        {
            _textureHoldCoroutine = routine;
        }
    }

    private static IEnumerator SetupTexturesAfterHolds()
    {
        yield return CacheHoldManager.WaitForHoldsAsync();
        try
        {
            InitializeVanillaTextures();
        }
        catch (Exception ex)
        {
            Main.logger?.LogError("Failed to initialize vanilla suit textures: " + ex);
        }
        _textureHoldCoroutine = null;
        _textureHoldRunning = false;
    }

    internal static void CancelAsyncTextureSetup()
    {
        if (_textureHoldCoroutine != null)
        {
            CoroutineHost.StopCoroutine(_textureHoldCoroutine);
        }
        _textureHoldCoroutine = null;
        _textureHoldRunning = false;
    }

    private static GameObject FindGameObject(Transform root, string path)
    {
        if (root == null)
        {
            return null;
        }
        Transform found = root.Find(path);
        return found != null ? found.gameObject : null;
    }

    private static void InitializeModelGOs()
    {
        if (Player.main == null)
        {
            return;
        }
        Transform geoRoot = Player.main.transform.Find("body/player_view/male_geo");
        if (geoRoot == null)
        {
            return;
        }

        _diveSuitInfo.suitBodyObject = FindGameObject(geoRoot, "diveSuit/diveSuit_body_geo");
        _diveSuitInfo.suitGlovesObject = FindGameObject(geoRoot, "diveSuit/diveSuit_hands_geo");
        _radiationSuitInfo.suitBodyObject = FindGameObject(geoRoot, "radiationSuit/radiationSuit_body_geo");
        _radiationSuitInfo.suitGlovesObject = FindGameObject(geoRoot, "radiationSuit/radiationSuit_gloves_geo");
        _reinforcedSuitInfo.suitBodyObject = FindGameObject(geoRoot, "reinforcedSuit/reinforced_suit_01_body_geo");
        _reinforcedSuitInfo.suitGlovesObject = FindGameObject(geoRoot, "reinforcedSuit/reinforced_suit_01_glove_geo");
        _filtrationSuitInfo.suitBodyObject = FindGameObject(geoRoot, "stillSuit/still_suit_01_body_geo");
    }

    internal static void InitializeVanillaTextures()
    {
        HashSet<string> cachedBodyTextures = new HashSet<string>();
        HashSet<string> cachedArmTextures = new HashSet<string>();
        foreach (ModdedSuit moddedSuits in ModdedSuitsManager.ModdedSuitsList)
        {
            if (moddedSuits == null)
            {
                continue;
            }
            if (moddedSuits.suitReplacementTexturePropertyPairs != null)
            {
                foreach (string item in moddedSuits.suitReplacementTexturePropertyPairs.Keys)
                {
                    if (cachedBodyTextures.Add(item))
                    {
                        _diveSuitInfo.AddBodyTexture(item);
                        _radiationSuitInfo.AddBodyTexture(item);
                        _reinforcedSuitInfo.AddBodyTexture(item);
                        _filtrationSuitInfo.AddBodyTexture(item);
                    }
                }
            }
            if (moddedSuits.armsReplacementTexturePropertyPairs != null)
            {
                foreach (string item2 in moddedSuits.armsReplacementTexturePropertyPairs.Keys)
                {
                    if (cachedArmTextures.Add(item2))
                    {
                        _diveSuitInfo.AddArmsTexture(item2);
                        _radiationSuitInfo.AddArmsTexture(item2);
                        _reinforcedSuitInfo.AddArmsTexture(item2);
                        _filtrationSuitInfo.AddArmsTexture(item2);
                    }
                }
            }
        }

        HashSet<string> cachedGloveTextures = new HashSet<string>();
        foreach (ModdedGloves moddedGloves in ModdedSuitsManager.ModdedGlovesList)
        {
            if (moddedGloves == null || moddedGloves.replacementTexturePropertyPairs == null)
            {
                continue;
            }
            foreach (string item3 in moddedGloves.replacementTexturePropertyPairs.Keys)
            {
                if (cachedGloveTextures.Add(item3))
                {
                    _diveSuitInfo.AddGlovesTexture(item3);
                    _radiationSuitInfo.AddGlovesTexture(item3);
                    _reinforcedSuitInfo.AddGlovesTexture(item3);
                }
            }
        }
    }

    internal static void UpdateActiveObjects(TechType typeInBodySlot, TechType typeInGlovesSlot, bool wearingAnySuit, bool wearingAnyGloves)
    {
        if (_diveSuitInfo.suitBodyObject != null)
        {
            _diveSuitInfo.suitBodyObject.SetActive(!wearingAnySuit);
        }
        if (_diveSuitInfo.suitGlovesObject != null)
        {
            _diveSuitInfo.suitGlovesObject.SetActive(!wearingAnyGloves);
        }
        if (wearingAnySuit)
        {
            foreach (ModdedSuit moddedSuits in ModdedSuitsManager.ModdedSuitsList)
            {
                if (moddedSuits != null && moddedSuits.itemTechType == typeInBodySlot)
                {
                    GameObject model = GetModel(moddedSuits.vanillaModel, isSuit: true);
                    if (model != null)
                    {
                        model.SetActive(true);
                    }
                }
            }
        }
        if (!wearingAnyGloves)
        {
            return;
        }
        foreach (ModdedGloves moddedGloves in ModdedSuitsManager.ModdedGlovesList)
        {
            if (moddedGloves != null && moddedGloves.itemTechType == typeInGlovesSlot)
            {
                GameObject model2 = GetModel(moddedGloves.vanillaModel, isSuit: false);
                if (model2 != null)
                {
                    model2.SetActive(true);
                }
            }
        }
    }

    internal static void UpdateSuitTextures(bool wearingModdedSuit)
    {
        bool anyWorn = false;
        foreach (ModdedSuit moddedSuits in ModdedSuitsManager.ModdedSuitsList)
        {
            if (moddedSuits != null && Player_Patches.WearingItem(moddedSuits.itemTechType, "Body"))
            {
                anyWorn = true;
                break;
            }
        }
        if (!anyWorn)
        {
            _diveSuitInfo.ResetBodyTextures();
            _radiationSuitInfo.ResetBodyTextures();
            _reinforcedSuitInfo.ResetBodyTextures();
            _filtrationSuitInfo.ResetBodyTextures();
            return;
        }
        foreach (ModdedSuit moddedSuits2 in ModdedSuitsManager.ModdedSuitsList)
        {
            if (moddedSuits2 == null || !Player_Patches.WearingItem(moddedSuits2.itemTechType, "Body"))
            {
                continue;
            }
            GameObject model = GetModel(moddedSuits2.vanillaModel, isSuit: true);
            if (model == null)
            {
                continue;
            }
            Renderer component = model.GetComponent<Renderer>();
            if (component == null)
            {
                continue;
            }
            if (moddedSuits2.suitReplacementTexturePropertyPairs != null
                && MaterialIndexManager.ModelBodyTexIndices.TryGetValue(moddedSuits2.vanillaModel, out int[] bodyIndices))
            {
                foreach (string key in moddedSuits2.suitReplacementTexturePropertyPairs.Keys)
                {
                    Texture2D val = moddedSuits2.suitReplacementTexturePropertyPairs[key];
                    Material[] materials = component.materials;
                    foreach (int num in bodyIndices)
                    {
                        if (num >= 0 && num < materials.Length)
                        {
                            materials[num].SetTexture(key, val);
                        }
                    }
                }
            }
            if (moddedSuits2.armsReplacementTexturePropertyPairs != null
                && MaterialIndexManager.ModelArmTexIndices.TryGetValue(moddedSuits2.vanillaModel, out int[] armIndices))
            {
                foreach (string key2 in moddedSuits2.armsReplacementTexturePropertyPairs.Keys)
                {
                    Texture2D val2 = moddedSuits2.armsReplacementTexturePropertyPairs[key2];
                    Material[] materials = component.materials;
                    foreach (int num2 in armIndices)
                    {
                        if (num2 >= 0 && num2 < materials.Length)
                        {
                            materials[num2].SetTexture(key2, val2);
                        }
                    }
                }
            }
        }
    }

    internal static void UpdateGloveTextures(bool wearingModdedGloves)
    {
        bool anyWorn = false;
        foreach (ModdedGloves moddedGloves in ModdedSuitsManager.ModdedGlovesList)
        {
            if (moddedGloves != null && Player_Patches.WearingItem(moddedGloves.itemTechType, "Gloves"))
            {
                anyWorn = true;
                break;
            }
        }
        if (!anyWorn)
        {
            _diveSuitInfo.ResetGloveTextures();
            _radiationSuitInfo.ResetGloveTextures();
            _reinforcedSuitInfo.ResetGloveTextures();
            return;
        }
        foreach (ModdedGloves moddedGloves2 in ModdedSuitsManager.ModdedGlovesList)
        {
            if (moddedGloves2 == null || !Player_Patches.WearingItem(moddedGloves2.itemTechType, "Gloves"))
            {
                continue;
            }
            if (moddedGloves2.replacementTexturePropertyPairs == null)
            {
                continue;
            }
            GameObject model = GetModel(moddedGloves2.vanillaModel, isSuit: false);
            if (model == null)
            {
                continue;
            }
            Renderer component = model.GetComponent<Renderer>();
            if (component == null)
            {
                continue;
            }
            foreach (string key in moddedGloves2.replacementTexturePropertyPairs.Keys)
            {
                Texture2D val = moddedGloves2.replacementTexturePropertyPairs[key];
                component.material.SetTexture(key, val);
            }
        }
    }

    private static GameObject GetModel(ModdedSuitsManager.VanillaModel type, bool isSuit)
    {
        switch (type)
        {
            case ModdedSuitsManager.VanillaModel.Dive:
                return isSuit ? _diveSuitInfo.suitBodyObject : _diveSuitInfo.suitGlovesObject;
            case ModdedSuitsManager.VanillaModel.Radiation:
                return isSuit ? _radiationSuitInfo.suitBodyObject : _radiationSuitInfo.suitGlovesObject;
            case ModdedSuitsManager.VanillaModel.Reinforced:
                return isSuit ? _reinforcedSuitInfo.suitBodyObject : _reinforcedSuitInfo.suitGlovesObject;
            case ModdedSuitsManager.VanillaModel.WaterFiltration:
                return isSuit ? _filtrationSuitInfo.suitBodyObject : _filtrationSuitInfo.suitGlovesObject;
            default:
                return null;
        }
    }
}
