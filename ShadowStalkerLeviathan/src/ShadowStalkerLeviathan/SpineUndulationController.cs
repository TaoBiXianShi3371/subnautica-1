using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace ShadowStalkerLeviathanMod;

public class SpineUndulationController : MonoBehaviour
{
	public struct SpineColliderBinding
	{
		public Transform boneTransform;

		public Vector3 baseLocalPos;

		public Quaternion baseLocalRot;
	}

	public const int SpineBoneCount = 22;

	public const int FinBoneCountPerSide = 3;

	public const int LeftFinBoneStart = 22;

	public const int RightFinBoneStart = 25;

	public const int TotalBoneCount = 28;

	public const int JawCloseBlendShapeIndex = 0;

	public const int JawExtraOpenBlendShapeIndex = 1;

	private const float MaxExtraOpenValue = 0.28f;

	private const float FinAnchorX = 16.5f;

	private const int SpineNodeCount = 20;

	private const float SpineTotalLength = 106.4f;

	private const float SpineSegmentLength = 5.6f;

	public static readonly float[] SpineBoneZ;

	public static readonly float[] FinBoneZ;

	private static readonly float[] BoneTailProgress;

	private static readonly float[] BoneHermiteProg;

	private static readonly float[] BoneTailPower;

	private static readonly float[] BoneWaveEnvelope;

	private static readonly float[] BoneWhipPower;

	private static readonly float[] BoneFlukeProg;

	private static readonly float[] BoneChestFactor;

	private static readonly float[] BoneHeadWeight;

	private static readonly float[] BoneHeadDistance;

	private static readonly float[] BoneTwistWeight;

	private static readonly float[] BoneThrashProg;

	private static readonly float[] BoneLungeProg;

	private static readonly float[] BoneRoarArchFactor;

	private static readonly int[] FinSpineIdx0;

	private static readonly int[] FinSpineIdx1;

	private static readonly float[] FinSpineLerpT;

	private static readonly int PropColor;

	private static readonly int PropSpecInt;

	private static readonly int PropIllum;

	private static readonly int PropEmissionMap;

	private static readonly int PropGlowColor;

	private static readonly int PropEmissionColor;

	private static readonly int PropGlowStrength;

	private static readonly int PropGlowStrengthNight;

	private static Texture2D sharedStandardDarkTex;

	private static Texture2D sharedVoidDarkTex;

	private static Material sharedGreenEyeMat;

	private SkinnedMeshRenderer skinnedMeshRenderer;

	private Renderer bodyRenderer;

	private Transform[] rigBones;

	private readonly Vector3[] cachedSpineBonePos = (Vector3[])(object)new Vector3[22];

	private readonly Quaternion[] cachedSpineBoneRot = (Quaternion[])(object)new Quaternion[22];

	private readonly float[] cachedSpineBoneScaleX = new float[22];

	private readonly Vector3[] spineWorldPos = (Vector3[])(object)new Vector3[20];

	private readonly Vector3[] spineWorldFwd = (Vector3[])(object)new Vector3[20];

	private readonly Vector3[] spineLocalPos = (Vector3[])(object)new Vector3[20];

	private readonly Quaternion[] spineLocalRot = (Quaternion[])(object)new Quaternion[20];

	private bool spineInitialized;

	private Vector3 prevRootWorldPos = Vector3.zero;

	private readonly List<SpineColliderBinding> colliderBindings = new List<SpineColliderBinding>();

	[Header("Undulation & Bending Parameters")]
	public float baseWaveSpeed = 1.55f;

	public float waveSpatialFrequency = 0.036f;

	public float maxTailAmplitude = 5.4f;

	public float maxTurnFlex = 8.5f;

	public float finFlapAmplitude = 1.45f;

	public float verticalSwellAmplitude = 0.85f;

	public float breathingAmplitude = 0.52f;

	private float accumulatedPhase;

	private float secondaryPhase;

	private float tertiaryPhase;

	private float finPhase;

	private float currentAmplitude = 2.4f;

	private float filteredSwimIntensity = 0.45f;

	private float tailBend;

	private float tailBendVelocity;

	private float pitchBend;

	private float pitchBendVelocity;

	private float bodyRoll;

	private float bodyRollVelocity;

	private float headLookYaw;

	private float headLookPitch;

	private float headLookYawVelocity;

	private float headLookPitchVelocity;

	private float jawVelocity;

	private float biteAnimStartTime;

	private float biteStartJaw;

	private float roarAnimStartTime;

	public float currentJawOpen;

	private float targetJawOpen;

	private float lastAppliedJawCloseWeight = -1f;

	private float lastAppliedJawOpenWeight = -1f;

	private float roarAnimEndTime;

	private float roarAnimDuration = 2.4f;

	private float biteAnimEndTime;

	private float biteAnimDuration = 0.85f;

	private float grabHoldThrashEndTime;

	private float grabHoldTargetJaw = 0.88f;

	private float attackLungeEndTime;

	private float attackLungeDuration = 1.2f;

	private float flinchStartTime = -99f;

	private float flinchDuration = 0.65f;

	private float flinchSideSign = 1f;

	private bool isDead;

	private float deathStartTime;

	private float currentDeathRoll;

	private float smoothYawRate;

	private float smoothPitchRate;

	private Vector3 lastForward = Vector3.forward;

	private ShadowStalkerAI ai;

	private float lastWallCheckTime;

	private float cachedLeftWallClearance = 30f;

	private float cachedRightWallClearance = 30f;

	private float smoothedLeftWallClearance = 30f;

	private float smoothedRightWallClearance = 30f;

	private int frameCounter;

	private bool hasAppliedInitialPose;

	private static readonly Vector3[] EyeOrbBasePositions;

	private static readonly float[] EyeOrbBaseScales;

	private Material instanceMaterial;

	private Material voidEyeOrbMat;

	private Texture2D standardDiffuseTex;

	private Texture2D shadowDarkTex;

	private Texture2D standardIllumTex;

	private Texture2D greenEyesIllumTex;

	private readonly List<Renderer> nightGreenEyeOrbRenderers = new List<Renderer>();

	private readonly List<Transform> nightGreenEyeOrbTransforms = new List<Transform>();

	private readonly List<Vector3> nightGreenEyeBaseOffsets = new List<Vector3>();

	private float currentShadowFactor;

	private float currentNightGreenEyeFactor;

	private float voidCloakBlend;

	private bool voidVisualsApplied;

	private bool anyEyeOrbsVisible;

	private bool matPropsCached;

	private bool matHasColor;

	private bool matHasSpecInt;

	private bool matHasIllum;

	private bool matHasEmissionMap;

	private bool matHasGlowColor;

	private bool matHasEmissionColor;

	private bool matHasGlowStrength;

	private bool matHasGlowStrengthNight;

	private bool voidOrbPropsCached;

	private bool voidOrbHasColor;

	private bool voidOrbHasGlowColor;

	private bool voidOrbHasEmissionColor;

	private bool voidOrbHasGlowStrength;

	private bool voidOrbHasGlowStrengthNight;

	private float lastMatShadow = -99f;

	private float lastMatNightEye = -99f;

	private float lastMatVoidCloak = -99f;

	private bool lastMatIsDead;

	private bool lastMatNightMode;

	private Texture lastAppliedMainTex;

	private Texture lastAppliedIllumTex;

	private float lastVoidOrbUpdateTime = -99f;

	private static readonly int SolidWallMask;

	public float CurrentJawOpen => currentJawOpen;

	static SpineUndulationController()
	{
		SpineBoneZ = new float[22]
		{
			14f, 7f, 0f, -5.6f, -11.2f, -16.8f, -22.4f, -28f, -33.6f, -39.2f,
			-44.8f, -50.4f, -56f, -61.6f, -67.2f, -72.8f, -78.4f, -84f, -89.6f, -95.2f,
			-100.8f, -106.4f
		};
		FinBoneZ = new float[3] { -14f, -26f, -38f };
		BoneTailProgress = new float[22];
		BoneHermiteProg = new float[22];
		BoneTailPower = new float[22];
		BoneWaveEnvelope = new float[22];
		BoneWhipPower = new float[22];
		BoneFlukeProg = new float[22];
		BoneChestFactor = new float[22];
		BoneHeadWeight = new float[22];
		BoneHeadDistance = new float[22];
		BoneTwistWeight = new float[22];
		BoneThrashProg = new float[22];
		BoneLungeProg = new float[22];
		BoneRoarArchFactor = new float[22];
		FinSpineIdx0 = new int[3];
		FinSpineIdx1 = new int[3];
		FinSpineLerpT = new float[3];
		PropColor = Shader.PropertyToID("_Color");
		PropSpecInt = Shader.PropertyToID("_SpecInt");
		PropIllum = Shader.PropertyToID("_Illum");
		PropEmissionMap = Shader.PropertyToID("_EmissionMap");
		PropGlowColor = Shader.PropertyToID("_GlowColor");
		PropEmissionColor = Shader.PropertyToID("_EmissionColor");
		PropGlowStrength = Shader.PropertyToID("_GlowStrength");
		PropGlowStrengthNight = Shader.PropertyToID("_GlowStrengthNight");
		EyeOrbBasePositions = (Vector3[])(object)new Vector3[4]
		{
			new Vector3(6.65f, 6.8f, 6.2f),
			new Vector3(-6.65f, 6.8f, 6.2f),
			new Vector3(7.55f, 6.6f, 3.2f),
			new Vector3(-7.55f, 6.6f, 3.2f)
		};
		EyeOrbBaseScales = new float[4] { 1.45f, 1.45f, 1.25f, 1.25f };
		SolidWallMask = -269230101;
		for (int i = 0; i < 22; i++)
		{
			float num = SpineBoneZ[i];
			float num2 = ((num < 0f) ? Mathf.Clamp01((0f - num) / 106.4f) : 0f);
			float num3 = num2 * num2 * (3f - 2f * num2);
			float num4 = Mathf.Pow(num2, 1.38f);
			float num5 = Mathf.Sin(num2 * (float)Math.PI) * 0.16f;
			float num6 = Mathf.Clamp01(num3 + num5);
			BoneTailProgress[i] = num2;
			BoneHermiteProg[i] = num3;
			BoneTailPower[i] = num4;
			BoneWaveEnvelope[i] = num6;
			BoneWhipPower[i] = ((num2 > 0.58f) ? Mathf.Pow((num2 - 0.58f) / 0.42f, 1.5f) : 0f);
			BoneFlukeProg[i] = ((num < -65f) ? Mathf.Clamp01((0f - num - 65f) * 0.02f) : 0f);
			BoneChestFactor[i] = ((num < -6f && num > -46f) ? Mathf.Max(0f, 1f - Mathf.Abs((num + 26f) * 0.05f)) : 0f);
			BoneHeadWeight[i] = Mathf.Clamp01((num + 26f) / 40f);
			BoneHeadDistance[i] = Mathf.Max(0f, num + 26f);
			BoneTwistWeight[i] = ((num < -6f) ? Mathf.Clamp01((0f - num - 6f) / 28f) : 0f);
			BoneThrashProg[i] = ((num > -24f) ? Mathf.Clamp01((num + 24f) / 38f) : 0f);
			BoneLungeProg[i] = ((num > -18f) ? Mathf.Clamp01((num + 18f) / 32f) : 0f);
			if (num > -22f && num <= 14f)
			{
				BoneRoarArchFactor[i] = Mathf.Clamp01((num + 22f) / 36f) * 2.8f;
			}
			else if (num <= -22f && num > -65f)
			{
				float num7 = 1f - Mathf.Abs((num + 43f) / 22f);
				BoneRoarArchFactor[i] = (0f - Mathf.Max(0f, num7)) * 1.6f;
			}
			else
			{
				BoneRoarArchFactor[i] = 0f;
			}
		}
		for (int j = 0; j < 3; j++)
		{
			float num8 = (0f - FinBoneZ[j]) / 5.6f;
			int num9 = Mathf.Clamp(Mathf.FloorToInt(num8), 0, 18);
			FinSpineIdx0[j] = 2 + num9;
			FinSpineIdx1[j] = 3 + num9;
			FinSpineLerpT[j] = Mathf.Clamp01(num8 - (float)num9);
		}
	}

