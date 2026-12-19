using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace PanoramicWindows;

internal sealed class Sections
{
	private sealed class ShellData
	{
		public string Name;

		public Vector3[] Positions;

		public Vector3[] Normals;

		public Vector4[] Tangents;

		public Vector2[] Uv;

		public Vector2[] Uv2;

		public Vector2[] Uv3;

		public Vector2[] Uv4;

		public int[][] BaseSubmeshes;

		public int[][] ClosedTris;

		public int[][] OpenTris;
	}

	private static readonly Dictionary<string, Sections> WindowData = new Dictionary<string, Sections>();

	private static readonly Dictionary<string, ShellData> ShellMap = new Dictionary<string, ShellData>();

	private Vector3[] positions;

	private Vector3[] normals;

	private Vector4[] tangents;

	private Vector2[] uv;

	private Vector2[] uv2;

	private sbyte[] sides;

	private int[][] triangles;

	private static string WindowKey(string name, int count, int mask)
	{
		return name + "/" + count + "/" + mask;
	}

	private static string ShellKey(string name, int count)
	{
		return name + "/" + count;
	}

	internal static bool KnownWindow(Mesh mesh)
	{
		return WindowData.ContainsKey(WindowKey(mesh.name, mesh.vertexCount, 1));
	}

	internal static bool KnownShell(Mesh mesh)
	{
		return ShellMap.ContainsKey(ShellKey(mesh.name, mesh.vertexCount));
	}

	internal static void Load()
	{
		WindowData.Clear();
		ShellMap.Clear();
		using Stream input = Assembly.GetExecutingAssembly().GetManifestResourceStream("sections.bin");
		using BinaryReader r = new BinaryReader(input);
		if (Encoding.ASCII.GetString(r.ReadBytes(4)) != "PNW2")
		{
			throw new InvalidDataException();
		}
		int windowCount = r.ReadInt32();
		for (int i = 0; i < windowCount; i++)
		{
			string name = Encoding.UTF8.GetString(r.ReadBytes(r.ReadInt32()));
			string key = WindowKey(name, r.ReadInt32(), r.ReadInt32());
			WindowData.Add(key, new Sections(r));
		}
		int shellCount = r.ReadInt32();
		for (int j = 0; j < shellCount; j++)
		{
			string name = Encoding.UTF8.GetString(r.ReadBytes(r.ReadInt32()));
			int count = r.ReadInt32();
			ShellMap.Add(ShellKey(name, count), ReadShell(name, r));
		}
	}

	private Sections(BinaryReader r)
	{
		int vertexCount = r.ReadInt32();
		positions = new Vector3[vertexCount];
		normals = new Vector3[vertexCount];
		tangents = new Vector4[vertexCount];
		uv = new Vector2[vertexCount];
		uv2 = new Vector2[vertexCount];
		sides = new sbyte[vertexCount];
		for (int i = 0; i < vertexCount; i++)
		{
			positions[i] = Read3(r);
			normals[i] = Read3(r).normalized;
			tangents[i] = Read4(r);
			uv[i] = Read2(r);
			uv2[i] = Read2(r);
			sides[i] = r.ReadSByte();
		}
		triangles = ReadSubmeshes(r);
	}

	private static ShellData ReadShell(string name, BinaryReader r)
	{
		bool hasUv2 = r.ReadByte() != 0;
		bool hasUv34 = r.ReadByte() != 0;
		int vertexCount = r.ReadInt32();
		ShellData data = new ShellData
		{
			Name = name,
			Positions = new Vector3[vertexCount],
			Normals = new Vector3[vertexCount],
			Tangents = new Vector4[vertexCount],
			Uv = new Vector2[vertexCount],
			Uv2 = hasUv2 ? new Vector2[vertexCount] : null,
			Uv3 = hasUv34 ? new Vector2[vertexCount] : null,
			Uv4 = hasUv34 ? new Vector2[vertexCount] : null
		};
		for (int i = 0; i < vertexCount; i++)
		{
			data.Positions[i] = Read3(r);
			data.Normals[i] = Read3(r).normalized;
			data.Tangents[i] = Read4(r);
			data.Uv[i] = Read2(r);
			if (hasUv2)
			{
				data.Uv2[i] = Read2(r);
			}
			if (hasUv34)
			{
				data.Uv3[i] = Read2(r);
				data.Uv4[i] = Read2(r);
			}
		}
		data.BaseSubmeshes = ReadSubmeshes(r);
		int sectionCount = r.ReadInt32();
		data.ClosedTris = new int[sectionCount][];
		data.OpenTris = new int[sectionCount][];
		for (int j = 0; j < sectionCount; j++)
		{
			data.ClosedTris[j] = ReadIndices(r);
			data.OpenTris[j] = ReadIndices(r);
		}
		return data;
	}

