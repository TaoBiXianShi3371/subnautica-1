using System;
using System.Collections;
using System.Threading.Tasks;
using UWE;
using UnityEngine;
using UnityEngine.Rendering;

namespace ForcefieldHatches;

internal static class ForcefieldMaterial
{
	private static readonly string[] SourcePrefabs = new string[3] { "5e5958db-f5ec-48a8-89e4-6e08f0f3140b", "19d017a5-2e59-4c1f-bc44-e642f7d7fbd3", "6bfb688d-2271-4f13-b3fc-28a611daf26c" };

	private static Material material;

	private static bool loading;

	public static Material Material => material;

	public static event Action<Material> Ready;

	public static void Prewarm()
	{
		if (PrefabDatabase.TryGetPrefabFilename(SourcePrefabs[0], out var _))
		{
			EnsureLoading();
		}
	}

	public static void EnsureLoading()
	{
		if (!(material != null) && !loading && !(Plugin.Instance == null))
		{
			loading = true;
			Plugin.Instance.StartCoroutine(Load());
		}
	}

	private static IEnumerator Load()
	{
		try
		{
			yield return PrepareMaterial();
		}
		finally
		{
			loading = false;
		}
		Ready?.Invoke(material);
	}

	private static IEnumerator PrepareMaterial()
	{
		Material source = null;
		string[] sourcePrefabs = SourcePrefabs;
		foreach (string classId in sourcePrefabs)
		{
			IPrefabRequest request = PrefabDatabase.GetPrefabAsync(classId);
			yield return request;
			if (!request.TryGetPrefab(out var prefab) || prefab == null)
			{
				Plugin.Log.LogWarning("Forcefield source " + classId + " did not load.");
				continue;
			}
			Material found = FromDoorway(prefab) ?? PickMaterial(prefab);
			if (found != null)
			{
				source = found;
				break;
			}
		}
		if (source == null)
		{
			if (Ready != null)
			{
				Plugin.Log.LogWarning("No precursor forcefield material found; using a plain fallback material.");
				material = MakeFallback();
			}
			yield break;
		}
		yield return Recolor(source);
	}

