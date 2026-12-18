using UnityEngine;
using UnityEngine.UI;

namespace TorpedoImprovements;

internal class TorpedoHudIcon : MonoBehaviour
{
    private const int TextSize = 18;
    private const float IconSize = 60f;

    private static readonly Color TextNoneColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);
    private static readonly Color IconNoneColor = new Color(1f, 1f, 1f, 0.3f);

    private uGUI_Icon icon;
    private Text text;
    private TechType techType = TechType.None;
    private int count = -1;

    public RectTransform rectTransform => transform as RectTransform;

    private void InitializeIcon()
    {
        if (icon == null)
        {
            icon = new GameObject("Icon", typeof(RectTransform)).AddComponent<uGUI_Icon>();
            RectTransformExtensions.SetParams(icon.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), transform);
            RectTransformExtensions.SetSize(icon.rectTransform, IconSize, IconSize);
            icon.raycastTarget = false;
        }
    }

    private void InitializeText()
    {
        if (text == null)
        {
            text = UiUtils.CreateText("Text", transform, TextSize, TextAnchor.UpperRight, Color.white);
            RectTransformExtensions.SetSize(text.rectTransform, IconSize, IconSize);
        }
    }

    public void SetTechType(TechType type)
    {
        if (techType != type)
        {
            techType = type;
            InitializeIcon();
            icon.sprite = SpriteManager.Get(techType);
        }
    }

    public void SetCount(int count)
    {
        if (count != this.count)
        {
            this.count = count;
            InitializeText();
            text.text = "x" + count;
            text.color = count == 0 ? TextNoneColor : Color.white;
            InitializeIcon();
            icon.color = count == 0 ? IconNoneColor : Color.white;
        }
    }

    public void Refresh(SeaMoth seamoth, int slotID)
    {
        ItemsContainer container = seamoth != null ? seamoth.GetStorageInSlot(slotID, TechType.SeamothTorpedoModule) : null;
        if (container != null)
        {
            SetCount(container.GetCount(techType));
        }
    }
}
