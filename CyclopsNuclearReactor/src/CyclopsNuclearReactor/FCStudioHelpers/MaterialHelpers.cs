namespace FCStudioHelpers
{
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>
    /// Minimal subset of the original FCStudios shader helpers actually used by the
    /// Cyclops Nuclear Reactor prefab. Unused helpers were dropped for the final build.
    /// </summary>
    internal static class MaterialHelpers
    {
        public static Texture2D FindTexture2D(string textureName, AssetBundle assetBundle)
        {
            var assets = new List<object>(assetBundle.LoadAllAssets(typeof(object)));
            for (int i = 0; i < assets.Count; i++)
            {
                if (assets[i] is Texture2D texture && texture.name.Equals(textureName))
                {
                    return texture;
                }
            }
            return null;
        }

        public static void ApplyEmissionShader(string materialName, string textureName,
            GameObject gameObject, AssetBundle assetBundle, Color emissionColor, float emissionMuli = 1f)
        {
            Shader shader = Shader.Find("MarmosetUBER");
            if (shader == null)
            {
                return;
            }

            foreach (Renderer renderer in gameObject.GetComponentsInChildren<Renderer>())
            {
                foreach (Material material in renderer.materials)
                {
                    if (!material.name.StartsWith(materialName))
                    {
                        continue;
                    }

                    material.shader = shader;
                    material.EnableKeyword("MARMO_EMISSION");
                    material.SetVector("_EmissionColor", emissionColor * emissionMuli);
                    material.SetTexture("_Illum", FindTexture2D(textureName, assetBundle));
                    material.SetVector("_Illum_ST", new Vector4(1f, 1f, 0f, 0f));
                }
            }
        }

        public static void ApplyNormalShader(string materialName, string textureName,
            GameObject gameObject, AssetBundle assetBundle)
        {
            Shader shader = Shader.Find("MarmosetUBER");
            if (shader == null)
            {
                return;
            }

            foreach (Renderer renderer in gameObject.GetComponentsInChildren<Renderer>())
            {
                foreach (Material material in renderer.materials)
                {
                    if (!material.name.StartsWith(materialName))
                    {
                        continue;
                    }

                    material.shader = shader;
                    material.EnableKeyword("_NORMALMAP");
                    material.SetTexture("_BumpMap", FindTexture2D(textureName, assetBundle));
                }
            }
        }

        public static void ApplyAlphaShader(string materialName, GameObject gameObject)
        {
            Shader shader = Shader.Find("MarmosetUBER");
            if (shader == null)
            {
                return;
            }

            foreach (Renderer renderer in gameObject.GetComponentsInChildren<Renderer>())
            {
                foreach (Material material in renderer.materials)
                {
                    if (!material.name.StartsWith(materialName))
                    {
                        continue;
                    }

                    material.shader = shader;
                    material.EnableKeyword("_ZWRITE_ON");
                    material.EnableKeyword("MARMO_ALPHA");
                    material.EnableKeyword("MARMO_ALPHA_CLIP");
                }
            }
        }
    }
}
