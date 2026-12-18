using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace DrillTool;

[Serializable]
public class SerialTechData
{
    [JsonConverter(typeof(BetterStringEnumConverter))]
    public TechType techType;

    public int craftAmount;

    public List<SerialIngredient> ingredients;

    public SerialTechData(TechType techType, int craftAmount = 1, List<SerialIngredient> ingredients = null)
    {
        this.techType = techType;
        this.craftAmount = craftAmount;
        this.ingredients = ingredients;
    }
}
