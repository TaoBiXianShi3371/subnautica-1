using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using ECCLibrary.Data;
using Nautilus.Assets;
using Nautilus.Utility;
using Nautilus.Utility.MaterialModifiers;
using UnityEngine;

namespace ECCLibrary;

/// <summary>
/// An alternative to <see cref="T:ECCLibrary.CreatureAsset" /> that does not use inheritance. Supply a template and any needed prefab code.
/// </summary>
public sealed class SealedCreatureAsset : CreatureAsset
{
	[CompilerGenerated]
	private sealed class _003CModifyPrefab_003Ed__10 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject prefab;

		public CreatureComponents components;

		public SealedCreatureAsset _003C_003E4__this;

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
		public _003CModifyPrefab_003Ed__10(int _003C_003E1__state)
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
				if (new Func<GameObject, CreatureComponents, IEnumerator>(_003C_003E4__this.ModifyPrefab) == null)
				{
					return false;
				}
				_003C_003E2__current = _003C_003E4__this.OnModifyPrefab(prefab, components);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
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

	/// <summary>
	/// An optional call that allows for modification of the prefab after creation.
	/// </summary>
	public Func<GameObject, CreatureComponents, IEnumerator> OnModifyPrefab { get; set; }

	/// <summary>
	/// An optional call that, if overriden, no longer applies the MarmosetUBER shader automatically and allows for full control of the materials. Called AFTER <see cref="P:ECCLibrary.SealedCreatureAsset.OnModifyPrefab" />!
	/// </summary>
	public Action<GameObject> OnApplyMaterials { get; set; }

	/// <summary>
	/// Creates a basic Creature Asset that does not use inheritance. Supply a template and any needed prefab code. Call the Register method to add the creature to the game.
	/// </summary>
	/// <param name="prefabInfo">The unique PrefabInfo of this creature instance.</param>
	/// <param name="template">The template that contains all of the creature's data.</param>
	/// <param name="modifyPrefab">An optional call that allows for modification of the prefab after creation.</param>
	/// <param name="applyMaterials">An optional call that, if overriden, no longer applies the MarmosetUBER shader automatically and allows for full control of the materials. Called AFTER <paramref name="modifyPrefab" />!</param>
	public SealedCreatureAsset(PrefabInfo prefabInfo, CreatureTemplate template, Func<GameObject, CreatureComponents, IEnumerator> modifyPrefab = null, Action<GameObject> applyMaterials = null)
		: base(prefabInfo)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		base.Template = template;
		OnModifyPrefab = modifyPrefab;
		OnApplyMaterials = applyMaterials;
	}

	/// <summary>
	/// Handled by the class.
	/// </summary>
	/// <returns></returns>
	protected override CreatureTemplate CreateTemplate()
	{
		return base.Template;
	}

	/// <summary>
	/// Handled by the class.
	/// </summary>
	/// <param name="prefab"></param>
	/// <param name="components"></param>
	/// <returns></returns>
	[IteratorStateMachine(typeof(_003CModifyPrefab_003Ed__10))]
	protected override IEnumerator ModifyPrefab(GameObject prefab, CreatureComponents components)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CModifyPrefab_003Ed__10(0)
		{
			_003C_003E4__this = this,
			prefab = prefab,
			components = components
		};
	}

	/// <summary>
	/// Handled by the class.
	/// </summary>
	/// <param name="prefab"></param>
	protected override void ApplyMaterials(GameObject prefab)
	{
		if (OnApplyMaterials != null)
		{
			OnApplyMaterials(prefab);
		}
		else
		{
			MaterialUtils.ApplySNShaders(prefab, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
		}
	}
}