	public static Vector3 GetBoneRestPosition(int boneIndex)
	{
		if (boneIndex < 22)
		{
			return new Vector3(0f, 0f, SpineBoneZ[boneIndex]);
		}
		if (boneIndex < 25)
		{
			return new Vector3(16.5f, 0f, FinBoneZ[boneIndex - 22]);
		}
		return new Vector3(-16.5f, 0f, FinBoneZ[boneIndex - 25]);
	}

	public static Transform[] CreateRigBoneHierarchy(Transform rigRoot)
	{
		Transform[] array = (Transform[])(object)new Transform[28];
		for (int i = 0; i < 28; i++)
		{
			string text = ((i >= 22) ? ((i >= 25) ? ("FinRight_" + (i - 25)) : ("FinLeft_" + (i - 22))) : ("SpineBone_" + i.ToString("D2")));
			GameObject val = new GameObject(text);
			val.transform.SetParent(rigRoot, false);
			val.transform.localPosition = GetBoneRestPosition(i);
			val.transform.localRotation = Quaternion.identity;
			val.transform.localScale = Vector3.one;
			array[i] = val.transform;
		}
		return array;
	}

	public static void ConfigureSkinnedLeviathanMesh(Mesh mesh)
	{
		if ((Object)(object)mesh == (Object)null)
		{
			return;
		}
		Vector3[] vertices = mesh.vertices;
		Vector3[] normals = mesh.normals;
		int num = vertices.Length;
		if (normals == null || normals.Length != num)
		{
			mesh.RecalculateNormals();
			normals = mesh.normals;
		}
		Matrix4x4[] array = (Matrix4x4[])(object)new Matrix4x4[28];
		for (int i = 0; i < 28; i++)
		{
			array[i] = Matrix4x4.TRS(-GetBoneRestPosition(i), Quaternion.identity, Vector3.one);
		}
		BoneWeight[] array2 = (BoneWeight[])(object)new BoneWeight[num];
		int[] array3 = new int[4];
		float[] array4 = new float[4];
		Vector3[] array5 = (Vector3[])(object)new Vector3[num];
		Vector3[] array6 = (Vector3[])(object)new Vector3[num];
		Vector3[] array7 = (Vector3[])(object)new Vector3[num];
		Vector3[] array8 = (Vector3[])(object)new Vector3[num];
		for (int j = 0; j < num; j++)
		{
			Vector3 val = vertices[j];
			Vector3 val2 = normals[j];
			float x = val.x;
			float y = val.y;
			float z = val.z;
			int num2;
			int num3;
			float num4;
			if (z >= SpineBoneZ[0])
			{
				num2 = 0;
				num3 = 0;
				num4 = 0f;
			}
			else if (z <= SpineBoneZ[21])
			{
				num2 = 21;
				num3 = num2;
				num4 = 0f;
			}
			else if (z >= 0f)
			{
				if (z >= 7f)
				{
					num2 = 0;
					num3 = 1;
					num4 = (14f - z) / 7f;
				}
				else
				{
					num2 = 1;
					num3 = 2;
					num4 = (7f - z) / 7f;
				}
			}
			else
			{
				float num5 = (0f - z) / 5.6f;
				int num6 = Mathf.Clamp(Mathf.FloorToInt(num5), 0, 18);
				num2 = 2 + num6;
				num3 = num2 + 1;
				num4 = Mathf.Clamp01(num5 - (float)num6);
			}
			float num7 = Mathf.Abs(x);
			float num8 = 0f;
			if (z < -14f && z > -38f && num7 > 4.5f)
			{
				float num9 = Mathf.Clamp01((num7 - 4.5f) * 0.08333333f);
				float num10 = Mathf.Clamp01((0f - z - 14f) / 2.5f);
				num10 = num10 * num10 * (3f - 2f * num10);
				float num11 = Mathf.Clamp01((z + 38f) / 2.5f);
				num11 = num11 * num11 * (3f - 2f * num11);
				num8 = num9 * num10 * num11;
			}
			BoneWeight val3 = default(BoneWeight);
			if (num8 > 0.001f)
			{
				int num12 = ((x > 0f) ? 22 : 25);
				float num13 = Mathf.Clamp01((0f - z - 14f) / 24f) * 2f;
				int num14 = ((!(num13 < 1f)) ? 1 : 0);
				float num15 = Mathf.Clamp01(num13 - (float)num14);
				float num16 = 1f - num8;
				array3[0] = num2;
				array4[0] = num16 * (1f - num4);
				array3[1] = num3;
				array4[1] = num16 * num4;
				array3[2] = num12 + num14;
				array4[2] = num8 * (1f - num15);
				array3[3] = num12 + num14 + 1;
				array4[3] = num8 * num15;
				for (int k = 0; k < 3; k++)
				{
					for (int l = k + 1; l < 4; l++)
					{
						if (array4[l] > array4[k])
						{
							float num17 = array4[k];
							array4[k] = array4[l];
							array4[l] = num17;
							int num18 = array3[k];
							array3[k] = array3[l];
							array3[l] = num18;
						}
					}
				}
				float num19 = array4[0] + array4[1] + array4[2] + array4[3];
				float num20 = ((num19 > 1E-06f) ? (1f / num19) : 1f);
				(val3).boneIndex0 = array3[0];
				(val3).weight0 = array4[0] * num20;
				(val3).boneIndex1 = array3[1];
				(val3).weight1 = array4[1] * num20;
				(val3).boneIndex2 = array3[2];
				(val3).weight2 = array4[2] * num20;
				(val3).boneIndex3 = array3[3];
				(val3).weight3 = array4[3] * num20;
			}
			else if (num2 == num3 || num4 <= 0.0001f)
			{
				(val3).boneIndex0 = num2;
				(val3).weight0 = 1f;
			}
			else if (num4 >= 0.9999f)
			{
				(val3).boneIndex0 = num3;
				(val3).weight0 = 1f;
			}
			else
			{
				float num21 = 1f - num4;
				float num22 = num4;
				if (num21 >= num22)
				{
					(val3).boneIndex0 = num2;
					(val3).weight0 = num21;
					(val3).boneIndex1 = num3;
					(val3).weight1 = num22;
				}
				else
				{
					(val3).boneIndex0 = num3;
					(val3).weight0 = num22;
					(val3).boneIndex1 = num2;
					(val3).weight1 = num21;
				}
			}
			array2[j] = val3;
			if (!(z > 0.5f))
			{
				continue;
			}
			float num23 = Mathf.Clamp01((z - 0.5f) * 0.07407f);
			float num24 = num23 * num23 * (3f - 2f * num23);
			if (y <= 0f)
			{
				float num25 = Mathf.Clamp01((0f - y) * 0.09091f);
				float num26 = (0.3f + 8.9f * num25) * num24;
				float num27 = 0.8f * num24;
				if (z > 9f && y > -6f)
				{
					float num28 = Mathf.Clamp01((z - 9f) * 0.2222f);
					float num29 = (1f - num25) * num28;
					num27 -= 1.35f * num29;
					num26 -= 0.55f * num29;
				}
				array5[j] = new Vector3(0f, num26, num27);
				Vector3 val4 = Quaternion.Euler(-18f * num24, 0f, 0f) * val2;
				array6[j] = val4 - val2;
				array7[j] = new Vector3(0f, -0.28f * (4.4f * num24), -0.28f * (1.2f * num24));
				Vector3 val5 = Quaternion.Euler(5.04f * num24, 0f, 0f) * val2;
				array8[j] = val5 - val2;
			}
			else
			{
				array5[j] = new Vector3(0f, -1.8f * num24, -0.3f * num24);
				Vector3 val6 = Quaternion.Euler(8f * num24, 0f, 0f) * val2;
				array6[j] = val6 - val2;
				array7[j] = new Vector3(0f, 0.28f * (3.4f * num24), 0f);
				Vector3 val7 = Quaternion.Euler(-2.24f * num24, 0f, 0f) * val2;
				array8[j] = val7 - val2;
			}
		}
		mesh.boneWeights = array2;
		mesh.bindposes = array;
		mesh.ClearBlendShapes();
		mesh.AddBlendShapeFrame("JawClose", 100f, array5, array6, (Vector3[])null);
		mesh.AddBlendShapeFrame("JawExtraOpen", 100f, array7, array8, (Vector3[])null);
		mesh.bounds = new Bounds(new Vector3(0f, 0f, -46f), new Vector3(120f, 90f, 170f));
	}

	private static Texture2D GetOrCreateSharedDarkTex(bool isVoid)
	{
		if (isVoid)
		{
			if ((Object)(object)sharedVoidDarkTex == (Object)null)
			{
				sharedVoidDarkTex = new Texture2D(4, 4, (TextureFormat)4, false);
				Color val = default(Color);
				val = new Color(0.006f, 0.012f, 0.028f, 1f);
				Color[] array = (Color[])(object)new Color[16];
				for (int i = 0; i < 16; i++)
				{
					array[i] = val;
				}
				sharedVoidDarkTex.SetPixels(array);
				sharedVoidDarkTex.Apply(false, true);
			}
			return sharedVoidDarkTex;
		}
		if ((Object)(object)sharedStandardDarkTex == (Object)null)
		{
			sharedStandardDarkTex = new Texture2D(4, 4, (TextureFormat)4, false);
			Color val2 = default(Color);
			val2 = new Color(0.018f, 0.022f, 0.032f, 1f);
			Color[] array2 = (Color[])(object)new Color[16];
			for (int j = 0; j < 16; j++)
			{
				array2[j] = val2;
			}
			sharedStandardDarkTex.SetPixels(array2);
			sharedStandardDarkTex.Apply(false, true);
		}
		return sharedStandardDarkTex;
	}

