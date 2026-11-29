using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using FCS_AlterraHub.Model.Utilities;
using FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono;
using FCS_AlterraHub.Mono;
using FCS_AlterraHub.Patches;
using FCS_AlterraHub.Registration;
using FCS_AlterraHub.Systems;
using FCSCommon.Utilities;
using FMOD;
using SMLHelper.V2.Crafting;
using SMLHelper.V2.Utility;
using UnityEngine;
using Object = UnityEngine.Object;
using UWE;
#if SUBNAUTICA_STABLE
using Newtonsoft.Json;
#else
using Newtonsoft.Json;
#endif


namespace FCS_AlterraHub.Configuration
{
    internal class Mod
    {
        private static ModSaver _saveObject;
        private static SaveData _saveData;
        public const string ModPackID = "AlterraHub";

        internal static string SaveDataFilename => $"{ModPackID}SaveData.json";

        internal static string KnownDevicesPath => Application.persistentDataPath + "/FCStudiosKnownDevices.dat";
        private const string KnownDevicesFilename = "KnownDevices.json";
        internal const string AssetBundleName = "fcsalterrahubbundle";



        internal const string AlterraHubClassID = "AlterraHub";

        internal const string KitClassID = "FCSKit";
        internal const string KitFriendly = "FCS Kit";
        internal const string KitDescription = "A Kit for FCS items";
        internal const string KitPrefabName = "MainConstructionKit";

        internal const string DebitCardClassID = "DebitCard";
        internal const string DebitCardFriendly = "Alterra Debit Card";
        internal const string DebitCardDescription = "This card lets you access your Alterra Account. You must have this card with you to make Alterra Hub purchases.";
        internal const string CardPrefabName = "CreditCard";
        internal static TechType DebitCardTechType { get; set; }
        
        internal const string AlterraHubDepotClassID = "AlterraHubDepot";
        internal const string AlterraHubDepotFriendly = "AlterraHub Depot";
        internal const string AlterraHubDepotDescription = "Holds delivered AlterraHub Orders for pickup.";
        internal const string AlterraHubDepotPrefabName = "AlterraHubDepot";
        internal const string AlterraHubDepotTabID = "AHD";

        internal const string DronePortPadHubNewClassID = "DronePortPad";
        internal const string DronePortPadHubNewKitClassID = "DronePortPad_Kit";
        internal const string DronePortPadHubNewFriendly = "Transport Drone Terminal";
        internal const string DronePortPadHubNewDescription = "Receives Transport Drones to transfer items to and from the AlterraHub Depot.";
        internal const string DronePortPadHubNewTabID = "DPP";

        internal const string AlterraHubStationClassID = "AlterraHubStation";
        internal const string AlterraHubStationFriendly = "AlterraHub Station";
        internal const string AlterraHubStationDescription = "N/A";
        internal const string AlterraHubStationPrefabName = "AlterraHubFabStation";

        internal static TechType AlterraHubDepotTechType { get; set; }
        internal const string OreConsumerTabID = "OC";

        internal static TechType OreConsumerTechType { get; set; }
        internal static Action<SaveData> OnDataLoaded { get; set; }
        internal static Action<List<KnownDevice>> OnDevicesDataLoaded { get; set; }

#if SUBNAUTICA
        internal static SMLHelper.V2.Crafting.TechData AlterraHubDepotIngredients => new()
#elif BELOWZERO
                internal static RecipeData AlterraHubDepotIngredients => new RecipeData
#endif
        {
            craftAmount = 1,
            Ingredients =
            {
                new Ingredient(TechType.Glass, 2),
                new Ingredient(TechType.TitaniumIngot, 1),
                new Ingredient(TechType.WiringKit, 1),
                new Ingredient(TechType.ComputerChip, 1)
            }
        };

