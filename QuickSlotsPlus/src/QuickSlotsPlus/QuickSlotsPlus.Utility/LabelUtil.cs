using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace QuickSlotsPlus.Utility;

public static class LabelUtil
{
	public static string[] slotNames = (from n in Enumerable.Range(1, 20)
		select "QuickSlot" + n).ToArray();

	public static Dictionary<string, string> CustomLabels = new Dictionary<string, string>();

	private static readonly Dictionary<int, GameInput.Button> buttonMap = new Dictionary<int, GameInput.Button>
	{
		{
			-4,
			(GameInput.Button)4
		},
		{
			-3,
			(GameInput.Button)5
		},
		{
			0,
			(GameInput.Button)8
		},
		{
			1,
			(GameInput.Button)9
		},
		{
			2,
			(GameInput.Button)10
		},
		{
			3,
			(GameInput.Button)11
		},
		{
			4,
			(GameInput.Button)12
		},
		{
			5,
			QuickSlotsPlus.Slot6
		},
		{
			6,
			QuickSlotsPlus.Slot7
		},
		{
			7,
			QuickSlotsPlus.Slot8
		},
		{
			8,
			QuickSlotsPlus.Slot9
		},
		{
			9,
			QuickSlotsPlus.Slot10
		},
		{
			10,
			QuickSlotsPlus.Slot11
		},
		{
			11,
			QuickSlotsPlus.Slot12
		},
		{
			12,
			QuickSlotsPlus.Slot13
		},
		{
			13,
			QuickSlotsPlus.Slot14
		},
		{
			14,
			QuickSlotsPlus.Slot15
		},
		{
			15,
			QuickSlotsPlus.Slot16
		},
		{
			16,
			QuickSlotsPlus.Slot17
		},
		{
			17,
			QuickSlotsPlus.Slot18
		},
		{
			18,
			QuickSlotsPlus.Slot19
		},
		{
			19,
			QuickSlotsPlus.Slot20
		}
	};

	public static readonly Dictionary<string, char> DefaultLabels = new Dictionary<string, char>
	{
		{ "None", ' ' },
		{ "Keypad1", '1' },
		{ "Keypad2", '2' },
		{ "Keypad3", '3' },
		{ "Keypad4", '4' },
		{ "Keypad5", '5' },
		{ "Keypad6", '6' },
		{ "Keypad7", '7' },
		{ "Keypad8", '8' },
		{ "Keypad9", '9' },
		{ "Keypad0", '0' },
		{ "Exclaim", '!' },
		{ "At", '@' },
		{ "Hash", '#' },
		{ "Dollar", '$' },
		{ "Caret", '^' },
		{ "Ampersand", '&' },
		{ "Asterisk", '*' },
		{ "LeftParen", '(' },
		{ "RightParen", ')' },
		{ "Plus", '+' },
		{ "Comma", ',' },
		{ "Minus", '-' },
		{ "Period", '.' },
		{ "Slash", '/' },
		{ "Colon", ':' },
		{ "Semicolon", ';' },
		{ "Less", '<' },
		{ "Equals", '=' },
		{ "Greater", '>' },
		{ "Question", '?' },
		{ "LeftBracket", '[' },
		{ "Backslash", '\\' },
		{ "RightBracket", ']' },
		{ "Underscore", '_' },
		{ "BackQuote", '`' },
		{ "Quote", '\'' },
		{ "DoubleQuote", '"' },
		{ "Alpha1", '1' },
		{ "Alpha2", '2' },
		{ "Alpha3", '3' },
		{ "Alpha4", '4' },
		{ "Alpha5", '5' },
		{ "Alpha6", '6' },
		{ "Alpha7", '7' },
		{ "Alpha8", '8' },
		{ "Alpha9", '9' },
		{ "Alpha0", '0' },
		{ "KeypadPeriod", '.' },
		{ "KeypadDivide", '/' },
		{ "KeypadMultiply", '*' },
		{ "KeypadMinus", '-' },
		{ "KeypadPlus", '+' },
		{ "KeypadEquals", '=' }
	};

