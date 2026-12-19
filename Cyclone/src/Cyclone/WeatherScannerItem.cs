using System;
using System.IO;
using System.Reflection;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Crafting;
using Nautilus.Handlers;
using Nautilus.Utility;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Cyclone;

public static class WeatherScannerItem
{
	public const string ClassID = "CycloneWeatherScanner";

	public static TechType TechType { get; private set; }

	public static bool Registered { get; private set; }

	public static Texture2D IconTexture { get; private set; }

	public static void Register()
	{
		if (!Registered)
		{
			Sprite val = LoadIcon();
			IconTexture = val.texture;
			PrefabInfo val2 = PrefabInfo.WithTechType("CycloneWeatherScanner", "Weather Scanner Chip", "Equip in chip slot to see weather forecast.", "English", false, (Assembly)null);
			PrefabInfo info = (val2).WithIcon(val);
			SpriteHandler.RegisterSprite((info).TechType, val);
			CustomPrefab val3 = new CustomPrefab(info);
			val3.SetGameObject((Func<GameObject>)(() => BuildPrefab((info).TechType)));
			GadgetExtensions.SetRecipe(val3, new RecipeData((Ingredient[])(object)new Ingredient[4]
			{
				new Ingredient((TechType)16, 1),
				new Ingredient((TechType)33, 1),
				new Ingredient((TechType)7, 1),
				new Ingredient((TechType)15, 1)
			})).WithFabricatorType(CraftTree.Type.Fabricator).WithStepsToFabricatorTab(new string[2] { "Personal", "Equipment" });
			GadgetExtensions.SetEquipment(val3, (EquipmentType)7);
			val3.Register();
			TechType = (info).TechType;
			KnownTechHandler.UnlockOnStart((info).TechType);
			Registered = true;
		}
	}

	public static void GiveToPlayer()
	{
		if (!Registered)
		{
			CyclonePlugin.Log.LogWarning((object)"[Scanner] Not registered");
			return;
		}
		CraftData.AddToInventory(TechType, 1, false, true);
		ErrorMessage.AddMessage(Localization.Translate("Weather Scanner Chip added to inventory"));
	}

