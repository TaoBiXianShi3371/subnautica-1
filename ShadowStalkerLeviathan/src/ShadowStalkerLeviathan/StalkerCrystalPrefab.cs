using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using BepInEx.Logging;
using Nautilus.Assets;
using Nautilus.Utility;
using Nautilus.Utility.MaterialModifiers;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;
using CellLevel = LargeWorldEntity.CellLevel;

namespace ShadowStalkerLeviathanMod;

public static class StalkerCrystalPrefab
{
	[CompilerGenerated]
	private sealed class _003CSpawnDroppedCrystalCoroutine_003Ed__15 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Vector3 dropPos;

		public Vector3 initialImpulse;

		private CoroutineTask<GameObject> _003Ctask_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CSpawnDroppedCrystalCoroutine_003Ed__15(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Ctask_003E5__2 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if ((int)TechType == 0)
				{
					return false;
				}
				_003Ctask_003E5__2 = CraftData.GetPrefabForTechTypeAsync(TechType, false);
				_003C_003E2__current = _003Ctask_003E5__2;
				_003C_003E1__state = 1;
				return true;
			case 1:
			{
				_003C_003E1__state = -1;
				GameObject result = _003Ctask_003E5__2.GetResult();
				if ((Object)(object)result == (Object)null)
				{
					return false;
				}
				if (dropPos.y > -1.5f)
				{
					dropPos.y = -2f;
				}
				Quaternion val = Quaternion.Euler(Random.Range(-25f, 25f), Random.Range(0f, 360f), Random.Range(-25f, 25f));
				GameObject val2 = Object.Instantiate<GameObject>(result, dropPos, val);
				if ((Object)(object)val2 != (Object)null)
				{
					val2.SetActive(true);
					LargeWorldEntity.Register(val2);
					Rigidbody component = val2.GetComponent<Rigidbody>();
					if ((Object)(object)component != (Object)null)
					{
						component.isKinematic = false;
						component.AddForce(initialImpulse, (ForceMode)2);
						component.AddTorque(Random.insideUnitSphere * 2f, (ForceMode)2);
					}
				}
				return false;
			}
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	public const string ClassId = "StalkerCrystal";

	public const string DisplayName = "Stalker Crystal";

	public const string Description = "A crystal dropped from a leviathan. May be useful in crafting recipes and vehicles.";

	private static Mesh cachedCrystalMesh;

	private static Texture2D cachedDiffuseTex;

	private static Texture2D cachedIllumTex;

	private static Material cachedMaterial;

	public static PrefabInfo Info { get; private set; }

	public static TechType TechType
	{
		get
		{
			_ = Info;
			PrefabInfo info = Info;
			return (info).TechType;
		}
	}

	public static void Register(string assetsFolder)
	{
		string text = Path.Combine(assetsFolder, "stalker_crystal_icon.png");
		Sprite val = (File.Exists(text) ? ImageUtils.LoadSpriteFromFile(text, (TextureFormat)25) : SpriteManager.Get((TechType)68));
		PrefabInfo val2 = PrefabInfo.WithTechType("StalkerCrystal", "Stalker Crystal", "A crystal dropped from a leviathan. May be useful in crafting recipes and vehicles.", "English", true, (Assembly)null);
		val2 = (val2).WithIcon(val);
		Info = (val2).WithSizeInInventory(new Vector2int(1, 1));
		CustomPrefab val3 = new CustomPrefab(Info);
		val3.SetGameObject((Func<GameObject>)(() => CreatePrefabGameObject(assetsFolder)));
		val3.Register();
	}

	private static GameObject CreatePrefabGameObject(string assetsFolder)
	{
		GameObject val = new GameObject("StalkerCrystal");
		val.SetActive(false);
		PrefabUtils.AddBasicComponents(val, "StalkerCrystal", TechType, (CellLevel)0);
		GameObject val2 = new GameObject("Model");
		val2.transform.SetParent(val.transform, false);
		MeshFilter val3 = val2.AddComponent<MeshFilter>();
		MeshRenderer val4 = val2.AddComponent<MeshRenderer>();
		if ((Object)(object)cachedCrystalMesh == (Object)null)
		{
			cachedCrystalMesh = OBJLoader.LoadOBJ(Path.Combine(assetsFolder, "stalker_crystal.obj"));
		}
		if ((Object)(object)cachedCrystalMesh != (Object)null)
		{
			val3.sharedMesh = cachedCrystalMesh;
		}
		if ((Object)(object)cachedMaterial == (Object)null)
		{
			cachedMaterial = new Material(Shader.Find("MarmosetUBER") ?? Shader.Find("Standard") ?? Shader.Find("Diffuse"));
			((Object)cachedMaterial).name = "StalkerCrystal_Material";
			cachedMaterial.color = Color.white;
			string text = Path.Combine(assetsFolder, "stalker_crystal_diffuse.png");
			string text2 = Path.Combine(assetsFolder, "stalker_crystal_illum.png");
			if ((Object)(object)cachedDiffuseTex == (Object)null && File.Exists(text))
			{
				cachedDiffuseTex = OBJLoader.LoadTexture(text);
			}
			if ((Object)(object)cachedIllumTex == (Object)null && File.Exists(text2))
			{
				cachedIllumTex = OBJLoader.LoadTexture(text2);
			}
			if ((Object)(object)cachedDiffuseTex != (Object)null)
			{
				cachedMaterial.mainTexture = (Texture)(object)cachedDiffuseTex;
				if (cachedMaterial.HasProperty("_Color"))
				{
					cachedMaterial.SetColor("_Color", Color.white);
				}
			}
			if ((Object)(object)cachedIllumTex != (Object)null)
			{
				if (cachedMaterial.HasProperty("_Illum"))
				{
					cachedMaterial.SetTexture("_Illum", (Texture)(object)cachedIllumTex);
				}
				if (cachedMaterial.HasProperty("_EmissionMap"))
				{
					cachedMaterial.SetTexture("_EmissionMap", (Texture)(object)cachedIllumTex);
				}
				cachedMaterial.EnableKeyword("MARMO_EMISSION");
				cachedMaterial.EnableKeyword("_EMISSION");
				if (cachedMaterial.HasProperty("_GlowColor"))
				{
					cachedMaterial.SetColor("_GlowColor", Color.white);
				}
				if (cachedMaterial.HasProperty("_EmissionColor"))
				{
					cachedMaterial.SetColor("_EmissionColor", Color.white);
				}
				if (cachedMaterial.HasProperty("_GlowStrength"))
				{
					cachedMaterial.SetFloat("_GlowStrength", 1.75f);
				}
				if (cachedMaterial.HasProperty("_GlowStrengthNight"))
				{
					cachedMaterial.SetFloat("_GlowStrengthNight", 2.35f);
				}
			}
			if (cachedMaterial.HasProperty("_SpecInt"))
			{
				cachedMaterial.SetFloat("_SpecInt", 1.15f);
			}
			if (cachedMaterial.HasProperty("_Shininess"))
			{
				cachedMaterial.SetFloat("_Shininess", 7f);
			}
		}
		((Renderer)val4).sharedMaterial = cachedMaterial;
		MaterialUtils.ApplySNShaders(val, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
		if ((Object)(object)((Renderer)val4).sharedMaterial != (Object)null && (Object)(object)cachedIllumTex != (Object)null)
		{
			if (((Renderer)val4).sharedMaterial.HasProperty("_Illum"))
			{
				((Renderer)val4).sharedMaterial.SetTexture("_Illum", (Texture)(object)cachedIllumTex);
			}
			if (((Renderer)val4).sharedMaterial.HasProperty("_GlowColor"))
			{
				((Renderer)val4).sharedMaterial.SetColor("_GlowColor", Color.white);
			}
			if (((Renderer)val4).sharedMaterial.HasProperty("_GlowStrength"))
			{
				((Renderer)val4).sharedMaterial.SetFloat("_GlowStrength", 1.75f);
			}
			if (((Renderer)val4).sharedMaterial.HasProperty("_GlowStrengthNight"))
			{
				((Renderer)val4).sharedMaterial.SetFloat("_GlowStrengthNight", 2.35f);
			}
			((Renderer)val4).sharedMaterial.EnableKeyword("MARMO_EMISSION");
		}
		GameObject val5 = new GameObject("CrystalGlowLight");
		val5.transform.SetParent(val.transform, false);
		val5.transform.localPosition = new Vector3(0f, 0.22f, 0f);
		Light obj = val5.AddComponent<Light>();
		obj.type = (LightType)2;
		obj.color = new Color(1f, 0.56f, 0.1f, 1f);
		obj.intensity = 1.1f;
		obj.range = 6f;
		obj.shadows = (LightShadows)0;
		BoxCollider obj2 = val.AddComponent<BoxCollider>();
		obj2.center = new Vector3(0f, 0.18f, 0f);
		obj2.size = new Vector3(0.3f, 0.44f, 0.3f);
		Rigidbody obj3 = val.AddComponent<Rigidbody>();
		obj3.mass = 2.5f;
		obj3.drag = 1.4f;
		obj3.angularDrag = 1.8f;
		obj3.useGravity = false;
		obj3.isKinematic = false;
		obj3.collisionDetectionMode = (CollisionDetectionMode)1;
		PrefabUtils.AddWorldForces(val, 2.5f, 1f, 0.55f, true);
		Pickupable obj4 = val.AddComponent<Pickupable>();
		obj4.isPickupable = true;
		obj4.randomizeRotationWhenDropped = true;
		val.AddComponent<VFXSurface>().surfaceType = (VFXSurfaceTypes)4;
		SkyApplier val6 = val.AddComponent<SkyApplier>();
		val6.renderers = (Renderer[])(object)new Renderer[1] { (Renderer)val4 };
		val6.anchorSky = (Skies)0;
		PrefabUtils.AddVFXFabricating(val, "Model", -0.05f, 0.45f, Vector3.zero, 0.7f, Vector3.zero);
		PrefabUtils.AddResourceTracker(val, TechType);
		return val;
	}

	[IteratorStateMachine(typeof(_003CSpawnDroppedCrystalCoroutine_003Ed__15))]
	public static IEnumerator SpawnDroppedCrystalCoroutine(Vector3 dropPos, Vector3 initialImpulse)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CSpawnDroppedCrystalCoroutine_003Ed__15(0)
		{
			dropPos = dropPos,
			initialImpulse = initialImpulse
		};
	}
}
