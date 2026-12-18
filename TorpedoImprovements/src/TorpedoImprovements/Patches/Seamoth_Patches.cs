using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine;

namespace TorpedoImprovements.Patches;

public static class Seamoth_Patches
{
    private static readonly AccessTools.FieldRef<Vehicle, bool[]> QuickSlotToggled =
        AccessTools.FieldRefAccess<Vehicle, bool[]>("quickSlotToggled");

    private static readonly AccessTools.FieldRef<Vehicle, float[]> QuickSlotTimeUsed =
        AccessTools.FieldRefAccess<Vehicle, float[]>("quickSlotTimeUsed");

    private static readonly AccessTools.FieldRef<Vehicle, float[]> QuickSlotCooldown =
        AccessTools.FieldRefAccess<Vehicle, float[]>("quickSlotCooldown");

    private static readonly AccessTools.FieldRef<CyclopsVehicleStorageTerminalManager, Vehicle> CurrentVehicle =
        AccessTools.FieldRefAccess<CyclopsVehicleStorageTerminalManager, Vehicle>("currentVehicle");

    [HarmonyPatch(typeof(SeaMoth), "Start")]
    private static class SeaMoth_Start_Patch
    {
        private static bool Prefix(SeaMoth __instance)
        {
            if (__instance.GetComponent<PrimaryTorpedo>() == null)
            {
                PrimaryTorpedo primary = __instance.gameObject.AddComponent<PrimaryTorpedo>();
                TorpedoType[] torpedoTypes = __instance.torpedoTypes;
                if (torpedoTypes != null)
                {
                    primary.Types = torpedoTypes.Where(t => t != null).Select(t => t.techType).ToList();
                }
            }

            Transform leftSilo = __instance.transform.Find("TorpedoSiloLeft");
            Transform rightSilo = __instance.transform.Find("TorpedoSiloRight");
            if (leftSilo == null || rightSilo == null)
            {
                Main.Log.LogWarning("SeaMoth torpedo silo transforms not found; extra torpedo bays are disabled.");
                return true;
            }

            GameObject siloLeft = leftSilo.gameObject;
            GameObject siloRight = rightSilo.gameObject;

            GameObject upperLeft = Object.Instantiate(siloLeft);
            upperLeft.name = "TorpedoSiloUpperLeft";
            upperLeft.transform.SetParent(__instance.transform, false);
            upperLeft.transform.localPosition += new Vector3(0f, 0.2f, 0f);

            GameObject upperRight = Object.Instantiate(siloRight);
            upperRight.name = "TorpedoSiloUpperRight";
            upperRight.transform.SetParent(__instance.transform, false);
            upperRight.transform.localPosition += new Vector3(0f, 0.2f, 0f);

            SubRoot parentSubRoot = __instance.GetComponentInParent<SubRoot>();
            bool dockedInCyclops = __instance.docked && parentSubRoot != null && !parentSubRoot.isBase;

            GameObject[] silos = { siloLeft, siloRight, upperLeft, upperRight };
            for (int i = 0; i < silos.Length; i++)
            {
                int index = i;
                GameObject silo = silos[i];
                if (silo == null)
                {
                    continue;
                }

                GenericHandTarget handTarget = silo.GetComponent<GenericHandTarget>();
                if (handTarget != null)
                {
                    handTarget.onHandHover.RemoveAllListeners();
                    handTarget.onHandHover.AddListener(e => __instance.OnHoverTorpedoStorageEx(index, e.transform));
                    handTarget.onHandClick.RemoveAllListeners();
                    handTarget.onHandClick.AddListener(e => __instance.OpenTorpedoStorageEx(index, e.transform));
                }

                CapsuleCollider capsule = silo.GetComponent<CapsuleCollider>();
                if (capsule != null)
                {
                    capsule.height /= 2f;
                    capsule.radius /= 2f;
                }
                silo.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
            }

            if (dockedInCyclops)
            {
                foreach (Collider collider in __instance.GetComponentsInChildren<Collider>())
                {
                    collider.enabled = false;
                }
            }

            return true;
        }
    }

