using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using Object = UnityEngine.Object;
using UnityEngine.EventSystems;
using VanillaExpandedLoreFriendly.Buildables;
using ShakeMode = MainCameraControl.ShakeMode;

namespace VanillaExpandedLoreFriendly.UI;

public class UITeleporterItem : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	[CompilerGenerated]
	private sealed class _003CTeleportPlayer_003Ed__4 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Vector3 pos;

		public Telepad current;

		public Telepad target;

		private Player _003Cplayer_003E5__1;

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
		public _003CTeleportPlayer_003Ed__4(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Cplayer_003E5__1 = null;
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
				_003C_003E2__current = delay_teleportPlayer;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003Cplayer_003E5__1 = Player.main;
				if ((_003Cplayer_003E5__1) != null && Player.main.IsAlive())
				{
					_003Cplayer_003E5__1.transform.position = pos;
					if (Plugin.ingameConfig.teleportCameraShake)
					{
						MainCameraControl.main.ShakeCamera(4f, 0.3f, (ShakeMode)0, 1f);
						GameAccess.UpdateCamShake(MainCameraControl.main);
					}
				}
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

	public Telepad current;

	public Telepad target;

	private static WaitForSeconds delay_teleportPlayer = new WaitForSeconds(0.63f);

	public void OnPointerClick(PointerEventData eventData)
	{
		UITeleporter get = UITeleporter.Get;
		if ((get) == null)
		{
			return;
		}
		Player main = Player.main;
		if ((main) == null || !Telepad.IsTelepadActive(current) || !Telepad.IsTelepadActive(target))
		{
			return;
		}
		float teleporterPowerCost = Vars.config.teleporterPowerCost;
		bool flag = false;
		GameModeUtils.GetGameMode(out GameModeOption currentGameMode, out _);
		float num = default(float);
		if (currentGameMode.ToString().Contains("Creative"))
		{
			flag = true;
		}
		else if (current.powerRelay.GetPower() >= teleporterPowerCost && PowerSystem.ConsumeEnergy((IPowerInterface)(object)current.powerRelay, teleporterPowerCost, out num))
		{
			flag = true;
		}
		if (flag)
		{
			current.fx2.Play();
			get.Close();
			current.StartCoroutine(TeleportPlayer(target.transform.position + new Vector3(0f, 2.5f, 0f), current, target));
			VEMethods.PlayFMODSound(Registries.sound_teleport, current.transform);
			if (Plugin.ingameConfig.teleportCameraShake)
			{
				MainCameraControl.main.ShakeCamera(4f, 0.3f, (ShakeMode)0, 1f);
				GameAccess.UpdateCamShake(MainCameraControl.main);
			}
		}
		else
		{
			ErrorMessage.AddMessage(string.Format(Vars.lang.txt_teleporter_not_enough_power, teleporterPowerCost));
		}
	}

	[IteratorStateMachine(typeof(_003CTeleportPlayer_003Ed__4))]
	public static IEnumerator TeleportPlayer(Vector3 pos, Telepad current, Telepad target)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CTeleportPlayer_003Ed__4(0)
		{
			pos = pos,
			current = current,
			target = target
		};
	}
}