	public static string GetSlotKeyText(int slotId)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (!buttonMap.TryGetValue(slotId, out var value))
		{
			ErrorMessage.AddDebug($"Missing button for slot id: {slotId}");
			return "";
		}
		string binding = GameInput.GetBinding(GameInput.PrimaryDevice, value, (GameInput.BindingSet)0);
		QuickSlotsPlus.logger.LogDebug((object)$"{value}: {binding}");
		if (binding == "None")
		{
			return "";
		}
		if (CustomLabels.TryGetValue(binding, out var value2))
		{
			return $"<color=#ADF8FFFF>{value2}</color>";
		}
		return GameInput.FormatButton(value, false);
	}

	public static void LoadCustomLabels()
	{
		string path = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "customLabels.json");
		if (File.Exists(path))
		{
			CustomLabels = CreateFromJSON(File.ReadAllText(path));
		}
	}

	private static Dictionary<string, string> CreateFromJSON(string jsonString)
	{
		//IL_000a: Expected O, but got Unknown
		try
		{
			return JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonString);
		}
		catch (JsonReaderException val)
		{
			JsonReaderException val2 = val;
			ErrorMessage.AddError("Error reading customLabels.json\n" + val2.Message);
			QuickSlotsPlus.logger.LogError((object)("Error reading customLabels.json\n" + val2.Message));
			return new Dictionary<string, string>();
		}
	}

	public static string KeyCodeToString(string keyCode)
	{
		if (CustomLabels.TryGetValue(keyCode, out var value))
		{
			return value;
		}
		if (DefaultLabels.TryGetValue(keyCode, out var value2))
		{
			return value2.ToString();
		}
		return keyCode;
	}

	public static void DrawLabels(uGUI_QuickSlots quickSlots)
	{
		uGUI_ItemIcon[] icons = PrivateAccess.QuickSlotsIcons(quickSlots);
		if (icons == null)
		{
			return;
		}
		RemoveLabels(icons);
		if (!ShouldShowLabels(quickSlots))
		{
			return;
		}
		LoadCustomLabels();
		TextMeshProUGUI textPrefab = GetTextPrefab();
		if ((Object)(object)textPrefab == (Object)null)
		{
			QuickSlotsPlus.logger.LogDebug((object)"Could not find text prefab.");
			return;
		}
		for (int i = 0; i < icons.Length; i++)
		{
			uGUI_ItemIcon val = icons[i];
			int num = i;
			if (Player.main.inExosuit && PDAClosed())
			{
				num = ((num >= 2) ? (num - 2) : (num - 4));
			}
			CreateNewText(textPrefab, ((Component)val).transform, num);
		}
	}

	private static void RemoveLabels(uGUI_ItemIcon[] icons)
	{
		if (icons == null)
		{
			return;
		}
		foreach (uGUI_ItemIcon val in icons)
		{
			if ((Object)(object)val == (Object)null)
			{
				continue;
			}
			Transform transform = ((Component)val).transform;
			for (int num = transform.childCount - 1; num >= 0; num--)
			{
				Transform child = transform.GetChild(num);
				if (((Object)child).name.StartsWith("QuickSlotText"))
				{
					Object.Destroy((Object)(object)((Component)child).gameObject);
				}
			}
		}
	}

	private static bool PDAClosed()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		PDA.State state = Player.main.pda.state;
		if ((int)state != 1)
		{
			return (int)state == 3;
		}
		return true;
	}

	private static TextMeshProUGUI GetTextPrefab()
	{
		return Object.FindObjectOfType<HandReticle>()?.compTextHand;
	}

	private static bool ShouldShowLabels(uGUI_QuickSlots quickSlots)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)quickSlots == (Object)null || !QuickSlotsPlus.Options.showLabels)
		{
			return false;
		}
		Player main = Player.main;
		if ((Object)(object)main != (Object)null)
		{
			if ((int)main.GetMode() != 0)
			{
				return QuickSlotsPlus.Options.showLabelsWhilePiloting;
			}
			return true;
		}
		return false;
	}

	private static TextMeshProUGUI CreateNewText(TextMeshProUGUI prefab, Transform parent, int index = -1)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		TextMeshProUGUI obj = Object.Instantiate<TextMeshProUGUI>(prefab);
		((Component)obj).gameObject.layer = ((Component)parent).gameObject.layer;
		((Object)((Component)obj).gameObject).name = "QuickSlotText" + ((index >= 0) ? index.ToString() : "");
		((TMP_Text)obj).transform.SetParent(parent, false);
		((TMP_Text)obj).transform.localScale = new Vector3(1f, 1f, 1f);
		((Component)obj).gameObject.SetActive(true);
		((Behaviour)obj).enabled = true;
		((TMP_Text)obj).text = GetSlotKeyText(index);
		((TMP_Text)obj).alignment = (TextAlignmentOptions)514;
		RectTransformExtensions.SetParams(((TMP_Text)obj).rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), parent);
		((TMP_Text)obj).rectTransform.SetSizeWithCurrentAnchors((RectTransform.Axis)0, 100f);
		((TMP_Text)obj).rectTransform.SetSizeWithCurrentAnchors((RectTransform.Axis)1, 100f);
		((Graphic)obj).raycastTarget = false;
		((TMP_Text)obj).fontSize = (int)QuickSlotsPlus.Options.labelSize;
		float labelXpos = QuickSlotsPlus.Options.labelXpos;
		float num = QuickSlotsPlus.Options.labelYpos - 36f;
		((TMP_Text)obj).rectTransform.anchoredPosition = (Vector2)(new Vector3(labelXpos, num));
		return obj;
	}
}