    [HarmonyPatch(typeof(SeaMoth), "OnDockedChanged")]
    private static class SeaMoth_OnDockedChanged_Patch
    {
        private static void Postfix(SeaMoth __instance, bool docked, Vehicle.DockType dockType)
        {
            bool enableSilos = dockType != Vehicle.DockType.Cyclops;
            string[] siloNames =
            {
                "TorpedoSiloLeft",
                "TorpedoSiloRight",
                "TorpedoSiloUpperLeft",
                "TorpedoSiloUpperRight",
            };
            foreach (string siloName in siloNames)
            {
                Transform silo = __instance.transform.Find(siloName);
                if (silo == null)
                {
                    continue;
                }
                Collider collider = silo.GetComponent<Collider>();
                if (collider != null)
                {
                    collider.enabled = enableSilos;
                }
            }
        }
    }

    [HarmonyPatch(typeof(SeaMoth), "Update")]
    private static class SeaMoth_Update_Patch
    {
        private static void Postfix(SeaMoth __instance)
        {
            if (!__instance.GetPilotingMode())
            {
                return;
            }

            Player player = Player.main;
            PDA pda = player != null ? player.GetPDA() : null;
            if (pda != null && pda.isInUse)
            {
                return;
            }

            HandReticle reticle = HandReticle.main;
            if (reticle == null)
            {
                return;
            }

            string changeTorpedo = LanguageCache.GetButtonFormat("Change Torpedo (<color=#ADF8FFFF>{0}</color>)", GameInput.Button.Deconstruct);
            string accessTorpedo = "";
            bool[] toggled = QuickSlotToggled(__instance);
            if (toggled != null)
            {
                for (int i = 0; i < toggled.Length; i++)
                {
                    if (!toggled[i])
                    {
                        continue;
                    }
                    InventoryItem slotItem = __instance.GetSlotItem(i);
                    if (slotItem != null && slotItem.item != null && slotItem.item.GetTechType() == TechType.SeamothTorpedoModule)
                    {
                        accessTorpedo = LanguageCache.GetButtonFormat("\nAccess Torpedo Storage (<color=#ADF8FFFF>{0}</color>)", GameInput.Button.AltTool);
                        break;
                    }
                }
            }

            string exitText = LanguageCache.GetButtonFormat("PressToExit", GameInput.Button.Exit);
            reticle.SetTextRaw(HandReticle.TextType.Use, exitText);
            reticle.SetTextRaw(HandReticle.TextType.UseSubscript, changeTorpedo + accessTorpedo);
        }
    }

    [HarmonyPatch(typeof(CyclopsVehicleStorageTerminalManager), "StorageButtonClick")]
    private static class CyclopsVehicleStorageTerminalManager_StorageButtonClick_Patch
    {
        private static bool Prefix(CyclopsVehicleStorageTerminalManager __instance, CyclopsVehicleStorageTerminalManager.VehicleStorageType type, int slotID)
        {
            Vehicle vehicle = CurrentVehicle(__instance);
            if (vehicle == null)
            {
                return false;
            }

            if (type == CyclopsVehicleStorageTerminalManager.VehicleStorageType.Torpedo)
            {
                SeaMoth seamoth = vehicle.GetComponent<SeaMoth>();
                if (seamoth != null)
                {
                    seamoth.OpenTorpedoStorageEx(slotID, __instance.transform);
                    return false;
                }
            }

            return true;
        }
    }

    [HarmonyPatch(typeof(SeaMoth), "OpenTorpedoStorage")]
    private static class Seamoth_OpenTorpedoStorage_Patch
    {
        private static bool Prefix()
        {
            return false;
        }
    }

    [HarmonyPatch(typeof(SeaMoth), "OnHoverTorpedoStorage")]
    private static class Seamoth_OnHoverTorpedoStorage_Patch
    {
        private static bool Prefix()
        {
            return false;
        }
    }

    [HarmonyPatch(typeof(SeaMoth), "OnOpenTorpedoStorage")]
    private static class Seamoth_OnOpenTorpedoStorage_Patch
    {
        private static bool Prefix()
        {
            return false;
        }
    }