        public static Dictionary<TechType, float> HeightRestrictions { get; set; } = new()
        {
            {TechType.BloodVine,.03f},
            {TechType.Creepvine,.03f},
            {TechType.MelonPlant,.5f},
            {TechType.AcidMushroom,0.3752623f},
            {TechType.WhiteMushroom,0.3752623f},
            {TechType.PurpleTentacle,0.398803f},
            {TechType.BulboTree,0.1638541f},
            {TechType.OrangeMushroom,0.3261985f},
            {TechType.PurpleVasePlant,0.3261985f},
            {TechType.HangingFruitTree,0.1932445f},
            {TechType.PurpleVegetablePlant,0.3793474f},
            {TechType.FernPalm,0.3770215f},
            {TechType.OrangePetalsPlant,0.2895765f},
            {TechType.PinkMushroom,0.5093553f},
            {TechType.PurpleRattle,0.5077053f},
            {TechType.PinkFlower,0.3104943f},
            //{TechType.PurpleTentacle,0.2173283f},
            {TechType.SmallKoosh,0.3104943f},
            {TechType.GabeSFeather,0.2198986f},
            {TechType.MembrainTree,0.1574817f},
            {TechType.BluePalm,0.4339138f},
            {TechType.EyesPlant,0.2179814f},
            {TechType.RedBush,0.1909147f},
            {TechType.RedGreenTentacle,0.2514144f},
            {TechType.RedConePlant,0.1909147f},
            {TechType.SpikePlant,0.2668017f},
            {TechType.SeaCrown,0.2668017f},
            {TechType.PurpleStalk,0.2668017f},
            {TechType.RedBasketPlant,0.2455478f},
            {TechType.ShellGrass,0.2455478f},
            {TechType.SpottedLeavesPlant,0.2455478f},
            {TechType.RedRollPlant,0.2082229f},
            {TechType.PurpleBranches,0.3902903f},
            {TechType.SnakeMushroom,0.3902903f},
            {TechType.PurpleFan,0.2761627f},
            {TechType.SmallFan,0.2761627f},
            {TechType.JellyPlant,0.2761627f},
            {TechType.PurpleBrainCoral, 0.3731633f}
        };

        public static FCSGamePlaySettings GamePlaySettings
        {
            get
            {
                if (_gamePlaySettings == null)
                {
                    _gamePlaySettings = new FCSGamePlaySettings();
                }

                return _gamePlaySettings;
            }
            set => _gamePlaySettings = value;
        }

        public static string GetAssetPath()
        {
            return Path.Combine(GetModDirectory(), "Assets");
        }

        internal static string GetModDirectory()
        {
            return Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        }

        /// <summary>
        /// Why the station settings file produced / failed to produce data. The
        /// difference matters because a missing file means "brand new save" (safe
        /// to write defaults) while a file that exists but cannot be parsed must
        /// never be overwritten with the empty runtime defaults.
        /// </summary>
        internal enum SettingsFileState
        {
            Unknown,
            Missing,
            Loaded,
            Failed
        }

        internal static SettingsFileState GamePlaySettingsState { get; private set; } = SettingsFileState.Unknown;

        /// <summary>
        /// The real save slot on disk (<c>SNAppData/SavedGames/slotNNNN</c>).
        /// <see cref="SaveUtils.GetCurrentSaveDataDir"/> returns the game's
        /// *temporary* save folder, which only holds the current data while the
        /// game is running its own save/load pass. Outside of those windows it is
        /// either empty or points at a leftover temp directory from an earlier
        /// session, which is why the old code could never read the settings back
        /// and happily overwrote the real file with defaults on the next save.
        /// </summary>
        internal static string GetDirectSlotDirectory()
        {
            try
            {
                var manager = SaveLoadManager.main;
                string slot = manager?.GetCurrentSlot();
                if (string.IsNullOrEmpty(slot)) return null;

                // SNAppData/SavedGames sits next to the "<game>_Data" folder.
                string gameRoot = Path.GetDirectoryName(Application.dataPath);
                if (string.IsNullOrEmpty(gameRoot)) return null;

                string slotDir = Path.Combine(gameRoot, "SNAppData", "SavedGames", slot);

                // Deliberately not requiring the folder to exist yet: a brand new
                // slot only gets its directory when the game saves for the first
                // time, but we still need to know where progress will be written.
                return slotDir;
            }
            catch (Exception ex)
            {
                QuickLogger.Warning("[FCS] Direct save slot lookup failed: " + ex.Message);
                return null;
            }
        }

