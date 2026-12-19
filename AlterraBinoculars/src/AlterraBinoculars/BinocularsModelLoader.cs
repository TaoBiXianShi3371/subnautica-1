using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Nautilus.Utility;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace AlterraBinoculars;

public static class BinocularsModelLoader
{
	private sealed class MaterialDef
	{
		public string Name;

		public Color Diffuse = Color.white;

		public Color Emissive = Color.black;

		public float Shininess = 32f;

		public bool UsesLensTexture;
	}

	private static GameObject _cachedBundlePrefab;

	private static Mesh _cachedRuntimeMesh;

	private static string[] _cachedSubmeshMaterialNames;

	private static Dictionary<string, MaterialDef> _cachedMaterialDefs;

	private static Texture2D _cachedLensEmissionTex;

	private static bool _initialized;

	public static GameObject CreateBinocularsModel(string objectName)
	{
		EnsureLoaded();
		if (_cachedBundlePrefab != null)
		{
			GameObject instance = Object.Instantiate(_cachedBundlePrefab);
			instance.name = objectName;
			return instance;
		}
		if (_cachedRuntimeMesh != null && _cachedSubmeshMaterialNames != null && _cachedSubmeshMaterialNames.Length != 0)
		{
			GameObject model = new GameObject(objectName);
			model.AddComponent<MeshFilter>().sharedMesh = _cachedRuntimeMesh;
			MeshRenderer renderer = model.AddComponent<MeshRenderer>();
			Material[] materials = new Material[_cachedSubmeshMaterialNames.Length];
			for (int i = 0; i < _cachedSubmeshMaterialNames.Length; i++)
			{
				materials[i] = CreateMarmosetMaterial(_cachedSubmeshMaterialNames[i]);
			}
			renderer.sharedMaterials = materials;
			return model;
		}
		Plugin.Log.LogWarning("Alterra Binoculars 3D mesh assets unavailable; using safe fallback geometry.");
		return CreateSafeFallbackModel(objectName);
	}

	public static void ReapplyEmissiveOverrides(GameObject root)
	{
		EnsureLoaded();
		if (root == null)
		{
			return;
		}
		Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
		for (int i = 0; i < renderers.Length; i++)
		{
			Material[] sharedMaterials = renderers[i].sharedMaterials;
			for (int j = 0; j < sharedMaterials.Length; j++)
			{
				Material material = sharedMaterials[j];
				if (material != null)
				{
					ConfigureMarmosetProperties(material, material.name);
				}
			}
		}
	}

	private static void EnsureLoaded()
	{
		if (_initialized)
		{
			return;
		}
		_initialized = true;
		LoadLensTexture();
		string[] bundleCandidates = new string[]
		{
			Path.Combine(Plugin.AssetsFolder, "alterra_binoculars.assets"),
			Path.Combine(Plugin.AssetsFolder, "alterra_binoculars.bundle"),
			Path.Combine(Plugin.AssetsFolder, "Alterra_Binoculars.assets")
		};
		foreach (string bundlePath in bundleCandidates)
		{
			if (!File.Exists(bundlePath))
			{
				continue;
			}
			try
			{
				AssetBundle bundle = AssetBundle.LoadFromFile(bundlePath);
				if (bundle != null)
				{
					GameObject[] prefabs = bundle.LoadAllAssets<GameObject>();
					if (prefabs != null && prefabs.Length != 0)
					{
						_cachedBundlePrefab = prefabs[0];
						return;
					}
				}
			}
			catch (Exception ex)
			{
				Plugin.Log.LogError("Failed loading AssetBundle '" + bundlePath + "': " + ex.Message);
			}
		}
		string mtlPath = Path.Combine(Plugin.AssetsFolder, "Alterra_Binoculars.mtl");
		if (File.Exists(mtlPath))
		{
			_cachedMaterialDefs = ParseMtl(mtlPath);
		}
		else
		{
			_cachedMaterialDefs = BuildDefaultMaterialDefs();
		}
		string objPath = Path.Combine(Plugin.AssetsFolder, "Alterra_Binoculars.obj");
		if (File.Exists(objPath))
		{
			try
			{
				LoadObjMesh(objPath, out _cachedRuntimeMesh, out _cachedSubmeshMaterialNames);
				return;
			}
			catch (Exception ex)
			{
				Plugin.Log.LogError("Failed to parse runtime mesh '" + objPath + "': " + ex);
				return;
			}
		}
		string fbxPath = Path.Combine(Plugin.AssetsFolder, "Alterra_Binoculars.fbx");
		if (File.Exists(fbxPath))
		{
			Plugin.Log.LogWarning("Found raw '" + fbxPath + "' without '" + objPath + "' or a Unity AssetBundle; Unity cannot import raw .fbx at runtime, falling back safely.");
		}
		else
		{
			Plugin.Log.LogWarning("Neither '" + objPath + "' nor AssetBundle found in '" + Plugin.AssetsFolder + "'.");
		}
	}

