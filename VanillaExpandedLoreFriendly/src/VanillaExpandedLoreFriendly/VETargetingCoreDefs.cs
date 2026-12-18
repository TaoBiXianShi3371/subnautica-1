using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using Object = UnityEngine.Object;

namespace VanillaExpandedLoreFriendly;

public static class VETargetingCoreDefs
{
	[CompilerGenerated]
	private sealed class _003CITargetSearcher_003Ed__3 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TargetingCore targetingCore;

		private GameObject _003Ccore_003E5__1;

		private Vector3 _003CvisionObjectPos_003E5__2;

		private LiveMixin _003CcoreTarget_003E5__3;

		private Vector3 _003CtargetPos_003E5__4;

		private Ray _003Cray_003E5__5;

		private RaycastHit _003Chit_003E5__6;

		private Collider _003Ccol_003E5__7;

		private LiveMixin _003CliveMixin_003E5__8;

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
		public _003CITargetSearcher_003Ed__3(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Ccore_003E5__1 = null;
			_003CcoreTarget_003E5__3 = null;
			_003Ccol_003E5__7 = null;
			_003CliveMixin_003E5__8 = null;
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
				_003Ccore_003E5__1 = targetingCore.gameObject;
				_003CvisionObjectPos_003E5__2 = targetingCore.visionObject.transform.position;
				break;
			case 1:
				_003C_003E1__state = -1;
				_003CcoreTarget_003E5__3 = null;
				break;
			}
			if ((_003Ccore_003E5__1) != null)
			{
				_003CcoreTarget_003E5__3 = targetingCore.Target;
				if ((_003CcoreTarget_003E5__3) == null)
				{
					targetingCore.SearchTarget();
				}
				else if (_003CcoreTarget_003E5__3.IsAlive())
				{
					_003CtargetPos_003E5__4 = _003CcoreTarget_003E5__3.transform.position;
					if (Vector3.Distance(_003CtargetPos_003E5__4, _003CvisionObjectPos_003E5__2) <= targetingCore.visionRadius)
					{
						_003Cray_003E5__5 = new Ray(_003CvisionObjectPos_003E5__2, _003CtargetPos_003E5__4 - _003CvisionObjectPos_003E5__2);
						if (Physics.Raycast(_003Cray_003E5__5, out _003Chit_003E5__6, 1000f, 1 | (LayerMask)(Vars.layerMask_terrain), (QueryTriggerInteraction)1))
						{
							_003Ccol_003E5__7 = _003Chit_003E5__6.collider;
							_003CliveMixin_003E5__8 = _003Ccol_003E5__7.GetComponent<LiveMixin>();
							if ((_003CliveMixin_003E5__8) == null)
							{
								_003CliveMixin_003E5__8 = _003Ccol_003E5__7.GetComponentInParent<LiveMixin>();
							}
							if ((_003CliveMixin_003E5__8) != (_003CcoreTarget_003E5__3))
							{
								targetingCore.Target = null;
								targetingCore.SearchTarget();
							}
							_003Ccol_003E5__7 = null;
							_003CliveMixin_003E5__8 = null;
						}
					}
					else
					{
						targetingCore.Target = null;
						targetingCore.SearchTarget();
					}
				}
				else
				{
					targetingCore.Target = null;
					targetingCore.SearchTarget();
				}
				i++;
				_003C_003E2__current = searchDelay;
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

	private static WaitForSeconds searchDelay = new WaitForSeconds(0.5f);

	public static int i = 0;

	public static void StartTargetSearching(this TargetingCore targetingCore)
	{
		Coroutine coroutine_targetSearching = targetingCore.coroutine_targetSearching;
		if (coroutine_targetSearching != null)
		{
			targetingCore.StopCoroutine(coroutine_targetSearching);
			targetingCore.coroutine_targetSearching = null;
		}
		targetingCore.coroutine_targetSearching = targetingCore.StartCoroutine(ITargetSearcher(targetingCore));
	}

	[IteratorStateMachine(typeof(_003CITargetSearcher_003Ed__3))]
	public static IEnumerator ITargetSearcher(TargetingCore targetingCore)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CITargetSearcher_003Ed__3(0)
		{
			targetingCore = targetingCore
		};
	}

	public static void SearchTarget(this TargetingCore targetingCore)
	{
		Vector3 visionObjectPos = targetingCore.visionObject.transform.position;
		Collider[] array = Physics.OverlapSphere(visionObjectPos, targetingCore.visionRadius, 1, (QueryTriggerInteraction)1);
		List<LiveMixin> list = new List<LiveMixin>();
		Collider[] array2 = array;
		foreach (Collider val in array2)
		{
			LiveMixin val2 = val.GetComponent<LiveMixin>();
			if ((val2) == null)
			{
				val2 = val.GetComponentInParent<LiveMixin>();
			}
			if (!((val2) != null) || !val2.IsAlive())
			{
				continue;
			}
			string text = (val2.gameObject).name.ToLower();
			string[] targetNames = targetingCore.targetNames;
			foreach (string value in targetNames)
			{
				if (text.Contains(value))
				{
					list.Add(val2);
					break;
				}
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		IOrderedEnumerable<LiveMixin> orderedEnumerable = list.OrderBy(delegate(LiveMixin x)
		{
			Vector3 val6 = x.transform.position - visionObjectPos;
			return val6.sqrMagnitude;
		});
		Ray val3 = default(Ray);
		RaycastHit val4 = default(RaycastHit);
		foreach (LiveMixin item in orderedEnumerable)
		{
			val3 = new Ray(visionObjectPos, item.transform.position - visionObjectPos);
			if (Physics.Raycast(val3, out val4, 1000f, 1 | (LayerMask)(Vars.layerMask_terrain), (QueryTriggerInteraction)1))
			{
				Collider collider = val4.collider;
				LiveMixin val5 = collider.GetComponent<LiveMixin>();
				if ((val5) == null)
				{
					val5 = collider.GetComponentInParent<LiveMixin>();
				}
				if ((val5) == (item))
				{
					targetingCore.Target = item;
					break;
				}
			}
		}
	}
}
