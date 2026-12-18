using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using KallieʼsPropPack.MonoBehaviours.Corpses;
using Nautilus.Assets;
using Nautilus.Utility;
using UWE;
using UnityEngine;

using CellLevel = LargeWorldEntity.CellLevel;

using Object = UnityEngine.Object;

namespace KallieʼsPropPack.Prefabs.Corpses;

public class CreatureCorpse
{
	[CompilerGenerated]
	private sealed class _003CGetPrefab_003Ed__9 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public IOut<GameObject> result;

		public CreatureCorpse _003C_003E4__this;

		private CoroutineTask<GameObject> _003Ctask_003E5__1;

		private GameObject _003CleviathanPrefab_003E5__2;

		private GameObject _003Cmodel_003E5__3;

		private GameObject _003Cprefab_003E5__4;

		private LODGroup _003ClodGroup_003E5__5;

		private TrailManager[] _003C_003Es__6;

		private int _003C_003Es__7;

		private TrailManager _003Ctm_003E5__8;

		private Animator _003Canimator_003E5__9;

		private Renderer[] _003Crenderers_003E5__10;

		private Renderer[] _003C_003Es__11;

		private int _003C_003Es__12;

		private Renderer _003Crenderer_003E5__13;

		private string _003CnameLower_003E5__14;

		private Collider[] _003C_003Es__15;

		private int _003C_003Es__16;

		private Collider _003Ccollider_003E5__17;

		private FMOD_CustomEmitter[] _003C_003Es__18;

		private int _003C_003Es__19;