	private static void LoadLensTexture()
	{
		string path = Path.Combine(Plugin.AssetsFolder, "Alterra_Lens_Emission.png");
		if (!File.Exists(path))
		{
			return;
		}
		try
		{
			_cachedLensEmissionTex = ImageUtils.LoadTextureFromFile(path, (TextureFormat)25);
			if (_cachedLensEmissionTex != null)
			{
				_cachedLensEmissionTex.name = "Alterra_Lens_Emission";
			}
		}
		catch (Exception ex)
		{
			Plugin.Log.LogWarning("Could not load lens emission texture '" + path + "': " + ex.Message);
		}
	}

	private static Material CreateMarmosetMaterial(string matName)
	{
		Material material = new Material(Shader.Find("MarmosetUBER") ?? Shader.Find("Standard"))
		{
			name = matName
		};
		ConfigureMarmosetProperties(material, matName);
		return material;
	}

	private static void ConfigureMarmosetProperties(Material mat, string rawName)
	{
		string text = rawName.Replace(" (Instance)", string.Empty).Trim();
		MaterialDef def = null;
		if (_cachedMaterialDefs != null)
		{
			_cachedMaterialDefs.TryGetValue(text, out def);
		}
		if (def == null)
		{
			def = new MaterialDef
			{
				Name = text
			};
		}
		if (mat.HasProperty("_Color"))
		{
			mat.SetColor("_Color", new Color(def.Diffuse.r, def.Diffuse.g, def.Diffuse.b, 1f));
		}
		if (mat.HasProperty("_SpecColor"))
		{
			float spec = Mathf.Clamp01(def.Shininess / 100f);
			mat.SetColor("_SpecColor", new Color(spec, spec, spec, 1f));
		}
		if (mat.HasProperty("_Shininess"))
		{
			mat.SetFloat("_Shininess", Mathf.Clamp(def.Shininess / 12f, 1.5f, 8f));
		}
		bool isLens = text.IndexOf("Lens_Glass", StringComparison.OrdinalIgnoreCase) >= 0;
		bool isLightCyan = text.IndexOf("Light_Cyan", StringComparison.OrdinalIgnoreCase) >= 0;
		bool isEyepiece = text.IndexOf("Eyepiece_Glass", StringComparison.OrdinalIgnoreCase) >= 0;
		if (isLens && _cachedLensEmissionTex != null)
		{
			if (mat.HasProperty("_MainTex"))
			{
				mat.SetTexture("_MainTex", _cachedLensEmissionTex);
			}
			if (mat.HasProperty("_Illum"))
			{
				mat.SetTexture("_Illum", _cachedLensEmissionTex);
			}
			mat.EnableKeyword("MARMO_EMISSION");
			if (mat.HasProperty("_GlowColor"))
			{
				mat.SetColor("_GlowColor", new Color(0.25f, 0.65f, 1f, 1f));
			}
			if (mat.HasProperty("_GlowStrength"))
			{
				mat.SetFloat("_GlowStrength", 1.35f);
			}
			if (mat.HasProperty("_GlowStrengthNight"))
			{
				mat.SetFloat("_GlowStrengthNight", 1.6f);
			}
		}
		else if (isLightCyan || def.Emissive.maxColorComponent > 0.05f)
		{
			mat.EnableKeyword("MARMO_EMISSION");
			Color glow = isLightCyan ? new Color(0.08f, 0.85f, 1f, 1f) : def.Emissive;
			if (mat.HasProperty("_GlowColor"))
			{
				mat.SetColor("_GlowColor", glow);
			}
			if (mat.HasProperty("_GlowStrength"))
			{
				mat.SetFloat("_GlowStrength", isLightCyan ? 2.5f : (isEyepiece ? 0.45f : 1f));
			}
			if (mat.HasProperty("_GlowStrengthNight"))
			{
				mat.SetFloat("_GlowStrengthNight", isLightCyan ? 3f : 0.6f);
			}
		}
	}