	private static Material GetOrCreateSharedGreenEyeMat()
	{
		if ((Object)(object)sharedGreenEyeMat != (Object)null)
		{
			return sharedGreenEyeMat;
		}
		sharedGreenEyeMat = new Material(Shader.Find("MarmosetUBER") ?? Shader.Find("Standard") ?? Shader.Find("Unlit/Color"));
		((Object)sharedGreenEyeMat).name = "ShadowStalker_NightGreenEye_Mat";
		Color val = default(Color);
		val = new Color(0.12f, 1f, 0.32f, 1f);
		sharedGreenEyeMat.color = val;
		if (sharedGreenEyeMat.HasProperty(PropColor))
		{
			sharedGreenEyeMat.SetColor(PropColor, val);
		}
		if (sharedGreenEyeMat.HasProperty(PropGlowColor))
		{
			sharedGreenEyeMat.SetColor(PropGlowColor, val);
		}
		if (sharedGreenEyeMat.HasProperty(PropEmissionColor))
		{
			sharedGreenEyeMat.SetColor(PropEmissionColor, val * 3.2f);
		}
		if (sharedGreenEyeMat.HasProperty(PropGlowStrength))
		{
			sharedGreenEyeMat.SetFloat(PropGlowStrength, 4.5f);
		}
		if (sharedGreenEyeMat.HasProperty(PropGlowStrengthNight))
		{
			sharedGreenEyeMat.SetFloat(PropGlowStrengthNight, 5.5f);
		}
		if (sharedGreenEyeMat.HasProperty(PropIllum))
		{
			sharedGreenEyeMat.SetTexture(PropIllum, (Texture)(object)Texture2D.whiteTexture);
		}
		if (sharedGreenEyeMat.HasProperty(PropEmissionMap))
		{
			sharedGreenEyeMat.SetTexture(PropEmissionMap, (Texture)(object)Texture2D.whiteTexture);
		}
		sharedGreenEyeMat.EnableKeyword("MARMO_EMISSION");
		sharedGreenEyeMat.EnableKeyword("_EMISSION");
		return sharedGreenEyeMat;
	}

	private void CacheInstanceMaterialProps()
	{
		if (!((Object)(object)instanceMaterial == (Object)null) && !matPropsCached)
		{
			matHasColor = instanceMaterial.HasProperty(PropColor);
			matHasSpecInt = instanceMaterial.HasProperty(PropSpecInt);
			matHasIllum = instanceMaterial.HasProperty(PropIllum);
			matHasEmissionMap = instanceMaterial.HasProperty(PropEmissionMap);
			matHasGlowColor = instanceMaterial.HasProperty(PropGlowColor);
			matHasEmissionColor = instanceMaterial.HasProperty(PropEmissionColor);
			matHasGlowStrength = instanceMaterial.HasProperty(PropGlowStrength);
			matHasGlowStrengthNight = instanceMaterial.HasProperty(PropGlowStrengthNight);
			matPropsCached = true;
			lastMatShadow = -99f;
			lastAppliedMainTex = null;
			lastAppliedIllumTex = null;
		}
	}

	public void RegisterColliderBone(Transform bone, Vector3 baseLocalPosition, Quaternion baseLocalRotation)
	{
		if (!((Object)(object)bone == (Object)null))
		{
			colliderBindings.Add(new SpineColliderBinding
			{
				boneTransform = bone,
				baseLocalPos = baseLocalPosition,
				baseLocalRot = baseLocalRotation
			});
		}
	}

	public void SetupVisualMaterialsAndNightEyes(Renderer renderer, Texture2D diffTex, Texture2D volcanicIllum, Texture2D greenEyesIllum)
	{
		bodyRenderer = renderer;
		skinnedMeshRenderer = (SkinnedMeshRenderer)(object)((renderer is SkinnedMeshRenderer) ? renderer : null);
		standardDiffuseTex = diffTex;
		standardIllumTex = volcanicIllum;
		greenEyesIllumTex = greenEyesIllum;
		shadowDarkTex = GetOrCreateSharedDarkTex(isVoid: false);
		Material orCreateSharedGreenEyeMat = GetOrCreateSharedGreenEyeMat();
		for (int i = 0; i < EyeOrbBasePositions.Length; i++)
		{
			GameObject val = GameObject.CreatePrimitive((PrimitiveType)0);
			((Object)val).name = "NightGreenEye_" + i;
			Collider component = val.GetComponent<Collider>();
			if ((Object)(object)component != (Object)null)
			{
				Object.DestroyImmediate((Object)(object)component);
			}
			val.transform.SetParent(((Component)this).transform, false);
			val.transform.localPosition = EyeOrbBasePositions[i];
			float num = EyeOrbBaseScales[i];
			val.transform.localScale = new Vector3(num * 0.75f, num * 0.65f, num * 1.05f);
			Renderer component2 = val.GetComponent<Renderer>();
			if ((Object)(object)component2 != (Object)null)
			{
				component2.sharedMaterial = orCreateSharedGreenEyeMat;
				component2.shadowCastingMode = (ShadowCastingMode)0;
				component2.receiveShadows = false;
				component2.enabled = false;
				nightGreenEyeOrbRenderers.Add(component2);
			}
			nightGreenEyeOrbTransforms.Add(val.transform);
			nightGreenEyeBaseOffsets.Add(EyeOrbBasePositions[i]);
		}
	}

	private void Start()
	{
		skinnedMeshRenderer = ((Component)this).GetComponentInChildren<SkinnedMeshRenderer>(true);
		if ((Object)(object)bodyRenderer == (Object)null)
		{
			bodyRenderer = (Renderer)(((object)skinnedMeshRenderer) ?? ((object)((Component)this).GetComponentInChildren<MeshRenderer>(true)));
		}
		if ((Object)(object)skinnedMeshRenderer != (Object)null)
		{
			rigBones = skinnedMeshRenderer.bones;
			skinnedMeshRenderer.updateWhenOffscreen = false;
			skinnedMeshRenderer.skinnedMotionVectors = false;
			skinnedMeshRenderer.quality = (SkinQuality)4;
		}
		ai = ((Component)this).GetComponent<ShadowStalkerAI>();
		lastForward = ((Component)this).transform.forward;
		currentAmplitude = maxTailAmplitude * 0.45f;
		filteredSwimIntensity = 0.45f;
		if ((Object)(object)bodyRenderer != (Object)null && (Object)(object)instanceMaterial == (Object)null)
		{
			instanceMaterial = bodyRenderer.material;
			CacheInstanceMaterialProps();
		}
		EnsureVisualAssetsInitialized();
		if ((Object)(object)ai != (Object)null && ai.isVoidTitan)
		{
			ApplyVoidTitanVisualProfile();
		}
		InitializeSpineChain();
	}

	private void EnsureVisualAssetsInitialized()
	{
		if ((Object)(object)skinnedMeshRenderer == (Object)null)
		{
			skinnedMeshRenderer = ((Component)this).GetComponentInChildren<SkinnedMeshRenderer>(true);
		}
		if ((Object)(object)bodyRenderer == (Object)null)
		{
			bodyRenderer = (Renderer)(((object)skinnedMeshRenderer) ?? ((object)((Component)this).GetComponentInChildren<MeshRenderer>(true)));
		}
		if (rigBones == null && (Object)(object)skinnedMeshRenderer != (Object)null)
		{
			rigBones = skinnedMeshRenderer.bones;
		}
		if ((Object)(object)ai == (Object)null)
		{
			ai = ((Component)this).GetComponent<ShadowStalkerAI>();
		}
		if ((Object)(object)bodyRenderer != (Object)null && (Object)(object)instanceMaterial == (Object)null)
		{
			instanceMaterial = bodyRenderer.material;
			CacheInstanceMaterialProps();
		}
		bool flag = (Object)(object)ai != (Object)null && ai.isVoidTitan;
		if ((Object)(object)standardDiffuseTex == (Object)null)
		{
			standardDiffuseTex = (flag ? (ShadowStalkerPrefab.VoidTitanDiffuseTex ?? ShadowStalkerPrefab.StandardDiffuseTex) : ShadowStalkerPrefab.StandardDiffuseTex);
		}
		if ((Object)(object)standardIllumTex == (Object)null)
		{
			standardIllumTex = (flag ? (ShadowStalkerPrefab.VoidTitanIllumTex ?? ShadowStalkerPrefab.StandardIllumTex) : ShadowStalkerPrefab.StandardIllumTex);
		}
		if ((Object)(object)greenEyesIllumTex == (Object)null)
		{
			greenEyesIllumTex = (flag ? (ShadowStalkerPrefab.VoidTitanPurpleEyesTex ?? ShadowStalkerPrefab.StandardGreenEyesTex) : ShadowStalkerPrefab.StandardGreenEyesTex);
		}
		if ((Object)(object)shadowDarkTex == (Object)null)
		{
			shadowDarkTex = GetOrCreateSharedDarkTex(flag);
		}
		if (nightGreenEyeOrbRenderers.Count != 0)
		{
			return;
		}
		nightGreenEyeOrbTransforms.Clear();
		nightGreenEyeBaseOffsets.Clear();
		for (int i = 0; i < EyeOrbBasePositions.Length; i++)
		{
			Transform val = ((Component)this).transform.Find("NightGreenEye_" + i);
			if ((Object)(object)val != (Object)null)
			{
				Renderer component = ((Component)val).GetComponent<Renderer>();
				if ((Object)(object)component != (Object)null)
				{
					nightGreenEyeOrbRenderers.Add(component);
				}
				nightGreenEyeOrbTransforms.Add(val);
				nightGreenEyeBaseOffsets.Add(EyeOrbBasePositions[i]);
			}
		}
	}

