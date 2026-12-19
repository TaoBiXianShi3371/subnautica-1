using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Cyclone;

public class LightningStrikeSystem : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CStrikeRoutine_003Ed__6 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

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
		public _003CStrikeRoutine_003Ed__6(int _003C_003E1__state)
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
				_003C_003E2__current = (object)new WaitForSecondsRealtime(0.1f);
				_003C_003E1__state = 1;
				return true;
			case 1:
			{
				_003C_003E1__state = -1;
				if (Player.main == (Object)null)
				{
					return false;
				}
				LiveMixin val = ((Component)Player.main).GetComponent<LiveMixin>();
				if (val == (Object)null)
				{
					val = ((Component)Player.main).GetComponentInParent<LiveMixin>();
				}
				if (val == (Object)null)
				{
					CyclonePlugin.Log.LogError((object)"[Lightning] LiveMixin not found on player!");
					return false;
				}
				if (Random.value < ConfigManager.LightningSurviveChance.Value)
				{
					CyclonePlugin.Log.LogWarning((object)"[Lightning] Player SURVIVED the strike!");
					val.TakeDamage(35f, ((Component)Player.main).transform.position, (DamageType)8, (GameObject)null);
					ErrorMessage.AddMessage(Localization.Translate("You survived a lightning strike!"));
				}
				else
				{
					CyclonePlugin.Log.LogError((object)"[Lightning] Player DIED from the strike");
					val.TakeDamage(10000f, ((Component)Player.main).transform.position, (DamageType)8, (GameObject)null);
					ErrorMessage.AddMessage(Localization.Translate("You were struck by lightning!"));
				}
				return false;
			}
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

	public static LightningStrikeSystem Instance;

	private void Awake()
	{
		if (Instance != (Object)null)
		{
			Object.Destroy(this);
			return;
		}
		Instance = this;
		Object.DontDestroyOnLoad(((Component)this).gameObject);
	}

	private void OnDestroy()
	{
		if (Instance == (Object)(object)this)
		{
			Instance = null;
		}
	}

	public void TryStrikePlayer()
	{
		if (!(Player.main == (Object)null) && !Player.main.IsUnderwater() && !ShelterHelper.IsPlayerSheltered())
		{
			float value = ConfigManager.LightningStrikeChance.Value;
			if (Random.value > value)
			{
				return;
			}
			CyclonePlugin.Log.LogWarning((object)"[Lightning] STRIKE HIT PLAYER!");
			SkyLightningRenderer.Instance?.SpawnAtPosition(((Component)Player.main).transform.position);
			PlayThunderAt(((Component)Player.main).transform.position);
			((MonoBehaviour)this).StartCoroutine(StrikeRoutine());
		}
	}

	public void ForceStrikePlayer()
	{
		if (!(Player.main == (Object)null))
		{
			if (Player.main.IsUnderwater())
			{
				ErrorMessage.AddMessage(Localization.Translate("Cannot strike: you are underwater."));
				return;
			}
			if (ShelterHelper.IsPlayerSheltered())
			{
				ErrorMessage.AddMessage(Localization.Translate("Cannot strike: you are sheltered."));
				return;
			}
			SkyLightningRenderer.Instance?.SpawnAtPosition(((Component)Player.main).transform.position);
			PlayThunderAt(((Component)Player.main).transform.position);
			((MonoBehaviour)this).StartCoroutine(StrikeRoutine());
		}
	}

	private void PlayThunderAt(Vector3 pos)
	{
		WeatherManager instance = WeatherManager.Instance;
		if (!(instance == (Object)null) && !(instance.ThunderClipRef == (Object)null))
		{
			AudioSource.PlayClipAtPoint(instance.ThunderClipRef, pos, 1f);
		}
	}

	[IteratorStateMachine(typeof(_003CStrikeRoutine_003Ed__6))]
	private IEnumerator StrikeRoutine()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CStrikeRoutine_003Ed__6(0);
	}
}
