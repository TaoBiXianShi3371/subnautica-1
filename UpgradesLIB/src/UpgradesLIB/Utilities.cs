using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BepInEx;
using Nautilus.Handlers;
using UnityEngine;
using UnityEngine.UI;

namespace UpgradesLIB;

public static class Utilities
{
    private static readonly Dictionary<BaseUnityPlugin, List<EquipmentType>> Types = new Dictionary<BaseUnityPlugin, List<EquipmentType>>();

    public static IEnumerator CreateUpgradesContainer(TechType tech, string equipmentTypeName, string storageName, string storageClassID, string label, int totalSlots, BaseUnityPlugin owner, Action<GameObject> method = null)
    {
        return CreateUpgradesContainer<ModdedUpgradeConsoleInput>(tech, equipmentTypeName, storageName, storageClassID, label, totalSlots, owner, method);
    }

    public static IEnumerator CreateUpgradesContainer<T>(TechType tech, string equipmentTypeName, string storageName, string storageClassID, string label, int totalSlots, BaseUnityPlugin owner, Action<GameObject> method = null) where T : ModdedUpgradeConsoleInput
    {
        if (EnumHandler.ModdedEnumExists<EquipmentType>(equipmentTypeName))
        {
            ErrorMessage.AddError("Equipment type of name " + equipmentTypeName + " already exists!");
        }
        else
        {
            EquipmentType equipmentType = EnumHandler.AddEntry<EquipmentType>(equipmentTypeName).Value;
            if (!Types.ContainsKey(owner))
            {
                Types.Add(owner, new List<EquipmentType> { equipmentType });
            }
            else
            {
                Types[owner].Add(equipmentType);
            }
        }

        CoroutineTask<GameObject> task = CraftData.GetPrefabForTechTypeAsync(tech, true);
        yield return task;
        GameObject prefab = task.GetResult();
        if (prefab == null)
        {
            Plugin.Logger?.LogWarning($"Could not load prefab for {tech}; upgrade container not created.");
            yield break;
        }
        GameObject child = new GameObject(storageName);
        child.transform.SetParent(prefab.transform, false);
        ChildObjectIdentifier cOI = child.AddComponent<ChildObjectIdentifier>();
        cOI.ClassId = storageClassID;
        T component = prefab.AddComponent<T>();
        if (!EnumHandler.TryGetValue(equipmentTypeName, out EquipmentType foundType))
        {
            yield break;
        }
        string[] slots = new string[totalSlots];
        for (int i = 0; i < totalSlots; i++)
        {
            string slotName = foundType.ToString() + (i + 1);
            slots[i] = slotName;
            Equipment.slotMapping.Add(slotName, foundType);
        }
        DataTypes.Slots.Add(new DataTypes(slots, tech));
        DataTypes.Equipment.Add(tech, slots);
        DataTypes.Labels.Add(tech, label);
        DataTypes.ChildObjects.Add(tech, storageName);
        method?.Invoke(prefab);
    }

    public static uGUI_EquipmentSlot CloneSlots(uGUI_Equipment equipment, DataTypes moddedUpgradeConsoleInput, string copyTarget = "SeamothModule", string imageTarget = "Seamoth", Vector3[] slotPositions = null, float scale = 1f)
    {
        string[] strings = moddedUpgradeConsoleInput.Strings;
        if (strings == null || strings.Length == 0)
        {
            return null;
        }
        uGUI_EquipmentSlot slot = CloneSlot(equipment, copyTarget + "1", strings[0], scale);
        if (slot == null)
        {
            return null;
        }
        if (imageTarget != null)
        {
            Transform imageTransform = slot.transform.Find(imageTarget);
            Image image = imageTransform != null ? imageTransform.GetComponent<Image>() : null;
            if (image != null)
            {
                image.sprite = SpriteManager.Get(moddedUpgradeConsoleInput.TechType);
                image.SetNativeSize();
                Color color = image.color;
                image.color = new Color(0f, color.g / 1.4f, color.b, 0.25f);
                image.rectTransform.localScale = Vector3.one * 2f;
            }
        }
        if (slotPositions != null)
        {
            slot.transform.localPosition = slotPositions[0];
        }
        for (int i = 1; i < strings.Length; i++)
        {
            uGUI_EquipmentSlot extra = CloneSlot(equipment, $"{copyTarget}{Mathf.Min(4, i + 1)}", strings[i], scale);
            if (extra != null && slotPositions != null && i < slotPositions.Length)
            {
                extra.transform.localPosition = slotPositions[i];
            }
        }
        return slot;
    }

