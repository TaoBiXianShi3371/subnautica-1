using System.Collections.Generic;
using UnityEngine;

namespace ArmorSuit;

/// <summary>
/// Minimal embedded replacement for the part of SuitLib (2.1.0) that ArmorSuit used: swapping the
/// reinforced suit body/arms and reinforced gloves textures, activating the reinforced suit models
/// for the modded suit/gloves and restoring the vanilla textures once they are taken off.
/// Only the Reinforced vanilla model is handled, which is the only one this mod registers.
/// </summary>
internal static class ArmorSuitVisuals
{
    private const string MainTex = "_MainTex";
    private const string SpecTex = "_SpecTex";

    private static readonly string[] TextureKeys = { MainTex, SpecTex };

    private static GameObject diveBody;
    private static GameObject diveGloves;
    private static GameObject reinforcedBody;
    private static GameObject reinforcedGloves;

    private static Dictionary<string, Texture> vanillaBody0;
    private static Dictionary<string, Texture> vanillaBody1;
    private static Dictionary<string, Texture> vanillaGloves0;

    private static Texture2D bodyTexture;
    private static Texture2D armsTexture;
    private static bool initialized;
    private static bool bodyApplied;
    private static bool glovesApplied;

    internal static void RegisterTextures(Texture2D body, Texture2D arms)
    {
        bodyTexture = body;
        armsTexture = arms;
    }

    /// <summary>Called from Player.Start prefix, before any equipment change can touch the materials.</summary>
    internal static void Initialize(Player player)
    {
        initialized = false;
        bodyApplied = false;
        glovesApplied = false;
        vanillaBody0 = null;
        vanillaBody1 = null;
        vanillaGloves0 = null;
        diveBody = null;
        diveGloves = null;
        reinforcedBody = null;
        reinforcedGloves = null;

        if (player == null)
        {
            return;
        }

        Transform root = player.transform;
        diveBody = Find(root, "body/player_view/male_geo/diveSuit/diveSuit_body_geo");
        diveGloves = Find(root, "body/player_view/male_geo/diveSuit/diveSuit_hands_geo");
        reinforcedBody = Find(root, "body/player_view/male_geo/reinforcedSuit/reinforced_suit_01_body_geo");
        reinforcedGloves = Find(root, "body/player_view/male_geo/reinforcedSuit/reinforced_suit_01_glove_geo");

        Renderer bodyRenderer = GetRenderer(reinforcedBody);
        if (bodyRenderer != null)
        {
            Material[] materials = bodyRenderer.materials;
            if (materials.Length > 0)
            {
                vanillaBody0 = Capture(materials[0]);
            }

            if (materials.Length > 1)
            {
                vanillaBody1 = Capture(materials[1]);
            }
        }

        Renderer glovesRenderer = GetRenderer(reinforcedGloves);
        if (glovesRenderer != null)
        {
            Material[] materials = glovesRenderer.materials;
            if (materials.Length > 0)
            {
                vanillaGloves0 = Capture(materials[0]);
            }
        }

        initialized = true;
    }

    /// <summary>Called from Player.EquipmentChanged postfix (mirrors SuitLib's EquipmentChanged patch).</summary>
    internal static void OnEquipmentChanged(Player player)
    {
        if (!initialized || player == null)
        {
            Initialize(player);
        }

        if (!initialized)
        {
            return;
        }

        Inventory inventory = Inventory.main;
        Equipment equipment = inventory != null ? inventory.equipment : null;
        if (equipment == null)
        {
            return;
        }

        TechType bodyType = equipment.GetTechTypeInSlot("Body");
        TechType glovesType = equipment.GetTechTypeInSlot("Gloves");

        SetActive(diveBody, bodyType == TechType.None);
        SetActive(diveGloves, glovesType == TechType.None);

        bool wearingArmorSuit = bodyType == ArmorSuitItem.thisTechType;
        bool wearingArmorGloves = glovesType == ArmorGlovesItem.techType;

        if (wearingArmorSuit)
        {
            SetActive(reinforcedBody, true);
        }

        if (wearingArmorGloves)
        {
            SetActive(reinforcedGloves, true);
        }

        ApplyBodyTextures(wearingArmorSuit);
        ApplyGloveTextures(wearingArmorGloves);
    }

    private static void ApplyBodyTextures(bool wearing)
    {
        Renderer renderer = GetRenderer(reinforcedBody);
        if (renderer == null)
        {
            return;
        }

        if (wearing)
        {
            if (bodyTexture == null || armsTexture == null)
            {
                return;
            }

            Material[] materials = renderer.materials;
            if (materials.Length > 0)
            {
                SetTextures(materials[0], bodyTexture);
            }

            if (materials.Length > 1)
            {
                SetTextures(materials[1], armsTexture);
            }

            bodyApplied = true;
            return;
        }

        if (!bodyApplied)
        {
            return;
        }

        Material[] current = renderer.materials;
        if (current.Length > 0)
        {
            Restore(current[0], vanillaBody0);
        }

        if (current.Length > 1)
        {
            Restore(current[1], vanillaBody1);
        }

        bodyApplied = false;
    }

    private static void ApplyGloveTextures(bool wearing)
    {
        Renderer renderer = GetRenderer(reinforcedGloves);
        if (renderer == null)
        {
            return;
        }

        if (wearing)
        {
            if (armsTexture == null)
            {
                return;
            }

            Material[] materials = renderer.materials;
            if (materials.Length > 0)
            {
                SetTextures(materials[0], armsTexture);
            }

            glovesApplied = true;
            return;
        }

        if (!glovesApplied)
        {
            return;
        }

        Material[] current = renderer.materials;
        if (current.Length > 0)
        {
            Restore(current[0], vanillaGloves0);
        }

        glovesApplied = false;
    }

    private static void SetTextures(Material material, Texture2D texture)
    {
        if (material == null)
        {
            return;
        }

        for (int i = 0; i < TextureKeys.Length; i++)
        {
            material.SetTexture(TextureKeys[i], texture);
        }
    }

    private static Dictionary<string, Texture> Capture(Material material)
    {
        Dictionary<string, Texture> textures = new Dictionary<string, Texture>();
        if (material == null)
        {
            return textures;
        }

        for (int i = 0; i < TextureKeys.Length; i++)
        {
            string key = TextureKeys[i];
            textures[key] = material.GetTexture(key);
        }

        return textures;
    }

    private static void Restore(Material material, Dictionary<string, Texture> vanilla)
    {
        if (material == null || vanilla == null)
        {
            return;
        }

        foreach (KeyValuePair<string, Texture> pair in vanilla)
        {
            material.SetTexture(pair.Key, pair.Value);
        }
    }

    private static GameObject Find(Transform root, string path)
    {
        Transform found = root.Find(path);
        return found != null ? found.gameObject : null;
    }

    private static Renderer GetRenderer(GameObject target)
    {
        if (target == null)
        {
            return null;
        }

        Renderer renderer = target.GetComponent<Renderer>();
        if (renderer == null)
        {
            renderer = target.GetComponentInChildren<Renderer>(true);
        }

        return renderer;
    }

    private static void SetActive(GameObject target, bool active)
    {
        if (target != null && target.activeSelf != active)
        {
            target.SetActive(active);
        }
    }
}
