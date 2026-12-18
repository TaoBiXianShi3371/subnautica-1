using UnityEngine;
using UnityEngine.EventSystems;

namespace CyclopsWindows.MonoBehaviours;

internal class WindowButton : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	private SubRootMarker marker;

	public void Awake()
	{
		marker = GetComponentInParent<SubRootMarker>();
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (marker == null)
		{
			marker = GetComponentInParent<SubRootMarker>();
			if (marker == null)
			{
				return;
			}
		}

		marker.FlipLockers();
	}
}
