using UnityEngine;

namespace SlotExtender;

internal static class SlotLayouts
{
	private static readonly Vector2[] GridSlots = (Vector2[])(object)new Vector2[12]
	{
		new Vector2(-146.66667f, 200f),
		new Vector2(0f, 200f),
		new Vector2(146.66667f, 200f),
		new Vector2(-146.66667f, 53.33333f),
		new Vector2(0f, 53.33333f),
		new Vector2(146.66667f, 53.33333f),
		new Vector2(-146.66667f, -93.33334f),
		new Vector2(0f, -93.33334f),
		new Vector2(146.66667f, -93.33334f),
		new Vector2(-146.66667f, -240.00002f),
		new Vector2(0f, -240.00002f),
		new Vector2(146.66667f, -240.00002f)
	};

	private static readonly Vector2[] CircleSlots = (Vector2[])(object)new Vector2[12]
	{
		new Vector2(-220f, 126.666664f),
		new Vector2(-73.333336f, 200f),
		new Vector2(73.333336f, 200f),
		new Vector2(220f, 126.666664f),
		new Vector2(-220f, -166.66666f),
		new Vector2(-73.333336f, -240f),
		new Vector2(73.333336f, -240f),
		new Vector2(220f, -166.66666f),
		new Vector2(-220f, -382.26666f),
		new Vector2(-73.333336f, -382.26666f),
		new Vector2(73.333336f, -382.26666f),
		new Vector2(220f, -382.26666f)
	};

	private static readonly Vector2[] GridArms = (Vector2[])(object)new Vector2[2]
	{
		new Vector2(-146.66667f, -386.6667f),
		new Vector2(146.66667f, -386.6667f)
	};

	private static readonly Vector2[] CircleArms = (Vector2[])(object)new Vector2[2]
	{
		new Vector2(-220f, -20f),
		new Vector2(220f, -20f)
	};

	internal static readonly Vector2[] Chips = (Vector2[])(object)new Vector2[2]
	{
		new Vector2(-136.5f, 184f),
		new Vector2(136.5f, 184f)
	};

	internal static Vector2[] Slots
	{
		get
		{
			if (!SlotConfig.UseGridLayout)
			{
				return CircleSlots;
			}
			return GridSlots;
		}
	}

	internal static Vector2[] Arms
	{
		get
		{
			if (!SlotConfig.UseGridLayout)
			{
				return CircleArms;
			}
			return GridArms;
		}
	}

	internal static Vector2 VehicleImage
	{
		get
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			if (!SlotConfig.UseGridLayout)
			{
				return new Vector2(220f, -126.666664f);
			}
			return GridSlots[11];
		}
	}
}
