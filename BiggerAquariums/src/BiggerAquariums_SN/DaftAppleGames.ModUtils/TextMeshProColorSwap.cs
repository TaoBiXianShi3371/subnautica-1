using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DaftAppleGames.ModUtils;

internal class TextMeshProColorSwap : MonoBehaviour
{
	[SerializeField]
	private bool resetToWhiteOnDisable;

	private void OnDisable()
	{
		if (resetToWhiteOnDisable)
		{
			MakeTextWhite();
		}
	}

	public void MakeTextBlack()
	{
		TextMeshProUGUI[] componentsInChildren = this.GetComponentsInChildren<TextMeshProUGUI>();
		Selectable val2 = default(Selectable);
		foreach (TextMeshProUGUI val in componentsInChildren)
		{
			Transform parent = val.transform.parent;
			if ((parent != null) && parent.gameObject.TryGetComponent<Selectable>(out val2) && !val2.interactable)
			{
				break;
			}
			val.color = Color.black;
		}
	}

	public void MakeTextWhite()
	{
		TextMeshProUGUI[] componentsInChildren = this.GetComponentsInChildren<TextMeshProUGUI>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].color = Color.white;
		}
	}
}
