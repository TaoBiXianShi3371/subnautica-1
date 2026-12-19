using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ShadowStalkerLeviathanMod;

public static class AneksisShipManager
{
	private static Mesh cachedHullMesh;

	private static Mesh cachedLogosMesh;

	private static Mesh cachedMarkingsMesh;

	private static Texture2D cachedDiffuseTex;

	private static Texture2D cachedIllumTex;

	private static Texture2D cachedLogoTex;

	private static Texture2D cachedNameplateTex;

	private static Material cachedHullMat;

	private static Material cachedLogoMat;

	private static Material cachedNameplateMat;

	private static Material cachedPlumeMat;

	private static readonly List<GameObject> activeShips = new List<GameObject>();

	private static bool EnsureAssetsLoaded()
	{
		string assetsDirectory = Plugin.AssetsDirectory;
		if (string.IsNullOrEmpty(assetsDirectory))
		{
			return false;
		}
		if ((Object)(object)cachedHullMesh == (Object)null)
		{
			string text = Path.Combine(assetsDirectory, "aneksis_hull.obj");
			if (!File.Exists(text))
			{
				if (Plugin.ModLogger != null)
				{
					Plugin.ModLogger.LogError((object)("[ANEKSIS] Missing hull OBJ: " + text));
				}
				return false;
			}
			cachedHullMesh = OBJLoader.LoadOBJ(text, weldNormals: false);
			if ((Object)(object)cachedHullMesh != (Object)null)
			{
				cachedHullMesh.bounds = new Bounds(Vector3.zero, new Vector3(480f, 240f, 480f));
			}
		}
		if ((Object)(object)cachedLogosMesh == (Object)null)
		{
			string text2 = Path.Combine(assetsDirectory, "aneksis_logos.obj");
			if (File.Exists(text2))
			{
				cachedLogosMesh = OBJLoader.LoadOBJ(text2, weldNormals: false);
				if ((Object)(object)cachedLogosMesh != (Object)null)
				{
					cachedLogosMesh.bounds = new Bounds(Vector3.zero, new Vector3(480f, 240f, 480f));
				}
			}
		}
		if ((Object)(object)cachedMarkingsMesh == (Object)null)
		{
			string text3 = Path.Combine(assetsDirectory, "aneksis_markings.obj");
			if (File.Exists(text3))
			{
				cachedMarkingsMesh = OBJLoader.LoadOBJ(text3, weldNormals: false);
				if ((Object)(object)cachedMarkingsMesh != (Object)null)
				{
					cachedMarkingsMesh.bounds = new Bounds(Vector3.zero, new Vector3(480f, 240f, 480f));
				}
			}
		}
		if ((Object)(object)cachedDiffuseTex == (Object)null)
		{
			string text4 = Path.Combine(assetsDirectory, "aneksis_diffuse.png");
			if (File.Exists(text4))
			{
				cachedDiffuseTex = OBJLoader.LoadTexture(text4);
			}
		}
		if ((Object)(object)cachedIllumTex == (Object)null)
		{
			string text5 = Path.Combine(assetsDirectory, "aneksis_illum.png");
			if (File.Exists(text5))
			{
				cachedIllumTex = OBJLoader.LoadTexture(text5);
			}
		}
		if ((Object)(object)cachedLogoTex == (Object)null)
		{
			string text6 = Path.Combine(assetsDirectory, "sol_logo.png");
			if (File.Exists(text6))
			{
				cachedLogoTex = OBJLoader.LoadTexture(text6);
				if ((Object)(object)cachedLogoTex != (Object)null)
				{
					((Texture)cachedLogoTex).wrapMode = (TextureWrapMode)1;
				}
			}
		}
		if ((Object)(object)cachedNameplateTex == (Object)null)
		{
			string text7 = Path.Combine(assetsDirectory, "aneksis_nameplate.png");
			if (File.Exists(text7))
			{
				cachedNameplateTex = OBJLoader.LoadTexture(text7);
				if ((Object)(object)cachedNameplateTex != (Object)null)
				{
					((Texture)cachedNameplateTex).wrapMode = (TextureWrapMode)1;
				}
			}
		}
		if ((Object)(object)cachedHullMat == (Object)null)
		{
			cachedHullMat = new Material(Shader.Find("MarmosetUBER") ?? Shader.Find("Standard") ?? Shader.Find("Diffuse"));
			((Object)cachedHullMat).name = "ANEKSIS_Hull_Mat";
			cachedHullMat.color = Color.white;
			if ((Object)(object)cachedDiffuseTex != (Object)null)
			{
				cachedHullMat.mainTexture = (Texture)(object)cachedDiffuseTex;
				if (cachedHullMat.HasProperty("_MainTex"))
				{
					cachedHullMat.SetTexture("_MainTex", (Texture)(object)cachedDiffuseTex);
				}
			}
			if ((Object)(object)cachedIllumTex != (Object)null)
			{
				if (cachedHullMat.HasProperty("_Illum"))
				{
					cachedHullMat.SetTexture("_Illum", (Texture)(object)cachedIllumTex);
				}
				if (cachedHullMat.HasProperty("_EmissionMap"))
				{
					cachedHullMat.SetTexture("_EmissionMap", (Texture)(object)cachedIllumTex);
				}
				cachedHullMat.EnableKeyword("MARMO_EMISSION");
				cachedHullMat.EnableKeyword("_EMISSION");
				if (cachedHullMat.HasProperty("_GlowColor"))
				{
					cachedHullMat.SetColor("_GlowColor", Color.white);
				}
				if (cachedHullMat.HasProperty("_EmissionColor"))
				{
					cachedHullMat.SetColor("_EmissionColor", Color.white * 1.8f);
				}
				if (cachedHullMat.HasProperty("_GlowStrength"))
				{
					cachedHullMat.SetFloat("_GlowStrength", 2.4f);
				}
				if (cachedHullMat.HasProperty("_GlowStrengthNight"))
				{
					cachedHullMat.SetFloat("_GlowStrengthNight", 3.6f);
				}
			}
			if (cachedHullMat.HasProperty("_SpecInt"))
			{
				cachedHullMat.SetFloat("_SpecInt", 0.85f);
			}
			if (cachedHullMat.HasProperty("_Shininess"))
			{
				cachedHullMat.SetFloat("_Shininess", 5.8f);
			}
			if (cachedHullMat.HasProperty("_SpecColor"))
			{
				cachedHullMat.SetColor("_SpecColor", new Color(0.84f, 0.9f, 0.96f, 1f));
			}
		}
		if ((Object)(object)cachedLogoMat == (Object)null && (Object)(object)cachedLogoTex != (Object)null)
		{
			cachedLogoMat = new Material(Shader.Find("Sprites/Default") ?? Shader.Find("Unlit/Transparent") ?? Shader.Find("UI/Default"));
			((Object)cachedLogoMat).name = "ANEKSIS_SOL_Logo_Mat";
			cachedLogoMat.mainTexture = (Texture)(object)cachedLogoTex;
			cachedLogoMat.color = new Color(0.96f, 0.96f, 0.96f, 1f);
		}
		if ((Object)(object)cachedNameplateMat == (Object)null && (Object)(object)cachedNameplateTex != (Object)null)
		{
			cachedNameplateMat = new Material(Shader.Find("Sprites/Default") ?? Shader.Find("Unlit/Transparent") ?? Shader.Find("UI/Default"));
			((Object)cachedNameplateMat).name = "ANEKSIS_Nameplate_Mat";
			cachedNameplateMat.mainTexture = (Texture)(object)cachedNameplateTex;
			cachedNameplateMat.color = new Color(0.98f, 0.98f, 0.98f, 1f);
		}
		if ((Object)(object)cachedPlumeMat == (Object)null)
		{
			cachedPlumeMat = new Material(Shader.Find("Legacy Shaders/Particles/Additive") ?? Shader.Find("Sprites/Default") ?? Shader.Find("Unlit/Color"));
			((Object)cachedPlumeMat).name = "ANEKSIS_ThrusterPlume_Mat";
			cachedPlumeMat.color = new Color(1f, 0.68f, 0.18f, 0.55f);
		}
		return (Object)(object)cachedHullMesh != (Object)null;
	}

