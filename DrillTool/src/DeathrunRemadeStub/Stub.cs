using System.Collections.Generic;

// Minimal surface of DeathrunRemade that DrillTool touches.
// Only used as a compile-time reference; the real mod supplies these types at runtime.

namespace DeathrunRemade.Objects
{
    public class SerialIngredient
    {
        public TechType techType;
        public int amount;

        public SerialIngredient(TechType techType, int amount)
        {
            this.techType = techType;
            this.amount = amount;
        }
    }

    public class SerialScanData
    {
        public TechType techType;
        public int amount;

        public SerialScanData(TechType techType, int amount)
        {
            this.techType = techType;
            this.amount = amount;
        }
    }

    public class SerialTechData
    {
        public TechType techType;
        public int craftAmount;
        public List<SerialIngredient> ingredients;
    }
}

namespace DeathrunRemade.Items
{
    using DeathrunRemade.Objects;

    public class VanillaRecipeChanges
    {
        public Dictionary<string, List<SerialTechData>> _recipeJson;
        public Dictionary<string, List<SerialScanData>> _fragmentJson;
    }
}

namespace DeathrunRemade
{
    using DeathrunRemade.Items;

    public static class DeathrunInit
    {
        public static VanillaRecipeChanges _recipeChanges;
    }
}
