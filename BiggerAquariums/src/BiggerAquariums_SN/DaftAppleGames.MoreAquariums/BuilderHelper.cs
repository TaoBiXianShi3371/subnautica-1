using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace DaftAppleGames.MoreAquariums;

public class BuilderHelper : MonoBehaviour
{
	[SerializeField]
	private GameObject prefab;

	[SerializeField]
	private List<OrientedBounds> bounds;

	[SerializeField]
	private List<Collider> colliders;

	[SerializeField]
	private List<Renderer> renderers;

	[SerializeField]
	private GameObject ghostModel;

	[SerializeField]
	private bool isPlacing;

	[SerializeField]
	private List<GameObject> obstacles;

	[SerializeField]
	private List<GameObject> overlappingColliders;

	private static readonly FieldInfo PrefabField = AccessTools.Field(typeof(Builder), "prefab");
	private static readonly FieldInfo BoundsField = AccessTools.Field(typeof(Builder), "bounds");
	private static readonly FieldInfo CollidersField = AccessTools.Field(typeof(Builder), "sCollidersList");
	private static readonly FieldInfo RenderersField = AccessTools.Field(typeof(Builder), "sRenderers");
	private static readonly FieldInfo GhostModelField = AccessTools.Field(typeof(Builder), "ghostModel");
	private static readonly FieldInfo PlacePositionField = AccessTools.Field(typeof(Builder), "placePosition");
	private static readonly FieldInfo PlaceRotationField = AccessTools.Field(typeof(Builder), "placeRotation");
	private static readonly FieldInfo PlaceLayerMaskField = AccessTools.Field(typeof(Builder), "placeLayerMask");
	private static readonly MethodInfo CheckAsSubModuleMethod =
		AccessTools.Method(typeof(Builder), "CheckAsSubModule", new[] { typeof(Collider).MakeByRefType() });

	private static T GetStatic<T>(FieldInfo field, T fallback) where T : class
	{
		return field != null ? field.GetValue(null) as T : fallback;
	}

	private static Vector3 GetPlacePosition()
	{
		return PlacePositionField != null ? (Vector3)PlacePositionField.GetValue(null) : Vector3.zero;
	}

	private static Quaternion GetPlaceRotation()
	{
		return PlaceRotationField != null ? (Quaternion)PlaceRotationField.GetValue(null) : Quaternion.identity;
	}

	private static LayerMask GetPlaceLayerMask()
	{
		return PlaceLayerMaskField != null ? (LayerMask)PlaceLayerMaskField.GetValue(null) : default(LayerMask);
	}

	private void Refresh()
	{
		prefab = GetStatic(PrefabField, (GameObject)null);
		bounds = GetStatic(BoundsField, (List<OrientedBounds>)null);
		colliders = GetStatic(CollidersField, (List<Collider>)null);
		renderers = GetStatic(RenderersField, (List<Renderer>)null);
		ghostModel = GetStatic(GhostModelField, (GameObject)null);
		isPlacing = Builder.isPlacing;
	}

	private void RefreshBlockers()
	{
		obstacles = new List<GameObject>();
		overlappingColliders = new List<GameObject>();
		Vector3 position = GetPlacePosition();
		Quaternion rotation = GetPlaceRotation();
		List<OrientedBounds> localBounds = GetStatic(BoundsField, new List<OrientedBounds>());
		Builder.GetObstacles(position, rotation, localBounds, null, obstacles);
		Collider hitCollider = null;
		if (CheckAsSubModuleMethod != null)
		{
			object[] args = new object[] { null };
			CheckAsSubModuleMethod.Invoke(null, args);
			hitCollider = args[0] as Collider;
		}
		Builder.CheckSpace(position, rotation, localBounds, GetPlaceLayerMask().value, hitCollider, overlappingColliders);
	}
}
