using UnityEngine;
using UnityEngine.UI;

namespace Common.Helpers;

public static class GameHelper
{
	public static void SetProgressColor(Color color)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		((Graphic)HandReticle.main.progressText).color = color;
		((Graphic)HandReticle.main.progressImage).color = color;
	}

	public static void SetInteractColor(Color color, bool isSetSecondary = true)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		((Graphic)HandReticle.main.compTextHand).color = color;
		if (isSetSecondary)
		{
			((Graphic)HandReticle.main.compTextUse).color = color;
		}
	}

	public static int GetSlotIndex(Vehicle vehicle, TechType techType)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		InventoryItem val = null;
		for (int i = 0; i < vehicle.GetSlotCount(); i++)
		{
			try
			{
				val = vehicle.GetSlotItem(i);
			}
			catch
			{
				continue;
			}
			if (val != null && val.item.GetTechType() == techType)
			{
				if (!(((object)vehicle).GetType() == typeof(Exosuit)))
				{
					return i;
				}
				return i - 2;
			}
		}
		return -1;
	}
}