	private static Material FromDoorway(GameObject prefab)
	{
		PrecursorDoorway componentInChildren = prefab.GetComponentInChildren<PrecursorDoorway>(includeInactive: true);
		if (componentInChildren == null || componentInChildren.forceField == null)
		{
			return null;
		}
		Renderer[] componentsInChildren = componentInChildren.forceField.GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer renderer in componentsInChildren)
		{
			if (!(renderer is ParticleSystemRenderer) && !(renderer.sharedMaterial == null))
			{
				return renderer.sharedMaterial;
			}
		}
		return null;
	}

	private static Material PickMaterial(GameObject prefab)
	{
		Material result = null;
		int num = -1;
		Renderer[] componentsInChildren = prefab.GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer renderer in componentsInChildren)
		{
			if (renderer is ParticleSystemRenderer || renderer is LineRenderer || renderer is TrailRenderer)
			{
				continue;
			}
			Material[] sharedMaterials = renderer.sharedMaterials;
			foreach (Material material2 in sharedMaterials)
			{
				if (!(material2 == null))
				{
					string text = (material2.name + " " + ((material2.shader != null) ? material2.shader.name : "") + " " + renderer.name).ToLowerInvariant();
					int num2 = 0;
					if (text.Contains("forcefield") || text.Contains("force_field"))
					{
						num2 += 10;
					}
					if (text.Contains("field"))
					{
						num2 += 3;
					}
					if (text.Contains("particles"))
					{
						num2 -= 5;
					}
					if (num2 > num)
					{
						num = num2;
						result = material2;
					}
				}
			}
		}
		if (result != null && num > 0)
		{
			return result;
		}
		return null;
	}

	private static IEnumerator Recolor(Material source)
	{
		string text = Plugin.ForcefieldColor.Value?.Trim();
		if (string.IsNullOrEmpty(text) || !ColorUtility.TryParseHtmlString(text, out var color))
		{
			material = source;
			yield break;
		}
		Color.RGBToHSV(color, out var targetHue, out var targetSat, out var _);
		Material copy = new Material(source)
		{
			name = source.name + "_ForcefieldHatches"
		};
		Shader shader = copy.shader;
		for (int i = 0; i < shader.GetPropertyCount(); i++)
		{
			string prop = shader.GetPropertyName(i);
			ShaderPropertyType propertyType = shader.GetPropertyType(i);
			if (propertyType == ShaderPropertyType.Color)
			{
				Color color2 = ShiftHue(copy.GetColor(prop), targetHue, targetSat);
				copy.SetColor(prop, color2);
			}
			else if (propertyType == ShaderPropertyType.Texture && copy.GetTexture(prop) is Texture2D t2d)
			{
				Texture2D shifted = ReadTexture(t2d, out Color32[] pixels);
				if (shifted != null)
				{
					System.Threading.Tasks.Task<bool> job = System.Threading.Tasks.Task.Run(() => ShiftPixels(pixels, targetHue, targetSat));
					while (!job.IsCompleted)
					{
						yield return null;
					}
					try
					{
						if (job.IsFaulted)
						{
							Plugin.Log.LogWarning("Could not tint " + t2d.name + ": " + job.Exception.GetBaseException().Message);
						}
						else if (!job.IsCanceled && job.Result && Upload(copy, prop, shifted, pixels))
						{
							shifted = null;
						}
					}
					finally
					{
						if (shifted != null)
						{
							UnityEngine.Object.Destroy(shifted);
						}
					}
					yield return null;
				}
			}
		}
		material = copy;
	}

	private static Color ShiftHue(Color c, float hue, float targetSat)
	{
		Color.RGBToHSV(c, out var _, out var S, out var V);
		if (S < 0.08f)
		{
			return c;
		}
		Color result = Color.HSVToRGB(hue, Mathf.Lerp(S, targetSat, 0.5f), V, hdr: true);
		result.a = c.a;
		return result;
	}

	internal static bool ShiftPixels(Color32[] pixels, float hue, float targetSat)
	{
		bool result = false;
		for (int i = 0; i < pixels.Length; i++)
		{
			Color color = pixels[i];
			Color color2 = ShiftHue(color, hue, targetSat);
			if (!(color2 == color))
			{
				pixels[i] = color2;
				result = true;
			}
		}
		return result;
	}

	private static Texture2D ReadTexture(Texture2D src, out Color32[] pixels)
	{
		pixels = null;
		RenderTexture active = RenderTexture.active;
		RenderTexture renderTexture = null;
		Texture2D texture2D = null;
		try
		{
			renderTexture = RenderTexture.GetTemporary(src.width, src.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
			Graphics.Blit(src, renderTexture);
			RenderTexture.active = renderTexture;
			texture2D = new Texture2D(src.width, src.height, TextureFormat.RGBA32, mipChain: true, linear: false)
			{
				name = src.name + "_ForcefieldHatches",
				wrapMode = src.wrapMode,
				filterMode = src.filterMode,
				anisoLevel = src.anisoLevel
			};
			texture2D.ReadPixels(new Rect(0f, 0f, src.width, src.height), 0, 0, recalculateMipMaps: false);
			pixels = texture2D.GetPixels32();
			return texture2D;
		}
		catch (Exception ex)
		{
			if (texture2D != null)
			{
				UnityEngine.Object.Destroy(texture2D);
			}
			Plugin.Log.LogWarning("Could not read texture '" + src.name + "': " + ex.Message);
			return null;
		}
		finally
		{
			RenderTexture.active = active;
			if (renderTexture != null)
			{
				RenderTexture.ReleaseTemporary(renderTexture);
			}
		}
	}

	private static bool Upload(Material copy, string prop, Texture2D texture, Color32[] pixels)
	{
		try
		{
			texture.SetPixels32(pixels);
			texture.Apply(updateMipmaps: true, makeNoLongerReadable: true);
			copy.SetTexture(prop, texture);
			return true;
		}
		catch (Exception ex)
		{
			Plugin.Log.LogWarning("Could not upload " + prop + ": " + ex.Message);
			return false;
		}
	}

	private static Material MakeFallback()
	{
		Color color;
		return new Material(Shader.Find("Legacy Shaders/Particles/Additive") ?? Shader.Find("Sprites/Default"))
		{
			name = "ForcefieldHatch_Fallback",
			color = (ColorUtility.TryParseHtmlString(Plugin.ForcefieldColor.Value, out color) ? new Color(color.r, color.g, color.b, 0.35f) : new Color(0.25f, 1f, 0.45f, 0.35f))
		};
	}
}
