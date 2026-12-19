using System;
using UnityEngine;

namespace ForcefieldHatches;

internal static class ObservatoryBuildTarget
{
	private const string TargetName = "ForcefieldHatch_Construction";

	private static Mesh hull;

	internal static void Ensure(Transform model)
	{
		Transform transform = model.Find("ForcefieldHatch_Construction");
		if (transform != null)
		{
			transform.GetComponent<MeshCollider>().enabled = true;
			return;
		}
		if (hull == null)
		{
			hull = CreateHull(CustomHatchModel.Mesh.bounds);
		}
		GameObject gameObject = new GameObject("ForcefieldHatch_Construction");
		gameObject.layer = LayerID.Useable;
		gameObject.transform.SetParent(model, worldPositionStays: false);
		MeshCollider meshCollider = gameObject.AddComponent<MeshCollider>();
		meshCollider.convex = true;
		meshCollider.isTrigger = true;
		meshCollider.sharedMesh = hull;
	}

	internal static Mesh CreateHull(Bounds bounds)
	{
		float num = (Mathf.Max(bounds.extents.y, bounds.extents.z) + 0.025f) / Mathf.Cos((float)Math.PI / 20f);
		Vector3[] array = new Vector3[42];
		int[] triangles = new int[240];
		int index = 0;
		Vector3 vector = Vector3.right * (bounds.extents.x + 0.025f);
		array[40] = bounds.center - vector;
		array[41] = bounds.center + vector;
		for (int i = 0; i < 20; i++)
		{
			float f = (float)Math.PI * 2f * (float)i / 20f;
			Vector3 vector2 = new Vector3(0f, Mathf.Cos(f), Mathf.Sin(f)) * num;
			array[i] = array[40] + vector2;
			array[i + 20] = array[41] + vector2;
			int num2 = (i + 1) % 20;
			Face(40, num2, i);
			Face(41, i + 20, num2 + 20);
			Face(i, num2, i + 20);
			Face(num2, num2 + 20, i + 20);
		}
		return new Mesh
		{
			name = "ForcefieldHatch_Construction",
			vertices = array,
			triangles = triangles
		};
		void Face(int a, int b, int c)
		{
			triangles[index++] = a;
			triangles[index++] = b;
			triangles[index++] = c;
		}
	}
}