	public void ApplyVoidTitanVisualProfile()
	{
		EnsureVisualAssetsInitialized();
		if ((Object)(object)ShadowStalkerPrefab.VoidTitanDiffuseTex != (Object)null)
		{
			standardDiffuseTex = ShadowStalkerPrefab.VoidTitanDiffuseTex;
		}
		if ((Object)(object)ShadowStalkerPrefab.VoidTitanIllumTex != (Object)null)
		{
			standardIllumTex = ShadowStalkerPrefab.VoidTitanIllumTex;
		}
		if ((Object)(object)ShadowStalkerPrefab.VoidTitanPurpleEyesTex != (Object)null)
		{
			greenEyesIllumTex = ShadowStalkerPrefab.VoidTitanPurpleEyesTex;
		}
		shadowDarkTex = GetOrCreateSharedDarkTex(isVoid: true);
		if ((Object)(object)instanceMaterial != (Object)null)
		{
			CacheInstanceMaterialProps();
			if ((Object)(object)standardDiffuseTex != (Object)null)
			{
				instanceMaterial.mainTexture = (Texture)(object)standardDiffuseTex;
				lastAppliedMainTex = (Texture)(object)standardDiffuseTex;
			}
			instanceMaterial.color = Color.white;
			if (matHasColor)
			{
				instanceMaterial.SetColor(PropColor, Color.white);
			}
			if (matHasSpecInt)
			{
				instanceMaterial.SetFloat(PropSpecInt, 0.72f);
			}
			if ((Object)(object)standardIllumTex != (Object)null)
			{
				if (matHasIllum)
				{
					instanceMaterial.SetTexture(PropIllum, (Texture)(object)standardIllumTex);
				}
				if (matHasEmissionMap)
				{
					instanceMaterial.SetTexture(PropEmissionMap, (Texture)(object)standardIllumTex);
				}
				lastAppliedIllumTex = (Texture)(object)standardIllumTex;
				instanceMaterial.EnableKeyword("MARMO_EMISSION");
				instanceMaterial.EnableKeyword("_EMISSION");
			}
			if (matHasGlowColor)
			{
				instanceMaterial.SetColor(PropGlowColor, Color.white);
			}
			if (matHasEmissionColor)
			{
				instanceMaterial.SetColor(PropEmissionColor, Color.white);
			}
			if (matHasGlowStrength)
			{
				instanceMaterial.SetFloat(PropGlowStrength, 2f);
			}
			if (matHasGlowStrengthNight)
			{
				instanceMaterial.SetFloat(PropGlowStrengthNight, 2.3f);
			}
			lastMatShadow = -99f;
		}
		if ((Object)(object)voidEyeOrbMat == (Object)null)
		{
			Shader val = Shader.Find("MarmosetUBER") ?? Shader.Find("Standard") ?? Shader.Find("Unlit/Color");
			voidEyeOrbMat = new Material(val);
			((Object)voidEyeOrbMat).name = "VoidTitan_AbyssalBlueEye_Mat";
			Color val2 = default(Color);
			val2 = new Color(0.06f, 0.52f, 1f, 1f);
			voidEyeOrbMat.color = val2;
			voidOrbHasColor = voidEyeOrbMat.HasProperty(PropColor);
			voidOrbHasGlowColor = voidEyeOrbMat.HasProperty(PropGlowColor);
			voidOrbHasEmissionColor = voidEyeOrbMat.HasProperty(PropEmissionColor);
			voidOrbHasGlowStrength = voidEyeOrbMat.HasProperty(PropGlowStrength);
			voidOrbHasGlowStrengthNight = voidEyeOrbMat.HasProperty(PropGlowStrengthNight);
			voidOrbPropsCached = true;
			if (voidOrbHasColor)
			{
				voidEyeOrbMat.SetColor(PropColor, val2);
			}
			if (voidOrbHasGlowColor)
			{
				voidEyeOrbMat.SetColor(PropGlowColor, val2);
			}
			if (voidOrbHasEmissionColor)
			{
				voidEyeOrbMat.SetColor(PropEmissionColor, val2 * 5f);
			}
			if (voidOrbHasGlowStrength)
			{
				voidEyeOrbMat.SetFloat(PropGlowStrength, 8.5f);
			}
			if (voidOrbHasGlowStrengthNight)
			{
				voidEyeOrbMat.SetFloat(PropGlowStrengthNight, 10.5f);
			}
			if (voidEyeOrbMat.HasProperty(PropIllum))
			{
				voidEyeOrbMat.SetTexture(PropIllum, (Texture)(object)Texture2D.whiteTexture);
			}
			if (voidEyeOrbMat.HasProperty(PropEmissionMap))
			{
				voidEyeOrbMat.SetTexture(PropEmissionMap, (Texture)(object)Texture2D.whiteTexture);
			}
			voidEyeOrbMat.EnableKeyword("MARMO_EMISSION");
			voidEyeOrbMat.EnableKeyword("_EMISSION");
		}
		bool flag = !voidVisualsApplied && (Object)(object)ai != (Object)null && ai.IsVoidBlueEyesOnlyCloakActive;
		if (flag)
		{
			voidCloakBlend = 1f;
			if ((Object)(object)bodyRenderer != (Object)null)
			{
				bodyRenderer.enabled = false;
			}
		}
		for (int i = 0; i < nightGreenEyeOrbRenderers.Count; i++)
		{
			Renderer val3 = nightGreenEyeOrbRenderers[i];
			if ((Object)(object)val3 != (Object)null)
			{
				val3.sharedMaterial = voidEyeOrbMat;
				if (flag)
				{
					val3.enabled = true;
				}
			}
		}
		if (flag)
		{
			anyEyeOrbsVisible = true;
		}
		voidVisualsApplied = true;
	}

	private void InitializeSpineChain()
	{
		Vector3 position = ((Component)this).transform.position;
		Vector3 forward = ((Component)this).transform.forward;
		if ((forward).sqrMagnitude < 0.001f)
		{
			forward = Vector3.forward;
		}
		float num = ((((Component)this).transform.localScale.z > 0.01f) ? ((Component)this).transform.localScale.z : 1f);
		float num2 = 5.6f * num;
		for (int i = 0; i < 20; i++)
		{
			spineWorldPos[i] = position - forward * ((float)i * num2);
			spineWorldFwd[i] = forward;
			spineLocalPos[i] = new Vector3(0f, 0f, (float)(-i) * 5.6f);
			spineLocalRot[i] = Quaternion.identity;
		}
		prevRootWorldPos = position;
		spineInitialized = true;
	}

	private void UpdateVertebralSpineChain(float dt, float swimSpeed)
	{
		Vector3 position = ((Component)this).transform.position;
		Vector3 val;
		if (spineInitialized)
		{
			val = position - prevRootWorldPos;
			if (!((val).sqrMagnitude > 1225f))
			{
				goto IL_0036;
			}
		}
		InitializeSpineChain();
		goto IL_0036;
		IL_0036:
		prevRootWorldPos = position;
		float num = ((((Component)this).transform.localScale.z > 0.01f) ? ((Component)this).transform.localScale.z : 1f);
		float num2 = 5.6f * num;
		spineWorldPos[0] = position;
		spineWorldFwd[0] = ((Component)this).transform.forward;
		spineLocalPos[0] = Vector3.zero;
		spineLocalRot[0] = Quaternion.identity;
		float num3 = Mathf.Clamp(2.2f + swimSpeed * 0.16f, 2.5f, 9.5f);
		float num4 = (float)Math.PI * 7f / 120f;
		for (int i = 1; i < 20; i++)
		{
			Vector3 val2 = spineWorldPos[i - 1];
			Vector3 val3 = spineWorldFwd[i - 1];
			Vector3 val4 = spineWorldPos[i] - val2;
			float sqrMagnitude = (val4).sqrMagnitude;
			Vector3 val5 = ((sqrMagnitude < 0.0001f) ? (-val3) : (val4 / Mathf.Sqrt(sqrMagnitude)));
			Vector3 val6 = -val3;
			float num5 = (float)i * (1f / 19f);
			float num6 = num3 * Mathf.Lerp(1.15f, 0.58f, num5);
			val = Vector3.Slerp(val5, val6, Mathf.Clamp01(dt * num6));
			Vector3 normalized = (val).normalized;
			val = Vector3.RotateTowards(val6, normalized, num4, 0f);
			Vector3 normalized2 = (val).normalized;
			spineWorldPos[i] = val2 + normalized2 * num2;
			spineWorldFwd[i] = -normalized2;
			spineLocalPos[i] = ((Component)this).transform.InverseTransformPoint(spineWorldPos[i]);
			Vector3 val7 = ((Component)this).transform.InverseTransformDirection(spineWorldFwd[i]);
			if ((val7).sqrMagnitude > 0.0001f)
			{
				spineLocalRot[i] = Quaternion.LookRotation((val7).normalized, Vector3.up);
			}
			else
			{
				spineLocalRot[i] = Quaternion.identity;
			}
		}
	}

	public void EvaluateSpineAtLocalZ(float bz, out Vector3 spineOffset, out Quaternion spineRot)
	{
		if (bz >= 0f || !spineInitialized)
		{
			spineOffset = Vector3.zero;
			spineRot = Quaternion.identity;
			return;
		}
		float num = Mathf.Clamp01((0f - bz) / 106.4f) * 19f;
		int num2 = Mathf.Clamp(Mathf.FloorToInt(num), 0, 19);
		int num3 = Mathf.Min(num2 + 1, 19);
		float num4 = num - (float)num2;
		Vector3 val = Vector3.Lerp(spineLocalPos[num2], spineLocalPos[num3], num4);
		spineOffset = new Vector3(val.x, val.y, val.z - bz);
		spineRot = Quaternion.Slerp(spineLocalRot[num2], spineLocalRot[num3], num4);
	}

	public void TriggerRoarJawAnimation(float duration = 2.4f)
	{
		if (!isDead)
		{
			roarAnimDuration = Mathf.Max(1.5f, duration);
			roarAnimStartTime = Time.time;
			roarAnimEndTime = Time.time + roarAnimDuration;
			biteAnimEndTime = 0f;
		}
	}

	public void TriggerBiteJawAnimation(float duration = 0.85f)
	{
		if (!isDead && !(Time.time < biteAnimEndTime))
		{
			biteAnimDuration = Mathf.Max(0.95f, duration);
			biteAnimStartTime = Time.time;
			biteAnimEndTime = Time.time + biteAnimDuration;
			biteStartJaw = currentJawOpen;
			roarAnimEndTime = 0f;
		}
	}

	public void StartVehicleHoldThrash(float duration = 7f, float baseJawAperture = 0.88f)
	{
		if (!isDead)
		{
			grabHoldThrashEndTime = Time.time + Mathf.Max(0.5f, duration);
			grabHoldTargetJaw = Mathf.Clamp(baseJawAperture, 0.65f, 1.15f);
		}
	}

	public void StopVehicleHoldThrash()
	{
		grabHoldThrashEndTime = 0f;
	}

	public void TriggerAttackLunge(float duration = 1.2f)
	{
		if (!isDead)
		{
			attackLungeDuration = Mathf.Max(0.5f, duration);
			attackLungeEndTime = Time.time + attackLungeDuration;
			TriggerRoarJawAnimation(attackLungeDuration * 0.9f);
		}
	}

	public void TriggerDamageFlinch(Vector3 hitWorldPos)
	{
		if (!isDead && (!((Object)(object)ai != (Object)null) || !ai.isFrozenInStasis))
		{
			flinchStartTime = Time.time;
			Vector3 val = ((Component)this).transform.InverseTransformPoint(hitWorldPos);
			flinchSideSign = ((val.x >= 0f) ? (-1f) : 1f);
		}
	}

	public void TriggerDeathAnimation()
	{
		if (!isDead)
		{
			isDead = true;
			deathStartTime = Time.time;
			grabHoldThrashEndTime = 0f;
			roarAnimEndTime = 0f;
			biteAnimEndTime = 0f;
		}
	}

