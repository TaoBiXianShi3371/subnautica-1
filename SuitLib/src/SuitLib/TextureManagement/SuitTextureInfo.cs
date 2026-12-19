using System.Collections.Generic;
using SuitLib.API;
using UnityEngine;

namespace SuitLib.TextureManagement;

internal struct SuitTextureInfo
{
    public GameObject suitBodyObject;

    public GameObject suitGlovesObject;

    private readonly ModdedSuitsManager.VanillaModel suitModel;

    private readonly Dictionary<string, Texture> vanillaSuitTextures;

    private readonly Dictionary<string, Texture> vanillaGloveTextures;

    private readonly Dictionary<string, Texture> vanillaArmTextures;

    public SuitTextureInfo()
        : this(ModdedSuitsManager.VanillaModel.None)
    {
    }

    public SuitTextureInfo(ModdedSuitsManager.VanillaModel suitModel)
    {
        suitBodyObject = null;
        suitGlovesObject = null;
        this.suitModel = suitModel;
        vanillaSuitTextures = new Dictionary<string, Texture>();
        vanillaGloveTextures = new Dictionary<string, Texture>();
        vanillaArmTextures = new Dictionary<string, Texture>();
    }

    public void AddBodyTexture(string textureName)
    {
        if (suitBodyObject == null)
        {
            return;
        }
        if (!MaterialIndexManager.ModelBodyTexIndices.TryGetValue(suitModel, out int[] indices) || indices.Length == 0)
        {
            return;
        }
        Renderer renderer = suitBodyObject.GetComponent<Renderer>();
        if (renderer == null)
        {
            return;
        }
        Material[] materials = renderer.materials;
        int index = indices[0];
        if (index < 0 || index >= materials.Length)
        {
            return;
        }
        vanillaSuitTextures[textureName] = materials[index].GetTexture(textureName);
    }

    public void AddArmsTexture(string textureName)
    {
        if (suitBodyObject == null)
        {
            return;
        }
        if (!MaterialIndexManager.ModelArmTexIndices.TryGetValue(suitModel, out int[] indices) || indices.Length == 0)
        {
            return;
        }
        Renderer renderer = suitBodyObject.GetComponent<Renderer>();
        if (renderer == null)
        {
            return;
        }
        Material[] materials = renderer.materials;
        int index = indices[0];
        if (index < 0 || index >= materials.Length)
        {
            return;
        }
        vanillaArmTextures[textureName] = materials[index].GetTexture(textureName);
    }

    public void AddGlovesTexture(string textureName)
    {
        if (suitGlovesObject == null)
        {
            return;
        }
        if (!MaterialIndexManager.ModelGloveTexIndices.TryGetValue(suitModel, out int[] indices) || indices.Length == 0)
        {
            return;
        }
        Renderer renderer = suitGlovesObject.GetComponent<Renderer>();
        if (renderer == null)
        {
            return;
        }
        Material[] materials = renderer.materials;
        int index = indices[0];
        if (index < 0 || index >= materials.Length)
        {
            return;
        }
        vanillaGloveTextures[textureName] = materials[index].GetTexture(textureName);
    }

    public void ResetBodyTextures()
    {
        if (suitBodyObject == null)
        {
            return;
        }
        Renderer bodyRenderer = suitBodyObject.GetComponent<Renderer>();
        if (bodyRenderer == null)
        {
            return;
        }
        if (MaterialIndexManager.ModelBodyTexIndices.TryGetValue(suitModel, out int[] bodyIndices))
        {
            foreach (string key in vanillaSuitTextures.Keys)
            {
                Texture texture = vanillaSuitTextures[key];
                Material[] materials = bodyRenderer.materials;
                foreach (int index in bodyIndices)
                {
                    if (index >= 0 && index < materials.Length)
                    {
                        materials[index].SetTexture(key, texture);
                    }
                }
            }
        }
        if (MaterialIndexManager.ModelArmTexIndices.TryGetValue(suitModel, out int[] armIndices))
        {
            foreach (string key2 in vanillaArmTextures.Keys)
            {
                Texture texture2 = vanillaArmTextures[key2];
                Material[] materials2 = bodyRenderer.materials;
                foreach (int index2 in armIndices)
                {
                    if (index2 >= 0 && index2 < materials2.Length)
                    {
                        materials2[index2].SetTexture(key2, texture2);
                    }
                }
            }
        }
    }

    public void ResetGloveTextures()
    {
        if (suitGlovesObject == null)
        {
            return;
        }
        Renderer renderer = suitGlovesObject.GetComponent<Renderer>();
        if (renderer == null)
        {
            return;
        }
        if (!MaterialIndexManager.ModelGloveTexIndices.TryGetValue(suitModel, out int[] indices))
        {
            return;
        }
        foreach (string key in vanillaGloveTextures.Keys)
        {
            Texture texture = vanillaGloveTextures[key];
            Material[] materials = renderer.materials;
            foreach (int index in indices)
            {
                if (index >= 0 && index < materials.Length)
                {
                    materials[index].SetTexture(key, texture);
                }
            }
        }
    }
}
