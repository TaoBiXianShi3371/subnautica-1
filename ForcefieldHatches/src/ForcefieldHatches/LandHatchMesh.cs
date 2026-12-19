using System;
using System.Collections.Generic;
using UnityEngine;

namespace ForcefieldHatches;

internal static class LandHatchMesh
{
	private static Mesh shared;

	private static Mesh treadOnly;

	private static int firstTreadVertex;

	public static Mesh Collision(bool solid)
	{
		if (solid)
		{
			return shared;
		}
		if (treadOnly == null)
		{
			List<int> list = new List<int>();
			int[] triangles = shared.triangles;
			foreach (int num in triangles)
			{
				if (num >= firstTreadVertex)
				{
					list.Add(num - firstTreadVertex);
				}
			}
			Vector3[] vertices = shared.vertices;
			Vector3[] array = new Vector3[vertices.Length - firstTreadVertex];
			Array.Copy(vertices, firstTreadVertex, array, 0, array.Length);
			treadOnly = new Mesh
			{
				name = "LandHatch_Tread",
				vertices = array,
				triangles = list.ToArray()
			};
		}
		return treadOnly;
	}

	public static Mesh Get(Mesh source, List<string> slots)
	{
		if (shared != null)
		{
			return shared;
		}
		int dark = slots.IndexOf("Black");
		int trim = slots.IndexOf("White");
		int yellow = slots.IndexOf("Yellow");
		if (dark < 0 || trim < 0 || yellow < 0)
		{
			return null;
		}
		List<Vector3> v = new List<Vector3>(source.vertices);
		List<Vector3> i = new List<Vector3>(source.normals);
		List<Vector2> uv = new List<Vector2>(source.uv);
		List<int>[] tris = new List<int>[slots.Count];
		for (int j = 0; j < slots.Count; j++)
		{
			tris[j] = new List<int>(source.GetTriangles(j));
		}
		for (int k = 0; k < v.Count; k++)
		{
			Vector3 vector = v[k];
			float num = Mathf.Sqrt(vector.y * vector.y + vector.z * vector.z);
			if (!(num < 0.85f) && !(num >= 1f))
			{
				float num2 = (1.067f + 0.16f * (num - 0.9f)) / num;
				v[k] = new Vector3(vector.x, vector.y * num2, vector.z * num2);
				Vector3 vector2 = i[k];
				i[k] = new Vector3(vector2.x * 0.16f, vector2.y, vector2.z).normalized;
			}
		}
		firstTreadVertex = v.Count;
		Run(2.06f, -1.087f, 0.73f, 2.49f, -0.93f, 0.63f, 3);
		Run(2.49f, -0.93f, 0.63f, 4.02f, -0.93f, 0.63f, 9);
		Run(4.02f, -0.93f, 0.63f, 4.92f, -1.555f, 0.87f, 8);
		Mesh mesh = new Mesh
		{
			name = "ForcefieldHatches_LandHatch",
			indexFormat = source.indexFormat
		};
		mesh.SetVertices(v);
		mesh.SetNormals(i);
		mesh.SetUVs(0, uv);
		mesh.subMeshCount = tris.Length;
		for (int l = 0; l < tris.Length; l++)
		{
			mesh.SetTriangles(tris[l], l);
		}
		mesh.RecalculateBounds();
		mesh.RecalculateTangents();
		shared = mesh;
		return shared;
		void Quad(int slot, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
		{
			int count = v.Count;
			Vector3 normalized = Vector3.Cross(b - a, d - a).normalized;
			v.Add(a);
			v.Add(b);
			v.Add(c);
			v.Add(d);
			for (int m = 0; m < 4; m++)
			{
				i.Add(normalized);
			}
			uv.Add(Vector2.zero);
			uv.Add(Vector2.up);
			uv.Add(Vector2.one);
			uv.Add(Vector2.right);
			List<int> obj = tris[slot];
			obj.Add(count);
			obj.Add(count + 1);
			obj.Add(count + 2);
			obj.Add(count);
			obj.Add(count + 2);
			obj.Add(count + 3);
		}
		void Run(float x0, float y0, float w0, float x1, float y1, float w1, int bands)
		{
			for (int n = 0; n < bands; n++)
			{
				float num3 = (float)n / (float)bands;
				float num4 = (float)(n + 1) / (float)bands;
				float num5 = Mathf.Lerp(num3, num4, 0.91f);
				Strip(dark, -0.82f, 0.82f, num3, num5);
				Strip((n == bands - 1) ? yellow : trim, -0.82f, 0.82f, num5, num4);
			}
			Strip(trim, -1f, -0.88f, 0f, 1f);
			Strip(yellow, -0.88f, -0.82f, 0f, 1f);
			Strip(yellow, 0.82f, 0.88f, 0f, 1f);
			Strip(trim, 0.88f, 1f, 0f, 1f);
			Quad(trim, Point(0f, -1f), Point(1f, -1f), Point(1f, -1f, 0.11f), Point(0f, -1f, 0.11f));
			Quad(trim, Point(1f, 1f), Point(0f, 1f), Point(0f, 1f, 0.11f), Point(1f, 1f, 0.11f));
			Quad(dark, Point(0f, -1f, 0.11f), Point(1f, -1f, 0.11f), Point(1f, 1f, 0.11f), Point(0f, 1f, 0.11f));
			Vector3 Point(float t, float side, float drop = 0f)
			{
				return new Vector3(Mathf.Lerp(x0, x1, t), Mathf.Lerp(y0, y1, t) - drop, Mathf.Lerp(w0, w1, t) * side);
			}
			void Strip(int slot, float left, float right, float start, float end)
			{
				Quad(slot, Point(start, left), Point(start, right), Point(end, right), Point(end, left));
			}
		}
	}
}
