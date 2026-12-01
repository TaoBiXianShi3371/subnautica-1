using System;
using System.Collections;
using System.IO;
using UWE;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Common.Helpers;

public static class GraphicsHelper
{
	public static void GetResourceMaterial(string resourcePath, string meshName, int materialIndex, out Material material)
	{
		GameObject val = Resources.Load<GameObject>(resourcePath);
		if ((Object)(object)val == (Object)null)
		{
			material = null;
			SNLogger.Error("GameObject not found in Resources at path [" + resourcePath + "]");
			return;
		}
		MeshRenderer[] componentsInChildren = val.GetComponentsInChildren<MeshRenderer>(true);
		foreach (MeshRenderer val2 in componentsInChildren)
		{
			if (((Object)val2).name.Equals(meshName, StringComparison.CurrentCultureIgnoreCase))
			{
				material = Object.Instantiate<Material>(((Renderer)val2).materials[materialIndex]);
				return;
			}
		}
		SNLogger.Error("Mesh not found in gameobject [" + meshName + "]");
		material = null;
	}

	public static IEnumerator GetResourceMaterialAsync(string resourcePath, string meshName, int materialIndex, IOut<Material> material)
	{
		IPrefabRequest resourceRequest = PrefabDatabase.GetPrefabForFilenameAsync(resourcePath);
		yield return resourceRequest;
		GameObject val = default(GameObject);
		if (!resourceRequest.TryGetPrefab(out val))
		{
			SNLogger.Error("Resource cannot be loaded from this location: [" + resourcePath + "]");
			yield break;
		}
		MeshRenderer[] componentsInChildren = val.GetComponentsInChildren<MeshRenderer>(true);
		foreach (MeshRenderer val2 in componentsInChildren)
		{
			if (((Object)val2).name.Equals(meshName, StringComparison.CurrentCultureIgnoreCase))
			{
				material.Set(Object.Instantiate<Material>(((Renderer)val2).materials[materialIndex]));
				yield break;
			}
		}
		SNLogger.Error("Mesh not found in gameobject [" + meshName + "]");
		material.Set((Material)null);
	}

	public static void SetMeshMaterial(GameObject model, Material newMaterial, int index)
	{
		Renderer component = model.GetComponent<Renderer>();
		Material[] materials = component.materials;
		materials.SetValue(newMaterial, index);
		component.materials = materials;
	}

	public static void SetMeshMaterial(GameObject model, Material newMaterial, int index, string newMaterialName)
	{
		Renderer component = model.GetComponent<Renderer>();
		Material[] materials = component.materials;
		materials.SetValue(newMaterial, index);
		((Object)materials[index]).name = newMaterialName;
		component.materials = materials;
	}

	public static void ChangeObjectTexture(GameObject model, int materialIndex, Texture2D mainTex = null, Texture2D illumTex = null, Texture2D bumpMap = null, Texture2D specTex = null)
	{
		Renderer component = model.GetComponent<Renderer>();
		if (materialIndex < 0 || materialIndex >= component.materials.Length)
		{
			throw new ArgumentException("Material index is out of range!");
		}
		if ((Object)(object)mainTex != (Object)null)
		{
			component.materials[materialIndex].SetTexture(ShaderPropertyID._MainTex, (Texture)(object)mainTex);
		}
		if ((Object)(object)illumTex != (Object)null)
		{
			component.materials[materialIndex].SetTexture(ShaderPropertyID._Illum, (Texture)(object)illumTex);
		}
		if ((Object)(object)bumpMap != (Object)null)
		{
			component.materials[materialIndex].SetTexture(ShaderPropertyID._BumpMap, (Texture)(object)bumpMap);
		}
		if ((Object)(object)specTex != (Object)null)
		{
			component.materials[materialIndex].SetTexture(ShaderPropertyID._SpecTex, (Texture)(object)specTex);
		}
	}

	public static Texture2D GetTextureFromRenderer(Renderer renderer, string shaderPropertyKeyword)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		Material[] materials = renderer.materials;
		foreach (Material val in materials)
		{
			if (val.HasProperty(shaderPropertyKeyword))
			{
				return CreateRWTextureFromNonReadableTexture((Texture2D)val.GetTexture(Shader.PropertyToID(shaderPropertyKeyword)));
			}
		}
		return null;
	}

	public static Texture2D CreateRWTextureFromNonReadableTexture(Texture2D texture)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		RenderTexture temporary = RenderTexture.GetTemporary(((Texture)texture).width, ((Texture)texture).height, 32, (RenderTextureFormat)0, (RenderTextureReadWrite)1);
		Graphics.Blit((Texture)(object)texture, temporary);
		RenderTexture active = RenderTexture.active;
		RenderTexture.active = temporary;
		Texture2D val = new Texture2D(((Texture)texture).width, ((Texture)texture).height, (TextureFormat)5, false, true);
		val.ReadPixels(new Rect(0f, 0f, (float)((Texture)temporary).width, (float)((Texture)temporary).height), 0, 0);
		val.Apply();
		RenderTexture.active = active;
		RenderTexture.ReleaseTemporary(temporary);
		return val;
	}

	public static void WriteTextureToPNG(Texture2D texture, string filename)
	{
		byte[] bytes = ImageConversion.EncodeToPNG(texture);
		File.WriteAllBytes(Path.Combine(Environment.CurrentDirectory, filename + ".png"), bytes);
	}
}
