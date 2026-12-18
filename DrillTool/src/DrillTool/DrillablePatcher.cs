using System.Collections.Generic;
using HarmonyLib;
using Nautilus.Handlers;
using UnityEngine;

namespace DrillTool;

[HarmonyPatch(typeof(Drillable))]
public class DrillablePatcher
{
    private static bool invalidatedAutoCollect;

    public static void RegisterConsoleCommands()
    {
        ConsoleCommandsHandler.RegisterConsoleCommand("RestoreDrillable", typeof(DrillablePatcher), "RestoreDrillable", null);
        ConsoleCommandsHandler.RegisterConsoleCommand("CrumbleDrillable", typeof(DrillablePatcher), "CrumbleDrillable", null);
    }

    [HarmonyPatch("HoverDrillable")]
    [HarmonyPrefix]
    public static bool HoverDrillable(Drillable __instance)
    {
        Inventory inventory = Inventory.Get();
        if (inventory == null)
        {
            return true;
        }

        DrillTool drillTool = inventory.GetHeldTool() as DrillTool;
        if (drillTool != null)
        {
            HandReticle.main.SetText(HandReticle.TextType.Hand, Language.main.GetFormat<string>("DrillResource", Language.main.Get(__instance.primaryTooltip)), false, GameInput.Button.RightHand);
            HandReticle.main.SetText(HandReticle.TextType.HandSubscript, __instance.secondaryTooltip, true, GameInput.Button.None);
            HandReticle.main.SetIcon(HandReticle.IconType.Drill, 1f);
            return false;
        }

        return true;
    }

    [HarmonyPatch("OnDrill")]
    [HarmonyPrefix]
    public static bool OnDrill(Drillable __instance, Vector3 position, Exosuit exo, out GameObject hitObject)
    {
        hitObject = null;
        __instance.lootPinataOnSpawn = exo != null || Plugin.ModConfig.DrillToolAutoCollect;
        invalidatedAutoCollect = false;
        return true;
    }

    [HarmonyPatch("ManagedUpdate")]
    [HarmonyPrefix]
    public static bool ManagedUpdate(Drillable __instance)
    {
        if (invalidatedAutoCollect)
        {
            return true;
        }
        if (!Plugin.ModConfig.DrillToolAutoCollect)
        {
            return true;
        }
        if (PrivateAccess.IsDrillingExo(__instance))
        {
            return true;
        }

        List<GameObject> lootPinataObjects = PrivateAccess.GetLootPinataObjects(__instance);
        if (lootPinataObjects.Count <= 0)
        {
            return true;
        }

        Player main = Player.main;
        if (main == null)
        {
            return true;
        }

        Inventory inventory = Inventory.Get();
        if (inventory == null)
        {
            return true;
        }

        if (!(inventory.GetHeldTool() is DrillTool) || main.GetVehicle() != null)
        {
            invalidatedAutoCollect = true;
            lootPinataObjects.Clear();
            return true;
        }

        List<GameObject> collected = new List<GameObject>();
        foreach (GameObject lootPinataObject in lootPinataObjects)
        {
            if (lootPinataObject == null)
            {
                collected.Add(lootPinataObject);
                continue;
            }

            Vector3 targetPosition = main.transform.position + new Vector3(0f, 0.6f, 0f);
            lootPinataObject.transform.position = Vector3.Lerp(lootPinataObject.transform.position, targetPosition, Time.deltaTime * 5f);
            if (Vector3.Distance(lootPinataObject.transform.position, targetPosition) > 2f)
            {
                continue;
            }

            Pickupable pickupable = lootPinataObject.GetComponentInChildren<Pickupable>();
            if (pickupable != null)
            {
                if (!inventory.HasRoomFor(pickupable))
                {
                    ErrorMessage.AddMessage(Language.main.Get("ContainerCantFit"));
                }
                else
                {
                    ErrorMessage.AddMessage(Language.main.Get(pickupable.GetTechName()) + " " + Language.main.Get("AddedToInventory"));
                    uGUI_IconNotifier.main.Play(pickupable.GetTechType(), uGUI_IconNotifier.AnimationType.From);
                    pickupable.Initialize();
                    InventoryItem item = new InventoryItem(pickupable);
                    inventory.container.UnsafeAdd(item);
                    pickupable.PlayPickupSound();
                }
                collected.Add(lootPinataObject);
            }
        }

        if (collected.Count > 0)
        {
            foreach (GameObject item in collected)
            {
                lootPinataObjects.Remove(item);
            }
        }

        return true;
    }

    public static void RestoreDrillable()
    {
        Drillable drillable = FindNearestDrillable();
        if (drillable != null)
        {
            drillable.Restore();
            ErrorMessage.AddMessage($"Drillable \"{PrivateAccess.GetDominantResourceType(drillable)}\" restored");
        }
    }

    public static void CrumbleDrillable()
    {
        Drillable drillable = FindNearestDrillable();
        if (drillable != null)
        {
            Crumble(drillable);
            ErrorMessage.AddMessage($"Drillable \"{PrivateAccess.GetDominantResourceType(drillable)}\" crumbled");
        }
    }

    private static Drillable FindNearestDrillable(float maxDistance = 10f)
    {
        Drillable result = null;
        float nearest = maxDistance;
        Drillable[] drillables = Object.FindObjectsOfType<Drillable>();
        foreach (Drillable drillable in drillables)
        {
            float distance = Vector3.Distance(Player.main.transform.position, drillable.transform.position);
            if (distance < nearest)
            {
                nearest = distance;
                result = drillable;
            }
        }

        return result;
    }

    public static void Crumble(Drillable drillable)
    {
        GameObject hitObject = null;
        MeshRenderer[] renderers = PrivateAccess.GetRenderers(drillable);
        for (int i = 0; i < drillable.health.Length; i++)
        {
            if (!(drillable.health[i] <= 0f))
            {
                drillable.health[i] = Mathf.Epsilon;
                Bounds bounds = UWE.Utils.GetEncapsulatedAABB(renderers[i].gameObject, -1);
                drillable.OnDrill(bounds.center, null, out hitObject);
            }
        }
    }
}
