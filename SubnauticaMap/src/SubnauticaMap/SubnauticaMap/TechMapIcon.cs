using System;
using UnityEngine;
using Object = UnityEngine.Object;
using UnityEngine.UI;

namespace SubnauticaMap;

public class TechMapIcon
{
	public static Color[] colors = new Color[5]
	{
		(new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue)),
		(new Color32(byte.MaxValue, byte.MaxValue, (byte)0, byte.MaxValue)),
		(new Color32(byte.MaxValue, (byte)150, (byte)150, byte.MaxValue)),
		(new Color32(byte.MaxValue, (byte)170, byte.MaxValue, byte.MaxValue)),
		(new Color32((byte)100, byte.MaxValue, byte.MaxValue, byte.MaxValue))
	};

	public Image image;

	public Vector3 position = Vector3.zero;

	public int colorIndex;

	public bool visible = true;

	public TechType type = (TechType)10002;

	public string uniqueId;

	public string biome = "";

	public bool active
	{
		get
		{
			return ((Component)image).gameObject.activeSelf;
		}
		set
		{
			if (((Component)image).gameObject.activeSelf != value)
			{
				((Component)image).gameObject.SetActive(value);
			}
		}
	}

	public bool isEnabled
	{
		get
		{
			Array values = Enum.GetValues(typeof(MapIconFlags));
			int index = Array.FindIndex(Controller.Instance.techMapIconsType, (TechType x) => x == type);
			uint num = (uint)values.GetValue(index);
			return (Controller.Settings.showMapIcons & num) == num;
		}
	}

	public void SetVisible(bool value)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		visible = value;
		Color color = (Color)((!visible) ? new Color(0.5f, 0.5f, 0.5f, 0.8f) : colors[colorIndex]);
		((Graphic)image).color = color;
	}

	public void ToggleVisible()
	{
		SetVisible(!visible);
	}

	public void SetColor(int index)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (visible)
		{
			colorIndex = index;
			Color color = colors[colorIndex];
			((Graphic)image).color = color;
		}
	}

	public void ToggleColor()
	{
		SetColor((colorIndex + 1) % 5);
	}

	public void Destroy()
	{
		Object.Destroy((Object)(object)((Component)image).gameObject);
	}

	public void Rescale()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if ((((Object)(object)image) != null))
		{
			((Transform)((Graphic)image).rectTransform).localScale = Vector3.one * Controller.Settings.iconsScale;
		}
	}
}
