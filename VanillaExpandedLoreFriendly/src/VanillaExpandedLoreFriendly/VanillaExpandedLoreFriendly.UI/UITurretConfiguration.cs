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

namespace VanillaExpandedLoreFriendly.UI;

public class UITurretConfiguration : uGUI_InputGroup
{
	[CompilerGenerated]
	private sealed class _003C_IEnableMovement_003Ed__21 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UITurretConfiguration _003C_003E4__this;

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
		public _003C_IEnableMovement_003Ed__21(int _003C_003E1__state)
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

	private TargetingCore _target;

	public TMP_InputField txtbox_targets;

	public TMP_InputField txtbox_targetingRange;

	public Player player;

	private GameObject turretRangeIndicatorSphere;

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
			if ((turretRangeIndicatorSphere) != null)
			{
				if (_state)
				{
					turretRangeIndicatorSphere.SetActive(true);
				}
				else
				{
					turretRangeIndicatorSphere.SetActive(false);
				}
			}
		}
	}

	public TargetingCore target
	{
		get
		{
			return _target;
		}
		set
		{
			_target = value;
			turretRangeIndicatorSphere.transform.position = value.visionObject.transform.position;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		canvasGroup = Radical.EnsureComponent<CanvasGroup>(this.gameObject);
		player = Player.main;
		state = true;
		Close();
		((UnityEvent)(this.transform.Find("BG/BtnApplyForTurret")).GetComponent<Button>().onClick).AddListener(new UnityAction(ApplyForTurret));
		((UnityEvent)(this.transform.Find("BG/BtnApplyForTurrets")).GetComponent<Button>().onClick).AddListener(new UnityAction(ApplyForTurrets));
		((UnityEvent)(this.transform.Find("BG/BtnCancel")).GetComponent<Button>().onClick).AddListener(new UnityAction(Cancel));
		((this.transform.Find("BG/txt_title")).GetComponent<TextMeshProUGUI>()).text = Vars.lang.ui_turretConfig_title;
		((this.transform.Find("BG/txt_targetingRange")).GetComponent<TextMeshProUGUI>()).text = Vars.lang.ui_turretConfig_label_targetingRange;
		((this.transform.Find("BG/txt_targets")).GetComponent<TextMeshProUGUI>()).text = Vars.lang.ui_turretConfig_label_targets;
		((this.transform.Find("BG/tip_visionRange")).GetComponent<TextMeshProUGUI>()).text = Vars.lang.ui_turretConfig_label_tipMaxRange;
		((this.transform.Find("BG/tip_targeting")).GetComponent<TextMeshProUGUI>()).text = Vars.lang.ui_turretConfig_label_tipTargets;
		((this.transform.Find("BG/BtnApplyForTurret/Text (TMP)")).GetComponent<TextMeshProUGUI>()).text = Vars.lang.ui_turretConfig_btn_applyForThisTurret;
		((this.transform.Find("BG/BtnApplyForTurrets/Text (TMP)")).GetComponent<TextMeshProUGUI>()).text = Vars.lang.ui_turretConfig_btn_applyForNearbyTurrets;
		((this.transform.Find("BG/Txtbox_targetWords/Text Area/Placeholder")).GetComponent<TextMeshProUGUI>()).text = Vars.lang.ui_turretConfig_txtbox_targets_entertext;
		txtbox_targets = (this.transform.Find("BG/Txtbox_targetWords")).GetComponent<TMP_InputField>();
		txtbox_targetingRange = (this.transform.Find("BG/Txtbox_visionRange")).GetComponent<TMP_InputField>();
		turretRangeIndicatorSphere = Object.Instantiate<GameObject>(Registries.prefab_indicatorSphere);
		turretRangeIndicatorSphere.gameObject.SetActive(false);
	}

	private void ApplyForTurret()
	{
		if (!((target) == null))
		{
			bool flag = ApplyChangesToCore(target);
			ErrorMessage.AddMessage(Vars.lang.txt_turretConfig_applyChanges_turretApplied);
			if (flag)
			{
				Close();
			}
		}
	}

	private void ApplyForTurrets()
	{
		Collider[] array = Physics.OverlapSphere(Player.mainCollider.transform.position, 100f);
		List<TargetingCore> list = new List<TargetingCore>();
		bool flag = false;
		int num = 0;
		Collider[] array2 = array;
		foreach (Collider val in array2)
		{
			TargetingCore targetingCore = val.GetComponent<TargetingCore>();
			if ((targetingCore) == null)
			{
				targetingCore = val.GetComponentInParent<TargetingCore>();
			}
			if ((targetingCore) != null && !list.Contains(targetingCore))
			{
				if (!ApplyChangesToCore(targetingCore))
				{
					flag = true;
				}
				list.Add(targetingCore);
				num++;
			}
		}
		if (num > 0)
		{
			ErrorMessage.AddMessage(string.Format(Vars.lang.txt_turretConfig_applyChanges_turretsApplied, num));
		}
		if (!flag)
		{
			Close();
		}
	}

	private bool ApplyChangesToCore(TargetingCore targetingCore)
	{
		bool result = true;
		if (float.TryParse(txtbox_targetingRange.text, out var result2))
		{
			float turretMaxVisionRadius = Vars.turretMaxVisionRadius;
			if (result2 > turretMaxVisionRadius)
			{
				result2 = turretMaxVisionRadius;
			}
			targetingCore.visionRadius = result2;
		}
		else
		{
			ErrorMessage.AddMessage(Vars.lang.txt_turretConfig_applyChanges_targetingRangeIsNotNumber);
			result = false;
		}
		if (txtbox_targets.text.Length > 0)
		{
			string[] array = txtbox_targets.text.Split(',');
			List<string> list = new List<string>();
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (text != "" && !string.IsNullOrWhiteSpace(text))
				{
					string item = text.ToLower().Replace(" ", "");
					list.Add(item);
				}
			}
			targetingCore.targetNames = list.ToArray();
		}
		else
		{
			targetingCore.targetNames = new string[0];
		}
		targetingCore.Target = null;
		return result;
	}

	private void Cancel()
	{
		Close();
	}

	public void LoadTargetCore(TargetingCore core)
	{
		txtbox_targetingRange.text = core.visionRadius.ToString();
		string[] targetNames = core.targetNames;
		string text = "";
		int num = targetNames.Length - 1;
		if (num != -1)
		{
			for (int i = 0; i < targetNames.Length; i++)
			{
				text = ((i == num) ? ((i == 0) ? (text + targetNames[i].Replace(" ", "")) : (text + " " + targetNames[i].Replace(" ", ""))) : ((i == 0) ? (text + targetNames[i].Replace(" ", "") + ",") : (text + " " + targetNames[i].Replace(" ", "") + ",")));
			}
			txtbox_targets.text = text;
		}
		else
		{
			txtbox_targets.text = "";
		}
	}

	protected override void Update()
	{
		base.Update();
		if (state)
		{
			if (float.TryParse(txtbox_targetingRange.text, out var result))
			{
				float num = result * 2f;
				turretRangeIndicatorSphere.transform.localScale = new Vector3(num, num, num);
			}
			MainCameraControl.main.SaveLockedVRViewModelAngle();
			canvasGroup.alpha = 1f;
			canvasGroup.interactable = true;
			canvasGroup.blocksRaycasts = true;
			base.Select(true);
			if ((player) != null && !player.IsAlive())
			{
				Close();
			}
		}
	}

	[IteratorStateMachine(typeof(_003C_IEnableMovement_003Ed__21))]
	private IEnumerator _IEnableMovement()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003C_IEnableMovement_003Ed__21(0)
		{
			_003C_003E4__this = this
		};
	}

	public void Open(TargetingCore core = null)
	{
		if (!((core) == null) && !state)
		{
			target = core;
			LoadTargetCore(core);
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
