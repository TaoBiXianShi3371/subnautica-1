using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using HarmonyLib;
using SuitLib.API;
using SuitLib.TextureManagement;

namespace SuitLib.Patches;

[HarmonyPatch(typeof(Player))]
internal static class Player_Patches
{
    private static Equipment GetPlayerEquipment()
    {
        return Inventory.main != null ? Inventory.main.equipment : null;
    }

    [HarmonyPatch("Start")]
    [HarmonyPrefix]
    private static bool Start()
    {
        try
        {
            PlayerTextureManager.InitializeAllSuitInfosAsync();
        }
        catch (Exception ex)
        {
            Main.logger?.LogError("Failed to initialize suit texture infos: " + ex);
        }
        return true;
    }

    [HarmonyPatch("EquipmentChanged")]
    [HarmonyPostfix]
    private static void EquipmentChanged_Patch()
    {
        try
        {
            Equipment equipment = GetPlayerEquipment();
            if (equipment == null)
            {
                return;
            }
            TechType techTypeInSlot = equipment.GetTechTypeInSlot("Body");
            TechType techTypeInSlot2 = equipment.GetTechTypeInSlot("Gloves");
            bool wearingModdedSuit = techTypeInSlot != TechType.None
                && techTypeInSlot != TechType.RadiationSuit
                && techTypeInSlot != TechType.ReinforcedDiveSuit
                && techTypeInSlot != TechType.WaterFiltrationSuit;
            bool wearingModdedGloves = techTypeInSlot2 != TechType.None
                && techTypeInSlot2 != TechType.RadiationGloves
                && techTypeInSlot2 != TechType.ReinforcedGloves;
            bool wearingAnySuit = (int)techTypeInSlot > 0;
            bool wearingAnyGloves = (int)techTypeInSlot2 > 0;
            PlayerTextureManager.UpdateActiveObjects(techTypeInSlot, techTypeInSlot2, wearingAnySuit, wearingAnyGloves);
            ModdedSuitsManager.OnSuitEquippedChanged(techTypeInSlot);
            ModdedSuitsManager.OnGlovesEquippedChanged(techTypeInSlot2);
            PlayerTextureManager.UpdateGloveTextures(wearingModdedGloves);
            PlayerTextureManager.UpdateSuitTextures(wearingModdedSuit);
        }
        catch (Exception ex)
        {
            Main.logger?.LogError("EquipmentChanged patch failed: " + ex);
        }
    }

    [HarmonyPatch("HasReinforcedSuit")]
    [HarmonyPostfix]
    private static void HasReinforcedSuit_Patch(ref bool __result)
    {
        try
        {
            foreach (ModdedSuit moddedSuits in ModdedSuitsManager.ModdedSuitsList)
            {
                if (moddedSuits != null
                    && WearingItem(moddedSuits.itemTechType, "Body")
                    && (moddedSuits.modifications & ModdedSuitsManager.Modifications.Reinforced) != 0)
                {
                    __result = true;
                }
            }
        }
        catch (Exception ex)
        {
            Main.logger?.LogError("HasReinforcedSuit patch failed: " + ex);
        }
    }

    [HarmonyPatch("HasReinforcedGloves")]
    [HarmonyPostfix]
    private static void HasReinforcedGloves_Patch(ref bool __result)
    {
        try
        {
            foreach (ModdedGloves moddedGloves in ModdedSuitsManager.ModdedGlovesList)
            {
                if (moddedGloves != null
                    && WearingItem(moddedGloves.itemTechType, "Gloves")
                    && (moddedGloves.modifications & ModdedSuitsManager.Modifications.Reinforced) != 0)
                {
                    __result = true;
                }
            }
        }
        catch (Exception ex)
        {
            Main.logger?.LogError("HasReinforcedGloves patch failed: " + ex);
        }
    }

    [HarmonyPatch("UpdateReinforcedSuit")]
    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> UpdateReinforcedSuit_Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        CodeMatch suitMatch = new CodeMatch(i => i.opcode == OpCodes.Ldc_R4 && (float)i.operand == 15f);
        CodeMatch glovesMatch = new CodeMatch(i => i.opcode == OpCodes.Ldc_R4 && (float)i.operand == 6f);
        CodeMatcher matcher = new CodeMatcher(instructions)
            .MatchForward(false, suitMatch);
        if (matcher.IsValid)
        {
            matcher.SetInstruction(Transpilers.EmitDelegate<Func<float>>(GetSuitTemp));
            matcher.MatchForward(false, glovesMatch);
            if (matcher.IsValid)
            {
                matcher.SetInstruction(Transpilers.EmitDelegate<Func<float>>(GetGlovesTemp));
            }
        }
        return matcher.InstructionEnumeration();
    }

    private static float GetSuitTemp()
    {
        Equipment equipment = GetPlayerEquipment();
        if (equipment == null)
        {
            return 15f;
        }
        TechType typeInBodySlot = equipment.GetTechTypeInSlot("Body");
        ModdedSuit suit = ModdedSuitsManager.ModdedSuitsList.FirstOrDefault(s => s != null && s.itemTechType == typeInBodySlot);
        return suit?.tempValue ?? 15f;
    }

    private static float GetGlovesTemp()
    {
        Equipment equipment = GetPlayerEquipment();
        if (equipment == null)
        {
            return 6f;
        }
        TechType typeInGlovesSlot = equipment.GetTechTypeInSlot("Gloves");
        ModdedGloves gloves = ModdedSuitsManager.ModdedGlovesList.FirstOrDefault(g => g != null && g.itemTechType == typeInGlovesSlot);
        return gloves?.tempValue ?? 6f;
    }

    public static bool WearingItem(TechType item, string slot)
    {
        Equipment equipment = GetPlayerEquipment();
        return equipment != null && item == equipment.GetTechTypeInSlot(slot);
    }
}
