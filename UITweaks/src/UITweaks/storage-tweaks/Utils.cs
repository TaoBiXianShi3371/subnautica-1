using UnityEngine;

namespace UITweaks.StorageTweaks
{
	using Common;

	internal static class Utils
	{
		public static string getPrefabClassId(MonoBehaviour cmp)
		{
			return cmp == null ? "" : cmp.GetComponentInParent<PrefabIdentifier>(true)?.ClassId ?? "";
		}

		public static int getItemSize(TechType techType)
		{
			var size = TechData.GetItemSize(techType);
			return size.x * size.y;
		}

		public static int getLineCount(this TMPro.TMP_Text text) => text.textInfo?.lineCount ?? 0;

		public static void forceRedraw(this TMPro.TMP_Text text, string str)
		{
			text.text = str;
			text.ForceMeshUpdate();
		}
	}
}
