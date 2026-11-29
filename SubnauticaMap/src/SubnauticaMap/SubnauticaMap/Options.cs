using System;
using System.Collections;
using HarmonyLib;
using TMPro;
using UnityEngine;
using Object = UnityEngine.Object;
using UnityEngine.Events;

namespace SubnauticaMap;

public class Options : MonoBehaviour
{
	public static Options instance;

	private uGUI_OptionsPanel optionsPanel;

	private void Awake()
	{
		instance = this;
		optionsPanel = ((Component)this).GetComponent<uGUI_OptionsPanel>();
	}

	private void OnEnable()
	{
		AddTab();
	}

	private void OnDisable()
	{
		Controller.Instance.ApplySettings();
		Controller.Settings.Save();
	}

	private void OnDestroy()
	{
		instance = null;
	}

	private void AddTab()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		IEnumerable value = Traverse.Create((object)optionsPanel).Field("tabs").GetValue<IEnumerable>();
		if (value != null)
		{
			int num2 = 0;
			foreach (object item in value)
			{
				GameObject val = (GameObject)item.GetType().GetField("tab").GetValue(item);
				if ((val != null ? ((TMP_Text)val.GetComponentInChildren<TextMeshProUGUI>()).text : null) == "Mods")
				{
					num = num2;
					break;
				}
				num2++;
			}
		}
		if (num == 0)
		{
			num = ((uGUI_TabbedControlsPanel)optionsPanel).AddTab("Mods");
		}
		((uGUI_TabbedControlsPanel)optionsPanel).AddHeading(num, "SubnauticaMap");
		((uGUI_TabbedControlsPanel)optionsPanel).AddChoiceOption(num, Language.main.Get("SM.Fog"), Enum.GetNames(typeof(FogStyle)), (int)Controller.Settings.fogStyle, (UnityAction<int>)OnStyleChanged, (string)null);
		((uGUI_TabbedControlsPanel)optionsPanel).AddSliderOption(num, Language.main.Get("SM.FogTransparency"), Controller.Settings.fogTransparency, 0f, 1f, 0f, 0.05f, (UnityAction<float>)OnFogTransparencyChanged, (SliderLabelMode)1, (string)null, (string)null);
		((uGUI_TabbedControlsPanel)optionsPanel).AddSliderOption(num, Language.main.Get("SM.MapTransparency"), Controller.Settings.mapTransparency, 0.3f, 1f, 0.8f, 0.05f, (UnityAction<float>)OnMapTransparencyChanged, (SliderLabelMode)1, (string)null, (string)null);
		((uGUI_TabbedControlsPanel)optionsPanel).AddSliderOption(num, Language.main.Get("SM.RevealingDistance"), (float)Controller.Settings.revealingDistance, 0f, 200f, 100f, 10f, (UnityAction<float>)OnRevealingDistanceChanged, (SliderLabelMode)2, (string)null, (string)null);
		((uGUI_TabbedControlsPanel)optionsPanel).AddSliderOption(num, Language.main.Get("SM.IconsScale"), Controller.Settings.iconsScale * 100f, 50f, 150f, 100f, 10f, (UnityAction<float>)OnIconsScaleChanged, (SliderLabelMode)2, (string)null, (string)null);
		((uGUI_TabbedControlsPanel)optionsPanel).AddToggleOption(num, Language.main.Get("SM.CoordinatesAndBiome"), Controller.Settings.showCoordinates, (UnityAction<bool>)OnShowCoordinatesChanged, (string)null);
		((uGUI_TabbedControlsPanel)optionsPanel).AddToggleOption(num, Language.main.Get("SM.DisableMapMovementWithArrows"), Controller.Settings.disableArrows, (UnityAction<bool>)OnDisableArrowsChanged, (string)null);
		((uGUI_TabbedControlsPanel)optionsPanel).AddToggleOption(num, Language.main.Get("SM.DontHideScannerRoom"), Controller.Settings.dontHideScannerRoom, (UnityAction<bool>)OnDontHideScannerRoomChanged, (string)null);
		Array values = Enum.GetValues(typeof(PingTypeFlags));
		int num3 = 0;
		string[] names = Enum.GetNames(typeof(PingTypeFlags));
		foreach (string text in names)
		{
			uint flag2 = (uint)values.GetValue(num3);
			((uGUI_TabbedControlsPanel)optionsPanel).AddToggleOption(num, Language.main.Get(text), (Controller.Settings.showPingIcons & flag2) == flag2, (UnityAction<bool>)delegate
			{
				Controller.Settings.showPingIcons ^= flag2;
				if (Controller.Instance.MapIsOpened())
				{
					Controller.Instance.UpdateIcons();
				}
			}, (string)null);
			num3++;
		}
		values = Enum.GetValues(typeof(MapIconFlags));
		num3 = 0;
		names = Enum.GetNames(typeof(MapIconFlags));
		foreach (string text2 in names)
		{
			uint flag = (uint)values.GetValue(num3);
			((uGUI_TabbedControlsPanel)optionsPanel).AddToggleOption(num, Language.main.Get(text2), (Controller.Settings.showMapIcons & flag) == flag, (UnityAction<bool>)delegate
			{
				Controller.Settings.showMapIcons ^= flag;
				if (Controller.Instance.MapIsOpened())
				{
					Controller.Instance.UpdateIcons();
				}
			}, (string)null);
			num3++;
		}
	}

	private void OnReloadMaps()
	{
		Controller.Instance.ReloadMaps();
		IngameMenu.main.Close();
	}

	private void OnStyleChanged(int index)
	{
		Controller.Settings.fogStyle = (FogStyle)index;
		ApplySettings();
	}

	private void OnFogTransparencyChanged(float value)
	{
		Controller.Settings.fogTransparency = value;
		ApplySettings();
	}

	private void OnMapTransparencyChanged(float value)
	{
		Controller.Settings.mapTransparency = value;
		ApplySettings();
	}

	private void OnRevealingDistanceChanged(float value)
	{
		Controller.Settings.revealingDistance = (int)value;
	}

	private void OnIconsScaleChanged(float value)
	{
		Controller.Settings.iconsScale = value / 100f;
		ApplySettings();
	}

	private void OnShowCoordinatesChanged(bool value)
	{
		Controller.Settings.showCoordinates = value;
		ApplySettings();
	}

	private void OnDisableArrowsChanged(bool value)
	{
		Controller.Settings.disableArrows = value;
	}

	private void OnDontHideScannerRoomChanged(bool value)
	{
		Controller.Settings.dontHideScannerRoom = value;
		ApplySettings();
	}

	private void ApplySettings()
	{
		if (Controller.Instance.MapIsOpened())
		{
			Controller.Instance.ApplySettings();
		}
	}

	private void AddBinding(int tabIndex, string label, string value, UnityAction<string> action)
	{
	}
}
