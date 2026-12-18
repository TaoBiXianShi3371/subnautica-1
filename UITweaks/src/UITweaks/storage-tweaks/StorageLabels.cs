using UnityEngine;

namespace UITweaks.StorageTweaks
{
	using Common;

	internal interface IStorageLabel
	{
		ColoredLabel label { get; }
		StorageContainer owner { get; }
	}

	internal interface IStorageLabelInfo
	{
		string type { get; }
		Vector2 size { get; }
		int maxCharCount { get; }
		int maxLineCount { get; }
	}

	internal static class StorageLabels
	{
		public static IStorageLabel[] allLabels => Object.FindObjectsOfType<StorageLabel>();

		abstract class StorageLabel : MonoBehaviour, IStorageLabel
		{
			public ColoredLabel label => _label ??= initLabel();
			ColoredLabel _label;

			public StorageContainer owner => _owner ??= gameObject.GetComponent<StorageContainer>();
			StorageContainer _owner;

			protected abstract ColoredLabel initLabel();
		}

		[StorageHandler(TechType.SmallLocker)]
		class SmallLockerLabel : StorageLabel, IStorageLabelInfo
		{
			public string type => "SmallLocker";
			public Vector2 size => new(420f, 150f);
			public int maxCharCount => 80;
			public int maxLineCount => 4;

			protected override ColoredLabel initLabel() => gameObject.getChild("Label")?.GetComponent<ColoredLabel>();
		}

		[StorageHandler(TechType.SmallStorage)]
		class SmallStorageLabel : StorageLabel, IStorageLabelInfo
		{
			public string type => "SmallStorage";
			public Vector2 size => new(270f, 150f);
			public int maxCharCount => 70;
			public int maxLineCount => 3;

			protected override ColoredLabel initLabel() => gameObject.getChild("../LidLabel/Label")?.GetComponent<ColoredLabel>();
		}
	}
}
