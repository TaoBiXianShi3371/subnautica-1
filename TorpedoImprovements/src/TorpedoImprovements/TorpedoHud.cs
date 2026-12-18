using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace TorpedoImprovements;

internal class TorpedoHud : MonoBehaviour
{
    private const int SlotTextSize = 40;

    private readonly List<TorpedoHudIcon> icons = new List<TorpedoHudIcon>();

    private int slotID;
    private Image background;
    private Image activeIndicator;
    private Text slotText;
    private SeaMoth subscribedSeaMoth;

    public RectTransform rectTransform => transform as RectTransform;

    public bool IsActive => activeIndicator != null && activeIndicator.gameObject.activeSelf;

    public void Initialize(int slot)
    {
        slotID = slot;

        background = new GameObject("Background", typeof(RectTransform)).AddComponent<Image>();
        RectTransformExtensions.SetParams(background.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), transform);
        background.sprite = ImageUtils.Load9SliceSprite(Main.GetAssetPath("Background.png"), new RectOffset(60, 60, 0, 0), default, 100f, SpriteMeshType.Tight);
        background.type = Image.Type.Sliced;
        background.color = new Color(0f, 0f, 0f, Settings.HudBackgroundAlpha.Value);
        background.raycastTarget = false;

        activeIndicator = new GameObject("ActiveIndicator", typeof(RectTransform)).AddComponent<Image>();
        activeIndicator.sprite = ImageUtils.LoadSprite(Main.GetAssetPath("Selected.png"), default, 100f, SpriteMeshType.Tight);
        RectTransformExtensions.SetParams(activeIndicator.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), transform);
        RectTransformExtensions.SetSize(activeIndicator.rectTransform, 60f, 60f);
        activeIndicator.raycastTarget = false;
        activeIndicator.gameObject.AddComponent<Outline>();
        activeIndicator.gameObject.AddComponent<Shadow>();
        activeIndicator.transform.localScale = new Vector3(slotID % 2 != 0 ? 1f : -1f, 1f, 1f);
        activeIndicator.gameObject.SetActive(false);

        slotText = UiUtils.CreateText("SlotText", transform, SlotTextSize, TextAnchor.MiddleCenter, Color.white);
        RectTransformExtensions.SetSize(slotText.rectTransform, 100f, 100f);
        slotText.text = (slotID + 1).ToString();

        int hudXOffset = Settings.HudXOffset.Value;
        int hudXSpacing = Settings.HudXSpacing.Value;
        int hudYOffset = Settings.HudYOffset.Value;
        int hudYSpacing = Settings.HudYSpacing.Value;
        Vector2[] positions =
        {
            new Vector2(-hudXOffset, hudYOffset),
            new Vector2(hudXOffset, hudYOffset),
            new Vector2(-hudXOffset - hudXSpacing, hudYOffset + hudYSpacing),
            new Vector2(hudXOffset + hudXSpacing, hudYOffset + hudYSpacing),
        };
        rectTransform.anchoredPosition = positions[Mathf.Clamp(slotID, 0, positions.Length - 1)];
    }

    internal TechType GetNextTorpedoType(SeaMoth seamoth)
    {
        ItemsContainer container = seamoth != null ? seamoth.GetStorageInSlot(slotID, TechType.SeamothTorpedoModule) : null;
        if (container == null || container.count == 0)
        {
            return TechType.None;
        }

        TorpedoType[] torpedoTypes = seamoth.torpedoTypes;
        if (torpedoTypes != null)
        {
            foreach (TorpedoType torpedoType in torpedoTypes)
            {
                if (torpedoType != null && container.GetCount(torpedoType.techType) > 0)
                {
                    return torpedoType.techType;
                }
            }
        }
        return TechType.None;
    }

    private void Update()
    {
        Player player = Player.main;
        Vehicle vehicle = player != null ? player.GetVehicle() : null;
        SeaMoth seamoth = vehicle as SeaMoth;
        if (seamoth == null || seamoth.torpedoTypes == null)
        {
            return;
        }

        if (subscribedSeaMoth != seamoth || icons.Count != seamoth.torpedoTypes.Length)
        {
            if (subscribedSeaMoth != null)
            {
                subscribedSeaMoth.onToggle -= OnTorpedoToggle;
            }
            CreateIcons(seamoth);
            seamoth.onToggle += OnTorpedoToggle;
            subscribedSeaMoth = seamoth;
        }

        foreach (TorpedoHudIcon icon in icons)
        {
            icon.Refresh(seamoth, slotID);
        }
    }

    private void OnDestroy()
    {
        if (subscribedSeaMoth != null)
        {
            subscribedSeaMoth.onToggle -= OnTorpedoToggle;
            subscribedSeaMoth = null;
        }
    }

    private void OnTorpedoToggle(int slot, bool state)
    {
        if (slot == slotID && activeIndicator != null)
        {
            activeIndicator.gameObject.SetActive(state);
        }
    }

    private void CreateIcons(SeaMoth seamoth)
    {
        DestroyIcons();
        TorpedoType[] torpedoTypes = seamoth.torpedoTypes;
        if (torpedoTypes == null)
        {
            return;
        }

        foreach (TorpedoType torpedoType in torpedoTypes)
        {
            if (torpedoType == null)
            {
                continue;
            }
            TechType techType = torpedoType.techType;
            TorpedoHudIcon icon = new GameObject(techType + "Icon", typeof(RectTransform)).AddComponent<TorpedoHudIcon>();
            RectTransformExtensions.SetParams(icon.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), transform);
            icon.SetTechType(techType);
            icon.rectTransform.anchoredPosition = new Vector2((slotID % 2 != 0 ? 1 : -1) * (icons.Count + 1) * 60, 0f);
            icons.Add(icon);
        }

        if (background != null)
        {
            float width = (icons.Count + 1) * 60 + 10;
            float height = 70;
            RectTransformExtensions.SetSize(background.rectTransform, width, height);
            background.rectTransform.anchoredPosition = new Vector2((slotID % 2 != 0 ? 1 : -1) * icons.Count * 60 / 2f, 0f);
        }
    }

    private void DestroyIcons()
    {
        foreach (TorpedoHudIcon icon in icons)
        {
            if (icon != null)
            {
                Destroy(icon.gameObject);
            }
        }
        icons.Clear();
    }

    public void Reset(SeaMoth seamoth)
    {
        if (seamoth == null || seamoth.torpedoTypes == null || icons.Count != seamoth.torpedoTypes.Length)
        {
            return;
        }

        for (int i = 0; i < seamoth.torpedoTypes.Length; i++)
        {
            TorpedoType torpedoType = seamoth.torpedoTypes[i];
            if (torpedoType == null)
            {
                continue;
            }
            icons[i].SetTechType(torpedoType.techType);
            icons[i].Refresh(seamoth, slotID);
        }
    }
}
