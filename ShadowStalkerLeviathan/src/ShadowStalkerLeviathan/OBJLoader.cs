using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace ShadowStalkerLeviathanMod;

public static class OBJLoader
{
	private static readonly char[] SpaceSeparator = new char[1] { ' ' };

	private static readonly char[] SlashSeparator = new char[1] { '/' };

	public static List<int[]> LastLoadedSeamGroups { get; private set; } = new List<int[]>();


	public static Mesh LoadOBJ(string filePath, bool weldNormals = true)
	{
		if (!File.Exists(filePath))
		{
			Debug.LogError((object)("[ShadowStalker] OBJ file not found at: " + filePath));
			return null;
		}
		List<Vector3> list = new List<Vector3>();
		List<Vector2> list2 = new List<Vector2>();
		List<Vector3> list3 = new List<Vector3>();
		List<Vector3> list4 = new List<Vector3>();
		List<Vector2> list5 = new List<Vector2>();
		List<Vector3> list6 = new List<Vector3>();
		List<int> list7 = new List<int>();
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		Dictionary<int, List<int>> dictionary2 = new Dictionary<int, List<int>>();
		CultureInfo invariantCulture = CultureInfo.InvariantCulture;
		string[] array = File.ReadAllLines(filePath);
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i].Trim();
			if (string.IsNullOrEmpty(text) || text[0] == '#')
			{
				continue;
			}
			string[] array2 = text.Split(SpaceSeparator, StringSplitOptions.RemoveEmptyEntries);
			if (array2.Length == 0)
			{
				continue;
			}
			string text2 = array2[0];
			if (text2 == "v" && array2.Length >= 4)
			{
				float num = float.Parse(array2[1], invariantCulture);
				float num2 = float.Parse(array2[2], invariantCulture);
				float num3 = float.Parse(array2[3], invariantCulture);
				list.Add(new Vector3(num, num2, num3));
			}
			else if (text2 == "vt" && array2.Length >= 3)
			{
				float num4 = float.Parse(array2[1], invariantCulture);
				float num5 = float.Parse(array2[2], invariantCulture);
				list2.Add(new Vector2(num4, num5));
			}
			else if (text2 == "vn" && array2.Length >= 4)
			{
				float num6 = float.Parse(array2[1], invariantCulture);
				float num7 = float.Parse(array2[2], invariantCulture);
				float num8 = float.Parse(array2[3], invariantCulture);
				Vector3 val = new Vector3(num6, num7, num8);
				list3.Add((val).normalized);
			}
			else
			{
				if (!(text2 == "f") || array2.Length < 4)
				{
					continue;
				}
				int num9 = array2.Length - 1;
				int[] array3 = new int[num9];
				for (int j = 0; j < num9; j++)
				{
					string text3 = array2[j + 1];
					if (dictionary.TryGetValue(text3, out var value))
					{
						array3[j] = value;
						continue;
					}
					string[] array4 = text3.Split(SlashSeparator);
					int num10 = int.Parse(array4[0], invariantCulture) - 1;
					int num11 = ((array4.Length > 1 && !string.IsNullOrEmpty(array4[1])) ? (int.Parse(array4[1], invariantCulture) - 1) : (-1));
					int num12 = ((array4.Length > 2 && !string.IsNullOrEmpty(array4[2])) ? (int.Parse(array4[2], invariantCulture) - 1) : (-1));
					Vector3 item = ((num10 >= 0 && num10 < list.Count) ? list[num10] : Vector3.zero);
					Vector2 item2 = ((num11 >= 0 && num11 < list2.Count) ? list2[num11] : Vector2.zero);
					Vector3 item3 = ((num12 >= 0 && num12 < list3.Count) ? list3[num12] : Vector3.up);
					int count = list4.Count;
					list4.Add(item);
					list5.Add(item2);
					list6.Add(item3);
					dictionary[text3] = count;
					array3[j] = count;
					if (num10 >= 0)
					{
						if (!dictionary2.TryGetValue(num10, out var value2))
						{
							value2 = (dictionary2[num10] = new List<int>(2));
						}
						value2.Add(count);
					}
				}
				for (int k = 1; k < num9 - 1; k++)
				{
					list7.Add(array3[0]);
					list7.Add(array3[k]);
					list7.Add(array3[k + 1]);
				}
			}
		}
		List<int[]> list9 = new List<int[]>();
		foreach (KeyValuePair<int, List<int>> item4 in dictionary2)
		{
			if (item4.Value.Count > 1)
			{
				list9.Add(item4.Value.ToArray());
			}
		}
		LastLoadedSeamGroups = list9;
		Mesh val2 = new Mesh();
		((Object)val2).name = Path.GetFileNameWithoutExtension(filePath);
		if (list4.Count > 65535)
		{
			val2.indexFormat = (IndexFormat)1;
		}
		val2.SetVertices(list4);
		if (list5.Count == list4.Count)
		{
			val2.SetUVs(0, list5);
		}
		val2.SetTriangles(list7, 0);
		if (list3.Count > 0 && list6.Count == list4.Count)
		{
			if (weldNormals)
			{
				WeldSeamNormals(list6, list9);
			}
			val2.SetNormals(list6);
		}
		else
		{
			val2.RecalculateNormals();
			if (weldNormals)
			{
				Vector3[] normals = val2.normals;
				WeldSeamNormals(normals, list9);
				val2.normals = normals;
			}
		}
		val2.RecalculateBounds();
		val2.RecalculateTangents();
		val2.Optimize();
		return val2;
	}

	public static void WeldSeamNormals(IList<Vector3> norms, List<int[]> seamGroups)
	{
		if (norms == null || seamGroups == null)
		{
			return;
		}
		for (int i = 0; i < seamGroups.Count; i++)
		{
			int[] array = seamGroups[i];
			Vector3 val = Vector3.zero;
			for (int j = 0; j < array.Length; j++)
			{
				val += norms[array[j]];
			}
			if ((val).sqrMagnitude > 1E-08f)
			{
				(val).Normalize();
				for (int k = 0; k < array.Length; k++)
				{
					norms[array[k]] = val;
				}
			}
		}
	}

	public static Texture2D LoadTexture(string filePath)
	{
		if (!File.Exists(filePath))
		{
			Debug.LogError((object)("[ShadowStalker] Texture file not found: " + filePath));
			return null;
		}
		byte[] array = File.ReadAllBytes(filePath);
		Texture2D val = new Texture2D(2, 2, (TextureFormat)4, true);
		if (ImageConversion.LoadImage(val, array, true))
		{
			((Texture)val).wrapMode = (TextureWrapMode)0;
			((Texture)val).filterMode = (FilterMode)2;
			((Texture)val).anisoLevel = 4;
			return val;
		}
		Object.Destroy((Object)(object)val);
		return null;
	}
}
