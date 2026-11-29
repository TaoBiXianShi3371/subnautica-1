using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Handlers;
using UnityEngine;
using UWE;

namespace SMLHelper.V2.Assets
{
    /// <summary>
    /// Compatibility stand-in for the SMLHelper prefab hierarchy. Registration is
    /// delegated to Nautilus CustomPrefab so that the original ClassID / TechType
    /// mapping is preserved without touching the 380+ original source files.
    /// </summary>
    public abstract class ModPrefab
    {
        public string ClassID { get; protected set; }
        public string PrefabFileName { get; protected set; }
        public TechType TechType { get; protected set; }

        protected ModPrefab(string classId, string prefabFileName, TechType techType = TechType.None)
        {
            ClassID = classId;
            PrefabFileName = prefabFileName;
            TechType = techType;
        }

        public virtual GameObject GetGameObject() => null;

        public virtual IEnumerator GetGameObjectAsync(IOut<GameObject> gameObject)
        {
            gameObject.Set(GetGameObject());
            yield break;
        }

        protected virtual void ProcessPrefab(GameObject gameObject) { }
    }

    public class SpawnLocation
    {
        public Vector3 Position { get; }
        public Vector3 EulerAngles { get; }
        public SpawnLocation(Vector3 position, Vector3 eulerAngles = default(Vector3))
        {
            Position = position;
            EulerAngles = eulerAngles;
        }
    }

    public class SpawnInfo
    {
        public TechType TechType { get; }
        public Vector3 Position { get; }
        public Quaternion Rotation { get; }
        public SpawnInfo(TechType techType, Vector3 position, Quaternion rotation)
        {
            TechType = techType;
            Position = position;
            Rotation = rotation;
        }
    }

    public abstract class Spawnable : ModPrefab
    {
        public delegate void PatchEvent();

        protected PatchEvent OnStartedPatching;
        protected PatchEvent OnFinishedPatching;

        public string FriendlyName { get; protected set; }
        public string Description { get; protected set; }
        public bool IsPatched { get; private set; }

        public virtual string AssetsFolder => Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        public virtual string IconFileName => ClassID + ".png";
        public virtual Vector2int SizeInInventory => new Vector2int(1, 1);
        public virtual bool HasSprite => false;
        public virtual List<SpawnLocation> CoordinatedSpawns => null;
        public virtual WorldEntityInfo EntityInfo => null;

        public virtual TechGroup GroupForPDA => (TechGroup)14;
        public virtual TechCategory CategoryForPDA => (TechCategory)24;
        public virtual TechType RequiredForUnlock => TechType.None;
        public virtual List<TechType> CompoundTechsForUnlock => null;
        public virtual bool AddScannerEntry => false;
        public virtual int FragmentsToScan => 1;
        public virtual float TimeToScanFragment => 2f;
        public virtual bool DestroyFragmentOnScan => false;
        public virtual bool UnlockedAtStart => false;
        public virtual string DiscoverMessage => null;
        public virtual PDAEncyclopedia.EntryData EncyclopediaEntryData => null;

        protected virtual Sprite GetItemSprite()
        {
            string path = Path.Combine(AssetsFolder, IconFileName);
            return File.Exists(path) ? Nautilus.Utility.ImageUtils.LoadSpriteFromFile(path) : null;
        }

        protected virtual SMLHelper.V2.Crafting.TechData GetBlueprintRecipe() => null;

        protected Spawnable(string classId, string friendlyName, string description)
            : base(classId, classId + "Prefab", TechType.None)
        {
            FriendlyName = friendlyName;
            Description = description;
        }