	public void SetJawTarget(float target)
	{
		targetJawOpen = Mathf.Clamp(target, 0f, 1.4f);
	}

	private void Update()
	{
		if (rigBones == null || rigBones.Length < 28)
		{
			return;
		}
		if ((Object)(object)ai != (Object)null && ai.isFrozenInStasis)
		{
			prevRootWorldPos = ((Component)this).transform.position;
			lastForward = ((Component)this).transform.forward;
			return;
		}
		float num = Mathf.Min(Time.deltaTime, 0.05f);
		if (num <= 1E-05f)
		{
			return;
		}
		float time = Time.time;
		frameCounter++;
		float num2 = 999f;
		if ((Object)(object)MainCameraControl.main != (Object)null)
		{
			num2 = Vector3.Distance(((Component)this).transform.position, ((Component)MainCameraControl.main).transform.position);
		}
		else if ((Object)(object)Player.main != (Object)null)
		{
			num2 = Vector3.Distance(((Component)this).transform.position, ((Component)Player.main).transform.position);
		}
		UpdateShadowAndNightEyeVisuals(num, time, num2);
		bool num3 = (Object)(object)ai != (Object)null && ai.isVoidTitan;
		float num4 = ((((Component)this).transform.localScale.z > 0.01f) ? ((Component)this).transform.localScale.z : 1f);
		float num5 = (num3 ? (CreatureConfig.ShadowMaxVisibleDist * 1.6f) : CreatureConfig.ShadowMaxVisibleDist);
		if (num2 > num5 + 20f)
		{
			prevRootWorldPos = ((Component)this).transform.position;
			lastForward = ((Component)this).transform.forward;
			return;
		}
		bool num6 = (Object)(object)ai != (Object)null && ai.isAirborne;
		ShadowStalkerAI.AIState aIState = (((Object)(object)ai != (Object)null) ? ai.currentState : ShadowStalkerAI.AIState.PatrolDeepWater);
		float num7 = (((Object)(object)ai != (Object)null) ? ai.currentSpeed : 18f);
		if (num2 <= 180f * num4 || (frameCounter & 1) == 0)
		{
			UpdateVertebralSpineChain(num, num7);
		}
		float num8 = Mathf.Clamp01((num7 - 1f) / 38f);
		float num9 = Mathf.Lerp(0.32f, 1f, num8);
		if (isDead)
		{
			float num10 = time - deathStartTime;
			num9 = ((num10 < 1.8f) ? (0.95f * (1f - num10 / 1.8f)) : 0.04f);
			currentDeathRoll = Mathf.MoveTowards(currentDeathRoll, (float)Math.PI * 14f / 15f, num * 0.42f);
		}
		else if (aIState == ShadowStalkerAI.AIState.GrabbingPrey || time < grabHoldThrashEndTime)
		{
			num9 = 0.82f;
		}
		else if (aIState == ShadowStalkerAI.AIState.HuntingCharge || aIState == ShadowStalkerAI.AIState.PostAttackRetreat)
		{
			num9 = Mathf.Max(num9, 0.92f);
		}
		else if (aIState == ShadowStalkerAI.AIState.StalkingBlindSpot)
		{
			num9 = Mathf.Min(num9, 0.42f);
		}
		else if (aIState == ShadowStalkerAI.AIState.CloseBiteThrash)
		{
			num9 = Mathf.Max(num9, 0.78f);
		}
		else if (aIState == ShadowStalkerAI.AIState.RoarTelegraph || time < roarAnimEndTime)
		{
			num9 *= 0.55f;
		}
		if (num6)
		{
			num9 *= 0.28f;
		}
		filteredSwimIntensity = Mathf.Lerp(filteredSwimIntensity, num9, 1f - Mathf.Exp((0f - num) * 1.6f));
		float num11 = 1f;
		if (isDead)
		{
			num11 = 0.25f;
		}
		else if (aIState == ShadowStalkerAI.AIState.GrabbingPrey || time < grabHoldThrashEndTime)
		{
			num11 = 1.38f;
		}
		else if (aIState == ShadowStalkerAI.AIState.HuntingCharge || aIState == ShadowStalkerAI.AIState.PostAttackRetreat)
		{
			num11 = 1.42f;
		}
		else if (aIState == ShadowStalkerAI.AIState.StalkingBlindSpot)
		{
			num11 = 0.6f;
		}
		else if (aIState == ShadowStalkerAI.AIState.CloseBiteThrash)
		{
			num11 = 1.45f;
		}
		else if (aIState == ShadowStalkerAI.AIState.RoarTelegraph || time < roarAnimEndTime)
		{
			num11 = 0.58f;
		}
		if (num6)
		{
			num11 *= 0.3f;
		}
		float num12 = baseWaveSpeed * Mathf.Lerp(0.55f, 1.58f, filteredSwimIntensity) * num11;
		accumulatedPhase = WrapPhase(accumulatedPhase + num * num12);
		secondaryPhase = WrapPhase(secondaryPhase + num * num12 * 0.64f);
		tertiaryPhase = WrapPhase(tertiaryPhase + num * num12 * 0.42f);
		finPhase = WrapPhase(finPhase + num * num12 * 0.82f);
		float num13 = maxTailAmplitude * Mathf.Lerp(0.35f, 1f, filteredSwimIntensity);
		if (aIState == ShadowStalkerAI.AIState.HuntingCharge || aIState == ShadowStalkerAI.AIState.PostAttackRetreat)
		{
			num13 *= 1.24f;
		}
		else if (aIState == ShadowStalkerAI.AIState.GrabbingPrey || time < grabHoldThrashEndTime)
		{
			num13 *= 1.15f;
		}
		if (num6)
		{
			num13 *= 0.3f;
		}
		currentAmplitude = Mathf.Lerp(currentAmplitude, num13, 1f - Mathf.Exp((0f - num) * 1.3f));
		if (num2 <= 105f * num4)
		{
			UpdateSynchronizedSpineColliders();
		}
		else if (num2 <= 220f * num4 && (frameCounter & 3) == 0)
		{
			UpdateSynchronizedSpineColliders();
		}
		if ((Object)(object)bodyRenderer != (Object)null && !bodyRenderer.enabled)
		{
			if (!anyEyeOrbsVisible)
			{
				return;
			}
			for (int i = 0; i < nightGreenEyeOrbTransforms.Count && i < nightGreenEyeBaseOffsets.Count; i++)
			{
				Transform val = nightGreenEyeOrbTransforms[i];
				if ((Object)(object)val != (Object)null)
				{
					val.localPosition = nightGreenEyeBaseOffsets[i];
				}
			}
		}
		else
		{
			if (num2 > num5)
			{
				return;
			}
			if (hasAppliedInitialPose && (Object)(object)bodyRenderer != (Object)null && !bodyRenderer.isVisible && num2 > 45f * num4)
			{
				lastForward = ((Component)this).transform.forward;
				return;
			}
			hasAppliedInitialPose = true;
			float num14 = 0f;
			float num15 = 0.28f;
			if (isDead)
			{
				num14 = 0.44f;
				num15 = 0.65f;
			}
			else if (time < grabHoldThrashEndTime || aIState == ShadowStalkerAI.AIState.GrabbingPrey)
			{
				float num16 = Mathf.Sin(time * 5.2f) * 0.14f + Mathf.Sin(time * 11.4f) * 0.05f;
				num14 = Mathf.Clamp(grabHoldTargetJaw + num16, 0.62f, 1.18f);
				num15 = 0.12f;
			}
			else if (time < biteAnimEndTime)
			{
				float num17 = time - biteAnimStartTime;
				if (num17 < 0.2f)
				{
					float num18 = Mathf.Clamp01(num17 / 0.2f);
					float num19 = num18 * num18 * (3f - 2f * num18);
					num14 = Mathf.Lerp(biteStartJaw, 1.12f, num19);
					num15 = 0.08f;
				}
				else if (num17 < 0.42000002f)
				{
					float num20 = Mathf.Clamp01((num17 - 0.2f) / 0.22f);
					float num21 = num20 * num20 * (3f - 2f * num20);
					num14 = Mathf.Lerp(1.12f, 0f, num21);
					num15 = 0.065f;
				}
				else
				{
					float num22 = num17 - 0.2f - 0.22f;
					float num23 = Mathf.Max(0.2f, biteAnimDuration - 0.2f - 0.22f);
					float num24 = 1f - Mathf.Clamp01(num22 / num23);
					num14 = Mathf.Abs(Mathf.Sin(num22 * 12f)) * (0.14f * num24);
					num15 = 0.14f;
				}
			}
			else if (time < roarAnimEndTime)
			{
				float num25 = time - roarAnimStartTime;
				float num26 = Mathf.Clamp(roarAnimDuration * 0.25f, 0.45f, 0.9f);
				float num27 = Mathf.Clamp(roarAnimDuration * 0.28f, 0.55f, 1.05f);
				float num28 = Mathf.Max(0.15f, roarAnimDuration - num26 - num27);
				if (num25 < num26)
				{
					float num29 = Mathf.Clamp01(num25 / num26);
					float num30 = num29 * num29 * (3f - 2f * num29);
					num14 = Mathf.Lerp(0f, 1.25f, num30);
					num15 = 0.18f;
				}
				else if (num25 < num26 + num28)
				{
					float num31 = Mathf.Sin(time * 7.5f) * 0.035f + Mathf.Sin(time * 14.2f) * 0.015f;
					num14 = 1.22f + num31;
					num15 = 0.15f;
				}
				else
				{
					float num32 = Mathf.Clamp01((num25 - (num26 + num28)) / num27);
					float num33 = num32 * num32 * (3f - 2f * num32);
					num14 = Mathf.Lerp(1.22f, 0f, num33);
					num15 = 0.26f;
				}
			}
			else if (aIState == ShadowStalkerAI.AIState.RoarTelegraph)
			{
				num14 = 1.22f + Mathf.Sin(time * 7f) * 0.03f;
				num15 = 0.2f;
			}
			else if (aIState == ShadowStalkerAI.AIState.CloseBiteThrash)
			{
				num14 = 0.25f + (Mathf.Sin(time * 4.5f) * 0.5f + 0.5f) * 0.45f;
				num15 = 0.16f;
			}
			else if (aIState == ShadowStalkerAI.AIState.HuntingCharge && (Object)(object)ai != (Object)null && (Object)(object)ai.currentTarget != (Object)null)
			{
				float num34 = Vector3.Distance(((Component)this).transform.position + ((Component)this).transform.forward * (14f * num4), ai.currentTarget.transform.position);
				float num35 = 28f * num4;
				if (num34 < num35)
				{
					num14 = Mathf.Clamp01((num35 - num34) / (22f * num4)) * 1.02f;
					num15 = 0.16f;
				}
				else
				{
					num14 = 0f;
				}
			}
			else
			{
				num14 = targetJawOpen;
				num15 = 0.32f;
			}
			float num36 = 0f;
			if (!isDead && time < flinchStartTime + flinchDuration)
			{
				float num37 = (time - flinchStartTime) / flinchDuration;
				num36 = Mathf.Sin(num37 * (float)Math.PI) * (1f - num37 * 0.4f);
				num14 = Mathf.Max(num14, 0.65f * num36);
				num15 = Mathf.Min(num15, 0.09f);
			}
			currentJawOpen = Mathf.SmoothDamp(currentJawOpen, num14, ref jawVelocity, num15, 5.5f, num);
			currentJawOpen = Mathf.Clamp(currentJawOpen, 0f, 1.4f);
			Vector3 forward = ((Component)this).transform.forward;
			if (lastForward != Vector3.zero && num > 0.0005f)
			{
				Vector3 val2 = Vector3.Cross(lastForward, forward);
				Vector3 val3 = ((Component)this).transform.InverseTransformDirection(val2) / num * 57.29578f;
				float num38 = Mathf.Clamp(val3.y, -20f, 20f);
				smoothYawRate = Mathf.Lerp(smoothYawRate, num38, 1f - Mathf.Exp((0f - num) * 4.5f));
				float num39 = Mathf.Clamp(0f - val3.x, -16f, 16f);
				smoothPitchRate = Mathf.Lerp(smoothPitchRate, num39, 1f - Mathf.Exp((0f - num) * 3.8f));
			}
			lastForward = forward;
			float num40 = (0f - smoothYawRate / 20f) * maxTurnFlex;
			tailBend = Mathf.SmoothDamp(tailBend, num40, ref tailBendVelocity, 0.48f, 22f, num);
			float num41 = smoothPitchRate / 16f * (maxTurnFlex * 0.35f);
			pitchBend = Mathf.SmoothDamp(pitchBend, num41, ref pitchBendVelocity, 0.55f, 15f, num);
			float num42 = (0f - Mathf.Clamp(smoothYawRate / 18f, -1f, 1f)) * 8.5f * ((float)Math.PI / 180f);
			bodyRoll = Mathf.SmoothDamp(bodyRoll, num42, ref bodyRollVelocity, 0.65f, 12f, num);
			float num43 = Mathf.Sin(time * 0.35f) * 4f;
			float num44 = Mathf.Sin(time * 0.28f + 1.1f) * 1.8f;
			GameObject val4 = ((!((Object)(object)ai != (Object)null)) ? null : (((Object)(object)ai.currentTarget != (Object)null) ? ai.currentTarget : ai.rivalLeviathanTarget));
			if (!isDead && (Object)(object)val4 != (Object)null)
			{
				Vector3 val5 = ((Component)this).transform.InverseTransformPoint(val4.transform.position);
				float num45 = val5.x * val5.x + val5.z * val5.z;
				if (num45 > 9f && val5.z > -5f)
				{
					float num46 = Mathf.Sqrt(num45);
					float num47 = Mathf.Atan2(val5.x, Mathf.Max(val5.z, 2f)) * 57.29578f;
					float num48 = Mathf.Atan2(val5.y, num46) * 57.29578f;
					num43 = Mathf.Clamp(num47, -18f, 18f);
					num44 = Mathf.Clamp(num48, -10f, 12f);
				}
			}
			headLookYaw = Mathf.SmoothDamp(headLookYaw, num43, ref headLookYawVelocity, 0.55f, 25f, num);
			headLookPitch = Mathf.SmoothDamp(headLookPitch, num44, ref headLookPitchVelocity, 0.55f, 16f, num);
			float num49 = ((!isDead && (time < roarAnimEndTime || aIState == ShadowStalkerAI.AIState.RoarTelegraph)) ? 1f : 0f);
			float num50 = time * ((num49 > 0f) ? 1.8f : 0.65f);
			float num51 = (Mathf.Sin(num50) + Mathf.Sin(num50 * 2.1f) * 0.2f) * breathingAmplitude * (1f + num49 * 0.85f);
			if (time >= lastWallCheckTime + 0.45f)
			{
				lastWallCheckTime = time;
				cachedLeftWallClearance = 30f;
				cachedRightWallClearance = 30f;
				Vector3 val6 = ((Component)this).transform.position - ((Component)this).transform.forward * (45f * num4);
				float num52 = 24f * num4;
				RaycastHit val7 = default(RaycastHit);
				if (Physics.Raycast(val6, -((Component)this).transform.right, out val7, num52, SolidWallMask, (QueryTriggerInteraction)1) && ShadowStalkerAI.IsActualTerrain((val7).collider) && (Object)(object)((Component)(val7).collider).gameObject != (Object)(object)((Component)this).gameObject && !((Component)(val7).collider).transform.IsChildOf(((Component)this).transform))
				{
					cachedLeftWallClearance = (val7).distance / num4;
				}
				if (Physics.Raycast(val6, ((Component)this).transform.right, out val7, num52, SolidWallMask, (QueryTriggerInteraction)1) && ShadowStalkerAI.IsActualTerrain((val7).collider) && (Object)(object)((Component)(val7).collider).gameObject != (Object)(object)((Component)this).gameObject && !((Component)(val7).collider).transform.IsChildOf(((Component)this).transform))
				{
					cachedRightWallClearance = (val7).distance / num4;
				}
			}
			float num53 = 1f - Mathf.Exp((0f - num) * 4f);
			smoothedLeftWallClearance = Mathf.Lerp(smoothedLeftWallClearance, cachedLeftWallClearance, num53);
			smoothedRightWallClearance = Mathf.Lerp(smoothedRightWallClearance, cachedRightWallClearance, num53);
			float num54 = Mathf.Max(2f, smoothedLeftWallClearance - 2.5f);
			float num55 = Mathf.Max(2f, smoothedRightWallClearance - 2.5f);
			float num56 = aIState switch
			{
				ShadowStalkerAI.AIState.HuntingCharge => 0.5f, 
				ShadowStalkerAI.AIState.StalkingBlindSpot => 0.35f, 
				_ => 1f, 
			};
			if (num49 > 0f)
			{
				num56 = 1.55f;
			}
			float num57 = finFlapAmplitude * num56;
			float num58 = Mathf.Clamp01(1f - currentJawOpen);
			float num59 = Mathf.Clamp(currentJawOpen - 1f, 0f, 0.28f);
			bool flag = !isDead && (time < grabHoldThrashEndTime || aIState == ShadowStalkerAI.AIState.GrabbingPrey);
			float num60 = 0f;
			if (!isDead && time < attackLungeEndTime)
			{
				num60 = Mathf.Sin(Mathf.Clamp01((attackLungeEndTime - time) / attackLungeDuration) * (float)Math.PI) * 3.2f;
			}
			float num61 = Mathf.Tan(headLookYaw * ((float)Math.PI / 180f)) * 0.38f;
			float num62 = Mathf.Tan(headLookPitch * ((float)Math.PI / 180f)) * 0.46f;
			float num63 = Mathf.Sin(time * 0.41f + 0.7f) * 0.24f + Mathf.Sin(time * 0.23f + 2.1f) * 0.12f;
			float num64 = time * 0.37f;
			float num65 = (flag ? (Mathf.Sin(time * 7.8f) * 2.35f) : 0f);
			float num66 = (flag ? (Mathf.Cos(time * 9.6f) * 1.25f) : 0f);
			float num67 = (flag ? (Mathf.Sin(time * 8.4f) * 0.22f) : 0f);
			float num68 = (time - flinchStartTime) * 18f;
			float num69 = 2.6f * num36 * flinchSideSign;
			float num70 = tailBend * 0.45f;
			float num71 = pitchBend * 0.45f;
			float num72 = secondaryPhase * 0.72f - 0.5f;
			float num73 = waveSpatialFrequency * 1.72f;
			float num74 = waveSpatialFrequency * 2.65f;
			float num75 = waveSpatialFrequency * 0.58f;
			float num76 = waveSpatialFrequency * 1.3f;
			Vector3 zero = default(Vector3);
			Vector3 val11 = default(Vector3);
			for (int j = 0; j < 22; j++)
			{
				float num77 = SpineBoneZ[j];
				float num78 = BoneTailProgress[j];
				float num79 = BoneHermiteProg[j];
				float num80 = BoneTailPower[j];
				float num81 = BoneWaveEnvelope[j];
				Quaternion val9;
				if (j >= 2)
				{
					int num82 = j - 2;
					Vector3 val8 = spineLocalPos[num82];
					zero = new Vector3(val8.x, val8.y, val8.z - num77);
					val9 = spineLocalRot[num82];
				}
				else
				{
					zero = Vector3.zero;
					val9 = Quaternion.identity;
				}
				float num83 = accumulatedPhase + num77 * waveSpatialFrequency;
				float num84 = Mathf.Sin(num83);
				float num85 = Mathf.Sin(secondaryPhase + num77 * num73 + 0.55f) * 0.22f;
				float num86 = BoneWhipPower[j];
				float num87 = ((num86 > 0f) ? (Mathf.Sin(tertiaryPhase + num77 * num74 - 0.7f) * (0.28f * num86)) : 0f);
				float num88 = Mathf.Sin(num64 - num77 * 0.012f) * 0.08f;
				float num89 = ((num36 > 0f) ? (Mathf.Sin(num78 * 6.911504f + num68) * (num69 * num81)) : 0f);
				float num90 = (num84 + num85 + num87 + num88) * currentAmplitude * num81 + num70 * num80 + num89;
				float num91 = Mathf.Clamp(zero.x + num90, 0f - num54, num55);
				float num92 = 0f;
				float num93 = 0f;
				float num94 = BoneFlukeProg[j];
				if (num94 > 0f)
				{
					num92 = (0f - Mathf.Cos(num83) * waveSpatialFrequency * currentAmplitude * num81) * (1.28f * num94);
					num93 = Mathf.Sin(num83 + 1.1f) * (0.48f * num94 * num81);
				}
				float num95 = Mathf.Sin(num72 + num77 * num75) * (verticalSwellAmplitude * num81);
				float num96 = Mathf.Sin(tertiaryPhase + num77 * 0.02f + 1.2f) * (0.18f * num79);
				float num97 = zero.y + num71 * num80;
				float num98 = ((num49 > 0f) ? (BoneRoarArchFactor[j] * num49) : 0f);
				float num99 = num51 * BoneChestFactor[j];
				float num100 = ((num99 != 0f) ? (1f + Mathf.Clamp(num99 * 0.095f, -0.14f, 0.2f)) : 1f);
				float num101 = BoneThrashProg[j];
				float num102 = num65 * num101;
				float num103 = num66 * num101;
				float num104 = num67 * num101;
				float num105 = num60 * BoneLungeProg[j];
				float num106 = BoneHeadDistance[j];
				float num107 = num61 * num106;
				float num108 = num62 * num106;
				float num109 = num63 * BoneHeadWeight[j];
				float num110 = ((num77 < -10f) ? (Mathf.Sin(secondaryPhase + num77 * num76 + 0.65f) * (0.024f * num81)) : 0f);
				float num111 = bodyRoll * BoneTwistWeight[j] + Mathf.Cos(secondaryPhase + num77 * 0.018f) * (0.045f * num79) + num110 + num104 + currentDeathRoll;
				float num112 = num91 + num102 + num107 + num109;
				float num113 = num95 + num96 + num97 + num98 + num99 * 0.4f + num103 + num93 + num108;
				float num114 = num77 + zero.z + num92 + num105;
				Quaternion val12;
				if (Mathf.Abs(num111) > 0.0005f)
				{
					float num115 = num111 * 0.5f;
					Quaternion val10 = new Quaternion(0f, 0f, Mathf.Sin(num115), Mathf.Cos(num115));
					float num116 = Mathf.Cos(num111);
					float num117 = Mathf.Sin(num111);
					val11 = new Vector3(num112 * num116 - num113 * num117, num112 * num117 + num113 * num116, num114);
					val12 = val10 * val9;
				}
				else
				{
					val11 = new Vector3(num112, num113, num114);
					val12 = val9;
				}
				cachedSpineBonePos[j] = val11;
				cachedSpineBoneRot[j] = val12;
				cachedSpineBoneScaleX[j] = num100;
				Transform obj = rigBones[j];
				obj.localPosition = val11;
				obj.localRotation = val12;
				obj.localScale = new Vector3(num100, 1f, 1f);
			}
			float num118 = Mathf.Clamp(1f - smoothYawRate / 22f * 0.48f, 0.35f, 1.7f);
			float num119 = Mathf.Clamp(1f + smoothYawRate / 22f * 0.48f, 0.35f, 1.7f);
			Vector3 localScale = default(Vector3);
			for (int k = 0; k < 3; k++)
			{
				int num120 = FinSpineIdx0[k];
				int num121 = FinSpineIdx1[k];
				float num122 = FinSpineLerpT[k];
				Vector3 val13 = Vector3.Lerp(cachedSpineBonePos[num120], cachedSpineBonePos[num121], num122);
				Quaternion val14 = Quaternion.Slerp(cachedSpineBoneRot[num120], cachedSpineBoneRot[num121], num122);
				float num123 = Mathf.Lerp(cachedSpineBoneScaleX[num120], cachedSpineBoneScaleX[num121], num122);
				float num124 = (float)k * 0.5f;
				float num125;
				float num126;
				float num127;
				if (isDead)
				{
					num125 = -2.6f;
					num126 = -2.6f;
					num127 = 0f;
				}
				else
				{
					float num128 = finPhase + num124 * 2.15f;
					float num129 = Mathf.Sin(num128);
					float num130 = Mathf.Sin(num128 * 2f + 0.7f) * (0.22f * num56);
					float num131 = Mathf.Cos(num128) * (num124 - 0.45f) * 0.82f;
					float num132 = num130 + num131;
					num125 = num129 * num57 * num118 + num132;
					num126 = num129 * num57 * num119 + num132;
					num127 = Mathf.Sin(num128 - 0.45f) * 0.28f;
				}
				localScale = new Vector3(num123, 1f, 1f);
				float num133 = 16.5f * num123;
				Transform obj2 = rigBones[22 + k];
				Vector3 val15 = val14 * new Vector3(num133, num125, 0f);
				obj2.localPosition = new Vector3(val13.x + val15.x, val13.y + val15.y, val13.z + val15.z + num127);
				obj2.localRotation = val14;
				obj2.localScale = localScale;
				Transform obj3 = rigBones[25 + k];
				Vector3 val16 = val14 * new Vector3(0f - num133, num126, 0f);
				obj3.localPosition = new Vector3(val13.x + val16.x, val13.y + val16.y, val13.z + val16.z + num127);
				obj3.localRotation = val14;
				obj3.localScale = localScale;
			}
			if ((Object)(object)skinnedMeshRenderer != (Object)null)
			{
				float num134 = num58 * 100f;
				if (Mathf.Abs(num134 - lastAppliedJawCloseWeight) > 0.04f)
				{
					lastAppliedJawCloseWeight = num134;
					skinnedMeshRenderer.SetBlendShapeWeight(0, num134);
				}
				float num135 = num59 / 0.28f * 100f;
				if (Mathf.Abs(num135 - lastAppliedJawOpenWeight) > 0.04f)
				{
					lastAppliedJawOpenWeight = num135;
					skinnedMeshRenderer.SetBlendShapeWeight(1, num135);
				}
			}
			if (anyEyeOrbsVisible)
			{
				UpdateNightGreenEyeOrbPositions(time, flag, num49, num60, num61, num62);
			}
		}
	}

