using System;
using System.Collections.Generic;

namespace SuitLib.API;

public static class ModdedSuitsManager
{
    public enum VanillaModel
    {
        None,
        Dive,
        Radiation,
        Reinforced,
        WaterFiltration
    }

    [Flags]
    public enum Modifications
    {
        None = 0,
        Reinforced = 1,
        Filtration = 2
    }

    public class StillsuitValues
    {
        public readonly float stillsuitDeltaTimeReduction;

        public float stillsuitWaterIncreaseMultiplier;

        public StillsuitValues(float stillsuitDeltaTimeReduction, float stillsuitWaterIncreaseMultiplier)
        {
            this.stillsuitDeltaTimeReduction = stillsuitDeltaTimeReduction;
            this.stillsuitWaterIncreaseMultiplier = stillsuitWaterIncreaseMultiplier;
        }
    }

    internal static readonly List<ModdedSuit> ModdedSuitsList = new List<ModdedSuit>();

    internal static readonly List<ModdedGloves> ModdedGlovesList = new List<ModdedGloves>();

    public static Dictionary<VanillaModel, TechType> suitModelTechTypes = new Dictionary<VanillaModel, TechType>
    {
        { VanillaModel.None, TechType.None },
        { VanillaModel.Dive, TechType.None },
        { VanillaModel.Radiation, TechType.RadiationSuit },
        { VanillaModel.Reinforced, TechType.ReinforcedDiveSuit },
        { VanillaModel.WaterFiltration, TechType.WaterFiltrationSuit }
    };

    public static Dictionary<VanillaModel, TechType> gloveModelTechTypes = new Dictionary<VanillaModel, TechType>
    {
        { VanillaModel.None, TechType.None },
        { VanillaModel.Dive, TechType.None },
        { VanillaModel.Radiation, TechType.RadiationGloves },
        { VanillaModel.Reinforced, TechType.ReinforcedGloves }
    };

    public static event Action<TechType> onSuitEquippedChanged;

    public static event Action<TechType> onGlovesEquippedChanged;

    public static void AddModdedSuit(ModdedSuit moddedSuit)
    {
        ModdedSuitsList.Add(moddedSuit);
    }

    public static void AddModdedSuits(List<ModdedSuit> moddedSuit)
    {
        ModdedSuitsList.AddRange(moddedSuit);
    }

    public static void AddModdedGloves(ModdedGloves moddedGloves)
    {
        ModdedGlovesList.Add(moddedGloves);
    }

    public static void AddModdedGloves(List<ModdedGloves> moddedGloves)
    {
        ModdedGlovesList.AddRange(moddedGloves);
    }

    internal static void OnSuitEquippedChanged(TechType techType)
    {
        OnSuitEquippedChangedEvent(techType);
    }

    internal static void OnGlovesEquippedChanged(TechType techType)
    {
        OnGlovesEquippedChangedEvent(techType);
    }

    private static void OnSuitEquippedChangedEvent(TechType techType)
    {
        onSuitEquippedChanged?.Invoke(techType);
    }

    private static void OnGlovesEquippedChangedEvent(TechType techType)
    {
        onGlovesEquippedChanged?.Invoke(techType);
    }
}
