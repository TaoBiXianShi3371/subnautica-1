using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using Object = UnityEngine.Object;
using VanillaExpandedLoreFriendly.UI;

namespace VanillaExpandedLoreFriendly;

public class VEPlayer : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CStart_003Ed__6 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public VEPlayer _003C_003E4__this;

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
		public _003CStart_003Ed__6(int _003C_003E1__state)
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
				_003C_003E2__current = (object)new WaitUntil((Func<bool>)(() => !SaveLoadManager.main.isLoading));
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E4__this.ui_turretConfig = Object.Instantiate<GameObject>(Registries.prefab_ui_turretConfiguration).GetComponent<UITurretConfiguration>();
				_003C_003E4__this.ui_teleporter = Object.Instantiate<GameObject>(Registries.prefab_ui_teleporterUI).GetComponent<UITeleporter>();
				_003C_003E4__this.ui_onlineHud = Object.Instantiate<GameObject>(Registries.prefab_ui_onlineHUD).GetComponent<UIOnlineHUD>();
				_003C_003E4__this.player = _003C_003E4__this.GetComponent<Player>();
				Get = _003C_003E4__this;
				_003C_003E4__this.loaded = true;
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

	public Player player;

	private bool loaded = false;

	private UITurretConfiguration ui_turretConfig;

	public UITeleporter ui_teleporter;

	public UIOnlineHUD ui_onlineHud;

	public static VEPlayer Get;

	[IteratorStateMachine(typeof(_003CStart_003Ed__6))]
	private IEnumerator Start()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CStart_003Ed__6(0)
		{
			_003C_003E4__this = this
		};
	}

	private void Update()
	{
		if (!loaded)
		{
			return;
		}
		if (Input.GetKeyDown(Vars.key_onlineHUD))
		{
			if (ui_onlineHud.state)
			{
				ui_onlineHud.Close();
			}
			else if (!FPSInputModule.current.lockMovement)
			{
				ui_onlineHud.Open();
			}
		}
		if (Input.GetKeyDown(Vars.key_turretConfig))
		{
			Camera mainCam = player.camRoot.mainCam;
			Vector3 forward = mainCam.transform.forward;
			Vector3 val = mainCam.transform.position + forward * 1.2f;
			Ray val2 = new Ray(val, forward);
			RaycastHit val3 = default(RaycastHit);
			if (Physics.Raycast(val2, out val3, 6f, -1, (QueryTriggerInteraction)1))
			{
				Collider collider = val3.collider;
				TargetingCore targetingCore = collider.GetComponent<TargetingCore>();
				if ((targetingCore) == null)
				{
					targetingCore = collider.GetComponentInParent<TargetingCore>();
				}
				if ((targetingCore) != null && !FPSInputModule.current.lockMovement)
				{
					ui_turretConfig.Open(targetingCore);
				}
			}
		}
		if (Input.GetKeyDown(Vars.key_save) && (IngameMenu.main) != null)
		{
			IngameMenu.main.SaveGame();
		}
	}
}
