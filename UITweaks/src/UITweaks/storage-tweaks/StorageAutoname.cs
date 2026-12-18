using System.Text;
using System.Collections.Generic;

namespace UITweaks.StorageTweaks
{
	using Common;

	[StorageHandler(TechType.SmallLocker)]
	[StorageHandler(TechType.SmallStorage)]
	internal partial class StorageAutoname : StorageContentsListener
	{
		public static bool tweakEnabled => StorageLabelFixers.tweakEnabled && Settings.Autoname.Value;

		public static void updateAllLabels()
		{
			if (tweakEnabled)
				UnityHelper.FindObjectsOfTypeAll<StorageAutoname>().ForEach(info => info.onContentsChanged());
		}

		// IDs of storages that are allowed to be auto-named (goes to a save)
		static HashSet<string> managedStorages = new();

		static void manageStorage(string id, bool manage)
		{
			if (string.IsNullOrEmpty(id))
				return;

			if (manage)
				managedStorages.Add(id);
			else
				managedStorages.Remove(id);
		}

		string storageID;
		uGUI_SignInput sign;

		string labelText
		{
			get
			{
				if (container == null || container.count == 0)
					return Language.main.Get("Empty");

				var items = getItems();
				StringBuilder sb = new();

				for (int i = 0; i < items.Count && i < Settings.AutonameMaxItemCount.Value; i++)
					sb.Append($"{items[i].name}, ");

				return sb.removeFromEnd(2).ToString();
			}
		}

		bool shouldAutoname => sign != null && (sign.text == "" || sign.text == Language.main.Get(sign.stringDefaultLabel));

		protected override void onContentsChanged()
		{
			if (sign == null || !tweakEnabled) // 'sign' can be null if we here before 'Start' (e.g. during loading)
				return;

			if (!managedStorages.Contains(storageID))
			{
				if (!shouldAutoname)
					return;

				manageStorage(storageID, true);
			}

			if (sign.inputField != null)
				sign.inputField.text = labelText.ToUpper();
		}

		void Start()
		{
			sign = GetComponent<IStorageLabel>()?.label?.signInput;
			storageID = GetComponent<StorageContainer>()?.storageRoot?.Id;

			if (sign == null || storageID == null)
			{
				$"StorageAutoname.Start: container {name} is invalid (sign: '{sign}', storageID: '{storageID}')".logError();
				Destroy(this);
			}
		}
	}
}