        internal static string GetSaveFileDirectory()
        {
            // Always use the real slot folder. The game's TempSave directory only
            // lives for the duration of its own save pass and is discarded
            // afterwards, so everything written there (which is what the station
            // progress did from Player.OnProtoSerialize) never reached the slot:
            // doors, fixed boxes, power cells and BreakerOn were lost on every
            // save while settings.json kept its stale contents.
            string direct = GetDirectSlotDirectory();
            if (!string.IsNullOrEmpty(direct))
            {
                return Path.Combine(direct, AlterraHubClassID);
            }

            try
            {
                string temp = SaveUtils.GetCurrentSaveDataDir();
                if (!string.IsNullOrEmpty(temp))
                {
                    return Path.Combine(temp, AlterraHubClassID);
                }
            }
            catch (Exception ex)
            {
                QuickLogger.Warning("[FCS] Temporary save path unavailable: " + ex.Message);
            }

            return Path.Combine(Path.GetTempPath(), AlterraHubClassID);
        }

        /// <summary>
        /// Locates settings.json, preferring the real slot folder. The temporary
        /// save directory is only consulted when the slot has no file yet (brand
        /// new save); its contents are still validated by the caller.
        /// </summary>
        internal static string ResolveSettingsFilePath(out string directory)
        {
            directory = null;

            string direct = GetDirectSlotDirectory();
            if (!string.IsNullOrEmpty(direct))
            {
                string slotDir = Path.Combine(direct, AlterraHubClassID);
                string candidate = Path.Combine(slotDir, "settings.json");
                if (File.Exists(candidate))
                {
                    directory = slotDir;
                    return candidate;
                }

                // A brand new slot has no folder yet; remember where it belongs.
                directory = slotDir;
            }

            try
            {
                string temp = SaveUtils.GetCurrentSaveDataDir();
                if (!string.IsNullOrEmpty(temp))
                {
                    string tempDir = Path.Combine(temp, AlterraHubClassID);
                    string candidate = Path.Combine(tempDir, "settings.json");
                    if (File.Exists(candidate))
                    {
                        directory = tempDir;
                        return candidate;
                    }
                }
            }
            catch (Exception)
            {
                // Ignored: fall through to the on-disk slot.
            }

            return null;
        }

        internal static void CollectKnownDevices()
        {
            if (File.Exists(KnownDevicesPath))
            {
                // Declare the hashtable reference.
                List<KnownDevice> addresses;

                FileStream fs = null;

                try
                {
                    // Open the file containing the data that you want to deserialize.
                    fs = new FileStream(KnownDevicesPath, FileMode.Open);

                    BinaryFormatter formatter = new BinaryFormatter();

                    addresses = (List<KnownDevice>)formatter.Deserialize(fs);
                    OnDevicesDataLoaded?.Invoke(addresses);
                }
                catch (SerializationException e)
                {
                    QuickLogger.Error("Failed to deserialize. Reason: " + e.Message);
                    throw;
                }
                finally
                {
                    fs?.Close();
                }

                foreach (KnownDevice de in addresses)
                {
                    QuickLogger.Debug($"{de.ID} has prefab ID {de.PrefabID}.");
                }
            }
            else
            {
                OnDevicesDataLoaded?.Invoke(new List<KnownDevice>());
            }
        }

        public static void SaveDevices(List<KnownDevice> devices)
        {
            FileStream fs = new FileStream(KnownDevicesPath, FileMode.Create);

            // Construct a BinaryFormatter and use it to serialize the data to the stream.
            BinaryFormatter formatter = new BinaryFormatter();
            try
            {
                formatter.Serialize(fs, devices);
            }
            catch (SerializationException e)
            {
                Console.WriteLine("Failed to serialize. Reason: " + e.Message);
                throw;
            }
            finally
            {
                fs.Close();
            }
        }

        public static Dictionary<string, Sound> AudioClips = new();
        private static AccountDetails _tempAccountDetails;
        private static FCSGamePlaySettings _gamePlaySettings = new();
        public static TechType FCSDataBoxTechType { get; set; }