    [HarmonyPatch(typeof(SeaMoth), "OnUpgradeModuleChange")]
    private static class Seamoth_OnUpgradeModuleChange_Patch
    {
        private static bool Prefix(SeaMoth __instance, int slotID, TechType techType, bool added)
        {
            if (techType != TechType.SeamothTorpedoModule)
            {
                return true;
            }

            if (added)
            {
                ItemsContainer container = __instance.GetStorageInSlot(slotID, techType);
                if (container != null)
                {
                    TorpedoType[] torpedoTypes = __instance.torpedoTypes;
                    if (torpedoTypes != null)
                    {
                        container.SetAllowedTechTypes(torpedoTypes.Where(t => t != null).Select(t => t.techType).ToArray());
                    }
                    container.Resize(Settings.TorpedoStorageWidth.Value, Settings.TorpedoStorageHeight.Value);
                }
            }

            if (slotID == 2 || slotID == 3)
            {
                Transform upperSilo = __instance.transform.Find(slotID == 2 ? "TorpedoSiloUpperLeft" : "TorpedoSiloUpperRight");
                if (upperSilo != null)
                {
                    upperSilo.gameObject.SetActive(added);
                }
            }

            return true;
        }
    }

    [HarmonyPatch(typeof(SeaMoth), "IsAllowedToRemove")]
    private static class Seamoth_IsAllowedToRemove_Patch
    {
        private static bool Prefix(SeaMoth __instance, ref bool __result, Pickupable pickupable, bool verbose)
        {
            if (pickupable == null || pickupable.GetTechType() != TechType.SeamothTorpedoModule)
            {
                return true;
            }

            SeamothStorageContainer container = pickupable.GetComponent<SeamothStorageContainer>();
            if (container == null)
            {
                return true;
            }

            bool empty = container.container == null || container.container.count == 0;
            if (verbose && !empty)
            {
                ErrorMessage.AddDebug(Language.main.Get("Torpedo silo is not empty"));
            }
            __result = empty;
            return false;
        }
    }

    [HarmonyPatch(typeof(SeaMoth), "OnUpgradeModuleUse")]
    private static class Seamoth_OnUpgradeModuleUse_Patch
    {
        private static bool Prefix(SeaMoth __instance, TechType techType, int slotID)
        {
            if (techType != TechType.SeamothTorpedoModule)
            {
                return true;
            }

            Transform[] silos =
            {
                __instance.transform.Find("TorpedoSiloLeft"),
                __instance.transform.Find("TorpedoSiloRight"),
                __instance.transform.Find("TorpedoSiloUpperLeft"),
                __instance.transform.Find("TorpedoSiloUpperRight"),
            };
            if (slotID < 0 || slotID >= silos.Length)
            {
                return true;
            }

            Transform muzzle = silos[slotID];
            ItemsContainer container = __instance.GetStorageInSlot(slotID, TechType.SeamothTorpedoModule);
            if (muzzle == null || container == null)
            {
                return true;
            }

            if (container.count == 0)
            {
                ErrorMessage.AddError(Language.main.Get("VehicleTorpedoNoAmmo"));
                return false;
            }

            TechType primaryType = TechType.None;
            PrimaryTorpedo primary = __instance.GetComponent<PrimaryTorpedo>();
            if (primary != null)
            {
                primaryType = primary.PrimaryTorpedoType;
            }
            else if (__instance.torpedoTypes != null && __instance.torpedoTypes.Length > 0 && __instance.torpedoTypes[0] != null)
            {
                primaryType = __instance.torpedoTypes[0].techType;
            }

            TorpedoType torpedoType = null;
            if (__instance.torpedoTypes != null)
            {
                List<TorpedoType> sorted = __instance.torpedoTypes.ToList();
                sorted.Sort((a, b) => PrimaryTorpedo.TorpedoSortOrder(a, primaryType).CompareTo(PrimaryTorpedo.TorpedoSortOrder(b, primaryType)));
                foreach (TorpedoType candidate in sorted)
                {
                    if (candidate != null && container.Contains(candidate.techType))
                    {
                        torpedoType = candidate;
                        break;
                    }
                }
            }

            bool fired = Vehicle.TorpedoShot(container, torpedoType, muzzle);
            if (fired && container.count == 0)
            {
                Utils.PlayFMODAsset(__instance.torpedoDisarmed, __instance.transform, 1f);
            }
            if (fired)
            {
                float[] timeUsed = QuickSlotTimeUsed(__instance);
                float[] cooldown = QuickSlotCooldown(__instance);
                if (timeUsed != null && cooldown != null && slotID < timeUsed.Length && slotID < cooldown.Length)
                {
                    timeUsed[slotID] = Time.time;
                    cooldown[slotID] = Settings.TorpedoShotCooldown.Value;
                }
            }

            return false;
        }
    }

