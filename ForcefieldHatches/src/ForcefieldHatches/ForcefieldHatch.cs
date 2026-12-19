using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Rendering;

namespace ForcefieldHatches;

public class ForcefieldHatch : MonoBehaviour
{
	private sealed class CutResult
	{
		public Mesh Mesh;

		public Vector3 Dir;

		public Vector3 RingCentre;

		public float FrontH;

		public float RingRadius;
	}

	private enum Crossing
	{
		Side,
		ToTank,
		ToRoom
	}

	private bool tankPassage;

	private Vector3 tankCenter;

	private WaterPark tank;

	private float nextTankProbe;

	internal static readonly List<ForcefieldHatch> All = new List<ForcefieldHatch>();

	private static readonly MethodInfo GetExitPositionMethod = AccessTools.Method(typeof(UseableDiveHatch), "GetExitPosition");

	private static float nextAllowedTransition;

	private static Mesh discMesh;

	private UseableDiveHatch hatch;

	private SubRoot subRoot;

	private Transform pieceRoot;

	private bool ready;

	private Vector3 setupInside;

	private Vector3 setupAxis;

	private float axisLength;

	private float outerDoorT;

	private float innerDoorT;

	private bool hasInnerHit;

	private float outerRadius;

	private float innerRadius;

	private readonly List<MeshRenderer> fieldRenderers = new List<MeshRenderer>();

	private bool physical;

	private bool disabledHatchClick;

	private GameObject customModel;

	private readonly List<Renderer> hiddenForCustom = new List<Renderer>();

	private bool customReplacesHatch;

	private bool fittedPassage;

	private bool steppedLanding;

	private CustomHatchModel.Mount mount;

	private bool reportedBlockedEntry;

	private float customBore;

	private Vector3 lineDir;

	private Vector3 innerPlane;

	private Vector3 outerPlane;

	private readonly List<Collider> disabledColliders = new List<Collider>();

	private GameObject tunnelFrame;

	private static readonly Dictionary<Mesh, CutResult> CutCache = new Dictionary<Mesh, CutResult>();

	private readonly List<KeyValuePair<SkinnedMeshRenderer, Mesh>> cutSkins = new List<KeyValuePair<SkinnedMeshRenderer, Mesh>>();

	private static ForcefieldHatch crossingOwner;

	private Player traveller;

	private Crossing crossing;

	private Vector3 startPose;

	private Vector3 endPose;

	private Vector3 sideRim;

	private float startedAt;

	private WaterPark startPark;

	private bool warnedTank;

	private bool landPassage;

	private bool SideMount => mount == CustomHatchModel.Mount.Side;

	private bool SetupContainment()
	{
		CustomHatchModel.FindHullTemplate(this);
		customModel = ContainmentHatch.Attach(hatch, hiddenForCustom, out var center);
		if (customModel == null)
		{
			return false;
		}
		ContainmentHatch.ApplyInteriorLighting(customModel, subRoot);
		tankCenter = base.transform.TransformPoint(center);
		lineDir = base.transform.right;
		outerPlane = tankCenter + lineDir * 0.23f;
		innerPlane = tankCenter - lineDir * 0.29f;
		outerRadius = 0.748f;
		innerRadius = 0.7956f;
		CreateField(outerPlane, lineDir, outerRadius, "ForcefieldHatch_TankRoom");
		if (Plugin.InnerForcefield.Value)
		{
			CreateField(innerPlane, -lineDir, innerRadius, "ForcefieldHatch_TankWater");
		}
		DisableDoorColliders(hatch.GetComponentsInChildren<Collider>(includeInactive: true));
		if (Plugin.CustomModelCollider.Value)
		{
			customModel.AddComponent<MeshCollider>().sharedMesh = CustomHatchModel.Mesh;
		}
		tunnelFrame = new GameObject("ForcefieldHatch_TankTargets");
		tunnelFrame.transform.SetParent(base.transform, worldPositionStays: false);
		tunnelFrame.transform.rotation = Quaternion.LookRotation(lineDir, Vector3.up);
		AddBuilderTarget(outerPlane, "ForcefieldHatch_BuilderTarget_Room", 0.69f);
		AddBuilderTarget(innerPlane, "ForcefieldHatch_BuilderTarget_Tank", 0.69f);
		if (hatch.enabled)
		{
			hatch.enabled = false;
			disabledHatchClick = true;
		}
		tankPassage = true;
		return true;
	}