	private static Sprite LoadIcon()
	{
		try
		{
			string text = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "scanner_icon.png");
			if (File.Exists(text))
			{
				return ImageUtils.LoadSpriteFromFile(text, (TextureFormat)25);
			}
		}
		catch
		{
		}
		return CreateIcon();
	}

	private static GameObject BuildPrefab(TechType techType)
	{
		GameObject val = new GameObject("WeatherScanner_Prefab");
		GameObject obj = GameObject.CreatePrimitive((PrimitiveType)3);
		((Object)obj).name = "Body";
		obj.transform.SetParent(val.transform, false);
		obj.transform.localScale = new Vector3(0.05f, 0.01f, 0.05f);
		Object.Destroy(obj.GetComponent<Collider>());
		Material val2 = new Material(Shader.Find("Standard"));
		val2.color = new Color(0.25f, 0.28f, 0.32f);
		obj.GetComponent<Renderer>().material = val2;
		GameObject obj2 = GameObject.CreatePrimitive((PrimitiveType)5);
		((Object)obj2).name = "Screen";
		obj2.transform.SetParent(val.transform, false);
		obj2.transform.localPosition = new Vector3(0f, 0.006f, 0f);
		obj2.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
		obj2.transform.localScale = new Vector3(0.04f, 0.04f, 1f);
		Object.Destroy(obj2.GetComponent<Collider>());
		Material val3 = new Material(Shader.Find("Unlit/Color"));
		val3.color = new Color(0.2f, 0.9f, 1f);
		obj2.GetComponent<Renderer>().material = val3;
		Rigidbody obj3 = val.AddComponent<Rigidbody>();
		obj3.mass = 0.1f;
		obj3.isKinematic = true;
		val.AddComponent<Pickupable>();
		val.AddComponent<TechTag>().type = techType;
		((UniqueIdentifier)val.AddComponent<PrefabIdentifier>()).ClassId = "CycloneWeatherScanner";
		return val;
	}

	private static Sprite CreateIcon()
	{
		Texture2D val = new Texture2D(256, 256, (TextureFormat)4, false);
		((Texture)val).filterMode = (FilterMode)1;
		((Texture)val).wrapMode = (TextureWrapMode)1;
		Color val2 = default(Color);
		val2 = new Color(0f, 0f, 0f, 0f);
		Color val3 = default(Color);
		val3 = new Color(0.3f, 0.34f, 0.4f, 1f);
		Color val4 = default(Color);
		val4 = new Color(0.14f, 0.17f, 0.2f, 1f);
		Color val5 = default(Color);
		val5 = new Color(0.42f, 0.47f, 0.54f, 1f);
		Color val6 = default(Color);
		val6 = new Color(0.05f, 0.12f, 0.18f, 1f);
		Color glowColor = default(Color);
		glowColor = new Color(0.2f, 0.85f, 1f, 1f);
		Color val7 = default(Color);
		val7 = new Color(0.85f, 0.7f, 0.3f, 1f);
		Color boltColor = default(Color);
		boltColor = new Color(1f, 0.88f, 0.25f, 1f);
		for (int i = 0; i < 256; i++)
		{
			for (int j = 0; j < 256; j++)
			{
				Color val8 = val2;
				if (InRoundedRect(j, i, 40, 40, 216, 216, 14))
				{
					val8 = val3;
					if (i < 50)
					{
						val8 = val5;
					}
					if (j < 42 || j > 213 || i < 42 || i > 213)
					{
						val8 = val4;
					}
				}
				if (j > 70 && j < 186 && i > 70 && i < 186)
				{
					val8 = val6;
					if (j < 73 || j > 182 || i < 73 || i > 182)
					{
						val8 = val4;
					}
				}
				val.SetPixel(j, i, val8);
			}
		}
		DrawBolt(val, 256, boltColor, glowColor);
		int num = 18;
		int num2 = 10;
		int[] array = new int[3] { 70, 123, 176 };
		foreach (int num3 in array)
		{
			for (int l = num3; l < num3 + num2; l++)
			{
				for (int m = 40 - num; m < 40; m++)
				{
					if (m >= 0 && m < 256 && l >= 0 && l < 256)
					{
						val.SetPixel(m, l, val7);
					}
				}
			}
			for (int n = num3; n < num3 + num2; n++)
			{
				for (int num4 = 216; num4 < 216 + num; num4++)
				{
					if (num4 >= 0 && num4 < 256 && n >= 0 && n < 256)
					{
						val.SetPixel(num4, n, val7);
					}
				}
			}
		}
		val.Apply();
		return Sprite.Create(val, new Rect(0f, 0f, 256f, 256f), new Vector2(0.5f, 0.5f), 100f);
	}

	private static bool InRoundedRect(int x, int y, int x0, int y0, int x1, int y1, int r)
	{
		if (x < x0 || x > x1 || y < y0 || y > y1)
		{
			return false;
		}
		int num = x - x0;
		int num2 = x1 - x;
		int num3 = y - y0;
		int num4 = y1 - y;
		int num5 = Mathf.Min(num, num2);
		int num6 = Mathf.Min(num3, num4);
		if (num5 < r && num6 < r)
		{
			float num7 = r - num5;
			float num8 = r - num6;
			return num7 * num7 + num8 * num8 <= (float)(r * r);
		}
		return true;
	}

	private static void DrawBolt(Texture2D tex, int S, Color boltColor, Color glowColor)
	{
		Vector2[] array = (Vector2[])(object)new Vector2[7]
		{
			new Vector2((float)S * 0.55f, (float)S * 0.32f),
			new Vector2((float)S * 0.45f, (float)S * 0.47f),
			new Vector2((float)S * 0.55f, (float)S * 0.47f),
			new Vector2((float)S * 0.42f, (float)S * 0.68f),
			new Vector2((float)S * 0.58f, (float)S * 0.5f),
			new Vector2((float)S * 0.48f, (float)S * 0.5f),
			new Vector2((float)S * 0.6f, (float)S * 0.32f)
		};
		for (int i = 0; i < array.Length - 1; i++)
		{
			DrawThickLine(tex, S, array[i], array[i + 1], glowColor, 6f);
		}
		for (int j = 0; j < array.Length - 1; j++)
		{
			DrawThickLine(tex, S, array[j], array[j + 1], boltColor, 2.5f);
		}
	}

	private static void DrawThickLine(Texture2D tex, int S, Vector2 a, Vector2 b, Color color, float thickness)
	{
		float num = b.x - a.x;
		float num2 = b.y - a.y;
		float num3 = Mathf.Sqrt(num * num + num2 * num2);
		if (num3 < 0.001f)
		{
			return;
		}
		int num4 = Mathf.CeilToInt(num3);
		for (int i = 0; i <= num4; i++)
		{
			float num5 = (float)i / (float)num4;
			float num6 = a.x + num * num5;
			float num7 = a.y + num2 * num5;
			int num8 = Mathf.CeilToInt(thickness);
			for (int j = -num8; j <= num8; j++)
			{
				for (int k = -num8; k <= num8; k++)
				{
					if (Mathf.Sqrt((float)(k * k + j * j)) > thickness)
					{
						continue;
					}
					int num9 = Mathf.RoundToInt(num6) + k;
					int num10 = Mathf.RoundToInt(num7) + j;
					if (num9 >= 0 && num10 >= 0 && num9 < S && num10 < S)
					{
						int num11 = 70;
						if (num9 > num11 + 3 && num9 < S - num11 - 4 && num10 > num11 + 3 && num10 < S - num11 - 4)
						{
							tex.SetPixel(num9, num10, color);
						}
					}
				}
			}
		}
	}
}
