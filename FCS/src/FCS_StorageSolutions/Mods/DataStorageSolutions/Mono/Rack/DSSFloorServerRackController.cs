using FCS_AlterraHub.Model;
using FCS_StorageSolutions.Configuration;
using FCSCommon.Utilities;
using UnityEngine;

namespace FCS_StorageSolutions.Mods.DataStorageSolutions.Mono.Rack
{
    internal class DSSFloorServerRackController : DSSRackBase
    {
        protected override int StorageWidth { get; } = 4;
        protected override int StorageHeight { get; } = 5;
        protected override string ModClassName { get; } = Mod.DSSFloorServerRackClassName;
        protected override DSSServerRackDataEntry SavedData { get; set; }
        
        protected override void ReadySaveData()
        {
            QuickLogger.Debug("In OnProtoDeserialize");
            SavedData = Mod.GetDSSFloorServerRackSaveData(GetPrefabID());
        }
        
        public override void Save(SaveData newSaveData, ProtobufSerializer serializer = null)
        {
            base.Save(newSaveData, serializer);

            // base.Save returns early for a rack that is not initialized or constructed, and then
            // SavedData and _colorManager are null. Carrying on would throw and abort the whole DSS save
            // (seen in a test save: the antenna's save loop died on a floor rack).
            if (SavedData == null || _colorManager == null) return;

            SavedData.ID = GetPrefabID();
            SavedData.ColorTemplate = _colorManager.SaveTemplate();
            newSaveData.DSSFloorServerRackDataEntries.Add(SavedData);
            QuickLogger.Debug($"Saving ID {SavedData.ID}", true);
        }

        public override void OnProtoDeserialize(ProtobufSerializer serializer)
        {
            base.OnProtoDeserialize(serializer);
            IsFromSave = true;
        }

        public override void Initialize()
        {
            base.Initialize();

            _colorManager?.ChangeColor(new ColorTemplate{SecondaryColor = Color.gray});
        }
    }
}