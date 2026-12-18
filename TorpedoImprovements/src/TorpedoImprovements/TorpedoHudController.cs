using System.Collections.Generic;
using TorpedoImprovements.Patches;
using UnityEngine;

namespace TorpedoImprovements;

internal class TorpedoHudController : MonoBehaviour
{
    private readonly List<TorpedoHud> huds = new List<TorpedoHud>();

    private GameObject root;
    private TorpedoHudIcon hudIcon;

    public RectTransform rectTransform => transform as RectTransform;

    private void Awake()
    {
        root = new GameObject("Root");
        root.transform.SetParent(transform, false);

        for (int i = 0; i < 4; i++)
        {
            TorpedoHud hud = new GameObject("Torpedo" + i, typeof(RectTransform)).AddComponent<TorpedoHud>();
            hud.transform.SetParent(root.transform, false);
            hud.Initialize(i);
            huds.Add(hud);
        }

        hudIcon = new GameObject("HudIcon", typeof(RectTransform)).AddComponent<TorpedoHudIcon>();
        RectTransformExtensions.SetParams(hudIcon.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), root.transform);
        hudIcon.gameObject.SetActive(false);
        hudIcon.rectTransform.anchoredPosition = new Vector2(0f, Settings.HudIconYOffset.Value);
    }

    private void Update()
    {
        SeaMoth seamoth = null;
        PDA pda = null;
        Player player = Player.main;
        if (player != null)
        {
            Vehicle vehicle = player.GetVehicle();
            seamoth = vehicle as SeaMoth;
            pda = player.GetPDA();
        }

        bool visible = seamoth != null && (pda == null || !pda.isInUse);
        if (root.activeSelf != visible)
        {
            root.SetActive(visible);
        }
        if (!visible)
        {
            return;
        }

        hudIcon.gameObject.SetActive(false);
        for (int i = 0; i < huds.Count; i++)
        {
            TorpedoHud hud = huds[i];
            ItemsContainer container = seamoth.GetStorageInSlot(i, TechType.SeamothTorpedoModule);
            hud.gameObject.SetActive(container != null);
            if (hud.IsActive && container != null && container.count > 0)
            {
                TechType next = hud.GetNextTorpedoType(seamoth);
                hudIcon.gameObject.SetActive(next != TechType.None);
                if (next != TechType.None)
                {
                    hudIcon.SetTechType(next);
                    hudIcon.SetCount(container.GetCount(next));
                }
            }
        }

        if (GameInput.GetButtonDown(GameInput.Button.Deconstruct))
        {
            PrimaryTorpedo primary = seamoth.GetComponent<PrimaryTorpedo>();
            if (primary != null)
            {
                primary.Next();
                foreach (TorpedoHud hud in huds)
                {
                    hud.Reset(seamoth);
                }
            }
        }

        if (GameInput.GetButtonDown(GameInput.Button.AltTool))
        {
            for (int i = 0; i < huds.Count; i++)
            {
                if (!huds[i].IsActive)
                {
                    continue;
                }
                seamoth.OpenTorpedoStorageEx(i, null);
                break;
            }
        }
    }
}
