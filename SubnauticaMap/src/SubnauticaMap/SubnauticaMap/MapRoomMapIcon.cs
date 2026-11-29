using System.Collections;
using UnityEngine;
using Object = UnityEngine.Object;
using UnityEngine.UI;

namespace SubnauticaMap;

public class MapRoomMapIcon
{
	public Image scanCircle;

	public Image image;

	public MapRoomFunctionality room;

	public int colorIndex;

	public bool visible;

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

	public bool isEnabled => (Controller.Settings.showPingIcons & 0x80) == 128;

	public void SetVisible(bool value)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (colorIndex >= PingManager.colorOptions.Length)
		{
			colorIndex = PingManager.colorOptions.Length - 1;
		}
		visible = value;
		((Graphic)image).color = ((!visible) ? Color.white : PingManager.colorOptions[colorIndex]);
	}

	public void ToggleVisible()
	{
		SetVisible(!visible);
	}

	public void SetColor(int index)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (visible)
		{
			if (colorIndex >= PingManager.colorOptions.Length)
			{
				colorIndex = PingManager.colorOptions.Length - 1;
			}
			colorIndex = index;
			((Graphic)image).color = PingManager.colorOptions[colorIndex];
		}
	}

	public void ToggleColor()
	{
		SetColor((colorIndex + 1) % PingManager.colorOptions.Length);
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

	public static IEnumerator Rotate(Image image)
	{
		while ((Object)(object)image != (Object)null)
		{
			if (((Behaviour)image).enabled && ((Component)image).gameObject.activeInHierarchy && (((Object)(object)image.sprite) != null) && ((Object)image.sprite).name == "scan_circle_active")
			{
				((Component)image).transform.eulerAngles = new Vector3(0f, 0f, (((Component)image).transform.eulerAngles.z - Time.deltaTime * 30f) % 360f);
			}
			yield return null;
		}
	}
}
