using UnityEngine;
using UnityEngine.EventSystems;

namespace SubnauticaMap;

internal class CreateNoteEvent : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	public void OnPointerClick(PointerEventData eventData)
	{
		if (Input.GetKey((KeyCode)306))
		{
			Controller.Instance.CreateNote();
		}
	}
}
