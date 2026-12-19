using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using mset;

namespace ForcefieldHatches;

internal static class CustomHatchModel
{
	internal enum Mount
	{
		Original,
		End,
		Side
	}

	private static bool attempted;

	private static Mesh mesh;

	private static List<string> materialNames;

	private static Dictionary<string, Color> diffuse;

	private static Dictionary<string, Color> emission;

	private static Material[] materials;

	private static Vector3[] meshVerts;

	public static Material HullTemplate;

	private static float nextGlobalHullSearch;

	private static readonly ShaderIDs SkyIds = new ShaderIDs();

	private static MaterialPropertyBlock sourceSky;

	private static MaterialPropertyBlock hullSky;

	public const string ObjectName = "ForcefieldHatch_CustomModel";

	private static readonly string[] BuildFxFloats = new string[5] { "_Cutoff", "_BuildLinear", "_NoiseStr", "_NoiseThickness", "_Built" };

	public static bool Available
	{
		get
		{
			if (Load())
			{
				return mesh != null;
			}
			return false;
		}
	}

	public static Mesh Mesh => mesh;

	public static Mesh LandMesh => LandHatchMesh.Get(mesh, materialNames);

	public static Material[] CachedMaterials => materials;

	private static string ResolvePath()
	{
		string text = Plugin.CustomModelFile.Value?.Trim();
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		if (Path.IsPathRooted(text))
		{
			return text;
		}
		return Path.Combine(Path.GetDirectoryName(typeof(Plugin).Assembly.Location), text);
	}

	private static bool Load()
	{
		if (attempted)
		{
			return mesh != null;
		}
		attempted = true;
		string text = ResolvePath();
		if (text == null || !File.Exists(text))
		{
			Plugin.Log.LogWarning("Custom hatch model not found at '" + text + "'. Using the game's hatch.");
			return false;
		}
		try
		{
			ParseObj(text);
			ParseMtl(Path.ChangeExtension(text, ".mtl"));
			Plugin.Log.LogInfo($"Loaded custom hatch model '{Path.GetFileName(text)}': {mesh.vertexCount} verts, {mesh.subMeshCount} materials.");
			return true;
		}
		catch (Exception arg)
		{
			Plugin.Log.LogError($"Could not load custom hatch model '{text}': {arg}");
			mesh = null;
			return false;
		}
	}

