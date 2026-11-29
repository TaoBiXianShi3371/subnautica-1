using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;
using UnityEngine.UI;

namespace SubnauticaMap;

[HarmonyPatch(typeof(uGUI_PingEntry), "GetSelectables")]
internal static class uGUI_PingEntry_GetSelectables_Patch
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static SelectableWrapper.ProcessButton _003C_003E9__0_1;

		internal bool _003CPrefix_003Eb__0_1(GameInput.Button button)
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Invalid comparison between Unknown and I4
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			if (button == GameInput.Button.LeftHand)
			{
				if ((Object)(object)Controller.Instance != (Object)null && Controller.Instance.MapIsOpened())
				{
					return false;
				}
				Selectable selectable = ((SelectableWrapper)UISelection.selected).selectable;
				Selectable obj = ((selectable is Toggle) ? selectable : null);
				((Toggle)obj).isOn = !((Toggle)obj).isOn;
				return true;
			}
			return false;
		}
	}

	private static bool Prefix(uGUI_PingEntry __instance, List<ISelectable> toFill)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		List<ISelectable> list = Traverse.Create((object)__instance).Field("selectables").GetValue<List<ISelectable>>();
		if (list == null)
		{
			list = new List<ISelectable>();
			list.Add((ISelectable)new SelectableWrapper((Selectable)(object)__instance.visibility, delegate(GameInput.Button button)
			{
				//IL_0000: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Invalid comparison between Unknown and I4
				if (button == GameInput.Button.LeftHand)
				{
					if ((Object)(object)Controller.Instance != (Object)null && Controller.Instance.MapIsOpened())
					{
						return false;
					}
					__instance.visibility.isOn = !__instance.visibility.isOn;
					return true;
				}
				return false;
			}));
			int i = 0;
			for (int num = __instance.colorSelectors.Length; i < num; i++)
			{
				Toggle val = __instance.colorSelectors[i];
				List<ISelectable> list2 = list;
				object obj = _003C_003Ec._003C_003E9__0_1;
				if (obj == null)
				{
					SelectableWrapper.ProcessButton val2 = delegate(GameInput.Button button)
					{
						//IL_0000: Unknown result type (might be due to invalid IL or missing references)
						//IL_0002: Invalid comparison between Unknown and I4
						//IL_0024: Unknown result type (might be due to invalid IL or missing references)
						if (button == GameInput.Button.LeftHand)
						{
							if ((Object)(object)Controller.Instance != (Object)null && Controller.Instance.MapIsOpened())
							{
								return false;
							}
							Selectable selectable = ((SelectableWrapper)UISelection.selected).selectable;
							Selectable obj2 = ((selectable is Toggle) ? selectable : null);
							((Toggle)obj2).isOn = !((Toggle)obj2).isOn;
							return true;
						}
						return false;
					};
					_003C_003Ec._003C_003E9__0_1 = val2;
					obj = (object)val2;
				}
				list2.Add((ISelectable)new SelectableWrapper((Selectable)(object)val, (SelectableWrapper.ProcessButton)obj));
			}
			Traverse.Create((object)__instance).Field("selectables").SetValue((object)list);
		}
		toFill.AddRange(list);
		return false;
	}
}
