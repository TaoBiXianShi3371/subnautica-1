using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;
using Plugin = CustomizedStorage2.Plugin;

namespace AdvancedInventory;

internal static class Main
{
	[CompilerGenerated]
	private sealed class _003CDeferredUpdateScrollView_003Ed__9 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public uGUI_ItemsContainer guiContainer;

		public ItemsContainer container;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CDeferredUpdateScrollView_003Ed__9(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Expected O, but got Unknown
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = (object)new WaitForEndOfFrame();
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				UpdateScrollView(guiContainer, container);
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private const int Offset = 2;

	/// <summary>Height of one inventory row at the default UI scale.</summary>
	internal const float RowHeight = 71f;

	/// <summary>
	/// How far below the container top the scrolling view sits. One full row cleared the header
	/// but felt too low, so it is pulled back up by 35px.
	/// </summary>
	internal const float ViewDrop = RowHeight - 35f;

	private const int ScrollbarWidth = 20;

	private static AssetBundle assets;

	private static GameObject scrollPrefab;

	private static Texture2D gridTexture;

	internal static void LoadAssets()
	{
		string text = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "advancedinventory");
		if (!File.Exists(text))
		{
			Plugin.Logger.LogError((object)("AssetBundle not found: " + text));
			return;
		}
		assets = AssetBundle.LoadFromFile(text);
		if ((Object)(object)assets == (Object)null)
		{
			Plugin.Logger.LogError((object)"Failed to load advancedinventory AssetBundle.");
			return;
		}
		scrollPrefab = assets.LoadAsset<GameObject>("ScrollView");
		gridTexture = assets.LoadAsset<Texture2D>("grid");
		if ((Object)(object)scrollPrefab == (Object)null)
		{
			Plugin.Logger.LogError((object)"ScrollView was not found in the AssetBundle.");
		}
		if ((Object)(object)gridTexture == (Object)null)
		{
			Plugin.Logger.LogError((object)"grid was not found in the AssetBundle.");
		}
		if ((Object)(object)scrollPrefab != (Object)null && (Object)(object)gridTexture != (Object)null)
		{
			Plugin.Logger.LogInfo((object)"Advanced Inventory assets loaded successfully.");
		}
	}

	internal static void EnableScrollView(uGUI_ItemsContainer guiContainer, ItemsContainer container)
	{
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		if (!Plugin.Settings.EnableScrolling)
		{
			return;
		}
		if ((Object)(object)guiContainer == (Object)null || container == null || (Object)(object)scrollPrefab == (Object)null)
		{
			return;
		}
		if ((Object)(object)guiContainer.grid != (Object)null && (Object)(object)gridTexture != (Object)null)
		{
			guiContainer.grid.texture = (Texture)(object)gridTexture;
		}
		ScrollRect val = GetComponentExtensions.GetComponentInParent<ScrollRect>((Component)(object)guiContainer, true);
		if ((Object)(object)val == (Object)null)
		{
			uGUI_PDATab tabEncyclopedia = Player.main.GetPDA().ui.tabEncyclopedia;
			uGUI_EncyclopediaTab val2 = (uGUI_EncyclopediaTab)(object)((tabEncyclopedia is uGUI_EncyclopediaTab) ? tabEncyclopedia : null);
			if ((Object)(object)val2 == (Object)null)
			{
				return;
			}
			val = Object.Instantiate<GameObject>(scrollPrefab, ((Component)guiContainer.inventory).transform).GetComponent<ScrollRect>();
			if ((Object)(object)val == (Object)null)
			{
				Plugin.Logger.LogError((object)"ScrollView prefab does not contain a ScrollRect.");
				return;
			}
			Transform transform = ((Component)val).transform;
			RectTransform val3 = (RectTransform)(object)((transform is RectTransform) ? transform : null);
			((Transform)guiContainer.rectTransform).SetParent(((Transform)val.content).GetChild(0), false);
			if ((Object)(object)guiContainer.grid != (Object)null)
			{
				foreach (Transform item in ((Component)guiContainer.grid).transform)
				{
					((Component)item).gameObject.SetActive(false);
				}
			}
			val3.pivot = guiContainer.rectTransform.pivot;
			val3.anchorMin = guiContainer.rectTransform.anchorMin;
			val3.anchorMax = guiContainer.rectTransform.anchorMax;
			// Drop the view by one row so the scrollbar no longer covers the container's header
			// ("物品栏" / "储物柜"). Upstream pinned it to y=0 and the bar started above the title.
			val3.anchoredPosition = new Vector2(guiContainer.rectTransform.anchoredPosition.x, -ViewDrop);
			Scrollbar val4 = (val.verticalScrollbar = Object.Instantiate<GameObject>(((Component)val2.contentScrollRect.verticalScrollbar).gameObject, ((Component)val).transform).GetComponent<Scrollbar>());
			val.verticalScrollbarSpacing = -20f;
			val.scrollSensitivity = RowHeight;
			Transform transform2 = ((Component)val4).transform;
			Transform obj = ((transform2 is RectTransform) ? transform2 : null);
			((RectTransform)obj).anchorMin = new Vector2(1f, 0f);
			((RectTransform)obj).anchorMax = new Vector2(1f, 1f);
			((RectTransform)obj).pivot = new Vector2(1f, 1f);
			((RectTransform)obj).sizeDelta = new Vector2(20f, 0f);
			((RectTransform)obj).anchoredPosition = Vector2.zero;
		}
		else
		{
			((Component)val).gameObject.SetActive(true);
		}
		UpdateScrollView(guiContainer, container, val);
		val.verticalNormalizedPosition = 1f;
	}