        public static bool SaveGamePlaySettings()
        {
            try
            {
                // A file that exists but could not be parsed must not be replaced by
                // the empty runtime defaults - that is exactly how the player's
                // station progress (power cells, breaker, fixed boxes, PDA unlock)
                // kept getting wiped on every load/save cycle.
                if (GamePlaySettingsState == SettingsFileState.Failed)
                {
                    QuickLogger.Warning("[FCS] settings.json is unreadable this session - refusing to overwrite it.");
                    return false;
                }

                try
                {
                    AlterraFabricatorStationController.Main?.Save();
                }
                catch (Exception ex)
                {
                    // Never abort the whole settings write because the station was
                    // only half initialised.
                    QuickLogger.Warning("[FCS] Station snapshot skipped: " + ex.Message);
                }

                ResolveSettingsFilePath(out string directory);
                if (string.IsNullOrEmpty(directory))
                {
                    directory = GetSaveFileDirectory();
                }

                QuickLogger.Info("[FCS] Saving station settings to " + Path.Combine(directory, "settings.json"));

                // Stamp the owner slot so a later session can tell this file apart
                // from leftovers of another save.
                try
                {
                    _gamePlaySettings.SlotName = SaveLoadManager.main?.GetCurrentSlot();
                }
                catch (Exception)
                {
                    // Ignored - the stamp is best effort.
                }

                ModUtils.Save(_gamePlaySettings, "settings.json", directory, OnSaveComplete);

                if (File.Exists(Path.Combine(directory, "settings.json")))
                {
                    QuickLogger.Debug("Saved Gameplay Settings", true);
                }
                else
                {
                    QuickLogger.DebugError("Gameplay Settings Save Not Found", true);
                }
                return true;
            }
            catch (Exception e)
            {
                QuickLogger.Error($"Error: {e.Message} | StackTrace: {e.StackTrace}");
                return false;
            }
        }

        /// <summary>
        /// Reads the station progress for the current slot.
        /// <paramref name="force"/> reloads even when a previous load succeeded for
        /// the same slot (used when the game starts loading a save, because the
        /// file on disk may have changed since the last session).
        /// </summary>
        internal static void LoadGamePlaySettings(bool force = false)
        {
            string slot = null;
            try
            {
                slot = SaveLoadManager.main?.GetCurrentSlot();
            }
            catch (Exception)
            {
                // Ignored - the slot is only used for de-duplication.
            }

            if (!force && ModGamePlaySettingsLoaded && GamePlaySettingsState == SettingsFileState.Loaded &&
                slot == _loadedForSlot)
            {
                // Re-reading now would discard whatever the player did since the
                // load (new power cells, breaker toggles, ...).
                OnGamePlaySettingsLoaded?.Invoke(GamePlaySettings);
                return;
            }

            QuickLogger.Info("Loading Game Play Settings...");

            string path = ResolveSettingsFilePath(out string directory);
            GamePlaySettingsState = SettingsFileState.Unknown;

            if (path == null)
            {
                if (string.IsNullOrEmpty(directory))
                {
                    // Could not even work out where this save lives - treat it as
                    // "unknown", never as "new save", so a failed lookup can never
                    // lead to overwriting the player's real progress.
                    GamePlaySettingsState = SettingsFileState.Failed;
                    QuickLogger.Warning("[FCS] Could not resolve the save slot - station progress will not be written this session.");
                }
                else
                {
                    GamePlaySettingsState = SettingsFileState.Missing;

                    // A new slot must never inherit the object still held in memory
                    // from the previously played save.
                    GamePlaySettings = new FCSGamePlaySettings();
                    QuickLogger.Info("[FCS] No station settings for this slot yet (new save) - starting fresh.");
                }
            }
            else
            {
                QuickLogger.Info("[FCS] Station settings file: " + path);

                // Guard against leftovers in the temporary save folder. A brand new
                // game can find a settings.json copied/stale from an earlier slot,
                // which made the new save start with 5 power cells and every door
                // already unlocked. Two independent checks:
                //   1. the embedded slot name must match this slot;
                //   2. this slot must actually own a file on disk (the temp copy is
                //      only trustworthy when the slot itself has one).
                string directDir = GetDirectSlotDirectory();
                bool slotOwnsFile = !string.IsNullOrEmpty(directDir) &&
                                    File.Exists(Path.Combine(directDir, AlterraHubClassID, "settings.json"));

                try
                {
                    ModUtils.LoadSaveData<FCSGamePlaySettings>("settings.json", directory, data =>
                    {
                        if (data == null)
                        {
                            GamePlaySettingsState = SettingsFileState.Failed;
                            QuickLogger.Warning("[FCS] settings.json deserialised to null: " + path);
                            return;
                        }

                        bool foreignSlot = !string.IsNullOrEmpty(data.SlotName) &&
                                           !string.IsNullOrEmpty(slot) &&
                                           !string.Equals(data.SlotName, slot, StringComparison.OrdinalIgnoreCase);

                        if (foreignSlot || (!slotOwnsFile && !string.IsNullOrEmpty(directDir)))
                        {
                            GamePlaySettings = new FCSGamePlaySettings();
                            GamePlaySettingsState = SettingsFileState.Missing;
                            QuickLogger.Warning("[FCS] Ignoring settings.json - belongs to slot '" +
                                                (data.SlotName ?? "?") + "', current='" + (slot ?? "?") +
                                                "', slotOwnsFile=" + slotOwnsFile +
                                                ". Starting with a fresh station state.");
                            return;
                        }

                        // Older or hand-edited files can carry explicit nulls.
                        if (data.AlterraHubDepotPowercellSlot == null)
                            data.AlterraHubDepotPowercellSlot = new List<string>();
                        if (data.AlterraHubDepotDoors == null)
                            data.AlterraHubDepotDoors = new KeyPadAccessSave();
                        if (data.FixedPowerBoxes == null)
                            data.FixedPowerBoxes = new HashSet<int>();

                        GamePlaySettings = data;
                        GamePlaySettingsState = SettingsFileState.Loaded;
                        QuickLogger.Info(
                            $"[FCS] Station progress loaded: breaker={data.BreakerOn} pda={data.IsPDAUnlocked} " +
                            $"powercells={data.AlterraHubDepotPowercellSlot?.Count ?? 0} " +
                            $"fixedBoxes={data.FixedPowerBoxes?.Count ?? 0} slot={data.SlotName ?? "?"}");
                    });
                }
                catch (Exception ex)
                {
                    GamePlaySettingsState = SettingsFileState.Failed;
                    QuickLogger.Error("[FCS] settings.json read failed: " + ex.Message);
                }
            }

            _loadedForSlot = slot;
            NotifyGamePlayLoaded();
        }

