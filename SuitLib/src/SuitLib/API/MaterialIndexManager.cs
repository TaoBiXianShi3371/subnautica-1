using System.Collections.Generic;

namespace SuitLib.API;

public static class MaterialIndexManager
{
    internal static readonly Dictionary<ModdedSuitsManager.VanillaModel, int[]> ModelBodyTexIndices = new Dictionary<ModdedSuitsManager.VanillaModel, int[]>
    {
        { ModdedSuitsManager.VanillaModel.Dive, new int[1] },
        { ModdedSuitsManager.VanillaModel.Radiation, new int[1] },
        { ModdedSuitsManager.VanillaModel.Reinforced, new int[1] },
        { ModdedSuitsManager.VanillaModel.WaterFiltration, new int[1] }
    };

    internal static readonly Dictionary<ModdedSuitsManager.VanillaModel, int[]> ModelArmTexIndices = new Dictionary<ModdedSuitsManager.VanillaModel, int[]>
    {
        { ModdedSuitsManager.VanillaModel.Dive, new int[1] { 1 } },
        { ModdedSuitsManager.VanillaModel.Radiation, new int[1] { 1 } },
        { ModdedSuitsManager.VanillaModel.Reinforced, new int[1] { 1 } },
        { ModdedSuitsManager.VanillaModel.WaterFiltration, new int[1] { 1 } }
    };

    internal static readonly Dictionary<ModdedSuitsManager.VanillaModel, int[]> ModelGloveTexIndices = new Dictionary<ModdedSuitsManager.VanillaModel, int[]>
    {
        { ModdedSuitsManager.VanillaModel.Dive, new int[1] },
        { ModdedSuitsManager.VanillaModel.Radiation, new int[1] },
        { ModdedSuitsManager.VanillaModel.Reinforced, new int[1] }
    };

    public static void SetBodyTextureIndexRemap(ModdedSuitsManager.VanillaModel model, int[] newIndices)
    {
        ModelBodyTexIndices[model] = newIndices;
    }

    public static void SetArmTextureIndexRemap(ModdedSuitsManager.VanillaModel model, int[] newIndices)
    {
        ModelArmTexIndices[model] = newIndices;
    }

    public static void SetGloveTextureIndexRemap(ModdedSuitsManager.VanillaModel model, int[] newIndices)
    {
        ModelGloveTexIndices[model] = newIndices;
    }
}
