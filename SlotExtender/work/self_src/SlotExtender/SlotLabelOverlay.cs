using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SlotExtender;

internal sealed class SlotLabelOverlay : MonoBehaviour
{
	private void Awake()
	{
		foreach (UiSlot uiSlot in SlotHelper.UiSlots)
		{
			if (uiSlot.LabelIndex >= 0)
			{
				Transform val = FindSlot(uiSlot.SlotName);
				if ((Object)(object)val != (Object)null)
				{
					AddLabel(val, SlotConfig.KeyLabel(uiSlot.LabelIndex));
				}
			}
		}
	}

	private Transform FindSlot(string slotName)
	{
		uGUI_EquipmentSlot[] componentsInChildren = ((Component)this).GetComponentsInChildren<uGUI_EquipmentSlot>(true);
		foreach (uGUI_EquipmentSlot val in componentsInChildren)
		{
			if (val.slot == slotName)
			{
				return ((Component)val).transform;
			}
		}
		return null;
	}

	private static void AddLabel(Transform parent, string text)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		TextMeshProUGUI val = CreateLabel();
		if (!((Object)(object)val == (Object)null))
		{
			((Component)val).gameObject.layer = ((Component)parent).gameObject.layer;
			((Object)((Component)val).gameObject).name = "SlotKeyLabel";
			((TMP_Text)val).transform.SetParent(parent, false);
			((TMP_Text)val).transform.localScale = Vector3.one;
			((TMP_Text)val).text = text;
			((TMP_Text)val).fontSize = 17f;
			((Graphic)val).color = SlotConfig.SlotTextColor;
			((TMP_Text)val).alignment = (TextAlignmentOptions)514;
			((Graphic)val).raycastTarget = false;
			RectTransform rectTransform = ((TMP_Text)val).rectTransform;
			rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
			rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
			rectTransform.pivot = new Vector2(0.5f, 0.5f);
			rectTransform.sizeDelta = new Vector2(100f, 40f);
			rectTransform.anchoredPosition = new Vector2(0f, 70f);
			((Component)val).gameObject.SetActive(true);
			((Behaviour)val).enabled = true;
		}
	}

	private static TextMeshProUGUI CreateLabel()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)HandReticle.main != (Object)null && (Object)(object)HandReticle.main.compTextHand != (Object)null)
		{
			return Object.Instantiate<TextMeshProUGUI>(HandReticle.main.compTextHand);
		}
		TextMeshProUGUI val = new GameObject("SlotKeyLabel").AddComponent<TextMeshProUGUI>();
		if ((Object)(object)TMP_Settings.defaultFontAsset != (Object)null)
		{
			((TMP_Text)val).font = TMP_Settings.defaultFontAsset;
		}
		return val;
	}
}
