using UnityEngine;
using UnityEngine.EventSystems;

namespace ResourceMonitor.Components;

public abstract class OnScreenButton : MonoBehaviour
{
	private bool isHoveredOutOfRange;

	public ResourceMonitorDisplay ResourceMonitorDisplay { get; set; }

	protected bool IsHovered { get; set; }

	protected string HoverText { get; set; }

	public virtual void OnDisable()
	{
		IsHovered = false;
		isHoveredOutOfRange = false;
	}

	public virtual void Update()
	{
		bool flag = InInteractionRange();
		if (IsHovered && flag)
		{
			HandReticle.main.SetTextRaw((HandReticle.TextType)0, HoverText);
		}
		if (IsHovered && !flag)
		{
			IsHovered = false;
		}
		if (!IsHovered && isHoveredOutOfRange && flag)
		{
			IsHovered = true;
		}
	}

	public virtual void OnPointerEnter(PointerEventData eventData)
	{
		if (InInteractionRange())
		{
			IsHovered = true;
		}
		isHoveredOutOfRange = true;
		ResourceMonitorDisplay.ResetIdleTimer();
	}

	public virtual void OnPointerExit(PointerEventData eventData)
	{
		IsHovered = false;
		isHoveredOutOfRange = false;
		ResourceMonitorDisplay.ResetIdleTimer();
	}

	public virtual void OnPointerClick(PointerEventData eventData)
	{
		ResourceMonitorDisplay.ResetIdleTimer();
	}

	protected bool InInteractionRange()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		return Mathf.Abs(Vector3.Distance(((Component)this).gameObject.transform.position, ((Component)Player.main).transform.position)) <= EntryPoint.SETTINGS.MaxInteractionDistance;
	}
}