        private static string _loadedForSlot;

        /// <summary>
        /// Hooks the station progress file into the game's own save/load passes.
        /// The temporary save folder Nautilus exposes is only populated while the
        /// game is loading or saving; reading/writing it from an arbitrary moment
        /// (the old <c>Player.Awake</c> call) always missed and the subsequent save
        /// then overwrote the real file with empty defaults.
        /// </summary>
        internal static void RegisterSaveEvents()
        {
            try
            {
                Nautilus.Utility.SaveUtils.RegisterOnStartLoadingEvent(() =>
                {
                    try
                    {
                        LoadGamePlaySettings(true);
                    }
                    catch (Exception ex)
                    {
                        QuickLogger.Warning("[FCS] Load hook failed: " + ex.Message);
                    }
                });

                Nautilus.Utility.SaveUtils.RegisterOnSaveEvent(() =>
                {
                    try
                    {
                        SaveGamePlaySettings();
                    }
                    catch (Exception ex)
                    {
                        QuickLogger.Warning("[FCS] Save hook failed: " + ex.Message);
                    }
                });

                QuickLogger.Info("[FCS] Save/load hooks registered");
            }
            catch (Exception ex)
            {
                QuickLogger.Warning("[FCS] Could not register save hooks: " + ex.Message);
            }
        }

        private static void NotifyGamePlayLoaded()
        {
            // Auto-unlock the PDA for every save. The store and encyclopedia are
            // core content of this mod pack; hiding them behind the whole station
            // puzzle (weld gate -> 5 cells -> power -> 3 keypads -> 5 boxes ->
            // pin 1993) meant most sessions never saw them at all.
            try
            {
                if (GamePlaySettings != null && !GamePlaySettings.IsPDAUnlocked)
                {
                    GamePlaySettings.IsPDAUnlocked = true;
                    QuickLogger.Info("[FCS] PDA auto-unlocked on load");
                }
            }
            catch (Exception ex)
            {
                QuickLogger.Warning("[FCS] PDA auto-unlock failed: " + ex.Message);
            }

            ModGamePlaySettingsLoaded = true;

            // Every FCS blueprint is unconditional. The PrefabInfo flag covers new
            // games; this pass covers saves whose KnownTech set predates the change
            // and TechTypes that were registered after the first KnownTech init.
            FcsBlueprints.RequestRefresh();

            QuickLogger.Debug("Notifying");
            OnGamePlaySettingsLoaded?.Invoke(GamePlaySettings);
        }

