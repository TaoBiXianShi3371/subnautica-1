using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using Object = UnityEngine.Object;
using UnityEngine.Events;
using UnityEngine.UI;
using VanillaExpandedLoreFriendly.Buildables;
using ButtonClickedEvent = UnityEngine.UI.Button.ButtonClickedEvent;

namespace VanillaExpandedLoreFriendly.UI;

public class UIOnlineHUD : uGUI_InputGroup
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static UnityAction _003C_003E9__9_0;

		public static UnityAction _003C_003E9__9_1;

		public static UnityAction _003C_003E9__9_2;

		internal void _003CAwake_003Eb__9_0()
		{
			Process.Start(ModPage);
		}

		internal void _003CAwake_003Eb__9_1()
		{
			Process.Start(ReportBugPage);
		}

		internal void _003CAwake_003Eb__9_2()
		{
			Process.Start(PatreonPage);
		}
	}

	[CompilerGenerated]
	private sealed class _003C_IEnableMovement_003Ed__13 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UIOnlineHUD _003C_003E4__this;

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
		public _003C_IEnableMovement_003Ed__13(int _003C_003E1__state)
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
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = _003C_003E4__this._delay_enableMovement;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				((uGUI_InputGroup)_003C_003E4__this).Select(false);
				((uGUI_InputGroup)_003C_003E4__this).Deselect();
				FPSInputModule.current.lockMovement = false;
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

	private const string ModPage = "https://www.nexusmods.com/subnautica/mods/2561";

	private const string ReportBugPage = "https://www.nexusmods.com/subnautica/mods/2561?tab=bugs";

	private const string PatreonPage = "https://patreon.com/ILoveBirds03?utm_medium=unknown&utm_source=join_link&utm_campaign=creatorshare_creator&utm_content=copyLink";

	private bool _state;

	public CanvasGroup canvasGroup;

	public static UIOnlineHUD Get;

	private Player _player;

	public TextMeshProUGUI txt_modVersion;

	public TextMeshProUGUI txt_notes;

	private WaitForSeconds _delay_enableMovement = new WaitForSeconds(0.1f);

	public bool state
	{
		get
		{
			return _state;
		}
		set
		{
			_state = value;
		}
	}

	private void Awake()
	{
		canvasGroup = Radical.EnsureComponent<CanvasGroup>(this.gameObject);
		Transform val = this.transform.Find("BG/Main");
		Transform val2 = val.Find("ContentList/GridContent");
		((val.Find("title")).GetComponent<TextMeshProUGUI>()).text = Vars.lang.ui_onlinehud_title;
		((val.Find("txt_patreon")).GetComponent<TextMeshProUGUI>()).text = Vars.lang.ui_onlinehud_patreontxt;
		((val2.Find("label_modName")).GetComponent<TextMeshProUGUI>()).text = Vars.lang.ui_onlinehud_label_modName;
		txt_modVersion = (val2.Find("txt_modVersion")).GetComponent<TextMeshProUGUI>();
		((val2.Find("label_modTip")).GetComponent<TextMeshProUGUI>()).text = Vars.lang.ui_onlinehud_txt_tip;
		((val2.Find("label_notes")).GetComponent<TextMeshProUGUI>()).text = Vars.lang.ui_onlinehud_label_notes;
		txt_notes = (val2.Find("txt_notes")).GetComponent<TextMeshProUGUI>();
		txt_modVersion.text = Vars.lang.ui_onlinehud_txt_modVersion.Replace("{CURRENT_VERSION}", PluginInfo.PLUGIN_VERSION);
		txt_notes.text = Vars.lang.ui_onlinehud_txt_notes_local;
		((UnityEvent)(val.Find("BtnExit")).GetComponent<Button>().onClick).AddListener(new UnityAction(Close));
		ButtonClickedEvent onClick = (val.Find("BtnModPage")).GetComponent<Button>().onClick;
		object obj = _003C_003Ec._003C_003E9__9_0;
		if (obj == null)
		{
			UnityAction val3 = delegate
			{
				Process.Start(ModPage);
			};
			_003C_003Ec._003C_003E9__9_0 = val3;
			obj = (object)val3;
		}
		((UnityEvent)onClick).AddListener((UnityAction)obj);
		ButtonClickedEvent onClick2 = (val.Find("BtnReportBug")).GetComponent<Button>().onClick;
		object obj2 = _003C_003Ec._003C_003E9__9_1;
		if (obj2 == null)
		{
			UnityAction val4 = delegate
			{
				Process.Start(ReportBugPage);
			};
			_003C_003Ec._003C_003E9__9_1 = val4;
			obj2 = (object)val4;
		}
		((UnityEvent)onClick2).AddListener((UnityAction)obj2);
		ButtonClickedEvent onClick3 = (val.Find("BtnPatreon")).GetComponent<Button>().onClick;
		object obj3 = _003C_003Ec._003C_003E9__9_2;
		if (obj3 == null)
		{
			UnityAction val5 = delegate
			{
				Process.Start(PatreonPage);
			};
			_003C_003Ec._003C_003E9__9_2 = val5;
			obj3 = (object)val5;
		}
		((UnityEvent)onClick3).AddListener((UnityAction)obj3);
		_state = true;
		Close();
		Get = this;
	}

	private void Start()
	{
		_player = Player.main;
	}

	private void Update()
	{
		if (state)
		{
			MainCameraControl.main.SaveLockedVRViewModelAngle();
			canvasGroup.alpha = 1f;
			canvasGroup.interactable = true;
			canvasGroup.blocksRaycasts = true;
			base.Select(true);
			if ((_player) != null && !_player.IsAlive())
			{
				Close();
			}
		}
	}

	[IteratorStateMachine(typeof(_003C_IEnableMovement_003Ed__13))]
	private IEnumerator _IEnableMovement()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003C_IEnableMovement_003Ed__13(0)
		{
			_003C_003E4__this = this
		};
	}

	public void Open(Telepad _telepad = null)
	{
		if (!state)
		{
			MainCameraControl.main.SaveLockedVRViewModelAngle();
			SetState(newState: true);
		}
	}

	public void Close()
	{
		if (state)
		{
			SetState(newState: false);
			this.StartCoroutine(_IEnableMovement());
		}
	}

	private void SetState(bool newState)
	{
		state = newState;
		if (state)
		{
			canvasGroup.alpha = 1f;
			canvasGroup.interactable = true;
			canvasGroup.blocksRaycasts = true;
			base.Select(true);
			return;
		}
		canvasGroup.alpha = 0f;
		canvasGroup.interactable = false;
		canvasGroup.blocksRaycasts = false;
		if (base.focused)
		{
			base.Deselect();
		}
	}
}
