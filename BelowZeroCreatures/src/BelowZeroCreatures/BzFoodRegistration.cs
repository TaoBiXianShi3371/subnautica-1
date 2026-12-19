using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Nautilus.Assets;

namespace BelowZeroCreatures;

internal static class BzFoodRegistration
{
	[CompilerGenerated]
	private sealed class _003CRegisterFoods_003Ed__0 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public IEnumerable<PrefabInfo> infos;

		public List<TechType> techTypeResults;

		private List<CookedCreature> _003CcookedCreatures_003E5__1;

		private IEnumerator<PrefabInfo> _003C_003Es__2;

		private PrefabInfo _003Cinfo_003E5__3;

		private string _003CtechTypeName_003E5__4;

		private List<CookedCreature>.Enumerator _003C_003Es__5;

		private CookedCreature _003Ccooked_003E5__6;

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
		public _003CRegisterFoods_003Ed__0(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003CcookedCreatures_003E5__1 = null;
			_003C_003Es__2 = null;
			_003Cinfo_003E5__3 = default(PrefabInfo);
			_003CtechTypeName_003E5__4 = null;
			_003C_003Es__5 = default(List<CookedCreature>.Enumerator);
			_003Ccooked_003E5__6 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			if (_003C_003E1__state != 0)
			{
				return false;
			}
			_003C_003E1__state = -1;
			_003CcookedCreatures_003E5__1 = new List<CookedCreature>();
			_003C_003Es__2 = infos.GetEnumerator();
			try
			{
				while (_003C_003Es__2.MoveNext())
				{
					_003Cinfo_003E5__3 = _003C_003Es__2.Current;
					_003CtechTypeName_003E5__4 = (_003Cinfo_003E5__3).ClassID;
					if (ModData.CookableCreatures.Contains(_003CtechTypeName_003E5__4))
					{
						_003CcookedCreatures_003E5__1.Add(new CookedCreature(_003Cinfo_003E5__3, cured: false));
						_003CcookedCreatures_003E5__1.Add(new CookedCreature(_003Cinfo_003E5__3, cured: true));
					}
					_003CtechTypeName_003E5__4 = null;
					_003Cinfo_003E5__3 = default(PrefabInfo);
				}
			}
			finally
			{
				if (_003C_003Es__2 != null)
				{
					_003C_003Es__2.Dispose();
				}
			}
			_003C_003Es__2 = null;
			_003C_003Es__5 = _003CcookedCreatures_003E5__1.GetEnumerator();
			try
			{
				while (_003C_003Es__5.MoveNext())
				{
					_003Ccooked_003E5__6 = _003C_003Es__5.Current;
					_003Ccooked_003E5__6.Register();
					List<TechType> list = techTypeResults;
					PrefabInfo info = _003Ccooked_003E5__6.Info;
					list.Add((info).TechType);
					_003Ccooked_003E5__6 = null;
				}
			}
			finally
			{
				((IDisposable)_003C_003Es__5).Dispose();
			}
			_003C_003Es__5 = default(List<CookedCreature>.Enumerator);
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

	[IteratorStateMachine(typeof(_003CRegisterFoods_003Ed__0))]
	public static IEnumerator RegisterFoods(IEnumerable<PrefabInfo> infos, List<TechType> techTypeResults)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CRegisterFoods_003Ed__0(0)
		{
			infos = infos,
			techTypeResults = techTypeResults
		};
	}
}