	internal static void UpdateScrollView(uGUI_ItemsContainer guiContainer, ItemsContainer container)
	{
		if (!((Object)(object)guiContainer == (Object)null) && container != null)
		{
			ScrollRect componentInParent = GetComponentExtensions.GetComponentInParent<ScrollRect>((Component)(object)guiContainer, true);
			if ((Object)(object)componentInParent != (Object)null)
			{
				UpdateScrollView(guiContainer, container, componentInParent);
			}
		}
	}

	private static void UpdateScrollView(uGUI_ItemsContainer guiContainer, ItemsContainer container, ScrollRect scrollRect)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		int num = Mathf.Min(container.sizeY, Plugin.Settings.MaxRows);
		Vector2 sizeDelta = guiContainer.rectTransform.sizeDelta;
		((RectTransform)((Component)scrollRect).transform).sizeDelta = new Vector2(sizeDelta.x + 20f + 2f, (RowHeight * num + 2));
		scrollRect.content.sizeDelta = new Vector2(sizeDelta.x + 2f, sizeDelta.y + 2f);
		guiContainer.rectTransform.pivot = new Vector2(0.5f, 1f);
		guiContainer.rectTransform.anchorMin = new Vector2(0.5f, 1f);
		guiContainer.rectTransform.anchorMax = new Vector2(0.5f, 1f);
		guiContainer.rectTransform.anchoredPosition = Vector2.zero;
	}

	[IteratorStateMachine(typeof(_003CDeferredUpdateScrollView_003Ed__9))]
	internal static IEnumerator DeferredUpdateScrollView(uGUI_ItemsContainer guiContainer, ItemsContainer container)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CDeferredUpdateScrollView_003Ed__9(0)
		{
			guiContainer = guiContainer,
			container = container
		};
	}

	internal static void DisableScrollView(uGUI_ItemsContainer guiContainer)
	{
		if (!((Object)(object)guiContainer == (Object)null))
		{
			ScrollRect componentInParent = GetComponentExtensions.GetComponentInParent<ScrollRect>((Component)(object)guiContainer, true);
			if ((Object)(object)componentInParent != (Object)null)
			{
				((Component)componentInParent).gameObject.SetActive(false);
			}
		}
	}
}
