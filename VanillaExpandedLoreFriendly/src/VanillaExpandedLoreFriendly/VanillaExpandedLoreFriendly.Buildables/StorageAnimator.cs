using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using Object = UnityEngine.Object;
using UnityEngine.Events;

namespace VanillaExpandedLoreFriendly.Buildables;

public class StorageAnimator : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CICloser_003Ed__7 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public StorageAnimator _003C_003E4__this;

		private WaitForSeconds _003Cdelay_003E5__1;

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
		public _003CICloser_003Ed__7(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Cdelay_003E5__1 = null;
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
				_003Cdelay_003E5__1 = new WaitForSeconds(0.5f);
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if ((_003C_003E4__this) != null)
			{
				if (!_003C_003E4__this._storageContainer.GetOpen() && _003C_003E4__this.opened)
				{
					_003C_003E4__this.opened = false;
					_003C_003E4__this.animator.SetBool(_003C_003E4__this.animProperty, _003C_003E4__this.opened);
					VEMethods.PlayFMODSound(_003C_003E4__this.sound_close, _003C_003E4__this.transform);
				}
				_003C_003E2__current = _003Cdelay_003E5__1;
				_003C_003E1__state = 1;
				return true;
			}
			return false;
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

	private StorageContainer _storageContainer;

	public Animator animator;

	private int animProperty;

	private bool opened = false;

	public string sound_open;

	public string sound_close;

	private void Start()
	{
		animProperty = Animator.StringToHash("opened");
		_storageContainer = this.GetComponent<StorageContainer>();
		((UnityEvent)_storageContainer.onUse).AddListener(new UnityAction(onOpen));
		this.StartCoroutine(ICloser());
	}

	[IteratorStateMachine(typeof(_003CICloser_003Ed__7))]
	private IEnumerator ICloser()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CICloser_003Ed__7(0)
		{
			_003C_003E4__this = this
		};
	}

	private void onOpen()
	{
		if (!((animator) == null))
		{
			opened = true;
			animator.SetBool(animProperty, opened);
			VEMethods.PlayFMODSound(sound_open, this.transform);
		}
	}
}