	public static string SpawnAneksis(string modeArg = "", float customDistance = -1f)
	{
		return string.Empty;
	}

	public static string ClearAllAneksis()
	{
		int num = 0;
		for (int i = 0; i < activeShips.Count; i++)
		{
			if ((Object)(object)activeShips[i] != (Object)null)
			{
				Object.Destroy((Object)(object)activeShips[i]);
				num++;
			}
		}
		activeShips.Clear();
		ErrorMessage.AddDebug("<color=#ffaa33>[TRANS-GOV SOL. // ANEKSIS]</color> Removed " + num + " ANEKSIS vessel(s).");
		return "Removed " + num + " ANEKSIS ship(s).";
	}

	private static void AddBoxCollider(Transform parent, string name, Vector3 center, Vector3 size, Vector3 rotDeg)
	{
		GameObject val = new GameObject("Col_" + name);
		val.transform.SetParent(parent, false);
		val.transform.localPosition = center;
		val.transform.localRotation = Quaternion.Euler(rotDeg);
		val.AddComponent<BoxCollider>().size = size;
	}

	private static void AddCompoundHullColliders(GameObject root)
	{
		Transform transform = root.transform;
		AddBoxCollider(transform, "CentralFuselage", new Vector3(0f, 1f, -15f), new Vector3(58f, 38f, 275f), Vector3.zero);
		AddBoxCollider(transform, "ForwardNose", new Vector3(0f, 0f, 155f), new Vector3(36f, 26f, 86f), Vector3.zero);
		AddBoxCollider(transform, "DorsalFin", new Vector3(0f, 32f, -76f), new Vector3(26f, 26f, 115f), Vector3.zero);
		AddBoxCollider(transform, "PortNacelle", new Vector3(-68f, 0f, -40f), new Vector3(38f, 36f, 250f), Vector3.zero);
		AddBoxCollider(transform, "StbdNacelle", new Vector3(68f, 0f, -40f), new Vector3(38f, 36f, 250f), Vector3.zero);
		AddBoxCollider(transform, "PortWingBridge", new Vector3(-45f, 1f, -30f), new Vector3(44f, 18f, 84f), Vector3.zero);
		AddBoxCollider(transform, "StbdWingBridge", new Vector3(45f, 1f, -30f), new Vector3(44f, 18f, 84f), Vector3.zero);
		AddBoxCollider(transform, "PortAftArch", new Vector3(-45f, 0f, -130f), new Vector3(44f, 14f, 42f), Vector3.zero);
		AddBoxCollider(transform, "StbdAftArch", new Vector3(45f, 0f, -130f), new Vector3(44f, 14f, 42f), Vector3.zero);
		AddBoxCollider(transform, "PortWinglet", new Vector3(-90f, 6f, -96f), new Vector3(20f, 14f, 82f), new Vector3(0f, 0f, -26f));
		AddBoxCollider(transform, "StbdWinglet", new Vector3(90f, 6f, -96f), new Vector3(20f, 14f, 82f), new Vector3(0f, 0f, 26f));
	}
}
