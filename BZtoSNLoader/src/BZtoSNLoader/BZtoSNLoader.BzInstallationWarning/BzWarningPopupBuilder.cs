using System.Runtime.CompilerServices;
using Nautilus.Utility;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Object = UnityEngine.Object;
using ButtonClickedEvent = UnityEngine.UI.Button.ButtonClickedEvent;

namespace BZtoSNLoader.BzInstallationWarning;

internal static class BzWarningPopupBuilder
{
	[CompilerGenerated]
	private static class _003C_003EO
	{
		public static UnityAction _003C0_003E__OnButtonOpenPluginFolder;

		public static UnityAction _003C1_003E__OnButtonEditPath;

		public static UnityAction _003C2_003E__OnButtonQuit;

		public static UnityAction _003C3_003E__OnButtonPurchaseBelowZero;
	}

	internal static void CreateMissingBzWarningPopup(uGUI_MainMenu mainMenu)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Expected O, but got Unknown
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Expected O, but got Unknown
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Expected O, but got Unknown
		Transform val = ((Component)mainMenu).transform.Find("Panel/Options");
		CreateDarkBackground(((Component)val.parent).GetComponent<RectTransform>());
		GameObject val2 = Object.Instantiate<GameObject>(((Component)val).gameObject, val.parent, true);
		((Object)val2).name = "BzMissingWindow";
		val2.SetActive(false);
		uGUI_OptionsPanel componentInChildren = val2.GetComponentInChildren<uGUI_OptionsPanel>();
		Object.DestroyImmediate((Object)(object)componentInChildren);
		Transform val3 = val2.transform.Find("Middle/PanesHolder");
		foreach (Transform item in val3)
		{
			Transform val4 = item;
			Object.Destroy((Object)(object)((Component)val4).gameObject);
		}
		GameObject panePrefab = ((uGUI_TabbedControlsPanel)componentInChildren).panePrefab;
		Transform transform = Object.Instantiate<GameObject>(panePrefab, val3).transform;
		Transform upHeaderTitle = val2.transform.Find("Header");
		((Component)val2.transform.Find("Middle/TabsHolder")).gameObject.SetActive(false);
		SetUpHeaderTitle(upHeaderTitle);
		string text = "Bottom/ButtonBack";
		string text2 = "Bottom/ButtonApply";
		GameObject gameObject = ((Component)val2.transform.Find(text2)).gameObject;
		Object.DestroyImmediate((Object)(object)gameObject.GetComponentInChildren<TranslationLiveUpdate>());
		((TMP_Text)gameObject.GetComponentInChildren<TextMeshProUGUI>()).text = "Open Plugin Folder";
		Button component = gameObject.GetComponent<Button>();
		((UnityEventBase)component.onClick).RemoveAllListeners();
		ButtonClickedEvent onClick = component.onClick;
		object obj = _003C_003EO._003C0_003E__OnButtonOpenPluginFolder;
		if (obj == null)
		{
			UnityAction val5 = BzInstallationPopupBehavior.OnButtonOpenPluginFolder;
			_003C_003EO._003C0_003E__OnButtonOpenPluginFolder = val5;
			obj = (object)val5;
		}
		((UnityEvent)onClick).AddListener((UnityAction)obj);
		GameObject gameObject2 = ((Component)val2.transform.Find(text)).gameObject;
		Object.DestroyImmediate((Object)(object)gameObject2.GetComponentInChildren<TranslationLiveUpdate>());
		((TMP_Text)gameObject2.GetComponentInChildren<TextMeshProUGUI>()).text = "Edit BZ Path";
		Button component2 = gameObject2.GetComponent<Button>();
		((UnityEventBase)component2.onClick).RemoveAllListeners();
		ButtonClickedEvent onClick2 = component2.onClick;
		object obj2 = _003C_003EO._003C1_003E__OnButtonEditPath;
		if (obj2 == null)
		{
			UnityAction val6 = BzInstallationPopupBehavior.OnButtonEditPath;
			_003C_003EO._003C1_003E__OnButtonEditPath = val6;
			obj2 = (object)val6;
		}
		((UnityEvent)onClick2).AddListener((UnityAction)obj2);
		GameObject val7 = Object.Instantiate<GameObject>(gameObject2.gameObject, gameObject2.transform.parent);
		Object.DestroyImmediate((Object)(object)val7.GetComponentInChildren<TranslationLiveUpdate>());
		((TMP_Text)val7.GetComponentInChildren<TextMeshProUGUI>()).text = "Quit Game";
		Button component3 = val7.GetComponent<Button>();
		((UnityEventBase)component3.onClick).RemoveAllListeners();
		ButtonClickedEvent onClick3 = component3.onClick;
		object obj3 = _003C_003EO._003C2_003E__OnButtonQuit;
		if (obj3 == null)
		{
			UnityAction val8 = BzInstallationPopupBehavior.OnButtonQuit;
			_003C_003EO._003C2_003E__OnButtonQuit = val8;
			obj3 = (object)val8;
		}
		((UnityEvent)onClick3).AddListener((UnityAction)obj3);
		RectTransform component4 = ((Component)transform.Find("Viewport/Content")).GetComponent<RectTransform>();
		AddTextContents(component4, gameObject2.gameObject);
		((HorizontalOrVerticalLayoutGroup)((Component)component4).GetComponent<VerticalLayoutGroup>()).spacing = 45f;
		val2.SetActive(true);
	}

	private static void CreateDarkBackground(RectTransform parent)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject("TransparentBackgroundForBZWarning");
		val.layer = 5;
		val.transform.parent = val.transform;
		RectTransform val2 = val.AddComponent<RectTransform>();
		((Transform)val2).SetParent((Transform)(object)parent);
		((Transform)val2).localPosition = Vector3.zero;
		((Transform)val2).localRotation = Quaternion.identity;
		((Transform)val2).localScale = Vector3.one;
		val2.anchorMin = Vector2.zero;
		val2.anchorMax = Vector2.one;
		val2.offsetMin = Vector2.zero;
		val2.offsetMax = Vector2.zero;
		Image val3 = val.AddComponent<Image>();
		((Graphic)val3).color = new Color(0.05f, 0.05f, 0.05f, 0.5f);
	}

	private static void AddTextContents(RectTransform parent, GameObject buttonReference)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		AddText("TopText", parent, 32f, "The <b><color=#fbaa1a>BZtoSNLoader modding library</color></b> failed to load!\n\nThis error appears when you have mods that load Below Zero assets but your installation of\nSubnautica: Below Zero <b>could not be automatically detected</b>.\n\nThis error prevents you from playing the game because the risk of serious errors.");
		GameObject val = Object.Instantiate<GameObject>(buttonReference, (Transform)(object)parent);
		Object.DestroyImmediate((Object)(object)val.GetComponentInChildren<TranslationLiveUpdate>());
		TextMeshProUGUI componentInChildren = val.GetComponentInChildren<TextMeshProUGUI>();
		((TMP_Text)componentInChildren).text = "Purchase Subnautica: Below Zero on Steam";
		((TMP_Text)componentInChildren).fontStyle = (FontStyles)4;
		((TMP_Text)componentInChildren).fontSize = 50f;
		Button component = val.GetComponent<Button>();
		((UnityEventBase)component.onClick).RemoveAllListeners();
		ButtonClickedEvent onClick = component.onClick;
		object obj = _003C_003EO._003C3_003E__OnButtonPurchaseBelowZero;
		if (obj == null)
		{
			UnityAction val2 = BzInstallationPopupBehavior.OnButtonPurchaseBelowZero;
			_003C_003EO._003C3_003E__OnButtonPurchaseBelowZero = val2;
			obj = (object)val2;
		}
		((UnityEvent)onClick).AddListener((UnityAction)obj);
		RectTransform component2 = ((Component)component).GetComponent<RectTransform>();
		((Transform)component2).localPosition = Vector3.zero;
		((Transform)component2).localRotation = Quaternion.identity;
		((Transform)component2).localScale = Vector3.one;
		val.AddComponent<LayoutElement>().preferredHeight = 90f;
		AddText("FixText", parent, 28f, "Make sure Subnautica: Below Zero is installed on your PC. If you don't own the game, you must purchase and\ninstall it. You may need to manually edit the path to point to your installation. Do so by pressing \"Edit BZ Path\"");
		AddText("UninstallText", parent, 28f, "If you are unable to purchase the game, it is recommended that you locate the plugin folder, close the game,\nand remove the BZtoSNLoader mod and any other mods that depend on it.");
		AddText("ReloadRequiredText", parent, 30f, "<u>A game reload is required!</u>");
	}

	private static void AddText(string name, RectTransform parent, float fontSize, string text)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		RectTransform val = new GameObject(name).AddComponent<RectTransform>();
		((Component)val).gameObject.layer = 5;
		((Transform)val).SetParent((Transform)(object)parent);
		((Transform)val).localPosition = Vector3.zero;
		((Transform)val).localRotation = Quaternion.identity;
		((Transform)val).localScale = Vector3.one;
		TextMeshProUGUI val2 = ((Component)val).gameObject.AddComponent<TextMeshProUGUI>();
		((TMP_Text)val2).font = FontUtils.Aller_Rg;
		((TMP_Text)val2).text = text;
		((TMP_Text)val2).fontSize = fontSize;
	}

	private static void SetUpHeaderTitle(Transform menuHeader)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		Object.DestroyImmediate((Object)(object)((Component)menuHeader).GetComponent<TranslationLiveUpdate>());
		RectTransform component = ((Component)menuHeader).GetComponent<RectTransform>();
		Vector2 offsetMin = component.offsetMin;
		offsetMin.y = -96f;
		component.offsetMin = offsetMin;
		Vector2 offsetMax = component.offsetMax;
		offsetMax.y = 0f;
		component.offsetMax = offsetMax;
		TextMeshProUGUI component2 = ((Component)menuHeader).GetComponent<TextMeshProUGUI>();
		((TMP_Text)component2).text = "Below Zero installation not found";
		((TMP_Text)component2).horizontalAlignment = (HorizontalAlignmentOptions)2;
		((TMP_Text)component2).verticalAlignment = (VerticalAlignmentOptions)512;
		((TMP_Text)component2).enableAutoSizing = true;
		((TMP_Text)component2).fontSizeMax = 70f;
	}
}
