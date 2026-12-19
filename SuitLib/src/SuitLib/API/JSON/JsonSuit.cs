using System.Collections.Generic;

namespace SuitLib.API.JSON;

internal class JsonSuit
{
    public Dictionary<string, string> suitFileNamePairs;

    public Dictionary<string, string> armFileNamePairs;

    public ModdedSuitsManager.VanillaModel vanillaModel;

    public ModdedSuitsManager.Modifications modifications;

    public ModdedSuitsManager.StillsuitValues stillsuitValues;

    public JsonSuit(Dictionary<string, string> suitFileNamePairs, Dictionary<string, string> armFileNamePairs, ModdedSuitsManager.VanillaModel vanillaModel, ModdedSuitsManager.Modifications modifications, ModdedSuitsManager.StillsuitValues stillsuitValues)
    {
        this.suitFileNamePairs = suitFileNamePairs;
        this.armFileNamePairs = armFileNamePairs;
        this.vanillaModel = vanillaModel;
        this.modifications = modifications;
        this.stillsuitValues = stillsuitValues;
    }
}
