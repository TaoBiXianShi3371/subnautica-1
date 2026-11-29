namespace CyclopsNuclearReactor
{
    using System.Collections.Generic;
    using System.IO;
    using Common;
    using EasyMarkup;
    using Nautilus.Utility;

    internal class CyNukeReactorSaveData : EmPropertyCollectionList<CyNukeRodSaveData>
    {
        // Resolved lazily: during BepInEx patch time there is no active save slot yet.
        private string SaveDirectory
        {
            get
            {
                string current = SaveUtils.GetCurrentSaveDataDir();
                return string.IsNullOrEmpty(current) ? null : Path.Combine(current, "CyclopsNuclearReactor");
            }
        }

        private string SaveFile => SaveDirectory == null ? null : Path.Combine(SaveDirectory, PreFabId + ".txt");

        private readonly string PreFabId;
        private readonly int MaxSlots;

        public CyNukeReactorSaveData(string prefabID, int maxSlots) : base("CNR")
        {
            PreFabId = prefabID;
            MaxSlots = maxSlots;
        }

        public void ClearOldData()
        {
            this.Values.Clear();
        }

        public IList<CyNukeRodSaveData> SlotData => this.Values;

        public void AddSlotData(IList<SlotData> slotDataCollection)
        {
            for (int r = 0; r < slotDataCollection.Count; r++)
                this.Values.Add(new CyNukeRodSaveData(slotDataCollection[r]));

        }

        public void SaveData()
        {
            if (SaveFile == null)
            {
                CnrLogger.Warning("No active save slot yet; reactor rod data was not written");
                return;
            }

            this.Save(SaveDirectory, this.SaveFile);
        }

        public bool LoadData()
        {
            // An empty save file means "nothing to restore", so the game can keep
            // whatever it already deserialized into the container.
            return SaveFile != null && this.Load(SaveDirectory, SaveFile) && SlotData.Count > 0;
        }

        internal override EmProperty Copy()
        {
            var cyNukeReactorSaveData = new CyNukeReactorSaveData(PreFabId, MaxSlots);

            for (int r = 0; r < this.Values.Count; r++)
                cyNukeReactorSaveData.Values.Add(this.Values[r].Copy() as CyNukeRodSaveData);

            return cyNukeReactorSaveData;
        }
    }
}
