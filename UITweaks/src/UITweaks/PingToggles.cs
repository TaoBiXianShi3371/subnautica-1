using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;

using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace UITweaks
{
	using Common;
	using Common.Harmony;
	using Common.GameSerialization;

	internal static class PingToggles
	{
		static bool pingTogglesEnabled => Settings.PdaEnabled.Value && Settings.PingTogglesEnabled.Value;

		public static void setPingEnabled(PingType pingType, int colorIndex, bool enabled)
		{
			if (!pingTogglesEnabled)
				return;

			if (PingToggleToolbar.instance != null)
			{
				PingToggleToolbar.instance.pingStates.setPingState(pingType, colorIndex, enabled);
				PingToggleToolbar.instance.updateButtons();
			}
		}

		class PingToggleToolbar : MonoBehaviour
		{
			public static PingToggleToolbar instance { get; private set; }

			const float iconScale = 0.7f;
			const float groupSpacing = 10f;
			static readonly Color colorDisabled = new(0.4f, 0.4f, 0.4f, 0.5f);

			bool dirty = true;
			bool suppressToggleEvents;

			uGUI_PingTab pingTab;

			GameObject buttonsPanel;
			GameObject tertiaryPingButton;
			List<GameObject> primaryPingButtons, secondaryPingButtons;

			[Serializable]
			public class PingStates
			{
				const string saveName = "pings";

				readonly Dictionary<int, bool> pingEnabled = new();

				static int hash(PingType pingType, int colorIndex) => ((int)pingType << 8) | (colorIndex & 0xFF);

				public static PingStates create() => SaveLoad.load<PingStates>(saveName) ?? new PingStates();

				public void setPingState(PingType pingType, int colorIndex, bool enabled, bool save = true)
				{
					pingEnabled[hash(pingType, colorIndex)] = enabled;

					if (save)
						SaveLoad.save(saveName, this);
				}

				public bool? getPingState(PingType pingType, int colorIndex)
				{
					if (!pingTogglesEnabled)
						return true;

					bool typeExist = pingEnabled.TryGetValue(hash(pingType, -1), out bool typeEnabled);
					bool colorExist = pingEnabled.TryGetValue(hash(pingType, colorIndex), out bool colorEnabled);

					if (!typeExist && !colorExist)
						return null;

					return (typeEnabled || !typeExist) && (colorEnabled || !colorExist);
				}

				public bool? getPingState(PingInstance ping) => ping ? getPingState(ping.pingType, ping.colorIndex) : null;
			}

			public PingStates pingStates { get; private set; }

			void Awake()
			{
				if (instance != null)
				{
					Destroy(this);
					return;
				}

				instance = this;

				pingTab = GetComponent<uGUI_PingTab>();
				if (pingTab == null || pingTab.visibilityToggle == null)
				{
					Log.msg("PingToggleToolbar: PingTab layout not supported, disabling ping toggles", Log.MsgType.WARNING);
					instance = null;
					Destroy(this);
					return;
				}

				subscribeToPingManager(true);
				pingStates = PingStates.create();

				if (!createToolbar())
				{
					subscribeToPingManager(false);
					instance = null;
					Destroy(this);
					return;
				}

				StartCoroutine(_initButtons());

				IEnumerator _initButtons()
				{
					yield return null; // wait one frame until uGUI_PingTab updates ping entries (in its LateUpdate())
					updateButtons();
				}
			}

			bool createToolbar()
			{
				RectTransform toggleRt = pingTab.visibilityToggle.GetComponent<RectTransform>();
				if (toggleRt == null)
					return false;

				Transform headerParent = toggleRt.parent;
				float btnSize = Mathf.Clamp(toggleRt.rect.height, 32f, 96f);

				buttonsPanel = _createLayout("PingButtons", groupSpacing, true);
				var panelRt = buttonsPanel.GetComponent<RectTransform>();
				panelRt.SetParent(headerParent, false);
				panelRt.anchorMin = toggleRt.anchorMin;
				panelRt.anchorMax = toggleRt.anchorMax;
				panelRt.pivot = toggleRt.pivot;
				panelRt.sizeDelta = new Vector2(toggleRt.rect.width * 2f + groupSpacing, btnSize);
				panelRt.anchoredPosition = toggleRt.anchoredPosition + new Vector2(toggleRt.rect.width + groupSpacing, 0f);

				tertiaryPingButton = _addPingButton(Settings.TertiaryPingType.Value, -1, buttonsPanel, btnSize);

				primaryPingButtons = _createPingButtons(Settings.PrimaryPingType.Value, "PrimaryPingButtons", btnSize);
				secondaryPingButtons = _createPingButtons(Settings.SecondaryPingType.Value, "SecondaryPingButtons", btnSize);

				return true;

				static GameObject _createLayout(string name, float spacing, bool sizeControl = false)
				{
					GameObject layout = new(name);

					var hlg = layout.AddComponent<HorizontalLayoutGroup>();
					hlg.childControlHeight = hlg.childControlWidth = sizeControl;
					hlg.childForceExpandHeight = hlg.childForceExpandWidth = false;
					hlg.spacing = spacing;

					layout.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
					return layout;
				}

				List<GameObject> _createPingButtons(PingType pingType, string layoutGroupName, float size)
				{
					var layout = _createLayout(layoutGroupName, 0f);
					layout.setParent(buttonsPanel);

					return Enumerable.Range(0, 5).Select(i => _addPingButton(pingType, i, layout, size)).ToList();
				}
			}

			GameObject _addPingButton(PingType pingType, int color, GameObject parent, float size)
			{
				var btn = new GameObject($"PingButton_{pingType}_{color}", typeof(RectTransform));
				btn.transform.SetParent(parent.transform, false);

				var rt = btn.GetComponent<RectTransform>();
				rt.sizeDelta = new Vector2(size, size);

				var background = btn.AddComponent<Image>();
				background.color = Color.white;

				var toggle = btn.AddComponent<Toggle>();
				toggle.targetGraphic = background;
				toggle.graphic = null;
				toggle.onValueChanged.AddListener(val =>
				{
					if (!suppressToggleEvents)
						toggleButton(btn, color, pingType, val);
				});

				btn.AddComponent<LayoutElement>();

				var iconGO = new GameObject("Icon", typeof(RectTransform));
				iconGO.transform.SetParent(btn.transform, false);
				var iconRt = iconGO.GetComponent<RectTransform>();
				iconRt.anchorMin = Vector2.zero;
				iconRt.anchorMax = Vector2.one;
				iconRt.offsetMin = Vector2.zero;
				iconRt.offsetMax = Vector2.zero;

				var icon = iconGO.AddComponent<uGUI_Icon>();
				icon.sprite = SpriteManager.Get(SpriteManager.Group.Pings, PingManager.sCachedPingTypeStrings.Get(pingType));
				iconRt.localScale = new Vector3(iconScale, iconScale, 1f);

				bool? enabled = pingStates.getPingState(pingType, color);
				if (enabled == null)
				{
					enabled = true;
					pingStates.setPingState(pingType, color, true, false);
				}

				setButtonState(btn, color, enabled ?? true);

				return btn;
			}

			void OnDestroy()
			{
				subscribeToPingManager(false);

				primaryPingButtons?.ForEach(Destroy);
				secondaryPingButtons?.ForEach(Destroy);
				Destroy(tertiaryPingButton);
				Destroy(buttonsPanel);

				updateEntries();

				if (instance == this)
					instance = null;
			}

			void LateUpdate()
			{
				if (dirty && !(dirty = false))
					updateButtons();
			}

			void subscribeToPingManager(bool subscribe)
			{
				if (subscribe)
				{
					PingManager.onAdd += _makeDirty;
					PingManager.onColor += _makeDirty;
					PingManager.onRemove += _makeDirty;
				}
				else
				{
					PingManager.onAdd -= _makeDirty;
					PingManager.onColor -= _makeDirty;
					PingManager.onRemove -= _makeDirty;
				}
			}

			void _makeDirty(PingInstance _) => _makeDirty();
			void _makeDirty(string _) => _makeDirty();
			void _makeDirty(string _1, Color _2) => _makeDirty();

			void _makeDirty() => dirty = true;

			void toggleButton(GameObject btn, int color, PingType pingType, bool val, bool updateEntries = true)
			{
				setButtonState(btn, color, val);
				pingStates.setPingState(pingType, color, val, updateEntries);

				if (updateEntries)
					this.updateEntries();
			}

			void setButtonState(GameObject btn, int color, bool val)
			{
				if (btn == null)
					return;

				static Color _color(int colorIndex) =>
					colorIndex >= 0 && colorIndex < PingManager.colorOptions.Length ? PingManager.colorOptions[colorIndex] : Color.white;

				bool prevSuppress = suppressToggleEvents;
				suppressToggleEvents = true;

				var toggle = btn.GetComponent<Toggle>();
				if (toggle != null)
					toggle.isOn = val;

				suppressToggleEvents = prevSuppress;

				var background = btn.GetComponent<Image>();
				if (background != null)
					background.color = val ? Color.white : colorDisabled;

				var icon = btn.GetComponentInChildren<uGUI_Icon>();
				if (icon != null)
					icon.color = val ? _color(color) : colorDisabled;
			}

			void updateEntries()
			{
				if (pingTab == null)
					return;

				if (GameAccess.pingEntries(pingTab) is not IDictionary entries)
					return;

				bool prevSuppress = suppressToggleEvents;
				suppressToggleEvents = true;

				try
				{
					foreach (DictionaryEntry de in entries)
					{
						if (de.Value is not uGUI_PingEntry entry || entry == null || entry.visibility == null)
							continue;

						bool? state = pingStates.getPingState(PingManager.Get(de.Key as string));
						if (state == null)
							continue;

						bool enabled = (bool)state;
						if (entry.visibility.isOn == enabled && entry.visibility.interactable == enabled)
							continue;

						entry.visibility.isOn = enabled;
						entry.visibility.interactable = enabled;

						var images = entry.visibility.gameObject.GetComponentsInChildren<Image>(true);
						foreach (var image in images)
							image.color = enabled ? Color.white : colorDisabled;

						if (entry.label != null)
							entry.label.color = enabled ? Color.white : colorDisabled;
					}
				}
				finally
				{
					suppressToggleEvents = prevSuppress;
				}
			}

			// show buttons for existing pings only (pingType & color)
			public void updateButtons()
			{
				if (pingTab == null || primaryPingButtons == null || secondaryPingButtons == null)
					return;

				_updateButtons(primaryPingButtons, Settings.PrimaryPingType.Value, false);
				_updateButtons(secondaryPingButtons, Settings.SecondaryPingType.Value, false);
				_updateTertiary(Settings.TertiaryPingType.Value);

				updateEntries();

				List<int> _colors(PingType pingType)
				{
					var result = new List<int>();
					if (GameAccess.pingEntries(pingTab) is not IDictionary entries)
						return result;

					foreach (DictionaryEntry de in entries)
					{
						var ping = PingManager.Get(de.Key as string);
						if (ping != null && ping.pingType == pingType && !result.Contains(ping.colorIndex))
							result.Add(ping.colorIndex);
					}

					return result;
				}

				void _updateButtons(List<GameObject> buttons, PingType pingType, bool tertiary)
				{
					var colors = _colors(pingType);

					for (int i = 0; i < 5 && i < buttons.Count; i++)
					{
						var btn = buttons[i];
						if (btn == null)
							continue;

						bool isActive = btn.activeSelf;
						bool isNeedActive = colors.Contains(i);

						btn.SetActive(isNeedActive);

						if (!isActive && isNeedActive) // if btn was hidden before we will show it as enabled
							toggleButton(btn, i, pingType, true, false);
						else
							toggleButton(btn, i, pingType, pingStates.getPingState(pingType, i) ?? true, false);
					}
				}

				void _updateTertiary(PingType pingType)
				{
					if (tertiaryPingButton == null)
						return;

					bool active = _colors(pingType).Count > 0;
					tertiaryPingButton.SetActive(active);

					if (active)
						setButtonState(tertiaryPingButton, -1, pingStates.getPingState(pingType, -1) ?? true);
				}
			}
		}

		[OptionalPatch, PatchClass]
		static class Patches
		{
			static bool prepare()
			{
				if (!pingTogglesEnabled && PingToggleToolbar.instance != null)
					UnityEngine.Object.Destroy(PingToggleToolbar.instance);

				return pingTogglesEnabled;
			}

			[HarmonyPrefix, Patch(typeof(uGUI_PingTab), "Open")]
			static void addToolbar(uGUI_PingTab __instance) =>
				__instance.gameObject.ensureComponent<PingToggleToolbar>();

			// skip disabled pings when ButtonAll clicked (replacement for upstream IL transpiler)
			[HarmonyPrefix, Patch(typeof(uGUI_PingTab), "SetEntriesVisibility")]
			static bool setEntriesVisibility(uGUI_PingTab __instance, bool visible)
			{
				if (PingToggleToolbar.instance == null)
					return true;

				if (__instance.visibilityToggleIndicator != null)
					__instance.visibilityToggleIndicator.sprite = visible ? __instance.spriteHideAll : __instance.spriteShowAll;

				if (GameAccess.pingEntries(__instance) is IDictionary entries)
				{
					foreach (DictionaryEntry de in entries)
					{
						if (de.Value is uGUI_PingEntry entry && entry.visibility != null && entry.visibility.interactable)
							entry.visibility.isOn = visible;
					}
				}

				return false;
			}

			// compatibility patch for SubnauticaMap mod: hides ping icons from the map for disabled pings
			[HarmonyPostfix, Patch("SubnauticaMap.Controller, SubnauticaMap", "UpdateIcons", true)]
			static void updateMapPings(object __instance)
			{
				if (PingToggleToolbar.instance == null)
					return;

				try
				{
					object[] pingIcons = new object[GameAccess.pingCount];
					Traverse.Create(__instance).Field("pingMapIconList").Property("Values")
						.Method("System.Collections.ICollection.CopyTo", new object[] { pingIcons, 0 }).GetValue();

					foreach (var pingIcon in pingIcons)
					{
						if (pingIcon == null)
							continue;

						var icon = Traverse.Create(pingIcon);
						bool? enabled = PingToggleToolbar.instance.pingStates.getPingState(icon.Field("ping").GetValue<PingInstance>());

						if (enabled != null)
							icon.Property("active").SetValue((bool)enabled);
					}
				}
				catch (Exception e) { Log.msg(e, "PingToggles: SubnauticaMap compatibility patch"); }
			}
		}
	}
}