	private static void ParseObj(string path)
	{
		CultureInfo ci = CultureInfo.InvariantCulture;
		List<Vector3> pos = new List<Vector3>();
		List<Vector2> uv = new List<Vector2>();
		List<Vector3> nrm = new List<Vector3>();
		List<Vector3> outVerts = new List<Vector3>();
		List<Vector2> outUv = new List<Vector2>();
		List<Vector3> outNrm = new List<Vector3>();
		Dictionary<(int, int, int), int> lookup = new Dictionary<(int, int, int), int>();
		List<List<int>> list = new List<List<int>>();
		materialNames = new List<string>();
		List<int> list2 = null;
		foreach (string item5 in File.ReadLines(path))
		{
			string text = item5.Trim();
			if (text.Length == 0 || text[0] == '#')
			{
				continue;
			}
			string[] array = text.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
			switch (array[0])
			{
			case "v":
				pos.Add(new Vector3(float.Parse(array[1], ci), float.Parse(array[2], ci), float.Parse(array[3], ci)));
				break;
			case "vt":
				uv.Add(new Vector2(float.Parse(array[1], ci), float.Parse(array[2], ci)));
				break;
			case "vn":
				nrm.Add(new Vector3(float.Parse(array[1], ci), float.Parse(array[2], ci), float.Parse(array[3], ci)));
				break;
			case "usemtl":
			{
				string item4 = ((array.Length > 1) ? array[1] : "default");
				int num = materialNames.IndexOf(item4);
				if (num < 0)
				{
					materialNames.Add(item4);
					list.Add(new List<int>());
					num = list.Count - 1;
				}
				list2 = list[num];
				break;
			}
			case "f":
			{
				if (list2 == null)
				{
					materialNames.Add("default");
					list.Add(new List<int>());
					list2 = list[list.Count - 1];
				}
				int item = Resolve(array[1]);
				for (int i = 2; i + 1 < array.Length; i++)
				{
					int item2 = Resolve(array[i]);
					int item3 = Resolve(array[i + 1]);
					list2.Add(item);
					list2.Add(item3);
					list2.Add(item2);
				}
				break;
			}
			}
		}
		Mesh mesh = new Mesh
		{
			name = "ForcefieldHatches_CustomHatch"
		};
		if (outVerts.Count > 65000)
		{
			mesh.indexFormat = IndexFormat.UInt32;
		}
		mesh.SetVertices(outVerts);
		mesh.SetUVs(0, outUv);
		mesh.subMeshCount = list.Count;
		for (int j = 0; j < list.Count; j++)
		{
			mesh.SetTriangles(list[j], j);
		}
		if (nrm.Count > 0)
		{
			mesh.SetNormals(outNrm);
		}
		else
		{
			mesh.RecalculateNormals();
		}
		mesh.RecalculateBounds();
		mesh.RecalculateTangents();
		CustomHatchModel.mesh = mesh;
		meshVerts = outVerts.ToArray();
		int Resolve(string token)
		{
			string[] array2 = token.Split('/');
			int num2 = int.Parse(array2[0], ci);
			int num3 = ((array2.Length > 1 && array2[1].Length > 0) ? int.Parse(array2[1], ci) : 0);
			int num4 = ((array2.Length > 2 && array2[2].Length > 0) ? int.Parse(array2[2], ci) : 0);
			num2 = ((num2 < 0) ? (pos.Count + num2) : (num2 - 1));
			num3 = ((num3 == 0) ? (-1) : ((num3 < 0) ? (uv.Count + num3) : (num3 - 1)));
			num4 = ((num4 == 0) ? (-1) : ((num4 < 0) ? (nrm.Count + num4) : (num4 - 1)));
			(int, int, int) key = (num2, num3, num4);
			if (lookup.TryGetValue(key, out var value))
			{
				return value;
			}
			value = outVerts.Count;
			lookup[key] = value;
			Vector3 vector = pos[num2];
			outVerts.Add(new Vector3(0f - vector.x, vector.y, vector.z));
			outUv.Add((num3 >= 0) ? uv[num3] : Vector2.zero);
			if (num4 >= 0)
			{
				Vector3 vector2 = nrm[num4];
				outNrm.Add(new Vector3(0f - vector2.x, vector2.y, vector2.z));
			}
			else
			{
				outNrm.Add(Vector3.zero);
			}
			return value;
		}
	}

