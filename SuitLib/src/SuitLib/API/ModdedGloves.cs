using System.Collections.Generic;
using UnityEngine;

namespace SuitLib.API;

public class ModdedGloves
{
    public Dictionary<string, Texture2D> replacementTexturePropertyPairs;

    public ModdedSuitsManager.VanillaModel vanillaModel;

    public TechType itemTechType;

    public ModdedSuitsManager.Modifications modifications;

    public ModdedSuitsManager.StillsuitValues stillsuitValues;

    public float tempValue;

    public bool jsonGloves;

    public ModdedGloves(Dictionary<string, Texture2D> replacementTexturePropertyPairs, ModdedSuitsManager.VanillaModel vanillaModel, TechType itemTechType, float tempValue = 6f)
    {
        this.replacementTexturePropertyPairs = replacementTexturePropertyPairs;
        this.vanillaModel = vanillaModel;
        this.itemTechType = itemTechType;
        this.tempValue = tempValue;
    }

    public ModdedGloves(Dictionary<string, Texture2D> replacementTexturePropertyPairs, ModdedSuitsManager.VanillaModel vanillaModel, TechType itemTechType, ModdedSuitsManager.Modifications modifications, ModdedSuitsManager.StillsuitValues stillsuitValues = null, float tempValue = 6f)
    {
        this.replacementTexturePropertyPairs = replacementTexturePropertyPairs;
        this.vanillaModel = vanillaModel;
        this.itemTechType = itemTechType;
        this.modifications = modifications;
        this.stillsuitValues = stillsuitValues;
        this.tempValue = tempValue;
    }

    public ModdedGloves(ModdedGloves copyFrom)
    {
        replacementTexturePropertyPairs = copyFrom.replacementTexturePropertyPairs;
        vanillaModel = copyFrom.vanillaModel;
        itemTechType = copyFrom.itemTechType;
        modifications = copyFrom.modifications;
        stillsuitValues = copyFrom.stillsuitValues;
        tempValue = copyFrom.tempValue;
        jsonGloves = copyFrom.jsonGloves;
    }
}
