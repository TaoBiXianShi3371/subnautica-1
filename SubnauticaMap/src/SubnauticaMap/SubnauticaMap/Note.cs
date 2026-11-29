using UnityEngine;
using Object = UnityEngine.Object;
using UnityEngine.UI;

namespace SubnauticaMap;

public class Note
{
	public Image image;

	public string text = "";

	public string map = "";

	public Vector2 position;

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

	public void Rescale()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if ((((Object)(object)image) != null))
		{
			((Transform)((Graphic)image).rectTransform).localScale = Vector3.one * Controller.Settings.iconsScale;
		}
	}

	public void Destroy()
	{
		Object.Destroy((Object)(object)((Component)image).gameObject);
	}
}
