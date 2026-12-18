using Common;

namespace UITweaks
{
	// game strings (English text is registered by LanguageHelper.init, Chinese comes from language/Chinese (Simplified).json)
	internal class L10n : LanguageHelper
	{
		public static readonly string ids_bulkCraftChangeAmount = "change amount";
		public static readonly string ids_PDAClearNotifications = "clear notifications";

		public static readonly string ids_beaconName = "Name";
		public static readonly string ids_beaconRename = "rename";

		public static readonly string ids_freeSlots = "Free slots: {0}/{1}";
		public static readonly string ids_fullContainer = "Full";
		public static readonly string ids_otherItems = " and other items";
	}
}
