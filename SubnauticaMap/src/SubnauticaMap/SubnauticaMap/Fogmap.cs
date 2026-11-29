using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SubnauticaMap;

public class Fogmap
{
	public string id = "";

	public bool isActive;

	public RenderTexture rt;

	public Texture2D temp;

	public Texture2D depth;

	public bool inSaving;

	private static List<Fogmap> fogmaps = new List<Fogmap>();

	public static List<Fogmap> All()
	{
		return fogmaps;
	}

	private static RenderTexture CreateRT()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		return new RenderTexture(512, 512, 0, (RenderTextureFormat)0, (RenderTextureReadWrite)0)
		{
			filterMode = (FilterMode)1,
			wrapMode = (TextureWrapMode)1,
			anisoLevel = 1,
			antiAliasing = 1,
			useMipMap = false
		};
	}

	public static Fogmap Create(Map map)
	{
		if (map.fogmapId == "")
		{
			return null;
		}
		Fogmap fogmap = fogmaps.Where((Fogmap x) => x.id == map.fogmapId).FirstOrDefault();
		if (fogmap == null)
		{
			fogmap = new Fogmap
			{
				id = map.fogmapId,
				depth = map.depth
			};
			fogmaps.Add(fogmap);
			fogmap.Load();
		}
		return fogmap;
	}

	public static void CheckState()
	{
		List<Map> source = Map.All();
		foreach (Fogmap fogmap in fogmaps)
		{
			if (source.Where((Map x) => x.fogmap == fogmap && x.isActive).Count() > 0)
			{
				if (!fogmap.isActive)
				{
					fogmap.LoadFromTemp();
					fogmap.isActive = true;
				}
			}
			else if (fogmap.isActive)
			{
				fogmap.SaveToTemp();
				fogmap.isActive = false;
			}
		}
	}

	private void LoadFromTemp()
	{
		rt = CreateRT();
		RenderTexture.active = rt;
		Graphics.Blit((Texture)(object)temp, rt);
		RenderTexture.active = null;
	}

	private void Load()
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		temp = null;
		if (Storage.Load((id == "world") ? "fogmap.bin" : ("fogmap_" + id + ".bin"), out var data))
		{
			try
			{
				temp = ImageUtils.LoadTexture(data, (TextureFormat)5);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				Logger.Show("Error loading fogmap '" + id + "'");
			}
		}
		if ((Object)(object)temp == (Object)null)
		{
			temp = new Texture2D(2, 2, (TextureFormat)5, false);
			temp.SetPixels((Color[])(object)new Color[4]
			{
				Color.white,
				Color.white,
				Color.white,
				Color.white
			});
			temp.Apply();
		}
	}

	private void SaveToTemp()
	{
		temp = ImageUtils.Render2Texture(rt, (TextureFormat)5);
		rt.Release();
		rt = null;
	}

	private void Save()
	{
		inSaving = true;
		try
		{
			Storage.SaveAsync(ImageConversion.EncodeToPNG(((Object)(object)rt != (Object)null) ? ImageUtils.Render2Texture(rt, (TextureFormat)5) : temp), (id == "world") ? "fogmap.bin" : ("fogmap_" + id + ".bin"), delegate
			{
				inSaving = false;
			}, delegate(string err)
			{
				inSaving = false;
				Logger.Write(err);
			});
		}
		catch (Exception ex)
		{
			Debug.LogException(ex);
			Logger.Show("Error saving fogmap '" + id + "'");
		}
	}

	public static void SaveAll()
	{
		fogmaps.ForEach(delegate(Fogmap x)
		{
			x.Save();
		});
	}

	public static void Release()
	{
		foreach (Fogmap fogmap in fogmaps)
		{
			if (fogmap.isActive)
			{
				fogmap.rt.Release();
			}
		}
	}
}