	private void UpdateSynchronizedSpineColliders()
	{
		int count = colliderBindings.Count;
		if (count == 0)
		{
			return;
		}
		float num = secondaryPhase * 0.72f - 0.5f;
		float num2 = waveSpatialFrequency * 0.58f;
		for (int i = 0; i < count; i++)
		{
			SpineColliderBinding spineColliderBinding = colliderBindings[i];
			if (!((Object)(object)spineColliderBinding.boneTransform == (Object)null))
			{
				float z = spineColliderBinding.baseLocalPos.z;
				EvaluateSpineAtLocalZ(z, out var spineOffset, out var spineRot);
				float num3 = ((z < 0f) ? Mathf.Clamp01((0f - z) / 106.4f) : 0f);
				float num4 = num3 * num3 * (3f - 2f * num3);
				float num5 = Mathf.Sin(accumulatedPhase + z * waveSpatialFrequency) * currentAmplitude * num4 + tailBend * Mathf.Pow(num3, 1.38f) * 0.45f;
				float num6 = Mathf.Sin(num + z * num2) * (verticalSwellAmplitude * num4);
				Vector3 val = spineRot * new Vector3(spineColliderBinding.baseLocalPos.x, spineColliderBinding.baseLocalPos.y, 0f);
				spineColliderBinding.boneTransform.localPosition = new Vector3(val.x + spineOffset.x + num5, val.y + spineOffset.y + num6, z + spineOffset.z + val.z);
				spineColliderBinding.boneTransform.localRotation = spineRot * spineColliderBinding.baseLocalRot;
			}
		}
	}