	private static int[][] ReadSubmeshes(BinaryReader r)
	{
		int[][] submeshes = new int[r.ReadInt32()][];
		for (int i = 0; i < submeshes.Length; i++)
		{
			submeshes[i] = ReadIndices(r);
		}
		return submeshes;
	}

	private static int[] ReadIndices(BinaryReader r)
	{
		int[] indices = new int[r.ReadInt32()];
		for (int i = 0; i < indices.Length; i++)
		{
			indices[i] = r.ReadUInt16();
		}
		return indices;
	}

	private static Vector2 Read2(BinaryReader r)
	{
		return new Vector2(r.ReadSingle(), r.ReadSingle());
	}

	private static Vector3 Read3(BinaryReader r)
	{
		return new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
	}

	private static Vector4 Read4(BinaryReader r)
	{
		return new Vector4(r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
	}

	internal static Mesh BuildWindow(Mesh original, int mask, float low, float high)
	{
		Sections sections = WindowData[WindowKey(original.name, original.vertexCount, mask)];
		Vector3[] vertices = (Vector3[])sections.positions.Clone();
		for (int i = 0; i < vertices.Length; i++)
		{
			if (sections.sides[i] < 0)
			{
				vertices[i].y = low;
			}
			if (sections.sides[i] > 0)
			{
				vertices[i].y = high;
			}
		}
		Mesh mesh = new Mesh();
		mesh.name = original.name + " (panoramic)";
		mesh.vertices = vertices;
		mesh.normals = sections.normals;
		mesh.tangents = sections.tangents;
		mesh.uv = sections.uv;
		mesh.uv2 = sections.uv2;
		mesh.subMeshCount = sections.triangles.Length;
		for (int j = 0; j < sections.triangles.Length; j++)
		{
			mesh.SetTriangles(sections.triangles[j], j, false);
		}
		mesh.RecalculateBounds();
		return mesh;
	}

	internal static Mesh BuildShell(Mesh original, int openMask)
	{
		ShellData shellData = ShellMap[ShellKey(original.name, original.vertexCount)];
		int submeshCount = shellData.BaseSubmeshes.Length;
		Mesh mesh = new Mesh();
		mesh.name = original.name + " (panoramic)";
		mesh.vertices = shellData.Positions;
		mesh.normals = shellData.Normals;
		mesh.tangents = shellData.Tangents;
		mesh.uv = shellData.Uv;
		mesh.subMeshCount = submeshCount;
		if (shellData.Uv2 != null)
		{
			mesh.uv2 = shellData.Uv2;
		}
		if (shellData.Uv3 != null)
		{
			mesh.uv3 = shellData.Uv3;
		}
		if (shellData.Uv4 != null)
		{
			mesh.uv4 = shellData.Uv4;
		}
		int[] baseIndices = shellData.BaseSubmeshes[0];
		int total = baseIndices.Length;
		for (int i = 0; i < shellData.ClosedTris.Length; i++)
		{
			int[] sectionIndices = ((openMask & (1 << i)) != 0) ? shellData.OpenTris[i] : shellData.ClosedTris[i];
			total += sectionIndices.Length;
		}
		int[] combined = new int[total];
		Array.Copy(baseIndices, 0, combined, 0, baseIndices.Length);
		int offset = baseIndices.Length;
		for (int j = 0; j < shellData.ClosedTris.Length; j++)
		{
			int[] sectionIndices = ((openMask & (1 << j)) != 0) ? shellData.OpenTris[j] : shellData.ClosedTris[j];
			if (sectionIndices.Length != 0)
			{
				Array.Copy(sectionIndices, 0, combined, offset, sectionIndices.Length);
				offset += sectionIndices.Length;
			}
		}
		mesh.SetTriangles(combined, 0, false);
		for (int k = 1; k < submeshCount; k++)
		{
			mesh.SetTriangles(shellData.BaseSubmeshes[k], k, false);
		}
		mesh.RecalculateBounds();
		return mesh;
	}
}
