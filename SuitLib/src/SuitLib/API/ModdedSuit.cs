using System.Collections.Generic;
using UnityEngine;

namespace SuitLib.API;

public class ModdedSuit
{
    public Dictionary<string, Texture2D> suitReplacementTexturePropertyPairs;

    public Dictionary<string, Texture2D> armsReplacementTexturePropertyPairs;

    public ModdedSuitsManager.VanillaModel vanillaModel;

    public TechType itemTechType;

    public ModdedSuitsManager.Modifications modifications;

    public ModdedSuitsManager.StillsuitValues stillsuitValues;

    public float tempValue;

    public bool jsonSuit;

    public ModdedSuit(Dictionary<string, Texture2D> suitReplacementTexturePropertyPairs, Dictionary<string, Texture2D> armReplacementTexturePropertyPairs, ModdedSuitsManager.VanillaModel vanillaModel, TechType itemTechType, float tempValue = 15f)
    {
        this.suitReplacementTexturePropertyPairs = suitReplacementTexturePropertyPairs;
        armsReplacementTexturePropertyPairs = armReplacementTexturePropertyPairs;
        this.vanillaModel = vanillaModel;
        this.itemTechType = itemTechType;
        this.tempValue = tempValue;
    }

    public ModdedSuit(Dictionary<string, Texture2D> suitReplacementTexturePropertyPairs, Dictionary<string, Texture2D> armReplacementTexturePropertyPairs, ModdedSuitsManager.VanillaModel vanillaModel, TechType itemTechType, ModdedSuitsManager.Modifications modifications, ModdedSuitsManager.StillsuitValues stillsuitValues = null, float tempValue = 15f)
    {
        this.suitReplacementTexturePropertyPairs = suitReplacementTexturePropertyPairs;
        armsReplacementTexturePropertyPairs = armReplacementTexturePropertyPairs;
        this.vanillaModel = vanillaModel;
        this.itemTechType = itemTechType;
        this.modifications = modifications;
        this.stillsuitValues = stillsuitValues;
        this.tempValue = tempValue;
    }

    public ModdedSuit(ModdedSuit copyFrom)
    {
        suitReplacementTexturePropertyPairs = copyFrom.suitReplacementTexturePropertyPairs;
        armsReplacementTexturePropertyPairs = copyFrom.armsReplacementTexturePropertyPairs;
        vanillaModel = copyFrom.vanillaModel;
        itemTechType = copyFrom.itemTechType;
        modifications = copyFrom.modifications;
        stillsuitValues = copyFrom.stillsuitValues;
        tempValue = copyFrom.tempValue;
        jsonSuit = copyFrom.jsonSuit;
    }
}
