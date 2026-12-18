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

namespace VanillaExpandedLoreFriendly.UI;

public class UITeleporter : uGUI_InputGroup
{
	[CompilerGenerated]
	private sealed class _003C_IEnableMovement_003Ed__18 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UITeleporter _003C_003E4__this;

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
		public _003C_IEnableMovement_003Ed__18(int _003C_003E1__state)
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

	private bool _state;

	public CanvasGroup canvasGroup;

	public TMP_InputField txtbox_teleporterName;

	public Telepad telepad;

	public Transform content;

	public List<GameObject> telepadItems = new List<GameObject>();

	public List<Telepad> activeTelepads;

	public static UITeleporter Get;

	public Player player;

	private float _requiredDistance = 2f;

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
		Get = this;
		canvasGroup = Radical.EnsureComponent<CanvasGroup>(this.gameObject);
		((this.transform.Find("BG/title")).GetComponent<TextMeshProUGUI>()).text = Vars.lang.ui_teleporter_title;
		((this.transform.Find("BG/label_teleporterName")).GetComponent<TextMeshProUGUI>()).text = Vars.lang.ui_teleporter_label_name;
		((this.transform.Find("BG/label_activeTeleporters")).GetComponent<TextMeshProUGUI>()).text = Vars.lang.ui_teleporter_label_activeTeleporters;
		((this.transform.Find("BG/tip_powerConsumption")).GetComponent<TextMeshProUGUI>()).text = Vars.lang.ui_teleporter_label_tipPowerConsume;
		txtbox_teleporterName = (this.transform.Find("BG/txtbox_teleporterName")).GetComponent<TMP_InputField>();
		((UnityEvent<string>)(object)txtbox_teleporterName.onValueChanged).AddListener((UnityAction<string>)UpdateTeleporterName);
		((this.transform.Find("BG/BtnExit/Text (TMP)")).GetComponent<TextMeshProUGUI>()).text = Vars.lang.ui_teleporter_btn_exit;
		((UnityEvent)(this.transform.Find("BG/BtnExit")).GetComponent<Button>().onClick).AddListener(new UnityAction(Close));
		content = this.transform.Find("BG/TelepadsList/GridContent");
		((UnityEvent)(this.transform.Find("BG/BtnExit")).GetComponent<Button>().onClick).AddListener(new UnityAction(Close));
		_state = true;
		Close();
	}

	private void UpdateTeleporterName(string txt)
	{
		if ((telepad) != null)
		{
			telepad.teleporterName = txt;
		}
	}

	private void Start()
	{
		player = Player.main;
	}

	private void Update()
	{
		if (!state)
		{
			return;
		}
		MainCameraControl.main.SaveLockedVRViewModelAngle();
		canvasGroup.alpha = 1f;
		canvasGroup.interactable = true;
		canvasGroup.blocksRaycasts = true;
		base.Select(true);
		if ((telepad) != null)
		{
			if (!telepad.constructable.constructed)
			{
				Close();
			}
			else if ((int)telepad.powerRelay.GetPowerStatus() == 0)
			{
				Close();
			}
			else if (Vector3.Distance(player.transform.position, telepad.transform.position) > _requiredDistance || !player.IsAlive())
			{
				Close();
			}
		}
	}

	[IteratorStateMachine(typeof(_003C_IEnableMovement_003Ed__18))]
	private IEnumerator _IEnableMovement()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003C_IEnableMovement_003Ed__18(0)
		{
			_003C_003E4__this = this
		};
	}

	public void UpdateDisplay()
	{
		txtbox_teleporterName.text = telepad.teleporterName;
		foreach (GameObject telepadItem in telepadItems)
		{
			if ((telepadItem) != null)
			{
				Object.Destroy((telepadItem));
			}
		}
		telepadItems.Clear();
		activeTelepads = Telepad.GetActiveTelepads();
		int num = activeTelepads.IndexOf(telepad);
		if (num != -1)
		{
			activeTelepads.RemoveAt(num);
		}
		foreach (Telepad activeTelepad in activeTelepads)
		{
			GameObject val = Object.Instantiate<GameObject>(Registries.prefab_ui_teleporterItem);
			TextMeshProUGUI component = (val.transform.Find("Text (TMP)")).GetComponent<TextMeshProUGUI>();
			RectTransform component2 = val.GetComponent<RectTransform>();
			component.text = string.Format(Vars.lang.ui_teleporter_btn_teleport_to_telepad, activeTelepad.teleporterName);
			component.fontSize = 36f;
			val.transform.SetParent(content.transform);
			component2.localScale = new Vector3(1f, 1f, 1f);
			component2.sizeDelta = new Vector2(1110.221f, 81.7052f);
			telepadItems.Add(val);
			UITeleporterItem uITeleporterItem = val.AddComponent<UITeleporterItem>();
			uITeleporterItem.current = telepad;
			uITeleporterItem.target = activeTelepad;
			val.gameObject.SetActive(true);
		}
	}

	public void Teleport(Telepad _telepad)
	{
	}

	public void Open(Telepad _telepad = null)
	{
		if (!((_telepad) == null) && _telepad.constructable.constructed && (int)_telepad.powerRelay.GetPowerStatus() != 0)
		{
			if (Vector3.Distance(_telepad.transform.position, player.transform.position) > _requiredDistance)
			{
				ErrorMessage.AddMessage(Vars.lang.txt_teleporter_not_close);
			}
			else if (!state)
			{
				telepad = _telepad;
				MainCameraControl.main.SaveLockedVRViewModelAngle();
				SetState(newState: true);
				UpdateDisplay();
			}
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
