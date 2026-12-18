using System;
using Newtonsoft.Json;

namespace DrillTool;

[Serializable]
public class SerialIngredient
{
    [JsonConverter(typeof(BetterStringEnumConverter))]
    public TechType techType;

    public int amount;

    public SerialIngredient(TechType techType, int amount = 1)
    {
        this.techType = techType;
        this.amount = amount;
    }

    public Ingredient ToIngredient()
    {
        return new Ingredient(techType, amount);
    }

    public override string ToString()
    {
        return $"({amount} {techType})";
    }
}
