using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace CyclopsLaserCannonModule;

public class CannonButton : MonoBehaviour
{
	public CannonControl control_instance;

	private bool mouseHover;

	public Image image;

	public EventTrigger eventTrigger;

	public void Awake()
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected O, but got Unknown
		image = ((Component)this).GetComponent<Image>();
		image.sprite = Main.buttonSprite;
		eventTrigger = ((Component)this).GetComponent<EventTrigger>();
		foreach (EventTrigger.Entry trigger in eventTrigger.triggers)
		{
			((UnityEventBase)trigger.callback).RemoveAllListeners();
		}
		eventTrigger.triggers.Clear();
		EventTrigger.Entry val = new EventTrigger.Entry
		{
			eventID = (EventTriggerType)0
		};
		((UnityEvent<BaseEventData>)(object)val.callback).AddListener((UnityAction<BaseEventData>)delegate
		{
			OnPointerEnter();
		});
		eventTrigger.triggers.Add(val);
		EventTrigger.Entry val2 = new EventTrigger.Entry
		{
			eventID = (EventTriggerType)1
		};
		((UnityEvent<BaseEventData>)(object)val2.callback).AddListener((UnityAction<BaseEventData>)delegate
		{
			OnPointerExit();
		});
		eventTrigger.triggers.Add(val2);
		EventTrigger.Entry val3 = new EventTrigger.Entry
		{
			eventID = (EventTriggerType)4
		};
		((UnityEvent<BaseEventData>)(object)val3.callback).AddListener((UnityAction<BaseEventData>)delegate
		{
			OnPointerClick();
		});
		eventTrigger.triggers.Add(val3);
	}

	public void OnPointerEnter()
	{
		if ((Object)(object)Player.main.currentSub == (Object)(object)control_instance.subroot)
		{
			mouseHover = true;
		}
	}

	public void OnPointerExit()
	{
		if ((Object)(object)Player.main.currentSub == (Object)(object)control_instance.subroot)
		{
			HandReticle.main.SetIcon((HandReticle.IconType)1, 1f);
			mouseHover = false;
		}
	}

	public void OnPointerClick()
	{
		if (control_instance.isPiloting)
		{
			control_instance.Cannon_Camera.GetComponent<CannonCamera>().EnterCamera();
		}
	}

	private void Update()
	{
		if (mouseHover)
		{
			HandReticle.main.SetText((HandReticle.TextType)0, Localization.Translate(Localization.ItemName), false, (GameInput.Button)44);
		}
	}
}