		private FMOD_CustomEmitter _003Cemitter_003E5__20;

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
		public _003CGetPrefab_003Ed__9(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Ctask_003E5__1 = null;
			_003CleviathanPrefab_003E5__2 = null;
			_003Cmodel_003E5__3 = null;
			_003Cprefab_003E5__4 = null;
			_003ClodGroup_003E5__5 = null;
			_003C_003Es__6 = null;
			_003Ctm_003E5__8 = null;
			_003Canimator_003E5__9 = null;
			_003Crenderers_003E5__10 = null;
			_003C_003Es__11 = null;
			_003Crenderer_003E5__13 = null;
			_003CnameLower_003E5__14 = null;
			_003C_003Es__15 = null;
			_003Ccollider_003E5__17 = null;
			_003C_003Es__18 = null;
			_003Cemitter_003E5__20 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_035d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0368: Unknown result type (might be due to invalid IL or missing references)
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Ctask_003E5__1 = CraftData.GetPrefabForTechTypeAsync(_003C_003E4__this._originalCreature, true);
				_003C_003E2__current = _003Ctask_003E5__1;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003CleviathanPrefab_003E5__2 = _003Ctask_003E5__1.GetResult();
				_003Cmodel_003E5__3 = ((Component)_003CleviathanPrefab_003E5__2.GetComponentInChildren<Animator>()).gameObject;
				_003Cprefab_003E5__4 = UWE.Utils.InstantiateDeactivated(_003Cmodel_003E5__3);
				_003C_003Es__6 = _003Cprefab_003E5__4.GetComponentsInChildren<TrailManager>(true);
				for (_003C_003Es__7 = 0; _003C_003Es__7 < _003C_003Es__6.Length; _003C_003Es__7++)
				{
					_003Ctm_003E5__8 = _003C_003Es__6[_003C_003Es__7];
					Object.DestroyImmediate((Object)(object)_003Ctm_003E5__8);
					_003Ctm_003E5__8 = null;
				}
				_003C_003Es__6 = null;
				Object.DestroyImmediate((Object)(object)_003Cprefab_003E5__4.GetComponentInChildren<AnimateByVelocity>());
				if (_003C_003E4__this.UseDeadAnimation)
				{
					_003Canimator_003E5__9 = _003Cprefab_003E5__4.GetComponent<Animator>();
					_003Canimator_003E5__9.SetBool("dead", true);
					_003Cprefab_003E5__4.AddComponent<CreatureCorpseAnimation>().animator = _003Canimator_003E5__9;
					_003Canimator_003E5__9 = null;
				}
				_003ClodGroup_003E5__5 = _003Cprefab_003E5__4.GetComponentInChildren<LODGroup>();
				if ((Object)(object)_003ClodGroup_003E5__5 == (Object)null)
				{
					_003Crenderers_003E5__10 = _003Cprefab_003E5__4.GetComponentsInChildren<Renderer>(true);
					_003C_003Es__11 = _003Crenderers_003E5__10;
					for (_003C_003Es__12 = 0; _003C_003Es__12 < _003C_003Es__11.Length; _003C_003Es__12++)
					{
						_003Crenderer_003E5__13 = _003C_003Es__11[_003C_003Es__12];
						_003CnameLower_003E5__14 = ((Object)((Component)_003Crenderer_003E5__13).gameObject).name.ToLower();
						if (_003CnameLower_003E5__14.Contains("lod") && !_003CnameLower_003E5__14.Contains("lod0"))
						{
							((Component)_003Crenderer_003E5__13).gameObject.SetActive(false);
						}
						_003CnameLower_003E5__14 = null;
						_003Crenderer_003E5__13 = null;
					}
					_003C_003Es__11 = null;
					_003Crenderers_003E5__10 = null;
				}
				_003C_003Es__15 = _003Cprefab_003E5__4.GetComponentsInChildren<Collider>(true);
				for (_003C_003Es__16 = 0; _003C_003Es__16 < _003C_003Es__15.Length; _003C_003Es__16++)
				{
					_003Ccollider_003E5__17 = _003C_003Es__15[_003C_003Es__16];
					Object.DestroyImmediate((Object)(object)((Component)_003Ccollider_003E5__17).gameObject.GetComponent<OnTouch>());
					Object.DestroyImmediate((Object)(object)_003Ccollider_003E5__17);
					_003Ccollider_003E5__17 = null;
				}
				_003C_003Es__15 = null;
				_003C_003Es__18 = _003Cprefab_003E5__4.GetComponentsInChildren<FMOD_CustomEmitter>(true);
				for (_003C_003Es__19 = 0; _003C_003Es__19 < _003C_003Es__18.Length; _003C_003Es__19++)
				{
					_003Cemitter_003E5__20 = _003C_003Es__18[_003C_003Es__19];
					Object.DestroyImmediate((Object)(object)_003Cemitter_003E5__20);
					_003Cemitter_003E5__20 = null;
				}
				_003C_003Es__18 = null;
				PrefabUtils.AddBasicComponents(_003Cprefab_003E5__4, (_003C_003E4__this._info).ClassID, (_003C_003E4__this._info).TechType, _003C_003E4__this._cellLevel);
				result.Set(_003Cprefab_003E5__4);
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

	private readonly PrefabInfo _info;

	private readonly TechType _originalCreature;

	private readonly CellLevel _cellLevel;

	public bool UseDeadAnimation { get; init; } = true;


	public CreatureCorpse(string name, TechType originalCreature, CellLevel cellLevel)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		string text = "Kallies_Corpse_" + name;
		PrefabInfo val = PrefabInfo.WithTechType(text, false, (Assembly)null);
		_info = (val).WithFileName("KallieʼsPropPack/Corpses/" + text);
		_originalCreature = originalCreature;
		_cellLevel = cellLevel;
	}

	public void Register()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		CustomPrefab val = new CustomPrefab(_info);
		val.SetGameObject((Func<IOut<GameObject>, IEnumerator>)GetPrefab);
		val.Register();
	}

	[IteratorStateMachine(typeof(_003CGetPrefab_003Ed__9))]
	private IEnumerator GetPrefab(IOut<GameObject> result)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CGetPrefab_003Ed__9(0)
		{
			_003C_003E4__this = this,
			result = result
		};
	}
}
