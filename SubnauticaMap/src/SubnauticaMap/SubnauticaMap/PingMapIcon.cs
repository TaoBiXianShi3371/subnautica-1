using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;
using UnityEngine.UI;

namespace SubnauticaMap;

public class PingMapIcon
{
	public PingInstance ping;

	public Image image;

	public uGUI_Icon icon;

	public SimpleTooltip tooltip;

	private PingType cachedPingType;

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
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Invalid comparison between Unknown and I4
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Expected I4, but got Unknown
			if ((int)ping.pingType == 0 || (Object)(object)icon.sprite == (Object)null)
			{
				return false;
			}
			if ((int)ping.pingType > 9)
			{
				return true;
			}
			uint num = (uint)Enum.GetValues(typeof(PingTypeFlags)).GetValue((int)ping.pingType - 1);
			return (Controller.Settings.showPingIcons & num) == num;
		}
	}

	public void Refresh(bool force = true)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (force || cachedPingType != ping.pingType)
		{
			string name = Enum.GetName(typeof(PingType), ping.pingType);
			icon.sprite = SpriteManager.Get(SpriteManager.Group.Pings, name, null);
			((Graphic)icon).color = Color.black;
			RectTransform rectTransform = ((Graphic)icon).rectTransform;
			rectTransform.sizeDelta = Vector2.one * 28f;
			((Transform)rectTransform).localPosition = Vector3.zero;
			cachedPingType = ping.pingType;
		}
	}

	public uGUI_PingEntry GetUIPingEntry()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		if (!(((Object)(object)ping) != null))
		{
			return null;
		}
		uGUI_PingTab val = (uGUI_PingTab)Player.main.GetPDA().ui.GetTab((PDATab)3);
		if ((((Object)(object)val) != null) && Traverse.Create((object)val).Field("entries").GetValue<Dictionary<string, uGUI_PingEntry>>()
			.TryGetValue(ping.Id, out var value))
		{
			return value;
		}
		return null;
	}

	public void SetVisible(bool visible)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if ((((Object)(object)ping) != null))
		{
			ping.SetVisible(visible);
			((Graphic)image).color = ((!ping.visible) ? Color.white : PingManager.colorOptions[ping.colorIndex]);
			uGUI_PingEntry uIPingEntry = GetUIPingEntry();
			if ((((Object)(object)uIPingEntry) != null))
			{
				uIPingEntry.visibility.isOn = ping.visible;
			}
		}
	}

	public void ToggleVisible()
	{
		if ((((Object)(object)ping) != null))
		{
			SetVisible(!ping.visible);
		}
	}

	public void SetColor(int colorIndex)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if ((((Object)(object)ping) != null) && ping.visible)
		{
			ping.SetColor(colorIndex);
			((Graphic)image).color = PingManager.colorOptions[ping.colorIndex];
			uGUI_PingEntry uIPingEntry = GetUIPingEntry();
			if ((((Object)(object)uIPingEntry) != null))
			{
				Traverse.Create((object)uIPingEntry).Method("SetColor", new Type[1] { typeof(int) }, new object[1] { ping.colorIndex }).GetValue();
			}
		}
	}

	public void ToggleColor()
	{
		if ((((Object)(object)ping) != null))
		{
			SetColor((ping.colorIndex + 1) % PingManager.colorOptions.Length);
		}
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
