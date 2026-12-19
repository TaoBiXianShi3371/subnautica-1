using System.Collections.Generic;

namespace SuitLib.API.JSON;

internal class JsonGloves
{
    public Dictionary<string, string> gloveTexturePairs;

    public ModdedSuitsManager.VanillaModel vanillaModel;

    public ModdedSuitsManager.Modifications modifications;

    public ModdedSuitsManager.StillsuitValues stillsuitValues;

    public JsonGloves(Dictionary<string, string> gloveTexturePairs, ModdedSuitsManager.VanillaModel vanillaModel, ModdedSuitsManager.Modifications modifications, ModdedSuitsManager.StillsuitValues stillsuitValues)
    {
        this.gloveTexturePairs = gloveTexturePairs;
        this.vanillaModel = vanillaModel;
        this.modifications = modifications;
        this.stillsuitValues = stillsuitValues;
    }
}
