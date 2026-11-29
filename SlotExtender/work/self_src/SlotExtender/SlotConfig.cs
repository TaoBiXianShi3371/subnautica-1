using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace SlotExtender;

internal static class SlotConfig
{
	internal const int MaxModuleSlots = 12;

	internal const int VanillaModuleSlots = 4;

	internal const int VanillaCyclopsSlots = 6;

	internal static readonly bool CyclopsExtraSlots = true;

	internal static readonly bool SeamothArmSlots = false;

	internal static readonly bool UseGridLayout = true;

	internal const int SeamothStorageOffset = 4;

	internal const int ExosuitStorageLimit = 4;

	internal static readonly Color SlotTextColor = new Color(0.45f, 1f, 0.45f, 1f);

	internal const KeyCode UpgradeKey = 116;

	internal const KeyCode StorageKey = 114;

	internal static readonly KeyCode[] ExtraSlotKeys;

	internal static int ExtraModuleSlots => 8;

	internal static string KeyLabel(int moduleIndex)
	{
		if (moduleIndex < 5)
		{
			return GameInput.FormatButton((Button)(8 + moduleIndex), false);
		}
		int num = moduleIndex - 5;
		if (num >= ExtraSlotKeys.Length)
		{
			return string.Empty;
		}
		return KeyName(ExtraSlotKeys[num]);
	}

	private static string KeyName(KeyCode key)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected I4, but got Unknown
		return (key - 47) switch
		{
			1 => "0", 
			2 => "1", 
			3 => "2", 
			4 => "3", 
			5 => "4", 
			6 => "5", 
			7 => "6", 
			8 => "7", 
			9 => "8", 
			10 => "9", 
			0 => "/", 
			14 => "=", 
			_ => ((object)(KeyCode)(ref key)).ToString(), 
		};
	}

	static SlotConfig()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		KeyCode[] array = new KeyCode[7];
		RuntimeHelpers.InitializeArray(array, (RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/);
		ExtraSlotKeys = (KeyCode[])(object)array;
	}
}
