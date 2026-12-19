using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SeamothAirBladder.UI;

public class SeamothAirBladderBar
{
	private Image? barImage;

	private GameObject? barRoot;

	private int lastKnownSlotIndex = -1;

	private static Material? cachedIconBarMaterial;

	public float FillAmount
	{
		get
		{
			if (barImage == null)
			{
				return 0f;
			}

			return barImage.fillAmount;
		}
		set
		{
			if (barImage != null)
			{
				barImage.fillAmount = Mathf.Clamp01(value);
			}
		}
	}

	public Color BarColor
	{
		get
		{
			if (barImage == null)
			{
				return Color.white;
			}

			return barImage.color;
		}
		set
		{
			if (barImage != null)
			{
				barImage.color = value;
			}
		}
	}

	public void Create()
	{
		Transform parent = FindSeamothHUDParent();
		if (parent != null)
		{
			CreateBarWithShaderProps(parent, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(67f, 67f), 37f, 8f, 0.1f);
		}
	}

	private Transform? FindSeamothHUDParent()
	{
		Canvas[] canvases = Object.FindObjectsOfType<Canvas>();
		Canvas[] array = canvases;
		foreach (Canvas canvas in array)
		{
			if (canvas.name != "ScreenCanvas")
			{
				continue;
			}

			Transform hud = canvas.transform.Find("HUD");
			if (hud == null)
			{
				continue;
			}

			Transform content = hud.Find("Content");
			if (content == null)
			{
				continue;
			}

			Transform quickSlots = content.Find("QuickSlots");
			if (quickSlots == null)
			{
				continue;
			}

			foreach (Transform child in quickSlots)
			{
				if (!child.name.StartsWith("QuickSlot Icon"))
				{
					continue;
				}

				Transform foreground = child.Find("Foreground");
				if (foreground != null)
				{
					uGUI_Icon icon = foreground.GetComponent<uGUI_Icon>();
					if (icon != null && icon.sprite != null &&
						icon.sprite.name.IndexOf("seamothairbladder", StringComparison.OrdinalIgnoreCase) >= 0 &&
						child.GetComponent<uGUI_ItemIcon>() != null)
					{
						return child;
					}
				}
			}

			return null;
		}

		return null;
	}

	private void CreateBarWithShaderProps(Transform parent, Vector2 parentAnchor, Vector2 offset, Vector2 size, float radius, float width, float cut)
	{
		barRoot = new GameObject("AirBladderBar_BG");
		barRoot.transform.SetParent(parent, false);
		RectTransform rootRect = barRoot.AddComponent<RectTransform>();
		rootRect.anchorMin = parentAnchor;
		rootRect.anchorMax = parentAnchor;
		rootRect.pivot = new Vector2(0.5f, 0.5f);
		rootRect.sizeDelta = size;
		rootRect.anchoredPosition = offset;

		Image backgroundImage = barRoot.AddComponent<Image>();
		backgroundImage.color = new Color(0f, 0f, 0f, 0f);
		backgroundImage.raycastTarget = false;

		GameObject barObject = new GameObject("AirBladderBar");
		barObject.transform.SetParent(barRoot.transform, false);
		RectTransform barRect = barObject.AddComponent<RectTransform>();
		barRect.anchorMin = new Vector2(0.5f, 0.5f);
		barRect.anchorMax = new Vector2(0.5f, 0.5f);
		barRect.pivot = new Vector2(0.5f, 0.5f);
		barRect.sizeDelta = size;
		barRect.anchoredPosition = Vector2.zero;

		Image image = barObject.AddComponent<Image>();
		image.sprite = null;
		image.type = Image.Type.Simple;
		image.color = Color.white;

		Material material = cachedIconBarMaterial;
		if (material == null)
		{
			material = (cachedIconBarMaterial = Resources.FindObjectsOfTypeAll<Material>().FirstOrDefault((Material m) => m.name == "UI/IconBar"));
		}

		if (material != null)
		{
			Material instanceMaterial = image.material = new Material(material);
			instanceMaterial.SetFloat("_Radius", radius);
			instanceMaterial.SetFloat("_Width", width);
			instanceMaterial.SetFloat("_Cut", cut);
			instanceMaterial.SetFloat("_Value", 1f);
			instanceMaterial.SetVector("_Size", new Vector4(size.x, size.y, 0f, 0f));
			instanceMaterial.SetFloat("_Antialias", 1.5f);
			instanceMaterial.SetFloat("_Edge", 2.3f);
			instanceMaterial.SetColor("_ColorBackground", new Color(0.212f, 0.318f, 0.525f, 1f));
			instanceMaterial.SetColor("_ColorEdge", new Color(0.867f, 0.961f, 0.996f, 0.7f));
			instanceMaterial.SetFloat("_Value0", 0.2f);
			instanceMaterial.SetFloat("_Value1", 0.5f);
			instanceMaterial.SetFloat("_Value2", 0.8f);
			instanceMaterial.SetColor("_Color0", new Color(0.816f, 0.447f, 0.325f, 1f));
			instanceMaterial.SetColor("_Color1", new Color(0.976f, 0.839f, 0.341f, 1f));
			instanceMaterial.SetColor("_Color2", new Color(0.643f, 0.843f, 0.412f, 1f));
		}
		else
		{
			Plugin.Log?.LogError("UI/IconBar material not found!");
		}

		if (barImage == null)
		{
			barImage = image;
		}
	}

