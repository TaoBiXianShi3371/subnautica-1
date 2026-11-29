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

        /// <summary>
        /// When true the prefab, TechType and recipe are still registered (so old
        /// saves and existing instances keep working) but the item is never added
        /// to the Builder menu or the PDA databank. The store hands purchases
        /// straight to the player now, so the drone logistics parts no longer have
        /// a purpose - the code stays, the blueprint is hidden.
        /// </summary>
        public virtual bool HiddenFromBuildMenu => false;
        public virtual List<TechType> CompoundTechsForUnlock => null;
        public virtual bool AddScannerEntry => false;
        public virtual int FragmentsToScan => 1;
        public virtual float TimeToScanFragment => 2f;
        public virtual bool DestroyFragmentOnScan => false;
        // Matches the original SMLHelper.PdaItem default: an item with no
        // prerequisite is known from the start. Hard-coding false here put
        // every FCS TechType into Nautilus' "LockedWithNoUnlocks" set, so no
        // FCS blueprint ever appeared in the builder or the PDA.
        public virtual bool UnlockedAtStart =>
            RequiredForUnlock == TechType.None && CompoundTechsForUnlock == null;
        public virtual string DiscoverMessage => null;
        public virtual PDAEncyclopedia.EntryData EncyclopediaEntryData => null;

        /// <summary>
        /// For a kit, the English device name that its label was built from.
        /// Lets FcsLocalization resolve "{0} Kit"-style templates.
        /// </summary>
        public virtual string KitItemName => null;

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

        private IEnumerator CreatePrefabAsync(IOut<GameObject> result)
        {
            var task = new TaskResult<GameObject>();
            yield return GetGameObjectAsync(task);

            GameObject go = task.Get();
            if (go != null)
            {
                FcsLocalization.LocalizeChildText(go);
                FCS_AlterraHub.Helpers.MaterialHelpers.EnsureEmissivePartGlow(go, 1.6f);
                // Nautilus caches the factory result as the prefab template;
                // an active template is copied active and logs a duplication
                // warning ("Adding prefab ... while it is active").
                go.SetActive(false);
            }
            result.Set(go);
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
                string chineseName = FcsLocalization.LocalizeKit("Chinese (Simplified)", FriendlyName.Trim(), KitItemName);
                string chineseDescription = FcsLocalization.LocalizeKit("Chinese (Simplified)", Description.Trim(), KitItemName);

                bool hiddenFromMenu = HiddenFromBuildMenu;

                // Every FCS blueprint is unconditional now: Nautilus adds the
                // TechType to PDAData.defaultTech, so it is known from the first
                // frame in both new games and existing saves. The hidden logistics
                // parts are excluded on purpose (they must not appear anywhere).
                bool unlockAtStart = !hiddenFromMenu;
                PrefabInfo info = PrefabInfo.WithTechType(ClassID, englishName, englishDescription,
                    "English", unlockAtStart, null);
                TechType = info.TechType;
                SMLHelper.V2.Handlers.TechTypeHandler.Remember(ClassID, TechType);
                // Hidden items stay out of KnownTech as well: unlocking them would
                // put an unobtainable entry in the player's databank.
                if (!hiddenFromMenu) FcsBlueprints.Register(TechType, unlockAtStart);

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

                    // Every FCS fixture uses the fcs01_BLEC emissive material. The
                    // bundle ships it with the Standard shader, where _GlowStrength
                    // does not exist, so lamps lit the room but their own housing
                    // stayed dark. Force the emission on for every prefab.
                    FCS_AlterraHub.Helpers.MaterialHelpers.EnsureEmissivePartGlow(go, 1.6f);
                    return go;
                };

                // Register asynchronously: several FCS buildables are cloned from
                // a vanilla prefab (SofaBase uses the Starship Chair) which can
                // only be fetched through CraftData.GetPrefabForTechTypeAsync in
                // current builds. The synchronous lookup returned null, so the
                // builder had no ghost for sofas / bar stool / toilet.
                prefab.SetGameObject((Func<IOut<GameObject>, IEnumerator>)CreatePrefabAsync);

                try
                {
                    var scanning = prefab.SetUnlock(RequiredForUnlock, FragmentsToScan);
                    if (!hiddenFromMenu)
                    {
                        scanning.WithPdaGroupCategory(GroupForPDA, CategoryForPDA);
                        if (this is Buildable) scanning.SetBuildable(true);
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("[FCS] PDA registration incomplete for " + ClassID + ": " + ex.Message);
                }

                var recipe = GetBlueprintRecipe();                if (recipe != null)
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

                // Craftables never reached any crafting tree before: Nautilus
                // registers Buildables in the builder menu, but the legacy
                // FabricatorType / StepsToFabricatorTab pair had no consumer in
                // the compatibility layer. The Wind Surfer operator (built on
                // the Mobile Vehicle Bay) was therefore missing from every menu.
                if (this is Craftable craftable && craftable.FabricatorType != CraftTree.Type.None)
                {
                    try
                    {
                        Nautilus.Handlers.CraftTreeHandler.AddCraftingNode(
                            craftable.FabricatorType, TechType,
                            craftable.StepsToFabricatorTab ?? new string[0]);
                    }
                    catch (Exception ex)
                    {
                        Debug.LogWarning("[FCS] Crafting node failed for " + ClassID + ": " + ex.Message);
                    }
                }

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

        // Upstream SMLHelper declares this as CraftTree.Type; nothing in the
        // compat layer consumes it, but the FCS sources override it.
        public virtual CraftTree.Type FabricatorType => CraftTree.Type.None;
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