        public static bool ModGamePlaySettingsLoaded { get; set; }

        public static Action<FCSGamePlaySettings> OnGamePlaySettingsLoaded { get; set; }

        internal static void OnSaveComplete()
        {
            _saveObject?.StartCoroutine(SaveCoroutine());
        }

        private static IEnumerator SaveCoroutine()
        {
            while (SaveLoadManager.main != null && SaveLoadManager.main.isSaving)
            {
                yield return null;
            }
            Object.DestroyImmediate(_saveObject.gameObject);
            _saveObject = null;
        }

        internal static void Save()
        {
            if (!IsSaving())
            {
                _saveObject = new GameObject().AddComponent<ModSaver>();

                SaveData newSaveData = new SaveData();

                QuickLogger.Debug($"Registered Devices Returned: {FCSAlterraHubService.PublicAPI.GetRegisteredDevices().Count}");

                foreach (var controller in FCSAlterraHubService.PublicAPI.GetRegisteredDevices())
                {
                    if (controller.Value.PackageId == ModPackID)
                    {
                        QuickLogger.Debug($"Saving device: {controller.Value.UnitID}");
                        ((IFCSSave<SaveData>) controller.Value).Save(newSaveData);
                    }
                }

                if (AlterraFabricatorStationController.Main != null)
                {
                    foreach (AlterraTransportDroneEntry entry in AlterraFabricatorStationController.Main.SaveDrones())
                    {
                        if(entry != null)
                            newSaveData.AlterraTransportDroneEntries.Add(entry);
                    }
                }

                QuickLogger.Debug("Attempting to save bases",true);
                newSaveData.BaseSaves = BaseManager.Save().ToList();
                Player_Patches.FCSPDA.Save(newSaveData);
                QuickLogger.Debug("Bases saved", true);

                if (_tempAccountDetails != null)
                {
                    newSaveData.AccountDetails = _tempAccountDetails;
                    _tempAccountDetails = null;
                }
                else
                {
                    newSaveData.AccountDetails = CardSystem.main.SaveDetails();
                }

                QuickLogger.Debug("After Saved Details", true);
                _saveData = newSaveData;

                SaveGamePlaySettings();

                ModUtils.Save(_saveData, SaveDataFilename, GetSaveFileDirectory(), OnSaveComplete);
            }
        }
        
        internal static void PurgeSave()
        {
            _saveData = null;
            // DO NOT reset GamePlaySettings here. This runs from the in-game
            // quit button, and the game saves the slot right after it - wiping
            // the in-memory station progress (doors, power cells, BreakerOn,
            // PDA unlock) made that save write the empty defaults over the
            // player's real progress, which is why every save slot ended up
            // with an locked station and the PDA showed the 404 panel.
            ModGamePlaySettingsLoaded = false;
            FCSAlterraHubService.PublicAPI.OnPurge?.Invoke();
        }
        
        internal static void LoadData()
        {
            QuickLogger.Info("Loading Save Data...");
            ModUtils.LoadSaveData<SaveData>(SaveDataFilename, GetSaveFileDirectory(), data =>
            {
                _saveData = data;
                QuickLogger.Info("Save Data Loaded");
                OnDataLoaded?.Invoke(_saveData);
            });


            if (_saveData != null && !CardSystem.main.IsLoaded)
            {
                CoroutineHost.StartCoroutine(CardSystem.main.Load(_saveData.AccountDetails));
            }
        }
        
        internal static bool IsSaving()
        {
            return _saveObject != null;
        }

        internal static SaveData GetSaveData()
        {
            return _saveData ?? new SaveData();
        }

        internal static OreConsumerDataEntry GetOreConsumerDataEntrySaveData(string id)
        {
            LoadData();

            var saveData = GetSaveData();

            foreach (var entry in saveData.OreConsumerEntries)
            {
                if (string.IsNullOrEmpty(entry.Id)) continue;

                if (entry.Id == id)
                {
                    return entry;
                }
            }

            return new OreConsumerDataEntry { Id = id };
        }
        