    [HarmonyPatch(typeof(uGUI_SeamothHUD), "Update")]
    private static class uGUI_SeamothHUD_Update_Patch
    {
        private static bool Prefix(uGUI_SeamothHUD __instance)
        {
            if (__instance.root == null)
            {
                return true;
            }

            Transform parent = __instance.root.transform.parent;
            if (parent == null || parent.Find("TorpedoHud") != null)
            {
                return true;
            }

            GameObject hudObject = new GameObject("TorpedoHud", typeof(RectTransform));
            hudObject.transform.SetParent(parent, false);
            RectTransformExtensions.SetParams((RectTransform)hudObject.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), parent);
            hudObject.AddComponent<TorpedoHudController>();
            return true;
        }
    }

    private static bool AllowTorpedoRemoval(Pickupable pickupable, bool verbose)
    {
        return true;
    }

    public static void OpenTorpedoStorageEx(this SeaMoth seamoth, int slotID, Transform useTransform)
    {
        if (seamoth == null || seamoth.modules.GetCount(TechType.SeamothTorpedoModule) <= 0)
        {
            return;
        }

        ItemsContainer container = seamoth.GetStorageInSlot(slotID, TechType.SeamothTorpedoModule);
        if (container == null)
        {
            return;
        }

        Inventory.main.ClearUsedStorage();
        container.isAllowedToRemove = AllowTorpedoRemoval;
        container.Resize(Settings.TorpedoStorageWidth.Value, Settings.TorpedoStorageHeight.Value);
        Inventory.main.SetUsedStorage(container, false);

        PDA pda = Player.main != null ? Player.main.GetPDA() : null;
        if (pda != null)
        {
            pda.Open(PDATab.Inventory, useTransform);
        }
    }

    public static void OnHoverTorpedoStorageEx(this SeaMoth seamoth, int slotID, Transform useTransform)
    {
        if (seamoth == null)
        {
            return;
        }

        ItemsContainer container = seamoth.GetStorageInSlot(slotID, TechType.SeamothTorpedoModule);
        if (container == null)
        {
            return;
        }

        HandReticle reticle = HandReticle.main;
        Language language = Language.main;
        if (reticle == null || language == null)
        {
            return;
        }

        string title = string.Format("{0} {1}", language.Get("SeamothTorpedoStorage"), slotID + 1);
        List<string> lines = new List<string>();
        TorpedoType[] torpedoTypes = seamoth.torpedoTypes;
        if (torpedoTypes != null)
        {
            foreach (TorpedoType torpedoType in torpedoTypes)
            {
                if (torpedoType == null)
                {
                    continue;
                }
                int count = container.GetCount(torpedoType.techType);
                if (count > 0)
                {
                    lines.Add(language.Get(torpedoType.techType) + " x" + count);
                }
            }
        }

        reticle.SetTextRaw(HandReticle.TextType.Hand, title);
        reticle.SetTextRaw(HandReticle.TextType.HandSubscript, lines.Count > 0 ? string.Join("\n", lines.ToArray()) : language.Get("Empty"));
        reticle.SetIcon(HandReticle.IconType.Hand, 1f);
    }
}
