using UnityEngine;

namespace MoreChipSlots.InfoObjects;

internal class ModInfo
{
	internal static string SlotToCreate = "Chip1";

	internal static string SlotName2 = "Chip2";

	internal static string SlotName13 = "Chip9";

	internal static string SlotName14 = "Chip10";

	internal static string SlotName5 = "Chip5";

	internal static string SlotName6 = "Chip6";

	internal static string SlotName7 = "Chip7";

	internal static string SlotName8 = "Chip8";

	internal static string SlotName9 = "Glove2";

	internal static string SlotName10 = "Head2";

	internal static string SlotName11 = "Flipper2";

	internal static string SlotName12 = "Body2";

	internal static Vector3 Glove8_2_Position;

	internal static Vector3 Flipper8_2_Position;

	internal static Vector3 Body8_2_Position;

	internal static Vector3 Head8_2_Position;

	internal static Vector3 Chip1_Position;

	internal static Vector3 Chip2_Position;

	internal static Vector3 Chip9_Position;

	internal static Vector3 Chip10_Position;

	internal static Vector3 Chip5_Position;

	internal static Vector3 Chip6_Position;

	internal static Vector3 Chip7_Position;

	internal static Vector3 Chip8_Position;

	internal static Vector3 Chip4_9_Position;

	internal static Vector3 Chip4_10_Position;

	internal static Vector3 Chip8_1_Position;

	internal static Vector3 Chip8_2_Position;

	internal static Vector3 Chip8_9_Position;

	internal static Vector3 Chip8_10_Position;

	internal static Vector3 Chip8_5_Position;

	internal static Vector3 Chip8_6_Position;

	internal static Vector3 Chip8_7_Position;

	internal static Vector3 Chip8_8_Position;

	internal static Vector3 Chip6_1_Position;

	internal static Vector3 Chip6_2_Position;

	internal static Vector3 Chip6_9_Position;

	internal static Vector3 Chip6_10_Position;

	internal static Vector3 Chip6_5_Position;

	internal static Vector3 Chip6_6_Position;

	public static void FourChipsLayout()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		Chip4_9_Position = new Vector3(-230f, 260f, 0f);
		Chip4_10_Position = new Vector3(230f, 260f, 0f);
	}

	public static void SixChipsLayout()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		Chip6_9_Position = new Vector3(-230f, 260f, 0f);
		Chip6_10_Position = new Vector3(230f, 260f, 0f);
		Chip6_5_Position = new Vector3(-250f, 150f, 0f);
		Chip6_6_Position = new Vector3(250f, 150f, 0f);
	}

	public static void EightChipsLayout()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		Chip8_1_Position = new Vector3(-233f, 236f, 0f);
		Chip8_2_Position = new Vector3(-115f, 236f, 0f);
		Chip8_9_Position = new Vector3(-236f, 200f, 0f);
		Chip8_10_Position = new Vector3(236f, 200f, 0f);
		Chip8_5_Position = new Vector3(-150f, 290f, 0f);
		Chip8_6_Position = new Vector3(150f, 290f, 0f);
		Chip8_7_Position = new Vector3(-250f, 90f, 0f);
		Chip8_8_Position = new Vector3(250f, 90f, 0f);
	}

	public static void BODYSLOT()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Body8_2_Position = new Vector3(230f, -160f, 0f);
	}

	public static void GLOVESLOT()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Glove8_2_Position = new Vector3(-250f, -20f, 0f);
	}

	public static void FLIPPERSLOT()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Flipper8_2_Position = new Vector3(-250f, -160f, 0f);
	}

	public static void HEADSLOT()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Head8_2_Position = new Vector3(250f, -20f, 0f);
	}
}