    private static uGUI_EquipmentSlot CloneSlot(uGUI_Equipment equipmentMenu, string childName, string newSlotName, float scale)
    {
        Transform template = equipmentMenu.transform.Find(childName);
        if (template == null)
        {
            return null;
        }
        Transform clone = UnityEngine.Object.Instantiate(template, equipmentMenu.transform);
        clone.localScale = Vector3.one * scale;
        clone.name = newSlotName;
        uGUI_EquipmentSlot component = clone.GetComponent<uGUI_EquipmentSlot>();
        if (component != null)
        {
            component.slot = newSlotName;
        }
        return component;
    }

    public static List<EquipmentType> ClaimEquipmentTypes(BaseUnityPlugin owner)
    {
        if (!Types.ContainsKey(owner))
        {
            Plugin.Logger?.LogError("No Equipment Types to claim for plugin " + owner.name);
            return null;
        }
        return Types[owner];
    }

    public static ModdedUpgradeConsoleInput GetPanel(GameObject instance, string storageName, string storageClassID = null)
    {
        return GetPanel<ModdedUpgradeConsoleInput>(instance, storageName, storageClassID);
    }

    public static T GetPanel<T>(GameObject instance, string storageName, string storageClassID = null) where T : ModdedUpgradeConsoleInput
    {
        if (instance == null)
        {
            return null;
        }
        if (instance.TryGetComponent(out T result))
        {
            return result;
        }
        Transform container = instance.transform.Find(storageName);
        if (container != null)
        {
            foreach (Transform item in container)
            {
                if (item.TryGetComponent(out T childResult))
                {
                    return childResult;
                }
            }
        }
        ChildObjectIdentifier[] componentsInChildren = instance.GetComponentsInChildren<ChildObjectIdentifier>();
        foreach (ChildObjectIdentifier identifier in componentsInChildren)
        {
            if (identifier.ClassId.Equals(storageClassID) && identifier.TryGetComponent(out T found))
            {
                return found;
            }
        }
        return null;
    }

    public static void Recover(this Equipment equipment, Transform root, IEnumerable<string> slots)
    {
        string[] slotArray = slots as string[] ?? slots.ToArray();
        foreach (Transform item in root)
        {
            if (!item.TryGetComponent(out Pickupable pickupable))
            {
                Plugin.Logger?.LogWarning($"[{GameAccess.EquipmentLabel(equipment)}] Found non-item ({item.gameObject}), destroying...");
                UnityEngine.Object.Destroy(item.gameObject);
                continue;
            }
            if (slotArray.All(slot => equipment.GetItemInSlot(slot) != null))
            {
                Plugin.Logger?.LogWarning($"[{GameAccess.EquipmentLabel(equipment)}] Found extra item ({pickupable.gameObject}), destroying...");
                UnityEngine.Object.Destroy(pickupable.gameObject);
                continue;
            }
            InventoryItem inventoryItem = new InventoryItem(pickupable);
            if (!slotArray.Any(slot => equipment.AddItem(slot, inventoryItem, false)))
            {
                Plugin.Logger?.LogWarning($"[{GameAccess.EquipmentLabel(equipment)}] Found invalid item ({pickupable.gameObject}), destroying...");
                UnityEngine.Object.Destroy(pickupable.gameObject);
            }
        }
    }
}
