using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ResourceMonitor.Components;

public class ItemButton : OnScreenButton, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
	private TechType type = (TechType)0;

	private RawImage rawImage;

	public int Amount { get; set; }

	public TechType Type
	{
		set
		{
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			if (EntryPoint.SETTINGS.AllowSelectingItemsFromMonitor)
			{
				base.HoverText = "Take " + TechTypeExtensions.Get((ILanguage)(object)Language.main, value);
			}
			else
			{
				base.HoverText = TechTypeExtensions.Get((ILanguage)(object)Language.main, value);
			}
			type = value;
		}
	}

	private void Awake()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		rawImage = ((Component)this).GetComponent<RawImage>();
		((Graphic)rawImage).color = EntryPoint.SETTINGS.ItemButtonBackgroundColor;
	}

	public override void OnPointerClick(PointerEventData eventData)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Invalid comparison between Unknown and I4
		base.OnPointerClick(eventData);
		if (EntryPoint.SETTINGS.AllowSelectingItemsFromMonitor && base.IsHovered && (Object)(object)base.ResourceMonitorDisplay != (Object)null && (Object)(object)base.ResourceMonitorDisplay.ResourceMonitorLogic != (Object)null && (int)type > 0)
		{
			base.ResourceMonitorDisplay.ResourceMonitorLogic.AttemptToTakeItem(type);
		}
	}

	public override void OnPointerEnter(PointerEventData eventData)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		base.OnPointerEnter(eventData);
		if (base.IsHovered)
		{
			((Graphic)rawImage).color = EntryPoint.SETTINGS.ItemButtonHoverColor;
		}
	}

	public override void OnPointerExit(PointerEventData eventData)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		base.OnPointerExit(eventData);
		((Graphic)rawImage).color = EntryPoint.SETTINGS.ItemButtonBackgroundColor;
	}
}