	private static Dictionary<string, MaterialDef> ParseMtl(string path)
	{
		Dictionary<string, MaterialDef> defs = BuildDefaultMaterialDefs();
		MaterialDef current = null;
		foreach (string line in File.ReadLines(path))
		{
			string text = line.Trim();
			if (text.Length == 0 || text[0] == '#')
			{
				continue;
			}
			string[] parts = text.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
			if (parts.Length < 2)
			{
				continue;
			}
			switch (parts[0])
			{
			case "newmtl":
			{
				string name = parts[1];
				if (!defs.TryGetValue(name, out current))
				{
					current = new MaterialDef
					{
						Name = name
					};
					defs[name] = current;
				}
				break;
			}
			case "Kd":
				if (current != null && parts.Length >= 4)
				{
					current.Diffuse = new Color(ParseFloat(parts[1]), ParseFloat(parts[2]), ParseFloat(parts[3]), 1f);
				}
				break;
			case "Ke":
				if (current != null && parts.Length >= 4)
				{
					current.Emissive = new Color(ParseFloat(parts[1]), ParseFloat(parts[2]), ParseFloat(parts[3]), 1f);
				}
				break;
			case "Ns":
				if (current != null)
				{
					current.Shininess = ParseFloat(parts[1]);
				}
				break;
			case "map_Kd":
			case "map_Ke":
				if (current != null)
				{
					current.UsesLensTexture = true;
				}
				break;
			}
		}
		return defs;
	}

	private static Dictionary<string, MaterialDef> BuildDefaultMaterialDefs()
	{
		return new Dictionary<string, MaterialDef>(StringComparer.OrdinalIgnoreCase)
		{
			["Alterra_Paint_White"] = new MaterialDef
			{
				Name = "Alterra_Paint_White",
				Diffuse = new Color(0.76f, 0.77f, 0.75f),
				Shininess = 34f
			},
			["Alterra_Metal_Dark"] = new MaterialDef
			{
				Name = "Alterra_Metal_Dark",
				Diffuse = new Color(0.16f, 0.18f, 0.21f),
				Shininess = 42f
			},
			["Alterra_Rubber_Black"] = new MaterialDef
			{
				Name = "Alterra_Rubber_Black",
				Diffuse = new Color(0.08f, 0.09f, 0.1f),
				Shininess = 4f
			},
			["Alterra_Lens_Glass"] = new MaterialDef
			{
				Name = "Alterra_Lens_Glass",
				Diffuse = new Color(0.8f, 0.8f, 0.8f),
				Emissive = new Color(0.25f, 0.65f, 1f),
				Shininess = 85f,
				UsesLensTexture = true
			},
			["Alterra_Orange"] = new MaterialDef
			{
				Name = "Alterra_Orange",
				Diffuse = new Color(0.93f, 0.62f, 0.1f),
				Shininess = 36f
			},
			["Alterra_Eyepiece_Glass"] = new MaterialDef
			{
				Name = "Alterra_Eyepiece_Glass",
				Diffuse = new Color(0.03f, 0.05f, 0.09f),
				Emissive = new Color(0.04f, 0.15f, 0.45f),
				Shininess = 81f
			},
			["Alterra_Light_Cyan"] = new MaterialDef
			{
				Name = "Alterra_Light_Cyan",
				Diffuse = new Color(0.1f, 0.88f, 1f),
				Emissive = new Color(0.1f, 0.88f, 1f),
				Shininess = 49f
			},
			["Alterra_Logo_Dark"] = new MaterialDef
			{
				Name = "Alterra_Logo_Dark",
				Diffuse = new Color(0.09f, 0.1f, 0.11f),
				Shininess = 16f
			},
			["Alterra_Plastic_Dark"] = new MaterialDef
			{
				Name = "Alterra_Plastic_Dark",
				Diffuse = new Color(0.12f, 0.13f, 0.15f),
				Shininess = 30f
			}
		};
	}