        public void Patch()
        {
            if (IsPatched) return;

            OnStartedPatching?.Invoke();

            try
            {
                // Register the ORIGINAL English text in the English row and a
                // translated Chinese row. Nautilus keys a TechType name by
                // techType.ToString() == ClassID. Never feed an already
                // localized string into WithTechType: that used to put Chinese
                // into the English row, so switching language showed English.
                string englishName = FriendlyName;
                string englishDescription = Description;
                string chineseName = FcsLocalization.Translate("Chinese (Simplified)", FriendlyName.Trim());
                string chineseDescription = FcsLocalization.Translate("Chinese (Simplified)", Description.Trim());

                PrefabInfo info = PrefabInfo.WithTechType(ClassID, englishName, englishDescription, "English", false, null);
                TechType = info.TechType;
                SMLHelper.V2.Handlers.TechTypeHandler.Remember(ClassID, TechType);

                // Nautilus keys a TechType's display name by its ClassID.
                // Explicitly register both language rows so switching
                // language (or a fallback lookup) never shows the raw ClassID.
                try
                {
                    if (!string.IsNullOrEmpty(chineseName) && !string.Equals(chineseName, englishName))
                    {
                        Nautilus.Handlers.LanguageHandler.SetLanguageLine(ClassID, chineseName,
                            "Chinese (Simplified)");
                        Nautilus.Handlers.LanguageHandler.SetLanguageLine(ClassID + "Description",
                            chineseDescription, "Chinese (Simplified)");
                        // TooltipFactory.techTypeTooltipStrings is a
                        // CachedEnumString<TechType>("Tooltip_"), so vanilla
                        // tooltips look up "Tooltip_" + techType.ToString().
                        // Without this row the game falls back to the English
                        // description even when the item name is Chinese.
                        string[] tooltipKeys = {
                            "Tooltip_" + ClassID,
                            "Tooltip_" + ((int)TechType),
                            "Tooltip_" + ClassID + "Description",
                            ClassID + "_Description"
                        };
                        foreach (string tooltipKey in tooltipKeys)
                        {
                            Nautilus.Handlers.LanguageHandler.SetLanguageLine(
                                tooltipKey, chineseDescription, "Chinese (Simplified)");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("[FCS] TechType language line failed for " + ClassID + ": " + ex.Message);
                }

                try
                {
                    Sprite icon = GetItemSprite();
                    if (icon != null) info.WithIcon(icon);
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("[FCS] Failed to load icon for " + ClassID + ": " + ex.Message);
                }

                var prefab = new CustomPrefab(info);
                Func<GameObject> factory = () =>
                {
                    GameObject go = GetGameObject();
                    FcsLocalization.LocalizeChildText(go);
                    return go;
                };
                prefab.SetGameObject(factory);

                try
                {
                    var scanning = prefab.SetUnlock(RequiredForUnlock, FragmentsToScan);
                    scanning.WithPdaGroupCategory(GroupForPDA, CategoryForPDA);
                    if (this is Buildable) scanning.SetBuildable(true);
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("[FCS] PDA registration incomplete for " + ClassID + ": " + ex.Message);
                }

                var recipe = GetBlueprintRecipe();
                if (recipe != null)
                {
                    try
                    {
                        CraftDataHandler.SetRecipeData(TechType, SmlConvert.ToNautilus(recipe));
                    }
                    catch (Exception ex)
                    {
                        Debug.LogWarning("[FCS] Recipe registration failed for " + ClassID + ": " + ex.Message);
                    }
                }

                prefab.Register();
                FcsPrefabRegistry.Register(ClassID, TechType, factory);

                try
                {
                    CraftDataHandler.SetItemSize(TechType, SizeInInventory);
                    if (this is Equipable equipable)
                    {
                        CraftDataHandler.SetEquipmentType(TechType, equipable.EquipmentType);
                        CraftDataHandler.SetQuickSlotType(TechType, equipable.QuickSlotType);
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("[FCS] Item metadata incomplete for " + ClassID + ": " + ex.Message);
                }

                try
                {
                    var spawns = CoordinatedSpawns;
                    if (spawns != null)
                    {
                        foreach (var spawn in spawns)
                        {
                            SMLHelper.V2.Handlers.CoordinatedSpawnsHandler.RegisterCoordinatedSpawn(
                                new SpawnInfo(TechType, spawn.Position, Quaternion.Euler(spawn.EulerAngles)));
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("[FCS] Coordinated spawn failed for " + ClassID + ": " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                Debug.LogError("[FCS] Failed to register prefab " + ClassID + ": " + ex);
            }
            finally
            {
                IsPatched = true;
                OnFinishedPatching?.Invoke();
            }
        }
    }

    public abstract class PdaItem : Spawnable
    {
        protected PdaItem(string classId, string friendlyName, string description)
            : base(classId, friendlyName, description) { }
    }

    public abstract class Buildable : PdaItem
    {
        protected Buildable(string classId, string friendlyName, string description)
            : base(classId, friendlyName, description) { }
    }

    public abstract class Craftable : PdaItem
    {
        protected Craftable(string classId, string friendlyName, string description)
            : base(classId, friendlyName, description) { }

        public virtual Type FabricatorType => null;
        public virtual string[] StepsToFabricatorTab => null;
        public virtual float CraftingTime => 0f;
    }

    public abstract class Equipable : PdaItem
    {
        protected Equipable(string classId, string friendlyName, string description)
            : base(classId, friendlyName, description) { }

        public abstract EquipmentType EquipmentType { get; }
        public virtual QuickSlotType QuickSlotType => QuickSlotType.Selectable;
    }
}