        internal static FCSPDAEntry GetAlterraHubSaveData()
        {
            LoadData();

            var saveData = GetSaveData();

            return saveData.FCSPDAEntry ?? new FCSPDAEntry();
        }

        internal static BaseSaveData GetBaseSaveData(string instanceId)
        {
            LoadData();

            var saveData = GetSaveData();
            
            if (saveData.BaseSaves == null) return null;

            foreach (var entry in saveData.BaseSaves)
            {
                if (string.IsNullOrEmpty(entry.InstanceID)) continue;

                if (entry.InstanceID == instanceId)
                {
                    return entry;
                }
            }


            return null;
        }

        public static void LoadAudioFiles()
        {
            AudioClips.Add("AH-Mission01-Pt1",AudioUtils.CreateSound(Path.Combine(GetAssetPath(), "Audio", "AH-Mission01-Pt1.wav")));
            AudioClips.Add("AH-Mission01-Pt2",AudioUtils.CreateSound(Path.Combine(GetAssetPath(), "Audio", "AH-Mission01-Pt2.wav")));
            AudioClips.Add("AH-Mission01-Pt3",AudioUtils.CreateSound(Path.Combine(GetAssetPath(), "Audio", "AH-Mission01-Pt3.wav")));
        }
        
        public static PingType AlterraHubStationPingType { get; set; }
        public static TechType DronePortPadHubNewTechType { get; set; }
        public static TechType AlterraTransportDroneTechType { get; set; }
        public static PingType AlterraTransportDronePingType { get; set; }
        public static void DeepCopySave(AccountDetails accountDetails)
        {
            _tempAccountDetails = new AccountDetails(accountDetails);
        }

        public static AlterraHubDepotEntry GetAlterraHubDepotEntrySaveData(string id)
        {
            LoadData();

            var saveData = GetSaveData();

            foreach (var entry in saveData.AlterraHubDepotEntries)
            {
                if (string.IsNullOrEmpty(entry.Id)) continue;

                if (entry.Id == id)
                {
                    return entry;
                }
            }

            return new AlterraHubDepotEntry { Id = id };
        }

        public static AlterraDronePortEntry GetAlterraDronePortSaveData(string id)
        {
            LoadData();

            var saveData = GetSaveData();

            foreach (var entry in saveData.AlterraDronePortEntries)
            {
                if (string.IsNullOrEmpty(entry.Id)) continue;

                if (entry.Id == id)
                {
                    return entry;
                }
            }

            return new AlterraDronePortEntry { Id = id };
        }
        
        public static void RegisterVoices()
        {
            VoiceNotificationSystem.RegisterVoice(Path.Combine(Mod.GetAssetPath(), "Audio", "ElectricalBoxesNeedFixing.mp3"), string.Empty);
            VoiceNotificationSystem.RegisterVoice(Path.Combine(Mod.GetAssetPath(), "Audio", "PDA_Instructions.mp3"), FcsLocalization.Localize("Hello! My name is Ava, I am your personal assistant embedded in your FCStudios PDA. I have established a connection to the nearest AlterraHub Fabricator Station. Alterra Universal Transponder is unable to establish a connection to an Authorized Alterra Network. AlterraHub now running in Autonomous Mode. Alternate instructions have been loaded to this PDA."));
            VoiceNotificationSystem.RegisterVoice(Path.Combine(Mod.GetAssetPath(), "Audio", "PDA_Account_Instructions.mp3"), FcsLocalization.Localize("Please create a temporary AlterraHub account. This temporary account is needed because the Alterra Universal Transponder is unable to establish a connection to an Authorized Alterra Network. This temporary account will let you accumulate Alterra Credits and order goods and services from AlterraHub. Don't worry, your temporary account will be merged with your official Alterra Account when in range of an Authorized Alterra Network."));
            VoiceNotificationSystem.RegisterVoice(Path.Combine(Mod.GetAssetPath(), "Audio", "PDA_Account_Created.mp3"), FcsLocalization.Localize(@"Thank you for creating a temporary Alterra Account. You can now order goods and services from enabled AlterraHub Catalogs. Ores deposited in an Alterra Ore Consumer will add credits to your account. The Alterra Depot holds your deliveries for pickup so a convenient location is preferable. The Alterra Transport Drone Terminal recharges the Transport Drone while it delivers your order. Please route base traffic accordingly. Please contact your Project Supervisor if any of these items are not available. For more information on these devices, please see the AlterraHub Encyclopedia on the FCStudios PDA."));
            VoiceNotificationSystem.RegisterVoice(Path.Combine(Mod.GetAssetPath(), "Audio", "PDA_Drone_Instructions.mp3"), FcsLocalization.Localize("An Alterra Transport Drone Terminal and Alterra Depot are necessary for orders to be delivered. Please notify your Project Supervisor."));
            VoiceNotificationSystem.RegisterVoice(Path.Combine(Mod.GetAssetPath(), "Audio", "Play_NotDebtPaid.mp3"), null /*"Hey Riley! Welcome home to Alterra, permission to land denied.  You still have an outstanding balance on your Alterra account."*/);
            VoiceNotificationSystem.RegisterVoice(Path.Combine(Mod.GetAssetPath(), "Audio", "Play_DebtPaid.mp3"), null /*"Hey Riley!  Welcome home to Alterra, permission to land granted. All debt has been paid."*/);
        }

