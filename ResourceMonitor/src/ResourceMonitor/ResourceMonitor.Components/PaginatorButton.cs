using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ResourceMonitor.Components;

public class PaginatorButton : OnScreenButton, IPointerEnterHandler, IEventSystemHandler, IPointerClickHandler, IPointerExitHandler
{
	private Text text;

	public int AmountToChangePageBy { get; set; } = 1;


	public void Start()
	{
		text = ((Component)this).GetComponent<Text>();
		base.HoverText = text.text;
	}

	public void OnEnable()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)text != (Object)null)
		{
			((Graphic)text).color = EntryPoint.SETTINGS.PaginatorStartingColor;
		}
	}

	public override void OnDisable()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)text != (Object)null)
		{
			((Graphic)text).color = EntryPoint.SETTINGS.PaginatorStartingColor;
		}
		base.OnDisable();
	}

	public override void OnPointerEnter(PointerEventData eventData)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		base.OnPointerEnter(eventData);
		if (base.IsHovered)
		{
			((Graphic)text).color = EntryPoint.SETTINGS.PaginatorHoverColor;
		}
	}

	public override void OnPointerExit(PointerEventData eventData)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		base.OnPointerExit(eventData);
		((Graphic)text).color = EntryPoint.SETTINGS.PaginatorStartingColor;
	}

	public override void OnPointerClick(PointerEventData eventData)
	{
		base.OnPointerClick(eventData);
		if (base.IsHovered)
		{
			base.ResourceMonitorDisplay.ChangePageBy(AmountToChangePageBy);
		}
	}
}
