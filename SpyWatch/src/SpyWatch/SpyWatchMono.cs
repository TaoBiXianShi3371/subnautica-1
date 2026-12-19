using System.Collections.Generic;
using System.IO;
using System.Reflection;
using EquippableItemIcons.API;
using Nautilus.Utility;
using UnityEngine;
using UtilityStuffs;

namespace SpyWatch;

internal class SpyWatchMono : MonoBehaviour
{
    private const string EnableCloakSoundPath = "event:/sub/cyclops/install_mod";

    private const string DisableCloakSoundPath = "event:/tools/builder/remove";

    public static ActivatedEquippableItem itemIcon;

    private Player player;

    // Original material arrays captured when the player spawns, keyed by the renderer's GameObject instance id.
    private readonly Dictionary<int, Material[]> originalMaterials = new Dictionary<int, Material[]>();

    public void Awake()
    {
        player = GetComponent<Player>();
        if (player == null)
        {
            return;
        }

        foreach (Renderer renderer in player.GetComponentsInChildren<Renderer>())
        {
            originalMaterials[renderer.gameObject.GetInstanceID()] = renderer.materials;
        }

        Sprite iconSprite = ImageUtils.LoadSpriteFromFile(
            Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Assets", "SpyWatchIconRotate.png"),
            TextureFormat.BC7);

        if (itemIcon == null)
        {
            itemIcon = new ActivatedEquippableItem("spyWatchIcon", iconSprite, SpyWatchItem.thisTechType);
            itemIcon.backgroundSprite = iconSprite;
            itemIcon.ActivateSound = Utility.GetFmodAsset(EnableCloakSoundPath);
            itemIcon.DeactivateSound = Utility.GetFmodAsset(DisableCloakSoundPath);
            Registries.RegisterHudItemIcon(itemIcon);
        }
        else
        {
            // The icon is shared across Player instances; clear any stale cloak state from a previous world.
            itemIcon.active = false;
        }

        itemIcon.activateKey = QMod.config.SpyWatchKey;
        itemIcon.Deactivate += Deactivate;
        itemIcon.Activate += Activate;
    }

    private void OnDestroy()
    {
        if (itemIcon == null)
        {
            return;
        }

        itemIcon.Deactivate -= Deactivate;
        itemIcon.Activate -= Activate;
    }

    public void Deactivate()
    {
        if (player == null)
        {
            return;
        }

        foreach (Renderer renderer in player.GetComponentsInChildren<Renderer>())
        {
            if (originalMaterials.TryGetValue(renderer.gameObject.GetInstanceID(), out Material[] original))
            {
                renderer.materials = original;
            }
        }
    }

    public void Activate()
    {
        if (player == null || QMod.CloakMaterial == null)
        {
            return;
        }

        Transform body = player.transform.Find("body");
        if (body == null)
        {
            return;
        }

        foreach (Renderer renderer in body.GetComponentsInChildren<Renderer>())
        {
            if (renderer.GetComponentInParent<PlayerTool>() != null)
            {
                continue;
            }

            Transform parent = renderer.transform.parent;
            if (parent != null && parent.name.Contains("PDA"))
            {
                continue;
            }

            Material[] materials = renderer.materials;
            for (int i = 0; i < materials.Length; i++)
            {
                materials[i] = QMod.CloakMaterial;
            }
            renderer.materials = materials;
        }
    }
}