	public void Update(float airRemaining, float airCapacity)
	{
		if (barImage == null)
		{
			return;
		}

		float fill = Mathf.Clamp01(airRemaining / airCapacity);
		Material material = barImage.material;
		if (material != null)
		{
			material.SetFloat("_Value", fill);
		}
	}

	public void RefreshPosition()
	{
		Transform slot = FindSlotWithAirBladderModule();
		if (slot == null)
		{
			HideBar();
			return;
		}

		int slotIndex = GetSlotIndex(slot);
		if (slotIndex != lastKnownSlotIndex)
		{
			if (barRoot == null)
			{
				CreateBarWithShaderProps(slot, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(67f, 67f), 37f, 8f, 0.1f);
			}
			else
			{
				barRoot.transform.SetParent(slot, false);
				RectTransform rect = barRoot.GetComponent<RectTransform>();
				if (rect != null)
				{
					rect.anchorMin = new Vector2(0.5f, 0.5f);
					rect.anchorMax = new Vector2(0.5f, 0.5f);
					rect.pivot = new Vector2(0.5f, 0.5f);
					rect.anchoredPosition = Vector2.zero;
				}

				barRoot.SetActive(true);
			}

			lastKnownSlotIndex = slotIndex;
		}
		else if (barRoot != null && !barRoot.activeSelf)
		{
			barRoot.SetActive(true);
		}
	}

	private Transform? FindSlotWithAirBladderModule()
	{
		Canvas[] canvases = Object.FindObjectsOfType<Canvas>();
		Canvas[] array = canvases;
		foreach (Canvas canvas in array)
		{
			if (canvas.name != "ScreenCanvas")
			{
				continue;
			}

			Transform hud = canvas.transform.Find("HUD");
			Transform content = hud != null ? hud.Find("Content") : null;
			Transform quickSlots = content != null ? content.Find("QuickSlots") : null;
			if (quickSlots == null)
			{
				continue;
			}

			foreach (Transform child in quickSlots)
			{
				if (!child.name.StartsWith("QuickSlot Icon"))
				{
					continue;
				}

				Transform foreground = child.Find("Foreground");
				if (foreground != null)
				{
					uGUI_Icon icon = foreground.GetComponent<uGUI_Icon>();
					if (icon != null && icon.sprite != null &&
						icon.sprite.name.IndexOf("seamothairbladder", StringComparison.OrdinalIgnoreCase) >= 0 &&
						child.GetComponent<uGUI_ItemIcon>() != null)
					{
						return child;
					}
				}
			}
		}

		return null;
	}

	private int GetSlotIndex(Transform slot)
	{
		if (slot.parent == null)
		{
			return -1;
		}

		int index = 0;
		foreach (Transform sibling in slot.parent)
		{
			if (sibling.name.StartsWith("QuickSlot Icon"))
			{
				if (sibling == slot)
				{
					return index;
				}

				index++;
			}
		}

		return -1;
	}

	public bool IsPositioned()
	{
		if (barRoot != null && barRoot.activeSelf)
		{
			return lastKnownSlotIndex >= 0;
		}

		return false;
	}

	public void HideBar()
	{
		if (barRoot != null && barRoot.activeSelf)
		{
			barRoot.SetActive(false);
		}

		lastKnownSlotIndex = -1;
	}

	public void DestroyBar()
	{
		if (barRoot != null)
		{
			Object.Destroy(barRoot);
		}

		barRoot = null;
		barImage = null;
		lastKnownSlotIndex = -1;
	}
}
