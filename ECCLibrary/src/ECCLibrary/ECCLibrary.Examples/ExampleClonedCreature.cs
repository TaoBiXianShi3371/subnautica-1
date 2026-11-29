using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using ECCLibrary.Data;
using Nautilus.Assets;
using UnityEngine;

namespace ECCLibrary.Examples;

internal class ExampleClonedCreature : CreatureAsset
{
	[CompilerGenerated]
	private sealed class _003CModifyPrefab_003Ed__2 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject prefab;

		public CreatureComponents components;

		public ExampleClonedCreature _003C_003E4__this;

		private Renderer[] _003C_003Es__1;

		private int _003C_003Es__2;

		private Renderer _003Crenderer_003E5__3;

		private Material[] _003C_003Es__4;

		private int _003C_003Es__5;

		private Material _003Cmaterial_003E5__6;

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
		public _003CModifyPrefab_003Ed__2(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003C_003Es__1 = null;
			_003Crenderer_003E5__3 = null;
			_003C_003Es__4 = null;
			_003Cmaterial_003E5__6 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			if (_003C_003E1__state != 0)
			{
				return false;
			}
			_003C_003E1__state = -1;
			_003C_003Es__1 = prefab.GetComponentsInChildren<Renderer>();
			for (_003C_003Es__2 = 0; _003C_003Es__2 < _003C_003Es__1.Length; _003C_003Es__2++)
			{
				_003Crenderer_003E5__3 = _003C_003Es__1[_003C_003Es__2];
				_003C_003Es__4 = _003Crenderer_003E5__3.materials;
				for (_003C_003Es__5 = 0; _003C_003Es__5 < _003C_003Es__4.Length; _003C_003Es__5++)
				{
					_003Cmaterial_003E5__6 = _003C_003Es__4[_003C_003Es__5];
					_003Cmaterial_003E5__6.color = Color.red;
					_003Cmaterial_003E5__6.SetColor("_SpecColor", Color.red);
					_003Cmaterial_003E5__6 = null;
				}
				_003C_003Es__4 = null;
				_003Crenderer_003E5__3 = null;
			}
			_003C_003Es__1 = null;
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

	public ExampleClonedCreature(PrefabInfo prefabInfo)
		: base(prefabInfo)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	protected override CreatureTemplate CreateTemplate()
	{
		CreatureTemplate creatureTemplate = new CreatureTemplate((TechType)2510, 420f);
		CreatureTemplateUtils.SetPreyEssentials(creatureTemplate, 4.2f, new PickupableFishData((TechType)2510, null, null), new EdibleData(6f, 9f, decomposes: false));
		return creatureTemplate;
	}

	[IteratorStateMachine(typeof(_003CModifyPrefab_003Ed__2))]
	protected override IEnumerator ModifyPrefab(GameObject prefab, CreatureComponents components)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CModifyPrefab_003Ed__2(0)
		{
			_003C_003E4__this = this,
			prefab = prefab,
			components = components
		};
	}
}
