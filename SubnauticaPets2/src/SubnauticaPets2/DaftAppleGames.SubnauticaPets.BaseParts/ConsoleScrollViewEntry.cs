using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DaftAppleGames.SubnauticaPets.BaseParts;

public class ConsoleScrollViewEntry : MonoBehaviour
{
	[SerializeField]
	private Image backgroundImage;

	[SerializeField]
	private Button button;

	[SerializeField]
	private TMP_Text nameText;

	internal Button Button => button;

	internal void SetText(string text)
	{
		nameText.text = text;
	}

	internal void SetBackgroundColor(Color newColor)
	{
		Color color = newColor;
		color.a = 128f;
		((Graphic)backgroundImage).color = color;
	}

	internal void SetTextColor(Color newColor)
	{
		((Graphic)nameText).color = newColor;
	}
}