	private static void LoadObjMesh(string objPath, out Mesh mesh, out string[] submeshMaterials)
	{
		List<Vector3> rawPositions = new List<Vector3>(12000);
		List<Vector2> rawUvs = new List<Vector2>(17000);
		List<Vector3> rawNormals = new List<Vector3>(14000);
		List<Vector3> outPositions = new List<Vector3>(24000);
		List<Vector2> outUvs = new List<Vector2>(24000);
		List<Vector3> outNormals = new List<Vector3>(24000);
		Dictionary<long, int> vertexCache = new Dictionary<long, int>(24000);
		List<string> submeshOrder = new List<string>();
		Dictionary<string, List<int>> submeshTris = new Dictionary<string, List<int>>(StringComparer.OrdinalIgnoreCase);
		string currentMaterial = "Alterra_Paint_White";
		foreach (string line in File.ReadLines(objPath))
		{
			if (line.Length < 2 || line[0] == '#')
			{
				continue;
			}
			if (line.StartsWith("v ", StringComparison.Ordinal))
			{
				string[] parts = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
				if (parts.Length >= 4)
				{
					rawPositions.Add(new Vector3(ParseFloat(parts[1]), ParseFloat(parts[2]), ParseFloat(parts[3])));
				}
			}
			else if (line.StartsWith("vt ", StringComparison.Ordinal))
			{
				string[] parts = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
				if (parts.Length >= 3)
				{
					rawUvs.Add(new Vector2(ParseFloat(parts[1]), ParseFloat(parts[2])));
				}
			}
			else if (line.StartsWith("vn ", StringComparison.Ordinal))
			{
				string[] parts = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
				if (parts.Length >= 4)
				{
					rawNormals.Add(new Vector3(ParseFloat(parts[1]), ParseFloat(parts[2]), ParseFloat(parts[3])));
				}
			}
			else if (line.StartsWith("usemtl ", StringComparison.Ordinal))
			{
				currentMaterial = line.Substring(7).Trim();
			}
			else if (line.StartsWith("f ", StringComparison.Ordinal))
			{
				string[] parts = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
				if (parts.Length >= 4)
				{
					List<int> triangles = GetOrCreateSubmesh(currentMaterial);
					int first = ResolveVertex(parts[1]);
					for (int i = 2; i < parts.Length - 1; i++)
					{
						int second = ResolveVertex(parts[i]);
						int third = ResolveVertex(parts[i + 1]);
						triangles.Add(first);
						triangles.Add(second);
						triangles.Add(third);
					}
				}
			}
		}
		mesh = new Mesh
		{
			name = "Alterra_Binoculars_Mesh"
		};
		if (outPositions.Count > 65000)
		{
			mesh.indexFormat = IndexFormat.UInt32;
		}
		mesh.SetVertices(outPositions);
		mesh.SetUVs(0, outUvs);
		mesh.SetNormals(outNormals);
		mesh.subMeshCount = submeshOrder.Count;
		for (int j = 0; j < submeshOrder.Count; j++)
		{
			mesh.SetTriangles(submeshTris[submeshOrder[j]], j, false);
		}
		mesh.RecalculateBounds();
		if (rawNormals.Count == 0)
		{
			mesh.RecalculateNormals();
		}
		submeshMaterials = submeshOrder.ToArray();

		List<int> GetOrCreateSubmesh(string matName)
		{
			if (!submeshTris.TryGetValue(matName, out List<int> triangles))
			{
				triangles = new List<int>(2048);
				submeshTris[matName] = triangles;
				submeshOrder.Add(matName);
			}
			return triangles;
		}

		int ResolveVertex(string token)
		{
			string[] parts = token.Split('/');
			int posIndex = int.Parse(parts[0], CultureInfo.InvariantCulture) - 1;
			int uvIndex = (parts.Length > 1 && parts[1].Length > 0) ? (int.Parse(parts[1], CultureInfo.InvariantCulture) - 1) : (-1);
			int normalIndex = (parts.Length > 2 && parts[2].Length > 0) ? (int.Parse(parts[2], CultureInfo.InvariantCulture) - 1) : (-1);
			long key = ((long)(posIndex + 1) << 42) | ((long)(uvIndex + 1) << 21) | (long)(normalIndex + 1);
			if (vertexCache.TryGetValue(key, out int cached))
			{
				return cached;
			}
			int index = outPositions.Count;
			outPositions.Add((posIndex >= 0 && posIndex < rawPositions.Count) ? rawPositions[posIndex] : Vector3.zero);
			outUvs.Add((uvIndex >= 0 && uvIndex < rawUvs.Count) ? rawUvs[uvIndex] : Vector2.zero);
			outNormals.Add((normalIndex >= 0 && normalIndex < rawNormals.Count) ? rawNormals[normalIndex] : Vector3.up);
			vertexCache[key] = index;
			return index;
		}
	}

	private static GameObject CreateSafeFallbackModel(string objectName)
	{
		GameObject root = new GameObject(objectName);
		GameObject barrelLeft = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
		barrelLeft.name = "FallbackBarrel_L";
		barrelLeft.transform.SetParent(root.transform, false);
		barrelLeft.transform.localPosition = new Vector3(-0.075f, 0f, 0f);
		barrelLeft.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
		barrelLeft.transform.localScale = new Vector3(0.09f, 0.11f, 0.09f);
		Object.DestroyImmediate(barrelLeft.GetComponent<Collider>());
		GameObject barrelRight = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
		barrelRight.name = "FallbackBarrel_R";
		barrelRight.transform.SetParent(root.transform, false);
		barrelRight.transform.localPosition = new Vector3(0.075f, 0f, 0f);
		barrelRight.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
		barrelRight.transform.localScale = new Vector3(0.09f, 0.11f, 0.09f);
		Object.DestroyImmediate(barrelRight.GetComponent<Collider>());
		GameObject bridge = GameObject.CreatePrimitive(PrimitiveType.Cube);
		bridge.name = "FallbackBridge";
		bridge.transform.SetParent(root.transform, false);
		bridge.transform.localPosition = Vector3.zero;
		bridge.transform.localScale = new Vector3(0.11f, 0.055f, 0.1f);
		Object.DestroyImmediate(bridge.GetComponent<Collider>());
		return root;
	}

	private static float ParseFloat(string s)
	{
		if (!float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out float value))
		{
			return 0f;
		}
		return value;
	}
}