        public static PatreonStatueDataEntry GetPatreonStatueEntrySaveData(string id)
        {
            LoadData();

            var saveData = GetSaveData();

            foreach (var entry in saveData.PatreonStatueEntries)
            {
                if (string.IsNullOrEmpty(entry.Id)) continue;

                if (entry.Id == id)
                {
                    return entry;
                }
            }

            return new PatreonStatueDataEntry() { Id = id };
        }
    }


    public class FCSGamePlaySettings
    {
        public List<string> AlterraHubDepotPowercellSlot = new();
        public KeyPadAccessSave AlterraHubDepotDoors = new();
        public bool BreakerOn;
        public bool IsPDAUnlocked;
        public HashSet<int> FixedPowerBoxes = new();
        /// <summary>
        /// Indexes (1..3) of the station's blueprint boxes the player already
        /// opened. The boxes themselves are NOT world entities any more - they are
        /// re-spawned from this list on every load, which avoids the game saving a
        /// half-initialised databox (missing model, stale TechType) in the slot.
        /// </summary>
        public HashSet<int> CollectedDataBoxes = new();
        public HashSet<string> Conditions = new();
        public bool IsPDAOpenFirstTime = true;
        public bool TransDroneSpawned { get; set; }
        public Dictionary<string,int> DronePortAssigns { get; set; } = new();
        /// <summary>
        /// Player-chosen drone port names (UnitID -> display name). These used to
        /// live in Configurations/port-names.json; keeping them in the save file
        /// removes the last user-editable external config file without losing the
        /// rename feature.
        /// </summary>
        public Dictionary<string, string> PortNames { get; set; } = new();
        public bool IsStationSpawned { get; set; }
        [JsonProperty] internal Dictionary<string, Shipment> PendingPurchases { get; set; }
        [JsonProperty] internal Shipment CurrentOrder { get; set; }
        public int FabStationBeaconColorIndex { get; set; }
        public bool FabStationBeaconVisible { get; set; } = true;
        public float Rate = 10;
        public bool AutomaticDebitDeduction;

        /// <summary>
        /// Slot this file belongs to. Used to reject data that was left behind in
        /// the game's temporary save folder by a previous slot: without it a brand
        /// new game could inherit the old station's power cells, door codes and
        /// PDA unlock state.
        /// </summary>
        public string SlotName;

        public bool ConditionMet(string condition)
        {
            return Conditions.Contains(condition);
        }

        public void SetCondition(string condition)
        {
            Conditions.Add(condition);
            Mod.SaveGamePlaySettings();
        }
    }
    
    public class KeyPadAccessSave
    {
        public bool KeyPad1;
        public bool KeyPad2;
        public bool KeyPad3;
        public bool KeyPad4;
        public float SecurityDoors;
    }

    [Serializable]
    public struct KnownDevice
    {
        public string PrefabID { get; set; }
        public string DeviceTabId { get; set; }
        public int ID { get; set; }

        public override string ToString()
        {
            return $"{DeviceTabId}{ID:D3}";
        }
    }
}