	private void UpdateNightGreenEyeOrbPositions(float now, bool isThrashing, float isRoaring, float lungeZ, float headYawFactor, float headPitchFactor)
	{
		int count = nightGreenEyeOrbTransforms.Count;
		if (count == 0)
		{
			return;
		}
		float num = Mathf.Clamp01(1f - currentJawOpen);
		float num2 = Mathf.Clamp(currentJawOpen - 1f, 0f, 0.28f);
		float num3 = (isThrashing ? (Mathf.Sin(now * 7.8f) * 2.35f) : 0f);
		float num4 = (isThrashing ? (Mathf.Cos(now * 9.6f) * 1.25f) : 0f);
		float num5 = Mathf.Sin(now * 0.41f + 0.7f) * 0.24f;
		for (int i = 0; i < count; i++)
		{
			Transform val = nightGreenEyeOrbTransforms[i];
			if (!((Object)(object)val == (Object)null))
			{
				Vector3 val2 = nightGreenEyeBaseOffsets[i];
				float z = val2.z;
				float num6 = Mathf.Clamp01((z - 0.5f) * 0.07407f);
				float num7 = num6 * num6 * (3f - 2f * num6);
				float num8 = (0f - num) * (1.8f * num7) + ((num2 > 0f) ? (num2 * 3.4f * num7) : 0f);
				float num9 = 0f;
				float num10 = 0f;
				if (isThrashing && z > -24f)
				{
					float num11 = Mathf.Clamp01((z + 24f) / 38f);
					num9 = num3 * num11;
					num10 = num4 * num11;
				}
				float num12 = 0f;
				if (isRoaring > 0f && z > -22f && z <= 14f)
				{
					num12 = Mathf.Clamp01((z + 22f) / 36f) * 2.8f * isRoaring;
				}
				float num13 = Mathf.Clamp01((z + 26f) / 40f);
				float num14 = Mathf.Max(0f, z + 26f);
				float num15 = headYawFactor * num14;
				float num16 = headPitchFactor * num14;
				float num17 = num5 * num13;
				val.localPosition = new Vector3(val2.x + num9 + num15 + num17, val2.y + num8 + num12 * 0.8f + num10 + num16, val2.z + lungeZ * 0.6f);
			}
		}
	}

