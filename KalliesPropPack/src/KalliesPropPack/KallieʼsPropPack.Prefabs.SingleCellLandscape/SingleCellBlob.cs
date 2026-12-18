using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using KallieʼsPropPack.MaterialModifiers;
using KallieʼsPropPack.MonoBehaviours;
using Nautilus.Assets;
using Nautilus.Utility;
using Nautilus.Utility.MaterialModifiers;
using UnityEngine;

using CellLevel = LargeWorldEntity.CellLevel;

using Object = UnityEngine.Object;

namespace KallieʼsPropPack.Prefabs.SingleCellLandscape;

public class SingleCellBlob
{
	[CompilerGenerated]
	private sealed class _003CCreatePrefab_003Ed__6 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public IOut<GameObject> result;

		public SingleCellBlob _003C_003E4__this;

		private GameObject _003Cprefab_003E5__1;

		private Collider _003Ccollider_003E5__2;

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
		public _003CCreatePrefab_003Ed__6(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Cprefab_003E5__1 = null;
			_003Ccollider_003E5__2 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Expected O, but got Unknown
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Expected O, but got Unknown
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				_003Cprefab_003E5__1 = Object.Instantiate<GameObject>(Plugin.Bundle.LoadAsset<GameObject>(_003C_003E4__this._prefabName));
				_003Cprefab_003E5__1.SetActive(false);
				GameObject obj = _003Cprefab_003E5__1;
				PrefabInfo info = _003C_003E4__this.Info;
				string classID = (info).ClassID;
				info = _003C_003E4__this.Info;
				PrefabUtils.AddBasicComponents(obj, classID, (info).TechType, (CellLevel)2);
				GameObject obj2 = _003Cprefab_003E5__1;
				MaterialModifier[] array = new MaterialModifier[3];
				WavingEffectModifier val = new WavingEffectModifier(1f)
				{
					Scale = new Vector4(0.4f, 0.4f, 0.4f, 0.1f),
					Frequency = new Vector4(0.3f, 0.3f, 0.3f, 0.7f),
					Speed = new Vector2(0.5f, 0.68f)
				};
				array[0] = (MaterialModifier)val;
				array[1] = (MaterialModifier)new FresnelModifier(0.6f);
				array[2] = new FloatPropertyModifier("_IBLreductionAtNight", 0f);
				MaterialUtils.ApplySNShaders(obj2, 5f, 0.2f, 1f, (MaterialModifier[])(object)array);
				_003Cprefab_003E5__1.AddComponent<ConstructionObstacle>();
				_003Ccollider_003E5__2 = _003Cprefab_003E5__1.GetComponentInChildren<Collider>();
				if ((Object)(object)_003Ccollider_003E5__2 != (Object)null)
				{
					((Component)_003Ccollider_003E5__2).gameObject.layer = LayerID.TerrainCollider;
					((Component)_003Ccollider_003E5__2).gameObject.AddComponent<VFXSurface>().surfaceType = (VFXSurfaceTypes)9;
				}
				info = _003C_003E4__this.Info;
				if ((info).ClassID.Equals("Kallies_SingleCell_Blob_Flat"))
				{
					_003Cprefab_003E5__1.AddComponent<DestroyIfIdMatches>().ids = new string[2] { "2ee22d3b-9c2c-4b20-81be-735b2c2251e5", "50143ef9-c0a2-4dee-bc80-0066d60c03e3" };
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			case 1:
				_003C_003E1__state = -1;
				result.Set(_003Cprefab_003E5__1);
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

	private readonly string _prefabName;

	private PrefabInfo Info { get; }

	public SingleCellBlob(string classId, string prefabName)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Info = PrefabInfo.WithTechType(classId, false, (Assembly)null);
		_prefabName = prefabName;
	}

	public void Register()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected O, but got Unknown
		CustomPrefab val = new CustomPrefab(Info);
		val.SetGameObject((Func<IOut<GameObject>, IEnumerator>)CreatePrefab);
		val.Register();
	}

	[IteratorStateMachine(typeof(_003CCreatePrefab_003Ed__6))]
	private IEnumerator CreatePrefab(IOut<GameObject> result)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CCreatePrefab_003Ed__6(0)
		{
			_003C_003E4__this = this,
			result = result
		};
	}
}
