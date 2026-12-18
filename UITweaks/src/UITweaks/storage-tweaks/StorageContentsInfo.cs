using System.Text;

namespace UITweaks.StorageTweaks
{
	using Common;

	internal partial class StorageContentsInfo : StorageContentsListener
	{
		public static bool tweakEnabled => Settings.StorageEnabled.Value && Settings.ShowContentsInfo.Value;

		public static void invalidateAll() =>
			UnityHelper.FindObjectsOfTypeAll<StorageContentsInfo>().ForEach(info => info.invalidateCache());

		string cachedInfo;
		void invalidateCache() => cachedInfo = null;

		protected override void onContentsChanged() => invalidateCache();

		public string getInfo() => container == null ? "" :
			cachedInfo ??= getRawInfo(Settings.ShowMaxItemCount.Value, Settings.ShowSlotsInfo.Value);

		string getRawInfo(int maxItemCount, bool slotsInfo)
		{
			if (container.count == 0)
				return Language.main.Get("Empty"); // don't show slot count for empty containers

			int slotsUsed = 0;
			var items = getItems();
			StringBuilder sb = new();

			for (int i = 0; i < items.Count; i++)
			{
				var item = items[i];

				if (i < maxItemCount)
					sb.Append($"{item.name}{(item.count == 1 ? "" : $" ({item.count})")}, ");

				slotsUsed += Utils.getItemSize(item.techType) * item.count;
			}

			if (sb.Length > 0)
			{
				sb.removeFromEnd(2);

				if (maxItemCount < items.Count)
					sb.Append(L10n.str(L10n.ids_otherItems));
			}

			string result = sb.ToString();

			if (slotsInfo)
			{
				int slotCount = container.sizeX * container.sizeY;

				if (result != "")
					result += "\n";

				if (slotCount == slotsUsed)
					result += L10n.str(L10n.ids_fullContainer);
				else
					result += L10n.str(L10n.ids_freeSlots).format(slotCount - slotsUsed, slotCount);
			}

			return result;
		}
	}
}