	private void UpdateShadowAndNightEyeVisuals(float dt, float now, float distToCamera)
	{
		if ((Object)(object)ai == (Object)null)
		{
			ai = ((Component)this).GetComponent<ShadowStalkerAI>();
		}
		bool flag = (Object)(object)ai != (Object)null && ai.isVoidTitan;
		if (flag && !voidVisualsApplied)
		{
			ApplyVoidTitanVisualProfile();
		}
		else if ((Object)(object)instanceMaterial == (Object)null || (Object)(object)standardDiffuseTex == (Object)null || (Object)(object)shadowDarkTex == (Object)null || nightGreenEyeOrbRenderers.Count == 0)
		{
			EnsureVisualAssetsInitialized();
		}
		if ((Object)(object)instanceMaterial == (Object)null)
		{
			return;
		}
		if (!matPropsCached)
		{
			CacheInstanceMaterialProps();
		}
		float num = (flag ? (CreatureConfig.ShadowTransitionStartDist * 1.45f) : CreatureConfig.ShadowTransitionStartDist);
		float num2 = (flag ? (CreatureConfig.ShadowFullSilhouetteDist * 1.55f) : CreatureConfig.ShadowFullSilhouetteDist);
		float num3 = Mathf.Clamp01((distToCamera - num) / Mathf.Max(1f, num2 - num));
		currentShadowFactor = Mathf.MoveTowards(currentShadowFactor, num3, dt * 2.5f);
		bool flag2 = flag;
		float num4 = (flag ? 0.9f : 0f);
		if ((Object)(object)DayNightCycle.main != (Object)null)
		{
			float lightScalar = DayNightCycle.main.GetLightScalar();
			if (!DayNightCycle.main.IsDay() || lightScalar < 0.42f)
			{
				flag2 = true;
				num4 = Mathf.Max(num4, Mathf.Clamp01(1f - lightScalar / 0.42f));
			}
		}
		if (((Component)this).transform.position.y < CreatureConfig.NightDepthThreshold)
		{
			flag2 = true;
			float num5 = Mathf.Clamp01((0f - ((Component)this).transform.position.y - (0f - CreatureConfig.NightDepthThreshold)) / 120f);
			num4 = Mathf.Max(num4, Mathf.Max(0.65f, num5));
		}
		float num6 = ((!isDead && flag2 && currentShadowFactor > 0.15f) ? (currentShadowFactor * Mathf.Max(0.75f, num4)) : 0f);
		currentNightGreenEyeFactor = Mathf.MoveTowards(currentNightGreenEyeFactor, num6, dt * 2.2f);
		if (flag)
		{
			bool flag3 = !isDead && (Object)(object)ai != (Object)null && ai.IsVoidBlueEyesOnlyCloakActive;
			float num7 = (flag3 ? 1f : 0f);
			float num8 = (flag3 ? 1.65f : 3.6f);
			voidCloakBlend = Mathf.MoveTowards(voidCloakBlend, num7, dt * num8);
			bool flag4 = flag3 && voidCloakBlend >= 0.9f;
			if ((Object)(object)bodyRenderer != (Object)null && bodyRenderer.enabled == flag4)
			{
				bodyRenderer.enabled = !flag4;
			}
			float num9 = Mathf.Max(CreatureConfig.ShadowMaxVisibleDist * 1.8f, 360f);
			bool flag5 = (anyEyeOrbsVisible = !isDead && distToCamera <= num9 && (flag3 || currentNightGreenEyeFactor > 0.25f));
			for (int i = 0; i < nightGreenEyeOrbRenderers.Count; i++)
			{
				Renderer val = nightGreenEyeOrbRenderers[i];
				if ((Object)(object)val != (Object)null && val.enabled != flag5)
				{
					val.enabled = flag5;
				}
			}
			if (flag5 && now >= lastVoidOrbUpdateTime + 0.033f)
			{
				lastVoidOrbUpdateTime = now;
				float num10 = (((Object)(object)ai != (Object)null) ? ai.VoidStareProgress : 0f);
				float num11 = Mathf.Lerp(2f, 9f, num10);
				float num12 = Mathf.Lerp(0.06f, 0.16f, num10);
				float num13 = 1f + Mathf.Sin(now * num11) * num12;
				if ((Object)(object)voidEyeOrbMat != (Object)null && voidOrbPropsCached)
				{
					Color val2 = Color.Lerp(new Color(0.05f, 0.46f, 1f, 1f), new Color(0.24f, 0.78f, 1f, 1f), num10);
					float num14 = Mathf.Lerp(8.5f, 15f, num10) * num13;
					float num15 = Mathf.Lerp(10.5f, 18f, num10) * num13;
					voidEyeOrbMat.color = val2;
					if (voidOrbHasColor)
					{
						voidEyeOrbMat.SetColor(PropColor, val2);
					}
					if (voidOrbHasGlowColor)
					{
						voidEyeOrbMat.SetColor(PropGlowColor, val2);
					}
					if (voidOrbHasEmissionColor)
					{
						voidEyeOrbMat.SetColor(PropEmissionColor, val2 * Mathf.Lerp(5f, 8.5f, num10) * num13);
					}
					if (voidOrbHasGlowStrength)
					{
						voidEyeOrbMat.SetFloat(PropGlowStrength, num14);
					}
					if (voidOrbHasGlowStrengthNight)
					{
						voidEyeOrbMat.SetFloat(PropGlowStrengthNight, num15);
					}
				}
				float num16 = (flag3 ? Mathf.Lerp(1.22f, 1.42f, num10) : 1f);
				for (int j = 0; j < nightGreenEyeOrbTransforms.Count && j < EyeOrbBaseScales.Length; j++)
				{
					Transform val3 = nightGreenEyeOrbTransforms[j];
					if ((Object)(object)val3 != (Object)null)
					{
						float num17 = EyeOrbBaseScales[j] * num16;
						val3.localScale = new Vector3(num17 * 0.75f, num17 * 0.65f, num17 * 1.05f);
					}
				}
			}
			if (flag4)
			{
				return;
			}
			float num18 = Mathf.Max(currentShadowFactor, voidCloakBlend);
			if (Mathf.Abs(num18 - lastMatVoidCloak) < 0.004f && isDead == lastMatIsDead)
			{
				return;
			}
			lastMatVoidCloak = num18;
			lastMatIsDead = isDead;
			Color val4 = Color.Lerp(Color.white, new Color(0.006f, 0.014f, 0.036f, 1f), num18);
			instanceMaterial.color = val4;
			if (matHasColor)
			{
				instanceMaterial.SetColor(PropColor, val4);
			}
			if (matHasSpecInt)
			{
				instanceMaterial.SetFloat(PropSpecInt, Mathf.Lerp(0.72f, 0.01f, num18));
			}
			if ((Object)(object)standardDiffuseTex != (Object)null && (Object)(object)shadowDarkTex != (Object)null)
			{
				Texture val5 = (Texture)(object)((num18 > 0.72f) ? shadowDarkTex : standardDiffuseTex);
				if ((Object)(object)lastAppliedMainTex != (Object)(object)val5)
				{
					lastAppliedMainTex = val5;
					instanceMaterial.mainTexture = val5;
				}
			}
			if ((Object)(object)standardIllumTex != (Object)null && (Object)(object)lastAppliedIllumTex != (Object)(object)standardIllumTex)
			{
				lastAppliedIllumTex = (Texture)(object)standardIllumTex;
				if (matHasIllum)
				{
					instanceMaterial.SetTexture(PropIllum, (Texture)(object)standardIllumTex);
				}
				if (matHasEmissionMap)
				{
					instanceMaterial.SetTexture(PropEmissionMap, (Texture)(object)standardIllumTex);
				}
			}
			float num19 = (isDead ? 0.05f : Mathf.Clamp01(1f - num18 * 1.15f));
			Color val6 = Color.white * num19;
			if (matHasGlowColor)
			{
				instanceMaterial.SetColor(PropGlowColor, val6);
			}
			if (matHasEmissionColor)
			{
				instanceMaterial.SetColor(PropEmissionColor, val6);
			}
			if (matHasGlowStrength)
			{
				instanceMaterial.SetFloat(PropGlowStrength, 2f * num19);
			}
			if (matHasGlowStrengthNight)
			{
				instanceMaterial.SetFloat(PropGlowStrengthNight, 2.3f * num19);
			}
			return;
		}
		if ((Object)(object)bodyRenderer != (Object)null && !bodyRenderer.enabled)
		{
			bodyRenderer.enabled = true;
		}
		bool flag6 = (anyEyeOrbsVisible = !isDead && currentNightGreenEyeFactor > 0.2f && distToCamera <= CreatureConfig.ShadowMaxVisibleDist);
		for (int k = 0; k < nightGreenEyeOrbRenderers.Count; k++)
		{
			Renderer val7 = nightGreenEyeOrbRenderers[k];
			if ((Object)(object)val7 != (Object)null && val7.enabled != flag6)
			{
				val7.enabled = flag6;
			}
		}
		bool flag7 = currentNightGreenEyeFactor > 0.25f && (Object)(object)greenEyesIllumTex != (Object)null;
		if (Mathf.Abs(currentShadowFactor - lastMatShadow) < 0.004f && Mathf.Abs(currentNightGreenEyeFactor - lastMatNightEye) < 0.004f && flag7 == lastMatNightMode && isDead == lastMatIsDead)
		{
			return;
		}
		lastMatShadow = currentShadowFactor;
		lastMatNightEye = currentNightGreenEyeFactor;
		lastMatNightMode = flag7;
		lastMatIsDead = isDead;
		Color val8 = Color.Lerp(Color.white, new Color(0.025f, 0.032f, 0.045f, 1f), currentShadowFactor);
		instanceMaterial.color = val8;
		if (matHasColor)
		{
			instanceMaterial.SetColor(PropColor, val8);
		}
		if (matHasSpecInt)
		{
			instanceMaterial.SetFloat(PropSpecInt, Mathf.Lerp(0.85f, 0.02f, currentShadowFactor));
		}
		if ((Object)(object)standardDiffuseTex != (Object)null && (Object)(object)shadowDarkTex != (Object)null)
		{
			Texture val9 = (Texture)(object)((currentShadowFactor > 0.72f) ? shadowDarkTex : standardDiffuseTex);
			if ((Object)(object)lastAppliedMainTex != (Object)(object)val9)
			{
				lastAppliedMainTex = val9;
				instanceMaterial.mainTexture = val9;
			}
		}
		if (flag7)
		{
			if ((Object)(object)lastAppliedIllumTex != (Object)(object)greenEyesIllumTex)
			{
				lastAppliedIllumTex = (Texture)(object)greenEyesIllumTex;
				if (matHasIllum)
				{
					instanceMaterial.SetTexture(PropIllum, (Texture)(object)greenEyesIllumTex);
				}
				if (matHasEmissionMap)
				{
					instanceMaterial.SetTexture(PropEmissionMap, (Texture)(object)greenEyesIllumTex);
				}
			}
			Color val10 = new Color(0.1f, 1f, 0.28f, 1f) * currentNightGreenEyeFactor;
			if (matHasGlowColor)
			{
				instanceMaterial.SetColor(PropGlowColor, val10);
			}
			if (matHasEmissionColor)
			{
				instanceMaterial.SetColor(PropEmissionColor, val10 * 2.5f);
			}
			if (matHasGlowStrength)
			{
				instanceMaterial.SetFloat(PropGlowStrength, 3.4f * currentNightGreenEyeFactor);
			}
			if (matHasGlowStrengthNight)
			{
				instanceMaterial.SetFloat(PropGlowStrengthNight, 4.2f * currentNightGreenEyeFactor);
			}
			return;
		}
		if ((Object)(object)standardIllumTex != (Object)null && (Object)(object)lastAppliedIllumTex != (Object)(object)standardIllumTex)
		{
			lastAppliedIllumTex = (Texture)(object)standardIllumTex;
			if (matHasIllum)
			{
				instanceMaterial.SetTexture(PropIllum, (Texture)(object)standardIllumTex);
			}
			if (matHasEmissionMap)
			{
				instanceMaterial.SetTexture(PropEmissionMap, (Texture)(object)standardIllumTex);
			}
		}
		float num20 = (isDead ? 0.05f : Mathf.Clamp01(1f - currentShadowFactor * 1.15f));
		Color val11 = new Color(1f, 0.45f, 0.1f, 1f) * num20;
		if (matHasGlowColor)
		{
			instanceMaterial.SetColor(PropGlowColor, val11);
		}
		if (matHasEmissionColor)
		{
			instanceMaterial.SetColor(PropEmissionColor, val11);
		}
		if (matHasGlowStrength)
		{
			instanceMaterial.SetFloat(PropGlowStrength, 1.8f * num20);
		}
		if (matHasGlowStrengthNight)
		{
			instanceMaterial.SetFloat(PropGlowStrengthNight, 2f * num20);
		}
	}

	private void OnDestroy()
	{
		if ((Object)(object)instanceMaterial != (Object)null)
		{
			Object.Destroy((Object)(object)instanceMaterial);
			instanceMaterial = null;
		}
		if ((Object)(object)voidEyeOrbMat != (Object)null)
		{
			Object.Destroy((Object)(object)voidEyeOrbMat);
			voidEyeOrbMat = null;
		}
	}

	private static float WrapPhase(float phase)
	{
		return Mathf.Repeat(phase, (float)Math.PI * 2000f);
	}
}