	private WaterPark ResolveTank(Vector3 point)
	{
		if (tank != null && tank.IsPointInside(point))
		{
			return tank;
		}
		if (Time.time < nextTankProbe || base.transform.parent == null)
		{
			return null;
		}
		nextTankProbe = Time.time + 0.5f;
		WaterParkGeometry[] componentsInChildren = base.transform.parent.GetComponentsInChildren<WaterParkGeometry>(includeInactive: false);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			WaterPark module = componentsInChildren[i].GetModule();
			if (module != null && module.IsPointInside(point))
			{
				return tank = module;
			}
		}
		return null;
	}

	private void UpdateContainment(Player player)
	{
		if (player.currentSub != subRoot)
		{
			return;
		}
		Vector3 vector = player.transform.position - tankCenter;
		float num = Vector3.Dot(vector, lineDir);
		bool flag = player.currentWaterPark != null;
		float num2 = (flag ? (0f - num) : num);
		if (num2 < 0.15f || num2 > 0.86f || (vector - lineDir * num).sqrMagnitude > 0.3136f)
		{
			return;
		}
		PlayerController playerController = player.playerController;
		Vector3 axis = (flag ? lineDir : (-lineDir));
		if (!FittedPassage.WalkingOut(playerController, axis, 0.55f))
		{
			return;
		}
		Vector3 vector2 = tankCenter - lineDir * 0.74f;
		Vector3 vector3 = vector2 + SwimOffset(playerController);
		WaterPark waterPark = ResolveTank(vector3);
		if (waterPark == null)
		{
			return;
		}
		if (flag)
		{
			if (!(player.currentWaterPark != waterPark))
			{
				float expectedFloor = hatch.insideSpawn.transform.position.y - playerController.standheight;
				Vector3 vector4 = tankCenter + lineDir * 0.79f;
				if (FittedPassage.TryStand(playerController, vector4, expectedFloor, stepped: false, out var target) || FittedPassage.TryStand(playerController, vector4 + lineDir * 0.25f, expectedFloor, stepped: false, out target))
				{
					BeginCrossing(player, Crossing.ToRoom, target);
				}
			}
			return;
		}
		float height = playerController.swimheight - playerController.cameraOffset;
		if (!FittedPassage.Fits(vector2, height, playerController.controllerRadius))
		{
			vector2 -= lineDir * 0.28f;
			vector3 = vector2 + SwimOffset(playerController);
			if (!waterPark.IsPointInside(vector3) || !FittedPassage.Fits(vector2, height, playerController.controllerRadius))
			{
				return;
			}
		}
		BeginCrossing(player, Crossing.ToTank, vector3);
	}

	private void ApplyCustomModel(ref Vector3 fieldCentre, ref Vector3 fieldNormal, ref float fieldRadius)
	{
		int layer;
		Material material = FindHatchTemplate(out layer);
		if (material == null)
		{
			Plugin.Log.LogWarning("Custom hatch: no hatch material to copy; keeping the game's model.");
			return;
		}
		CustomHatchModel.FindHullTemplate(this);
		if (!AttachCustomVisual(CustomHatchModel.GetMaterials(material), layer))
		{
			return;
		}
		if (Plugin.CustomReplaceDome.Value)
		{
			customReplacesHatch = true;
			if (mount != 0)
			{
				fieldNormal = customModel.transform.right;
				Vector3 position = customModel.transform.position;
				fieldCentre = position + fieldNormal * Vector3.Dot(fieldCentre - position, fieldNormal);
			}
			customBore = CustomHatchModel.SmallestOpening(customModel.transform, fieldCentre, fieldNormal);
		}
		if (CustomHatchModel.FitField(customModel.transform, fieldCentre, fieldNormal, out var centre, out var radius))
		{
			fieldCentre = centre;
			fieldRadius = radius;
		}
	}

	private Material FindHatchTemplate(out int layer)
	{
		layer = base.gameObject.layer;
		SkinnedMeshRenderer[] componentsInChildren = hatch.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
		{
			if (skinnedMeshRenderer.sharedMaterial != null && skinnedMeshRenderer.sharedMaterial.shader != null && skinnedMeshRenderer.sharedMaterial.shader.name.Contains("MarmosetUBER") && !skinnedMeshRenderer.sharedMaterial.IsKeywordEnabled("FX_BUILDING"))
			{
				layer = skinnedMeshRenderer.gameObject.layer;
				return skinnedMeshRenderer.sharedMaterial;
			}
		}
		return null;
	}

	private bool AttachCustomVisual(Material[] mats, int layer)
	{
		if (mats == null)
		{
			return false;
		}
		Transform transform = base.transform.Find("ForcefieldHatch_CustomModel");
		customModel = ((transform != null) ? transform.gameObject : CustomHatchModel.Attach(pieceRoot, base.transform, layer, mats));
		if (customModel == null)
		{
			return false;
		}
		mount = CustomHatchModel.Align(customModel.transform, base.transform);
		MeshRenderer component = customModel.GetComponent<MeshRenderer>();
		component.sharedMaterials = mats;
		CustomHatchModel.MatchHullLighting(pieceRoot, component);
		SkinnedMeshRenderer[] componentsInChildren = hatch.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
		foreach (SkinnedMeshRenderer skinnedMeshRenderer in componentsInChildren)
		{
			if (skinnedMeshRenderer.enabled)
			{
				skinnedMeshRenderer.enabled = false;
				hiddenForCustom.Add(skinnedMeshRenderer);
			}
		}
		if (Plugin.CustomReplaceDome.Value)
		{
			List<string> list = new List<string>();
			string[] array = (Plugin.CustomHideParts.Value ?? "").Split(',');
			foreach (string text in array)
			{
				if (text.Trim().Length > 0)
				{
					list.Add(text.Trim());
				}
			}
			Renderer[] componentsInChildren2 = hatch.GetComponentsInChildren<Renderer>(includeInactive: true);
			foreach (Renderer renderer in componentsInChildren2)
			{
				if (!renderer.enabled || renderer.gameObject == customModel)
				{
					continue;
				}
				foreach (string item in list)
				{
					if (renderer.name.StartsWith(item))
					{
						renderer.enabled = false;
						hiddenForCustom.Add(renderer);
						break;
					}
				}
			}
		}
		return true;
	}

	private void AddBuilderTarget(Vector3 position, string name, float halfSize)
	{
		GameObject obj = new GameObject(name);
		obj.layer = LayerID.Useable;
		obj.transform.SetParent(tunnelFrame.transform, worldPositionStays: true);
		obj.transform.position = position;
		obj.transform.rotation = tunnelFrame.transform.rotation;
		BoxCollider boxCollider = obj.AddComponent<BoxCollider>();
		boxCollider.isTrigger = true;
		Vector3 lossyScale = obj.transform.lossyScale;
		boxCollider.size = new Vector3(2f * halfSize / Mathf.Max(lossyScale.x, 0.0001f), 2f * halfSize / Mathf.Max(lossyScale.y, 0.0001f), 0.05f / Mathf.Max(lossyScale.z, 0.0001f));
	}

	private bool OpenTunnel()
	{
		float num = Vector3.Dot(outerPlane - innerPlane, lineDir);
		if (num < 0.2f)
		{
			return false;
		}
		Vector3[] array = new Vector3[7];
		for (int i = 0; i < 7; i++)
		{
			array[i] = innerPlane + lineDir * (num * (float)i / 6f);
		}
		int layer = base.gameObject.layer;
		Collider[] componentsInChildren = pieceRoot.GetComponentsInChildren<Collider>(includeInactive: false);
		foreach (Collider collider in componentsInChildren)
		{
			if (collider == null || !collider.enabled || collider.isTrigger || collider.name.ToLowerInvariant().Contains("blockvehicle") || (!(collider is BoxCollider) && !(collider is SphereCollider) && !(collider is CapsuleCollider) && !(collider is MeshCollider { convex: not false })))
			{
				continue;
			}
			Vector3[] array2 = array;
			foreach (Vector3 vector in array2)
			{
				if ((collider.ClosestPoint(vector) - vector).sqrMagnitude < 0.0001f)
				{
					collider.enabled = false;
					disabledColliders.Add(collider);
					layer = collider.gameObject.layer;
					break;
				}
			}
		}
		if (disabledColliders.Count == 0)
		{
			return false;
		}
		float num2 = Plugin.HoleRadius.Value;
		if (customReplacesHatch && customBore > num2 + 0.05f)
		{
			num2 = customBore - 0.05f;
		}
		if (SideMount)
		{
			num2 = 0.5f;
		}
		float num3 = (SideMount ? 0.9f : Mathf.Max(Plugin.TunnelHalfSize.Value, num2 + 0.1f));
		float z = num + (SideMount ? 0.08f : 0.3f);
		Vector3 upwards = ((Mathf.Abs(Vector3.Dot(lineDir, Vector3.up)) > 0.9f) ? Vector3.forward : Vector3.up);
		tunnelFrame = new GameObject("ForcefieldHatch_TunnelFrame");
		tunnelFrame.layer = layer;
		tunnelFrame.transform.SetParent(base.transform, worldPositionStays: true);
		tunnelFrame.transform.position = innerPlane + lineDir * (num * 0.5f);
		tunnelFrame.transform.rotation = Quaternion.LookRotation(lineDir, upwards);
		tunnelFrame.transform.localScale = Vector3.one;
		Vector3 lossyScale = tunnelFrame.transform.lossyScale;
		Vector3 inv = new Vector3(1f / Mathf.Max(lossyScale.x, 0.0001f), 1f / Mathf.Max(lossyScale.y, 0.0001f), 1f / Mathf.Max(lossyScale.z, 0.0001f));
		if (!customReplacesHatch || SideMount)
		{
			float num4 = num3 - num2;
			AddBox(new Vector3(0f, (num2 + num3) * 0.5f, 0f), new Vector3(2f * num3, num4, z));
			AddBox(new Vector3(0f, (0f - (num2 + num3)) * 0.5f, 0f), new Vector3(2f * num3, num4, z));
			AddBox(new Vector3((0f - (num2 + num3)) * 0.5f, 0f, 0f), new Vector3(num4, 2f * num2, z));
			AddBox(new Vector3((num2 + num3) * 0.5f, 0f, 0f), new Vector3(num4, 2f * num2, z));
		}
		AddBuilderTarget(innerPlane, "ForcefieldHatch_BuilderTarget_Inner", num2);
		AddBuilderTarget(outerPlane, "ForcefieldHatch_BuilderTarget_Outer", num2);
		return true;
		void AddBox(Vector3 centre, Vector3 size)
		{
			BoxCollider boxCollider = tunnelFrame.AddComponent<BoxCollider>();
			boxCollider.center = Vector3.Scale(centre, inv);
			boxCollider.size = Vector3.Scale(size, inv);
		}
	}

	private void Awake()
	{
		hatch = GetComponent<UseableDiveHatch>();
	}

	private IEnumerator Start()
	{
		if (!Plugin.Enabled.Value || hatch == null)
		{
			yield break;
		}
		yield return null;
		if (!IsEligible())
		{
			UnityEngine.Object.Destroy(this);
			yield break;
		}
		if (!Plugin.ApplyToAllHatches.Value)
		{
			float giveUp = Time.realtimeSinceStartup + 120f;
			while (!ForcefieldRegistry.Loaded && WaitScreen.IsWaiting && Time.realtimeSinceStartup < giveUp)
			{
				yield return null;
			}
			if (this == null || hatch == null)
			{
				yield break;
			}
			if (!ForcefieldRegistry.IsForcefield(hatch))
			{
				UnityEngine.Object.Destroy(this);
				yield break;
			}
		}
		Setup();
	}

	private bool IsEligible()
	{
		if (hatch == null || hatch.insideSpawn == null || hatch.outsideExit == null)
		{
			return false;
		}
		if (hatch.isForEscapePod || hatch.enterOnly)
		{
			return false;
		}
		if (base.name.ToLowerInvariant().Contains("ladder"))
		{
			return false;
		}
		if (base.transform.parent != null && base.transform.parent.name.StartsWith("BaseMoonpool"))
		{
			return false;
		}
		Base componentInParent = GetComponentInParent<Base>();
		if (componentInParent == null || componentInParent.isGhost)
		{
			return false;
		}
		subRoot = GetComponentInParent<SubRoot>();
		return subRoot != null;
	}

	private Transform FindPieceRoot()
	{
		Transform parent = base.transform;
		while (parent.parent != null && parent.parent.GetComponent<BaseCell>() == null)
		{
			parent = parent.parent;
		}
		if (!(parent.parent != null))
		{
			if (!(base.transform.parent != null))
			{
				return base.transform;
			}
			return base.transform.parent;
		}
		return parent;
	}

	private void Setup()
	{
		pieceRoot = FindPieceRoot();
		steppedLanding = pieceRoot.name.StartsWith("BaseObservatoryHatch", StringComparison.Ordinal);
		Vector3 position = hatch.insideSpawn.transform.position;
		Vector3 position2 = hatch.outsideExit.transform.position;
		Vector3 vector = position2 - position;
		axisLength = vector.magnitude;
		if (axisLength < 0.1f)
		{
			Plugin.Log.LogWarning("Hatch '" + GetPath(base.transform) + "' has overlapping spawn points; skipping.");
			UnityEngine.Object.Destroy(this);
			return;
		}
		vector /= axisLength;
		setupInside = position;
		setupAxis = vector;
		if (hatch.isForWaterPark)
		{
			if (SetupContainment())
			{
				CompleteSetup();
				return;
			}
			Plugin.Log.LogWarning("Unsupported containment hatch " + hatch.name + ". Keeping the native door.");
			UnityEngine.Object.Destroy(this);
			return;
		}
		BaseSurfaceModel baseSurfaceModel = LandEntrance.Surface(hatch);
		if (baseSurfaceModel != null)
		{
			if (SetupLand(baseSurfaceModel))
			{
				CompleteSetup();
				return;
			}
			Plugin.Log.LogWarning("Land entrance unavailable. Keeping the original door and stairs.");
			UnityEngine.Object.Destroy(this);
			return;
		}
		Collider[] componentsInChildren = pieceRoot.GetComponentsInChildren<Collider>(includeInactive: false);
		if (!RaycastSet(componentsInChildren, new Ray(position2, -vector), axisLength, out var best))
		{
			Plugin.Log.LogWarning("Hatch '" + GetPath(base.transform) + "': no door surface between spawn points; skipping.");
			UnityEngine.Object.Destroy(this);
			return;
		}
		outerDoorT = axisLength - best.distance;
		hasInnerHit = RaycastSet(componentsInChildren, new Ray(position, vector), axisLength, out var best2);
		innerDoorT = (hasInnerHit ? Mathf.Min(best2.distance, outerDoorT) : 0f);
		outerRadius = (innerRadius = Plugin.ForcefieldRadius.Value);
		Vector3 fieldCentre = position + vector * (outerDoorT + Plugin.ForcefieldOffset.Value);
		Vector3 fieldNormal = vector;
		if (Plugin.HideDoorMeshes.Value && TryCutDoor(out var centre, out var normal, out var radius))
		{
			fieldNormal = normal;
			fieldCentre = centre;
			outerRadius = Mathf.Clamp(radius * Plugin.RadiusScale.Value, 0.3f, 1.5f);
		}
		Vector3 vector2 = fieldCentre;
		if (Plugin.CustomModelEnabled.Value && CustomHatchModel.Available)
		{
			ApplyCustomModel(ref fieldCentre, ref fieldNormal, ref outerRadius);
		}
		CreateField(fieldCentre, fieldNormal, outerRadius, "ForcefieldHatch_Outer");
		if (Plugin.InnerForcefield.Value && hasInnerHit && innerDoorT < outerDoorT - 0.05f)
		{
			Vector3 vector3 = position + vector * innerDoorT;
			Vector3 vector4 = fieldCentre + fieldNormal * Vector3.Dot(vector3 - fieldCentre, fieldNormal) + fieldNormal * Plugin.InnerFieldInset.Value;
			Vector3 vector5 = vector4;
			float radius2 = Plugin.InnerFieldRadius.Value;
			Vector3 centre2;
			float radius3;
			if (SideMount)
			{
				vector5 = base.transform.position + fieldNormal * (1.11f + Plugin.CustomInnerOffset.Value);
				radius2 = 0.54f + Plugin.CustomFieldOverlap.Value;
				sideRim = customModel.transform.TransformPoint(Vector3.right * CustomHatchModel.Mesh.bounds.max.x);
			}
			else if (customReplacesHatch && CustomHatchModel.FitInner(customModel.transform, fieldCentre, fieldNormal, out centre2, out radius3))
			{
				vector5 = centre2;
				radius2 = radius3;
			}
			CreateField(vector5, -fieldNormal, radius2, "ForcefieldHatch_Inner");
			lineDir = fieldNormal;
			innerPlane = (customReplacesHatch ? vector5 : vector4);
			outerPlane = vector2;
			if (Plugin.PhysicalPassage.Value)
			{
				physical = OpenTunnel();
			}
			fittedPassage = physical && customReplacesHatch && customBore > 0f && Mathf.Abs(lineDir.y) < 0.05f;
			if (customModel != null && Plugin.CustomModelCollider.Value)
			{
				customModel.AddComponent<MeshCollider>().sharedMesh = CustomHatchModel.Mesh;
			}
			DisableClick();
		}
		CompleteSetup();
	}

	private void DisableClick()
	{
		if (Plugin.DisableHatchClick.Value && hatch.enabled)
		{
			hatch.enabled = false;
			disabledHatchClick = true;
		}
	}

	private void CompleteSetup()
	{
		ApplyMaterial(ForcefieldMaterial.Material);
		if (ForcefieldMaterial.Material == null)
		{
			ForcefieldMaterial.Ready += ApplyMaterial;
			ForcefieldMaterial.EnsureLoading();
		}
		All.Add(this);
		ready = true;
	}

	internal static void CollectAddedColliders(List<Collider> into)
	{
		foreach (ForcefieldHatch item in All)
		{
			if (!(item == null))
			{
				if (item.tunnelFrame != null)
				{
					into.AddRange(item.tunnelFrame.GetComponentsInChildren<Collider>(includeInactive: false));
				}
				if (item.customModel != null)
				{
					into.AddRange(item.customModel.GetComponents<Collider>());
				}
			}
		}
	}

	private static bool RaycastSet(Collider[] colliders, Ray ray, float maxDistance, out RaycastHit best)
	{
		best = default(RaycastHit);
		bool result = false;
		float num = float.MaxValue;
		foreach (Collider collider in colliders)
		{
			if (!(collider == null) && !collider.isTrigger && collider.enabled && collider.Raycast(ray, out var hitInfo, maxDistance) && hitInfo.distance < num)
			{
				num = hitInfo.distance;
				best = hitInfo;
				result = true;
			}
		}
		return result;
	}

	private static Vector3 CardinalLocal(Transform t, Vector3 worldDir)
	{
		Vector3 vector = t.InverseTransformDirection(worldDir);
		Vector3 vector2 = new Vector3(Mathf.Abs(vector.x), Mathf.Abs(vector.y), Mathf.Abs(vector.z));
		if (vector2.x >= vector2.y && vector2.x >= vector2.z)
		{
			return new Vector3(Mathf.Sign(vector.x), 0f, 0f);
		}
		if (vector2.y >= vector2.z)
		{
			return new Vector3(0f, Mathf.Sign(vector.y), 0f);
		}
		return new Vector3(0f, 0f, Mathf.Sign(vector.z));
	}

	private bool TryCutDoor(out Vector3 centre, out Vector3 normal, out float radius)
	{
		centre = (normal = Vector3.zero);
		radius = 0f;
		SkinnedMeshRenderer[] componentsInChildren = hatch.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true);
		SkinnedMeshRenderer skinnedMeshRenderer = null;
		SkinnedMeshRenderer[] array = componentsInChildren;
		foreach (SkinnedMeshRenderer skinnedMeshRenderer2 in array)
		{
			if (skinnedMeshRenderer2.sharedMesh != null && skinnedMeshRenderer2.enabled && skinnedMeshRenderer2.gameObject.activeInHierarchy && (skinnedMeshRenderer == null || skinnedMeshRenderer2.sharedMesh.vertexCount > skinnedMeshRenderer.sharedMesh.vertexCount))
			{
				skinnedMeshRenderer = skinnedMeshRenderer2;
			}
		}
		if (skinnedMeshRenderer == null)
		{
			return false;
		}
		CutResult cutResult = null;
		CutResult cutResult2 = null;
		Transform transform = null;
		array = componentsInChildren;
		foreach (SkinnedMeshRenderer skinnedMeshRenderer3 in array)
		{
			if (skinnedMeshRenderer3.sharedMesh == null)
			{
				continue;
			}
			Mesh sharedMesh = skinnedMeshRenderer3.sharedMesh;
			if (!CutCache.TryGetValue(sharedMesh, out var value))
			{
				value = Cut(skinnedMeshRenderer3, CardinalLocal(skinnedMeshRenderer3.transform, setupAxis));
				CutCache[sharedMesh] = value;
			}
			if (value != null)
			{
				skinnedMeshRenderer3.sharedMesh = value.Mesh;
				cutSkins.Add(new KeyValuePair<SkinnedMeshRenderer, Mesh>(skinnedMeshRenderer3, sharedMesh));
				if (skinnedMeshRenderer3 == skinnedMeshRenderer)
				{
					cutResult = value;
				}
				if (cutResult2 == null || value.Mesh.vertexCount > cutResult2.Mesh.vertexCount)
				{
					cutResult2 = value;
					transform = skinnedMeshRenderer3.transform;
				}
			}
		}
		Transform transform2 = skinnedMeshRenderer.transform;
		if (cutResult == null)
		{
			if (cutResult2 == null || cutResult2.Mesh.subMeshCount != skinnedMeshRenderer.sharedMesh.subMeshCount)
			{
				return false;
			}
			cutSkins.Add(new KeyValuePair<SkinnedMeshRenderer, Mesh>(skinnedMeshRenderer, skinnedMeshRenderer.sharedMesh));
			skinnedMeshRenderer.sharedMesh = cutResult2.Mesh;
			cutResult = cutResult2;
			transform2 = transform;
		}
		Vector3 position = cutResult.RingCentre + cutResult.Dir * (cutResult.FrontH - Plugin.FieldInset.Value);
		centre = transform2.TransformPoint(position);
		normal = transform2.TransformDirection(cutResult.Dir).normalized;
		Vector3 lossyScale = transform2.lossyScale;
		radius = cutResult.RingRadius * ((Mathf.Abs(lossyScale.x) + Mathf.Abs(lossyScale.y) + Mathf.Abs(lossyScale.z)) / 3f);
		return true;
	}

	private static void FitRing(List<Vector3> pts, Vector3 dir, out Vector3 centre, out float radius, out int kept)
	{
		Vector3 normalized = Vector3.Cross(dir, (Mathf.Abs(dir.y) < 0.9f) ? Vector3.up : Vector3.right).normalized;
		Vector3 vector = Vector3.Cross(dir, normalized);
		List<Vector2> list = new List<Vector2>(pts.Count);
		foreach (Vector3 pt in pts)
		{
			list.Add(new Vector2(Vector3.Dot(pt, normalized), Vector3.Dot(pt, vector)));
		}
		if (!SolveCircle(list, out var centre2, out var radius2))
		{
			centre2 = Vector2.zero;
			foreach (Vector2 item in list)
			{
				centre2 += item;
			}
			centre2 /= (float)list.Count;
		}
		float value = Plugin.RingSectorTolerance.Value;
		float num = 0f;
		kept = 0;
		for (int i = 0; i < 2; i++)
		{
			Vector2[] array = new Vector2[24];
			float[] array2 = new float[24];
			for (int j = 0; j < 24; j++)
			{
				array2[j] = -1f;
			}
			foreach (Vector2 item2 in list)
			{
				Vector2 vector2 = item2 - centre2;
				int num2 = Mathf.Clamp((int)((Mathf.Atan2(vector2.y, vector2.x) + (float)Math.PI) / ((float)Math.PI * 2f) * 24f), 0, 23);
				float magnitude = vector2.magnitude;
				if (magnitude > array2[num2])
				{
					array2[num2] = magnitude;
					array[num2] = item2;
				}
			}
			List<float> list2 = new List<float>();
			for (int k = 0; k < 24; k++)
			{
				if (array2[k] > 0f)
				{
					list2.Add(array2[k]);
				}
			}
			if (list2.Count == 0)
			{
				break;
			}
			list2.Sort();
			float num3 = list2[list2.Count / 2];
			List<Vector2> list3 = new List<Vector2>();
			for (int l = 0; l < 24; l++)
			{
				if (array2[l] > 0f && Mathf.Abs(array2[l] - num3) <= value)
				{
					list3.Add(array[l]);
				}
			}
			if (list3.Count >= 6 && SolveCircle(list3, out var centre3, out radius2))
			{
				centre2 = centre3;
			}
			num = 0f;
			foreach (Vector2 item3 in list3)
			{
				num = Mathf.Max(num, (item3 - centre2).magnitude);
			}
			kept = list3.Count;
		}
		centre = normalized * centre2.x + vector * centre2.y;
		radius = num;
	}

	private static bool SolveCircle(List<Vector2> pts, out Vector2 centre, out float radius)
	{
		centre = Vector2.zero;
		radius = 0f;
		if (pts.Count < 3)
		{
			return false;
		}
		double num = 0.0;
		double num2 = 0.0;
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = 0.0;
		double num6 = 0.0;
		double num7 = 0.0;
		double num8 = 0.0;
		foreach (Vector2 pt in pts)
		{
			double num9 = pt.x;
			double num10 = pt.y;
			double num11 = num9 * num9 + num10 * num10;
			num += num9;
			num2 += num10;
			num3 += num9 * num9;
			num4 += num10 * num10;
			num5 += num9 * num10;
			num6 += num11;
			num7 += num9 * num11;
			num8 += num10 * num11;
		}
		double num12 = pts.Count;
		double num13 = num3;
		double num14 = num5;
		double num15 = num;
		double num16 = num4;
		double num17 = num2;
		double num18 = num12;
		double num19 = 0.0 - num7;
		double num20 = 0.0 - num8;
		double num21 = 0.0 - num6;
		double num22 = num13 * (num16 * num18 - num17 * num17) - num14 * (num14 * num18 - num17 * num15) + num15 * (num14 * num17 - num16 * num15);
		if (Math.Abs(num22) < 1E-12)
		{
			return false;
		}
		double num23 = (num19 * (num16 * num18 - num17 * num17) - num14 * (num20 * num18 - num17 * num21) + num15 * (num20 * num17 - num16 * num21)) / num22;
		double num24 = (num13 * (num20 * num18 - num17 * num21) - num19 * (num14 * num18 - num17 * num15) + num15 * (num14 * num21 - num20 * num15)) / num22;
		double num25 = (num13 * (num16 * num21 - num20 * num17) - num14 * (num14 * num21 - num20 * num15) + num19 * (num14 * num17 - num16 * num15)) / num22;
		double num26 = (0.0 - num23) / 2.0;
		double num27 = (0.0 - num24) / 2.0;
		double num28 = num26 * num26 + num27 * num27 - num25;
		if (num28 <= 0.0)
		{
			return false;
		}
		centre = new Vector2((float)num26, (float)num27);
		radius = (float)Math.Sqrt(num28);
		return true;
	}

	private static float Radial(Vector3 p, Vector3 dir, Vector3 centre)
	{
		return (p - dir * Vector3.Dot(p, dir) - centre).magnitude;
	}

	private static bool InRing(Vector3 p, Vector3 dir, Vector3 centre, float frontH, float depth, float radius)
	{
		float num = Vector3.Dot(p, dir);
		if (num > frontH - depth)
		{
			return (p - dir * num - centre).magnitude < radius;
		}
		return false;
	}

	private static CutResult Cut(SkinnedMeshRenderer skin, Vector3 dir)
	{
		Mesh sharedMesh = skin.sharedMesh;
		Mesh mesh = new Mesh();
		bool flag = false;
		try
		{
			skin.BakeMesh(mesh);
			flag = mesh.vertexCount == sharedMesh.vertexCount && mesh.subMeshCount == sharedMesh.subMeshCount && mesh.GetIndexCount(0) != 0;
		}
		catch (Exception)
		{
		}
		Mesh mesh2;
		if (sharedMesh.isReadable)
		{
			mesh2 = UnityEngine.Object.Instantiate(sharedMesh);
		}
		else
		{
			if (!flag)
			{
				Plugin.Log.LogWarning("Hatch door mesh '" + sharedMesh.name + "' is not readable and could not be baked; skipping cut.");
				UnityEngine.Object.Destroy(mesh);
				return null;
			}
			mesh2 = mesh;
			mesh = null;
		}
		Vector3[] array = ((flag && mesh != null) ? mesh.vertices : mesh2.vertices);
		if (mesh != null)
		{
			UnityEngine.Object.Destroy(mesh);
		}
		if (array.Length != mesh2.vertexCount)
		{
			array = mesh2.vertices;
		}
		float num = float.MinValue;
		Vector3[] array2 = array;
		foreach (Vector3 lhs in array2)
		{
			num = Mathf.Max(num, Vector3.Dot(lhs, dir));
		}
		float value = Plugin.RingFrontSlice.Value;
		List<Vector3> list = new List<Vector3>();
		array2 = array;
		foreach (Vector3 vector in array2)
		{
			float num2 = Vector3.Dot(vector, dir);
			if (num2 > num - value)
			{
				list.Add(vector - dir * num2);
			}
		}
		if (list.Count == 0)
		{
			UnityEngine.Object.Destroy(mesh2);
			return null;
		}
		FitRing(list, dir, out var centre, out var radius, out _);
		float num3 = radius + Plugin.RingCutMargin.Value;
		float value2 = Plugin.RingCutDepth.Value;
		Mesh mesh3 = mesh2;
		mesh3.name = sharedMesh.name + "_forcefieldCut";
		int subMeshCount = mesh2.subMeshCount;
		int[][] array3 = new int[subMeshCount][];
		for (int j = 0; j < subMeshCount; j++)
		{
			array3[j] = mesh2.GetTriangles(j);
		}
		int[] array4 = new int[array.Length];
		Dictionary<Vector3Int, int> dictionary = new Dictionary<Vector3Int, int>();
		for (int k = 0; k < array.Length; k++)
		{
			Vector3Int key = new Vector3Int(Mathf.RoundToInt(array[k].x * 1000f), Mathf.RoundToInt(array[k].y * 1000f), Mathf.RoundToInt(array[k].z * 1000f));
			if (!dictionary.TryGetValue(key, out var value3))
			{
				value3 = (dictionary[key] = dictionary.Count);
			}
			array4[k] = value3;
		}
		int[] parent = new int[dictionary.Count];
		for (int l = 0; l < parent.Length; l++)
		{
			parent[l] = l;
		}
		int[][] array5 = array3;
		foreach (int[] array6 in array5)
		{
			for (int m = 0; m + 2 < array6.Length; m += 3)
			{
				Union(array4[array6[m]], array4[array6[m + 1]]);
				Union(array4[array6[m]], array4[array6[m + 2]]);
			}
		}
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		Dictionary<int, int> dictionary3 = new Dictionary<int, int>();
		Dictionary<int, float> dictionary4 = new Dictionary<int, float>();
		array5 = array3;
		foreach (int[] array7 in array5)
		{
			for (int n = 0; n + 2 < array7.Length; n += 3)
			{
				int key2 = Find(array4[array7[n]]);
				Vector3 vector2 = array[array7[n]];
				Vector3 vector3 = array[array7[n + 1]];
				Vector3 vector4 = array[array7[n + 2]];
				dictionary2[key2] = (dictionary2.TryGetValue(key2, out var value4) ? value4 : 0) + 1;
				if (InRing((vector2 + vector3 + vector4) / 3f, dir, centre, num, value2, num3))
				{
					dictionary3[key2] = (dictionary3.TryGetValue(key2, out var value5) ? value5 : 0) + 1;
				}
				float b2 = Mathf.Max(Radial(vector2, dir, centre), Mathf.Max(Radial(vector3, dir, centre), Radial(vector4, dir, centre)));
				dictionary4[key2] = Mathf.Max(dictionary4.TryGetValue(key2, out var value6) ? value6 : 0f, b2);
			}
		}
		bool value7 = Plugin.RemoveRing.Value;
		float num4 = (value7 ? Plugin.IslandFraction.Value : 0.95f);
		HashSet<int> hashSet = new HashSet<int>();
		float a2 = 0f;
		foreach (KeyValuePair<int, int> item in dictionary2)
		{
			int value8;
			int num5 = (dictionary3.TryGetValue(item.Key, out value8) ? value8 : 0);
			if (num5 > 0 && (float)num5 >= (float)item.Value * num4)
			{
				hashSet.Add(item.Key);
				a2 = Mathf.Max(a2, dictionary4[item.Key]);
			}
		}
		int num6 = 0;
		for (int num7 = 0; num7 < subMeshCount; num7++)
		{
			int[] array8 = array3[num7];
			List<int> list2 = new List<int>(array8.Length);
			int num8 = 0;
			for (int num9 = 0; num9 + 2 < array8.Length; num9 += 3)
			{
				Vector3 vector5 = array[array8[num9]];
				Vector3 vector6 = array[array8[num9 + 1]];
				Vector3 vector7 = array[array8[num9 + 2]];
				if (hashSet.Contains(Find(array4[array8[num9]])) || (value7 && InRing((vector5 + vector6 + vector7) / 3f, dir, centre, num, value2, num3)))
				{
					num8++;
					continue;
				}
				list2.Add(array8[num9]);
				list2.Add(array8[num9 + 1]);
				list2.Add(array8[num9 + 2]);
			}
			mesh3.SetTriangles(list2, num7);
			num6 += num8;
		}
		float num10 = Mathf.Max(num3, Mathf.Min(a2, num3 + 0.25f));
		if (num6 == 0)
		{
			UnityEngine.Object.Destroy(mesh3);
			return null;
		}
		return new CutResult
		{
			Mesh = mesh3,
			Dir = dir,
			RingCentre = centre,
			FrontH = num,
			RingRadius = num10
		};
		int Find(int x)
		{
			while (parent[x] != x)
			{
				parent[x] = parent[parent[x]];
				x = parent[x];
			}
			return x;
		}
		void Union(int a1, int b1)
		{
			a1 = Find(a1);
			b1 = Find(b1);
			if (a1 != b1)
			{
				parent[a1] = b1;
			}
		}
	}

	private void CreateField(Vector3 position, Vector3 facing, float radius, string name)
	{
		GameObject obj = new GameObject(name);
		obj.layer = base.gameObject.layer;
		obj.transform.SetParent(base.transform, worldPositionStays: false);
		obj.transform.position = position;
		obj.transform.rotation = Quaternion.LookRotation(facing);
		Vector3 lossyScale = base.transform.lossyScale;
		obj.transform.localScale = ((lossyScale.x > 0.0001f && lossyScale.y > 0.0001f && lossyScale.z > 0.0001f) ? new Vector3(radius / lossyScale.x, radius / lossyScale.y, radius / lossyScale.z) : (Vector3.one * radius));
		obj.AddComponent<MeshFilter>().sharedMesh = GetDiscMesh();
		MeshRenderer meshRenderer = obj.AddComponent<MeshRenderer>();
		meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
		meshRenderer.receiveShadows = false;
		fieldRenderers.Add(meshRenderer);
	}

	private void ApplyMaterial(Material m)
	{
		if (m == null || this == null)
		{
			return;
		}
		foreach (MeshRenderer fieldRenderer in fieldRenderers)
		{
			if (fieldRenderer != null)
			{
				fieldRenderer.sharedMaterial = m;
			}
		}
	}

	private void Update()
	{
		if (crossingOwner != null)
		{
			if (crossingOwner == this)
			{
				AdvanceCrossing();
			}
		}
		else
		{
			if (!ready || !Plugin.Enabled.Value || hatch == null || (!hatch.enabled && !disabledHatchClick) || (!tankPassage && !landPassage && Time.time < nextAllowedTransition && (!fittedPassage || !Plugin.WalkOut.Value)))
			{
				return;
			}
			Player main = Player.main;
			if (main == null || !main.IsAlive() || main.GetMode() != 0 || PlayerCinematicController.cinematicModeCount > 0 || main.GetVehicle() != null)
			{
				return;
			}
			if (tankPassage)
			{
				UpdateContainment(main);
				return;
			}
			if (landPassage)
			{
				UpdateLand(main);
				return;
			}
			if (physical)
			{
				UpdatePhysical(main);
				return;
			}
			Vector3 position = hatch.insideSpawn.transform.position;
			Vector3 vector = hatch.outsideExit.transform.position - position;
			float magnitude = vector.magnitude;
			if (magnitude < 0.1f)
			{
				return;
			}
			vector /= magnitude;
			Vector3 vector2 = main.transform.position - position;
			float num = Vector3.Dot(vector2, vector);
			if (num < -3f || num > magnitude + 3f || (vector2 - vector * num).magnitude > Plugin.TriggerRadius.Value)
			{
				return;
			}
			Vector3 moveDirection = GameInput.GetMoveDirection();
			if (moveDirection.sqrMagnitude < 0.01f || MainCameraControl.main == null)
			{
				return;
			}
			float num2 = Vector3.Dot((MainCameraControl.main.transform.rotation * moveDirection).normalized, vector);
			if (main.currentSub == subRoot && main.currentWaterPark == null)
			{
				if (num2 > 0.35f && num >= innerDoorT - Plugin.ExitReach.Value && num <= outerDoorT)
				{
					PassOut(main, vector);
				}
			}
			else if (!main.IsInsideWalkable() && main.currentWaterPark == null && num2 < -0.35f && num <= outerDoorT + Plugin.EnterReach.Value && num >= innerDoorT)
			{
				PassIn(main);
			}
		}
	}

	private void UpdatePhysical(Player player)
	{
		Vector3 vector = player.transform.position - innerPlane;
		float num = 0f - Vector3.Dot(vector, lineDir);
		if (num < -4f || num > 4f)
		{
			return;
		}
		float magnitude = (vector + lineDir * num).magnitude;
		if (player.currentSub == subRoot && player.currentWaterPark == null)
		{
			bool flag = customReplacesHatch && Plugin.WalkOut.Value;
			if (flag)
			{
				if (SideMount && fittedPassage)
				{
					TrySideExit(player, num, vector);
					return;
				}
				float num2 = (fittedPassage ? FittedPassage.ExitDepth : Plugin.WalkOutTrigger.Value);
				if (num < -1.5f || num > num2 || magnitude > Plugin.ExitStandRadius.Value)
				{
					return;
				}
				if (fittedPassage)
				{
					if ((!(num > 0f) || FittedPassage.WalkingOut(player.playerController, lineDir)) && FittedPassage.TryWalkOut(player, hatch, lineDir, innerPlane - lineDir * num, customBore))
					{
						nextAllowedTransition = Time.time + Plugin.Cooldown.Value;
						if (hatch.secureInventory)
						{
							Inventory.Get().SecureItems(verbose: true);
						}
					}
					return;
				}
			}
			else if (num < -0.2f || num > Plugin.ExitReach.Value || magnitude > Plugin.ExitStandRadius.Value)
			{
				return;
			}
			Vector3 moveDirection = GameInput.GetMoveDirection();
			if (moveDirection.sqrMagnitude < 0.01f || MainCameraControl.main == null || Vector3.Dot((MainCameraControl.main.transform.rotation * moveDirection).normalized, lineDir) <= 0.35f)
			{
				return;
			}
			if (flag)
			{
				nextAllowedTransition = Time.time + Plugin.Cooldown.Value;
				EnterExitHelper.Exit(hatch.transform, player, isForEscapePod: false, isForWaterPark: false);
				if (hatch.secureInventory)
				{
					Inventory.Get().SecureItems(verbose: true);
				}
				if (player.rigidBody != null && !player.rigidBody.isKinematic)
				{
					player.rigidBody.velocity = lineDir * 2f;
				}
				return;
			}
			nextAllowedTransition = Time.time + Plugin.Cooldown.Value;
			Vector3 position = innerPlane + lineDir * Plugin.ExitStartDepth.Value;
			EnterExitHelper.Exit(hatch.transform, player, isForEscapePod: false, isForWaterPark: false);
			player.SetPosition(position);
			player.playerController.ForceControllerSize();
			player.SetPosition(position);
			if (hatch.secureInventory)
			{
				Inventory.Get().SecureItems(verbose: true);
			}
			if (player.rigidBody != null && !player.rigidBody.isKinematic)
			{
				player.rigidBody.velocity = lineDir * 1.5f;
			}
		}
		else
		{
			if (player.IsInsideWalkable() || !(player.currentWaterPark == null) || num <= 0f || num >= (SideMount ? 1f : 2f))
			{
				return;
			}
			if (fittedPassage)
			{
				PlayerController playerController = player.playerController;
				float num3 = FittedPassage.EntryDepth(playerController);
				if (num < num3 || magnitude > customBore + playerController.controllerRadius)
				{
					return;
				}
				if (!FittedPassage.TryEnter(player, hatch, subRoot, lineDir, innerPlane - lineDir * num, steppedLanding))
				{
					FittedPassage.HoldOutsideEntry(player, lineDir, num - num3);
					if (!reportedBlockedEntry)
					{
						reportedBlockedEntry = true;
						Plugin.Log.LogWarning($"Hatch at {innerPlane}: no clear standing position. " + $"Depth {num:F2}, lateral {magnitude:F2}, height {playerController.standheight - playerController.cameraOffset:F2}, radius {playerController.controllerRadius:F2}.");
					}
					return;
				}
			}
			else
			{
				if (num <= Plugin.EnterDepth.Value || magnitude >= Plugin.HoleRadius.Value + 0.5f)
				{
					return;
				}
				EnterExitHelper.Enter(hatch.gameObject, player, isForEscapePod: false, setCurrentSubForced: true);
				if (customReplacesHatch && Plugin.InstantStand.Value)
				{
					player.playerController.ForceControllerSize();
				}
			}
			nextAllowedTransition = Time.time + Plugin.Cooldown.Value;
			FinishEntry(hatch);
		}
	}

	private static void FinishEntry(UseableDiveHatch hatch)
	{
		if (hatch.secureInventory)
		{
			Inventory.Get().SecureItems(verbose: true);
		}
		if (!string.IsNullOrEmpty(hatch.enterCustomGoalText) && (!hatch.customGoalWithLootOnly || Inventory.main.GetTotalItemCount() > 0))
		{
			GoalManager.main.OnCustomGoalEvent(hatch.enterCustomGoalText);
		}
	}

	private void PassIn(Player player)
	{
		nextAllowedTransition = Time.time + Plugin.Cooldown.Value;
		player.SetPosition(hatch.insideSpawn.transform.position);
		EnterExitHelper.Enter(hatch.gameObject, player, isForEscapePod: false, setCurrentSubForced: true);
		FinishEntry(hatch);
	}

	private void PassOut(Player player, Vector3 axis)
	{
		nextAllowedTransition = Time.time + Plugin.Cooldown.Value;
		Vector3 position = hatch.outsideExit.transform.position;
		if (GetExitPositionMethod != null)
		{
			object[] array = new object[1];
			if (!(bool)GetExitPositionMethod.Invoke(hatch, array))
			{
				return;
			}
			position = (Vector3)array[0];
		}
		player.SetPosition(position);
		EnterExitHelper.Exit(hatch.transform, player, isForEscapePod: false, isForWaterPark: false);
		if (hatch.secureInventory)
		{
			Inventory.Get().SecureItems(verbose: true);
		}
		if (player.rigidBody != null && !player.rigidBody.isKinematic)
		{
			player.rigidBody.velocity = axis * 1.5f;
		}
	}

	private void OnDestroy()
	{
		ForcefieldMaterial.Ready -= ApplyMaterial;
		All.Remove(this);
		foreach (KeyValuePair<SkinnedMeshRenderer, Mesh> cutSkin in cutSkins)
		{
			if (cutSkin.Key != null)
			{
				cutSkin.Key.sharedMesh = cutSkin.Value;
			}
		}
		foreach (Collider disabledCollider in disabledColliders)
		{
			if (disabledCollider != null)
			{
				disabledCollider.enabled = true;
			}
		}
		if (tunnelFrame != null)
		{
			UnityEngine.Object.Destroy(tunnelFrame);
		}
		if (disabledHatchClick && hatch != null)
		{
			hatch.enabled = true;
		}
		foreach (Renderer item in hiddenForCustom)
		{
			if (item != null)
			{
				item.enabled = true;
			}
		}
		if (customModel != null)
		{
			UnityEngine.Object.Destroy(customModel);
		}
	}

	private static Mesh GetDiscMesh()
	{
		if (discMesh != null)
		{
			return discMesh;
		}
		Vector3[] array = new Vector3[98];
		Vector2[] array2 = new Vector2[array.Length];
		Vector3[] array3 = new Vector3[array.Length];
		Color[] array4 = new Color[array.Length];
		int[] array5 = new int[288];
		for (int i = 0; i < 2; i++)
		{
			int num = i * 49;
			Vector3 vector = ((i == 0) ? Vector3.forward : Vector3.back);
			array[num] = Vector3.zero;
			array2[num] = new Vector2(0.5f, 0.5f);
			array3[num] = vector;
			array4[num] = Color.white;
			for (int j = 0; j < 48; j++)
			{
				float f = (float)j / 48f * (float)Math.PI * 2f;
				Vector3 vector2 = (array[num + 1 + j] = new Vector3(Mathf.Cos(f), Mathf.Sin(f), 0f));
				array2[num + 1 + j] = new Vector2(vector2.x * 0.5f + 0.5f, vector2.y * 0.5f + 0.5f);
				array3[num + 1 + j] = vector;
				array4[num + 1 + j] = Color.white;
				int num2 = (j + 1) % 48;
				int num3 = (i * 48 + j) * 3;
				if (i == 0)
				{
					array5[num3] = num;
					array5[num3 + 1] = num + 1 + num2;
					array5[num3 + 2] = num + 1 + j;
				}
				else
				{
					array5[num3] = num;
					array5[num3 + 1] = num + 1 + j;
					array5[num3 + 2] = num + 1 + num2;
				}
			}
		}
		discMesh = new Mesh
		{
			name = "ForcefieldHatchDisc",
			vertices = array,
			uv = array2,
			normals = array3,
			colors = array4,
			triangles = array5
		};
		discMesh.RecalculateBounds();
		discMesh.RecalculateTangents();
		return discMesh;
	}

	private static string GetPath(Transform t)
	{
		StringBuilder stringBuilder = new StringBuilder(t.name);
		Transform parent = t.parent;
		while (parent != null)
		{
			stringBuilder.Insert(0, parent.name + "/");
			parent = parent.parent;
		}
		return stringBuilder.ToString();
	}

	private static Vector3 SwimOffset(PlayerController pc)
	{
		return Vector3.up * ((pc.swimheight - pc.cameraOffset) * 0.5f + pc.cameraOffset);
	}

	private void TrySideExit(Player player, float depth, Vector3 rel)
	{
		PlayerController playerController = player.playerController;
		if (!(depth < -0.15f) && !(depth > 0.64f) && !(Mathf.Abs(rel.y) > 0.85f) && !(Mathf.Abs(Vector3.Dot(rel, Vector3.Cross(lineDir, Vector3.up))) > 0.46f) && FittedPassage.WalkingOut(playerController, lineDir, 0.55f))
		{
			Vector3 from = innerPlane - lineDir * depth;
			Vector3 vector = sideRim + lineDir * (playerController.controllerRadius + 0.06f);
			if (FittedPassage.ClearSwimLane(playerController, from, vector, customBore))
			{
				BeginCrossing(player, Crossing.Side, vector + SwimOffset(playerController));
			}
		}
	}

	private void BeginCrossing(Player player, Crossing kind, Vector3 target)
	{
		if (crossingOwner != null || !player.playerController.enabled)
		{
			return;
		}
		traveller = player;
		startPose = player.transform.position;
		startPark = player.currentWaterPark;
		endPose = target;
		crossing = kind;
		startedAt = Time.time;
		crossingOwner = this;
		try
		{
			player.playerController.SetEnabled(enabled: false);
		}
		catch
		{
			EndCrossing(complete: false);
			throw;
		}
	}

	internal static Vector3 CrossingPose(Vector3 start, Vector3 end, Vector3 axis, float t, bool side)
	{
		Vector3 vector = end - axis * Vector3.Dot(end - start, axis);
		float t2 = Mathf.SmoothStep(0f, 1f, t / (side ? 0.34f : 0.62f));
		float num = (side ? 0.16f : 0.04f);
		float num2 = Mathf.SmoothStep(0f, 1f, (t - num) / (1f - num));
		return Vector3.Lerp(start, vector, t2) + (end - vector) * num2;
	}

	private void AdvanceCrossing()
	{
		Player player = traveller;
		if (player == null || !ready || !Plugin.Enabled.Value || hatch == null || !player.IsAlive() || player.GetMode() != 0 || player.GetVehicle() != null || PlayerCinematicController.cinematicModeCount > 0 || player.currentSub != subRoot || (tankPassage && tank == null))
		{
			EndCrossing(complete: false);
			return;
		}
		float num = ((crossing == Crossing.Side) ? 0.43f : 0.32f);
		float num2 = (Time.time - startedAt) / num;
		if (num2 >= 1f)
		{
			EndCrossing(complete: true);
		}
		else
		{
			player.SetPosition(CrossingPose(startPose, endPose, lineDir, num2, crossing == Crossing.Side));
		}
	}

	private void EndCrossing(bool complete)
	{
		if (crossingOwner != this)
		{
			return;
		}
		Player player = traveller;
		crossingOwner = null;
		traveller = null;
		if (player == null || player.playerController == null)
		{
			return;
		}
		PlayerController playerController = player.playerController;
		if (!player.IsAlive() || player.GetMode() != 0 || player.GetVehicle() != null || PlayerCinematicController.cinematicModeCount > 0)
		{
			return;
		}
		bool flag = false;
		try
		{
			float num = ((crossing == Crossing.ToRoom) ? playerController.standheight : playerController.swimheight) - playerController.cameraOffset;
			Vector3 center = endPose - Vector3.up * (num * 0.5f + playerController.cameraOffset);
			if (complete && player.currentSub == subRoot && FittedPassage.Fits(center, num, playerController.controllerRadius))
			{
				player.SetPosition(endPose);
				if (crossing == Crossing.ToRoom)
				{
					EnterExitHelper.Enter(hatch.gameObject, player, isForEscapePod: false, setCurrentSubForced: true);
				}
				else
				{
					EnterExitHelper.Exit(hatch.transform, player, isForEscapePod: false, crossing == Crossing.ToTank);
				}
				flag = crossing != Crossing.ToTank || (tank != null && player.currentWaterPark == tank);
				if (!flag && !warnedTank)
				{
					warnedTank = true;
					Plugin.Log.LogWarning("Containment lookup changed while crossing. Returned to the room.");
				}
			}
		}
		finally
		{
			try
			{
				if (!flag && player.currentSub == subRoot)
				{
					player.currentWaterPark = startPark;
					player.SetPosition(startPose);
				}
				playerController.ForceControllerSize();
				if (flag || player.currentSub == subRoot)
				{
					player.SetPosition(flag ? endPose : startPose);
				}
			}
			finally
			{
				playerController.SetEnabled(enabled: true);
				startPark = null;
			}
		}
		if (flag)
		{
			if (crossing == Crossing.ToRoom)
			{
				FinishEntry(hatch);
			}
			else if (hatch.secureInventory)
			{
				Inventory.Get().SecureItems(verbose: true);
			}
			if (crossing == Crossing.Side)
			{
				playerController.velocity = lineDir * 2f;
				playerController.activeController.SetVelocity(playerController.velocity);
			}
		}
	}

	private void OnDisable()
	{
		if (crossingOwner == this)
		{
			EndCrossing(complete: false);
		}
	}

	private bool SetupLand(BaseSurfaceModel surface)
	{
		Transform transform = surface.aboveWaterModel.transform;
		Transform transform2 = surface.transform.Find("collisions/Cube");
		if (transform2 == null)
		{
			return false;
		}
		CustomHatchModel.FindHullTemplate(this);
		customModel = LandEntrance.Attach(hatch, surface, hiddenForCustom, out var bulkhead);
		if (customModel == null)
		{
			return false;
		}
		CustomHatchModel.MatchHullLighting(pieceRoot, customModel.GetComponent<MeshRenderer>());
		lineDir = transform.forward;
		CustomHatchModel.FitInner(customModel.transform, transform.position, lineDir, out innerPlane, out innerRadius);
		CustomHatchModel.FitField(customModel.transform, transform.position, lineDir, out outerPlane, out outerRadius);
		innerDoorT = Vector3.Dot(innerPlane - setupInside, setupAxis);
		outerDoorT = Vector3.Dot(outerPlane - setupInside, setupAxis);
		hasInnerHit = true;
		CreateField(outerPlane, lineDir, outerRadius, "ForcefieldHatch_Outer");
		if (Plugin.InnerForcefield.Value)
		{
			CreateField(innerPlane, -lineDir, innerRadius, "ForcefieldHatch_Inner");
		}
		DisableDoorColliders(bulkhead.GetComponentsInChildren<Collider>(includeInactive: true));
		DisableDoorColliders(transform2.GetComponents<Collider>());
		DisableDoorColliders(hatch.GetComponents<Collider>());
		customModel.AddComponent<MeshCollider>().sharedMesh = LandHatchMesh.Collision(Plugin.CustomModelCollider.Value);
		tunnelFrame = new GameObject("ForcefieldHatch_LandTargets");
		tunnelFrame.transform.SetParent(base.transform, worldPositionStays: false);
		tunnelFrame.transform.rotation = Quaternion.LookRotation(lineDir, Vector3.up);
		AddBuilderTarget(innerPlane, "ForcefieldHatch_BuilderTarget_Inner", 1f);
		AddBuilderTarget(outerPlane, "ForcefieldHatch_BuilderTarget_Outer", 1f);
		DisableClick();
		landPassage = true;
		return true;
	}

	private void DisableDoorColliders(Collider[] colliders)
	{
		foreach (Collider collider in colliders)
		{
			if (collider.enabled)
			{
				disabledColliders.Add(collider);
				collider.enabled = false;
			}
		}
	}

	private void UpdateLand(Player player)
	{
		if (player.currentWaterPark != null)
		{
			return;
		}
		Vector3 lhs = player.transform.position - innerPlane;
		float num = Vector3.Dot(lhs, lineDir);
		if (num < -1.5f || num > 2f || lhs.y < -0.45f || lhs.y > 1.12f || Mathf.Abs(Vector3.Dot(lhs, Vector3.Cross(lineDir, Vector3.up))) > 0.86f)
		{
			return;
		}
		if (player.currentSub == subRoot)
		{
			if (!(num < 0.09f))
			{
				EnterExitHelper.Exit(hatch.transform, player, isForEscapePod: false, isForWaterPark: false);
				if (hatch.secureInventory)
				{
					Inventory.Get().SecureItems(verbose: true);
				}
			}
		}
		else if (num <= -0.09f && !player.IsInsideWalkable())
		{
			EnterExitHelper.Enter(hatch.gameObject, player, isForEscapePod: false, setCurrentSubForced: true);
			FinishEntry(hatch);
		}
	}
}