	private static void ParseMtl(string path)
	{
		diffuse = new Dictionary<string, Color>();
		emission = new Dictionary<string, Color>();
		if (!File.Exists(path))
		{
			return;
		}
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		string text = null;
		foreach (string item in File.ReadLines(path))
		{
			string[] array = item.Trim().Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length != 0)
			{
				if (array[0] == "newmtl" && array.Length > 1)
				{
					text = array[1];
				}
				else if (text != null && array.Length >= 4 && (array[0] == "Kd" || array[0] == "Ke"))
				{
					Color value = new Color(float.Parse(array[1], invariantCulture), float.Parse(array[2], invariantCulture), float.Parse(array[3], invariantCulture), 1f);
					((array[0] == "Kd") ? diffuse : emission)[text] = value;
				}
			}
		}
	}

	private static void FindHullTemplateAnywhere()
	{
		if (HullTemplate != null || Time.realtimeSinceStartup < nextGlobalHullSearch)
		{
			return;
		}
		nextGlobalHullSearch = Time.realtimeSinceStartup + 5f;
		Base[] array = UnityEngine.Object.FindObjectsOfType<Base>();
		foreach (Base @base in array)
		{
			if (!@base.isGhost)
			{
				FindHullTemplate(@base);
				if (HullTemplate != null)
				{
					break;
				}
			}
		}
	}

	private static void UpgradeCachedHull()
	{
		if (materials != null && !(HullTemplate == null) && Plugin.HullMatchesTube.Value)
		{
			int num = materialNames.FindIndex((string n) => n.StartsWith("Hull"));
			if (num >= 0 && !(materials[num] == null) && !(materials[num].name == "CustomHatch_Hull_Tube"))
			{
				Material obj = materials[num];
				obj.shader = HullTemplate.shader;
				obj.CopyPropertiesFromMaterial(HullTemplate);
				obj.shaderKeywords = HullTemplate.shaderKeywords;
				obj.name = "CustomHatch_Hull_Tube";
			}
		}
	}

	public static void FindHullTemplate(Component anywhereInBase)
	{
		if (HullTemplate != null || anywhereInBase == null)
		{
			return;
		}
		Base componentInParent = anywhereInBase.GetComponentInParent<Base>();
		if (componentInParent == null)
		{
			return;
		}
		Renderer[] componentsInChildren = componentInParent.GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer renderer in componentsInChildren)
		{
			Material[] sharedMaterials = renderer.sharedMaterials;
			foreach (Material material in sharedMaterials)
			{
				if (material != null && material.name.StartsWith("Base_exterior_Corridor_01") && material.shader != null && material.shader.name.Contains("MarmosetUBER"))
				{
					HullTemplate = material;
					UpgradeCachedHull();
					return;
				}
			}
		}
	}

	public static void MatchHullLighting(Transform piece, MeshRenderer target)
	{
		if (!Plugin.HullMatchesTube.Value)
		{
			return;
		}
		int num = materialNames.IndexOf("Hull");
		if (num < 0)
		{
			return;
		}
		MeshRenderer meshRenderer = null;
		MeshRenderer meshRenderer2 = null;
		MeshRenderer[] componentsInChildren = piece.GetComponentsInChildren<MeshRenderer>(includeInactive: true);
		foreach (MeshRenderer meshRenderer3 in componentsInChildren)
		{
			if (!(meshRenderer3 == target) && meshRenderer3.HasPropertyBlock())
			{
				Material sharedMaterial = meshRenderer3.sharedMaterial;
				if (sharedMaterial != null && sharedMaterial.name.StartsWith("Base_exterior_Corridor_01", StringComparison.Ordinal) && CopyHullSky(meshRenderer3, target, num))
				{
					return;
				}
				if (meshRenderer3.name == "BaseCorridorExteriorCapHatch_ext")
				{
					meshRenderer = meshRenderer3;
				}
				else if (meshRenderer3.gameObject.activeInHierarchy && meshRenderer3.name.StartsWith("BaseCorridorExteriorCap_02", StringComparison.Ordinal))
				{
					meshRenderer2 = meshRenderer3;
				}
			}
		}
		if ((!(meshRenderer2 != null) || !CopyHullSky(meshRenderer2, target, num)) && (meshRenderer == null || !CopyHullSky(meshRenderer, target, num)))
		{
			return;
		}
	}

	private static bool CopyHullSky(Renderer source, Renderer target, int slot)
	{
		if (!SkyIds.valid)
		{
			SkyIds.Link();
		}
		if (sourceSky == null)
		{
			sourceSky = new MaterialPropertyBlock();
		}
		source.GetPropertyBlock(sourceSky);
		Texture texture = sourceSky.GetTexture(SkyIds.specCubeIBL);
		if (texture == null)
		{
			return false;
		}
		if (hullSky == null)
		{
			hullSky = new MaterialPropertyBlock();
		}
		target.GetPropertyBlock(hullSky, slot);
		hullSky.SetTexture(SkyIds.specCubeIBL, texture);
		hullSky.SetVector(SkyIds.exposureIBL, sourceSky.GetVector(SkyIds.exposureIBL));
		hullSky.SetVector(SkyIds.exposureLM, sourceSky.GetVector(SkyIds.exposureLM));
		hullSky.SetMatrix(SkyIds.skyMatrix, sourceSky.GetMatrix(SkyIds.skyMatrix));
		hullSky.SetMatrix(SkyIds.invSkyMatrix, sourceSky.GetMatrix(SkyIds.invSkyMatrix));
		hullSky.SetVector(SkyIds.skyMin, sourceSky.GetVector(SkyIds.skyMin));
		hullSky.SetVector(SkyIds.skyMax, sourceSky.GetVector(SkyIds.skyMax));
		int[] sH = SkyIds.SH;
		foreach (int nameID in sH)
		{
			hullSky.SetVector(nameID, sourceSky.GetVector(nameID));
		}
		hullSky.SetFloat(SkyIds.affectedByDayNightCycle, sourceSky.GetFloat(SkyIds.affectedByDayNightCycle));
		hullSky.SetFloat(SkyIds.outdoors, sourceSky.GetFloat(SkyIds.outdoors));
		target.SetPropertyBlock(hullSky, slot);
		return true;
	}

	public static Material[] GetMaterials(Material template)
	{
		if (materials != null)
		{
			return materials;
		}
		if (template == null)
		{
			return null;
		}
		FindHullTemplateAnywhere();
		materials = BuildMaterials(template);
		return materials;
	}

	public static Material[] BuildMaterials(Material template)
	{
		Material[] array = new Material[materialNames.Count];
		for (int i = 0; i < materialNames.Count; i++)
		{
			string text = materialNames[i];
			if (text.StartsWith("Hull") && HullTemplate != null && Plugin.HullMatchesTube.Value)
			{
				array[i] = new Material(HullTemplate)
				{
					name = "CustomHatch_Hull_Tube"
				};
				continue;
			}
			Material material = new Material(template)
			{
				name = "CustomHatch_" + text
			};
			Color value;
			Color color = (diffuse.TryGetValue(text, out value) ? value.gamma : Color.white);
			color.a = 1f;
			SetTex(material, "_MainTex", Texture2D.whiteTexture);
			SetCol(material, "_Color", color);
			SetTex(material, "_BumpMap", null);
			material.DisableKeyword("MARMO_NORMALMAP");
			SetTex(material, "_SpecTex", null);
			material.DisableKeyword("MARMO_SPECMAP");
			SetTex(material, "_DetailDiffuseTex", null);
			SetTex(material, "_DetailBumpTex", null);
			SetTex(material, "_DetailSpecTex", null);
			Color value2;
			bool flag2 = emission.TryGetValue(text, out value2) && value2.maxColorComponent > 0.01f;
			if (flag2)
			{
				Color gamma = value2.gamma;
				gamma.a = 1f;
				SetTex(material, "_Illum", Texture2D.whiteTexture);
				SetCol(material, "_GlowColor", gamma);
				SetFloat(material, "_GlowStrength", Plugin.CustomGlowStrength.Value);
				SetFloat(material, "_GlowStrengthNight", Plugin.CustomGlowStrength.Value);
				material.EnableKeyword("MARMO_EMISSION");
			}
			else
			{
				SetTex(material, "_Illum", Texture2D.blackTexture);
				SetFloat(material, "_GlowStrength", 0f);
				SetFloat(material, "_GlowStrengthNight", 0f);
			}
			material.DisableKeyword("FX_BUILDING");
			array[i] = material;
		}
		return array;
	}

	public static Material MakeBuildMaterial(Material finished, Material gameBuildSample)
	{
		Material material = new Material(finished)
		{
			name = finished.name + "_Building"
		};
		material.EnableKeyword("FX_BUILDING");
		string[] buildFxFloats = BuildFxFloats;
		foreach (string name in buildFxFloats)
		{
			if (gameBuildSample.HasProperty(name) && material.HasProperty(name))
			{
				material.SetFloat(name, gameBuildSample.GetFloat(name));
			}
		}
		if (gameBuildSample.HasProperty("_BorderColor") && material.HasProperty("_BorderColor"))
		{
			material.SetColor("_BorderColor", gameBuildSample.GetColor("_BorderColor"));
		}
		if (gameBuildSample.HasProperty("_BuildParams") && material.HasProperty("_BuildParams"))
		{
			material.SetVector("_BuildParams", gameBuildSample.GetVector("_BuildParams"));
		}
		if (gameBuildSample.HasProperty("_EmissiveTex") && material.HasProperty("_EmissiveTex"))
		{
			material.SetTexture("_EmissiveTex", gameBuildSample.GetTexture("_EmissiveTex"));
		}
		return material;
	}

	private static void SetTex(Material m, string p, Texture t)
	{
		if (m.HasProperty(p))
		{
			m.SetTexture(p, t);
		}
	}

	private static void SetCol(Material m, string p, Color c)
	{
		if (m.HasProperty(p))
		{
			m.SetColor(p, c);
		}
	}

	private static void SetFloat(Material m, string p, float f)
	{
		if (m.HasProperty(p))
		{
			m.SetFloat(p, f);
		}
	}

	public static Mount Align(Transform model, Transform hatch)
	{
		if (!Plugin.CustomReplaceDome.Value)
		{
			return Mount.Original;
		}
		BaseSurfaceModel baseSurfaceModel = ((hatch.parent != null) ? hatch.parent.GetComponent<BaseSurfaceModel>() : null);
		if (baseSurfaceModel != null && baseSurfaceModel.underWaterModel == hatch.gameObject)
		{
			model.localPosition = Vector3.zero;
			model.localRotation = Quaternion.Euler(0f, -90f, 0f);
			model.localScale = Vector3.one;
			return Mount.End;
		}
		if (hatch.name.StartsWith("BaseCorridorIShapeHatchSide", StringComparison.Ordinal))
		{
			model.localPosition = Vector3.right * (1.42f - mesh.bounds.min.x * 0.5f);
			model.localRotation = Quaternion.identity;
			model.localScale = Vector3.one * 0.5f;
			return Mount.Side;
		}
		return Mount.Original;
	}

	public static GameObject Attach(Transform pieceRoot, Transform hatchObject, int layer, Material[] mats)
	{
		if (mats == null || mesh == null)
		{
			return null;
		}
		GameObject gameObject = new GameObject("ForcefieldHatch_CustomModel");
		gameObject.layer = layer;
		gameObject.transform.SetParent(pieceRoot, worldPositionStays: false);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.SetParent(hatchObject, worldPositionStays: true);
		gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
		gameObject.AddComponent<MeshRenderer>().sharedMaterials = mats;
		return gameObject;
	}

	public static float SmallestOpening(Transform model, Vector3 lineOrigin, Vector3 lineDir)
	{
		float num = float.MaxValue;
		if (meshVerts == null)
		{
			return 0f;
		}
		Vector3[] array = meshVerts;
		foreach (Vector3 position in array)
		{
			Vector3 vector = model.TransformPoint(position) - lineOrigin;
			float num2 = Vector3.Dot(vector, lineDir);
			num = Mathf.Min(num, (vector - lineDir * num2).magnitude);
		}
		if (num != float.MaxValue)
		{
			return num;
		}
		return 0f;
	}

	public static bool FitInner(Transform model, Vector3 lineOrigin, Vector3 lineDir, out Vector3 centre, out float radius)
	{
		centre = lineOrigin;
		radius = 0f;
		if (meshVerts == null || meshVerts.Length == 0)
		{
			return false;
		}
		Vector3[] array = new Vector3[meshVerts.Length];
		float num = float.MaxValue;
		for (int i = 0; i < meshVerts.Length; i++)
		{
			array[i] = model.TransformPoint(meshVerts[i]);
			num = Mathf.Min(num, Vector3.Dot(array[i] - lineOrigin, lineDir));
		}
		float num2 = num + Plugin.CustomInnerOffset.Value;
		float num3 = float.MaxValue;
		float num4 = float.MaxValue;
		float num5 = float.MaxValue;
		Vector3[] array2 = array;
		for (int j = 0; j < array2.Length; j++)
		{
			Vector3 vector = array2[j] - lineOrigin;
			float num6 = Vector3.Dot(vector, lineDir);
			float magnitude = (vector - lineDir * num6).magnitude;
			num5 = Mathf.Min(num5, magnitude);
			if (num6 - num <= 0.01f)
			{
				num3 = Mathf.Min(num3, magnitude);
			}
			if (Mathf.Abs(num6 - num2) <= 0.1f)
			{
				num4 = Mathf.Min(num4, magnitude);
			}
		}
		if (num3 == float.MaxValue)
		{
			num3 = ((num4 != float.MaxValue) ? num4 : num5);
		}
		centre = lineOrigin + lineDir * num2;
		radius = num3 + Plugin.CustomFieldOverlap.Value;
		return true;
	}

	public static bool FitField(Transform model, Vector3 lineOrigin, Vector3 lineDir, out Vector3 centre, out float radius)
	{
		centre = lineOrigin;
		radius = 0f;
		if (meshVerts == null || meshVerts.Length == 0)
		{
			return false;
		}
		float num = float.MinValue;
		Vector3[] array = new Vector3[meshVerts.Length];
		for (int i = 0; i < meshVerts.Length; i++)
		{
			array[i] = model.TransformPoint(meshVerts[i]);
			num = Mathf.Max(num, Vector3.Dot(array[i] - lineOrigin, lineDir));
		}
		float num2 = num - Plugin.CustomFieldInset.Value;
		float num3 = float.MaxValue;
		float num4 = float.MaxValue;
		Vector3[] array2 = array;
		for (int j = 0; j < array2.Length; j++)
		{
			Vector3 vector = array2[j] - lineOrigin;
			float num5 = Vector3.Dot(vector, lineDir);
			float magnitude = (vector - lineDir * num5).magnitude;
			num4 = Mathf.Min(num4, magnitude);
			if (Mathf.Abs(num5 - num2) <= 0.08f)
			{
				num3 = Mathf.Min(num3, magnitude);
			}
		}
		if (num3 == float.MaxValue)
		{
			num3 = num4;
		}
		centre = lineOrigin + lineDir * num2;
		radius = num3 + Plugin.CustomFieldOverlap.Value;
		return true;
	}
}
