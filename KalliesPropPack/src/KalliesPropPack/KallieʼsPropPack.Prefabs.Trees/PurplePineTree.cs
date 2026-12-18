using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using Nautilus.Assets;
using Nautilus.Utility;
using UWE;
using UnityEngine;

using CellLevel = LargeWorldEntity.CellLevel;

using Object = UnityEngine.Object;

namespace KallieʼsPropPack.Prefabs.Trees;

public static class PurplePineTree
{
	[CompilerGenerated]
	private sealed class _003CBuildGameObject_003Ed__4 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public IOut<GameObject> result;

		private GameObject _003Cprefab_003E5__1;

		private List<(string classId, Vector3 position, Quaternion rotation, Vector3 scale)> _003Centities_003E5__2;

		private Dictionary<string, GameObject> _003CloadedPrefabs_003E5__3;

		private List<(string classId, Vector3 position, Quaternion rotation, Vector3 scale)>.Enumerator _003C_003Es__4;

		private (string classId, Vector3 position, Quaternion rotation, Vector3 scale) _003Centity_003E5__5;

		private GameObject _003CentityPrefab_003E5__6;

		private GameObject _003Cchild_003E5__7;

		private IPrefabRequest _003Ctask_003E5__8;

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
		public _003CBuildGameObject_003Ed__4(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 1)
			{
				try
				{
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			}
			_003Cprefab_003E5__1 = null;
			_003Centities_003E5__2 = null;
			_003CloadedPrefabs_003E5__3 = null;
			_003C_003Es__4 = default(List<(string, Vector3, Quaternion, Vector3)>.Enumerator);
			_003Centity_003E5__5 = default((string, Vector3, Quaternion, Vector3));
			_003CentityPrefab_003E5__6 = null;
			_003Cchild_003E5__7 = null;
			_003Ctask_003E5__8 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Expected O, but got Unknown
			//IL_0239: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0247: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0250: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				int num = _003C_003E1__state;
				if (num != 0)
				{
					if (num != 1)
					{
						return false;
					}
					_003C_003E1__state = -3;
					_003Ctask_003E5__8.TryGetPrefab(out _003CentityPrefab_003E5__6);
					_003CloadedPrefabs_003E5__3.Add(_003Centity_003E5__5.classId, _003CentityPrefab_003E5__6);
					_003Ctask_003E5__8 = null;
					goto IL_011f;
				}
				_003C_003E1__state = -1;
				_003Cprefab_003E5__1 = new GameObject("PurplePineTree");
				_003Cprefab_003E5__1.SetActive(false);
				_003Centities_003E5__2 = GetEntities();
				_003CloadedPrefabs_003E5__3 = new Dictionary<string, GameObject>();
				_003C_003Es__4 = _003Centities_003E5__2.GetEnumerator();
				_003C_003E1__state = -3;
				goto IL_0210;
				IL_011f:
				if ((Object)(object)_003CentityPrefab_003E5__6 == (Object)null)
				{
					Plugin.Logger.LogWarning((object)("Purple pine tree entity not found: " + _003Centity_003E5__5.classId));
					_003Centity_003E5__5 = default((string, Vector3, Quaternion, Vector3));
					goto IL_0210;
				}
				_003Cchild_003E5__7 = Object.Instantiate<GameObject>(_003CentityPrefab_003E5__6, _003Cprefab_003E5__1.transform);
				Object.DestroyImmediate((Object)(object)_003Cchild_003E5__7.GetComponent<PrefabIdentifier>());
				Object.DestroyImmediate((Object)(object)_003Cchild_003E5__7.GetComponent<LargeWorldEntity>());
				Object.DestroyImmediate((Object)(object)_003Cchild_003E5__7.GetComponent<BreakableResource>());
				Object.DestroyImmediate((Object)(object)_003Cchild_003E5__7.GetComponent<SkyApplier>());
				_003Cchild_003E5__7.transform.localPosition = _003Centity_003E5__5.position;
				_003Cchild_003E5__7.transform.localRotation = _003Centity_003E5__5.rotation;
				_003Cchild_003E5__7.transform.localScale = _003Centity_003E5__5.scale;
				_003CentityPrefab_003E5__6 = null;
				_003Cchild_003E5__7 = null;
				_003Centity_003E5__5 = default((string, Vector3, Quaternion, Vector3));
				goto IL_0210;
				IL_0210:
				if (_003C_003Es__4.MoveNext())
				{
					_003Centity_003E5__5 = _003C_003Es__4.Current;
					if (!_003CloadedPrefabs_003E5__3.TryGetValue(_003Centity_003E5__5.classId, out _003CentityPrefab_003E5__6))
					{
						_003Ctask_003E5__8 = PrefabDatabase.GetPrefabAsync(_003Centity_003E5__5.classId);
						_003C_003E2__current = _003Ctask_003E5__8;
						_003C_003E1__state = 1;
						return true;
					}
					goto IL_011f;
				}
				_003C_003Em__Finally1();
				_003C_003Es__4 = default(List<(string, Vector3, Quaternion, Vector3)>.Enumerator);
				GameObject obj = _003Cprefab_003E5__1;
				PrefabInfo info = Info;
				string classID = (info).ClassID;
				info = Info;
				PrefabUtils.AddBasicComponents(obj, classID, (info).TechType, (CellLevel)1);
				result.Set(_003Cprefab_003E5__1);
				return false;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003Es__4).Dispose();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	public static PrefabInfo Info { get; } = PrefabInfo.WithTechType("Kallies_PurplePineTree", false, (Assembly)null);


	public static void Register()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		CustomPrefab val = new CustomPrefab(Info);
		val.SetGameObject((Func<IOut<GameObject>, IEnumerator>)BuildGameObject);
		val.Register();
	}

	[IteratorStateMachine(typeof(_003CBuildGameObject_003Ed__4))]
	private static IEnumerator BuildGameObject(IOut<GameObject> result)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CBuildGameObject_003Ed__4(0)
		{
			result = result
		};
	}

	private static List<(string classId, Vector3 position, Quaternion rotation, Vector3 scale)> GetEntities()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_0435: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0462: Unknown result type (might be due to invalid IL or missing references)
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_052b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Unknown result type (might be due to invalid IL or missing references)
		//IL_0558: Unknown result type (might be due to invalid IL or missing references)
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0596: Unknown result type (might be due to invalid IL or missing references)
		//IL_05aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0621: Unknown result type (might be due to invalid IL or missing references)
		//IL_063a: Unknown result type (might be due to invalid IL or missing references)
		//IL_064e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0673: Unknown result type (might be due to invalid IL or missing references)
		//IL_068c: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06de: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0717: Unknown result type (might be due to invalid IL or missing references)
		//IL_0730: Unknown result type (might be due to invalid IL or missing references)
		//IL_0744: Unknown result type (might be due to invalid IL or missing references)
		return new List<(string, Vector3, Quaternion, Vector3)>
		{
			("2aea1607-0519-44a3-b6c8-ccdf32370fa0", Vector3.zero, new Quaternion(0f, 0f, 0f, 1f), new Vector3(6.1067033f, 4.380586f, 5.2389927f)),
			("d8838f12-2e24-40c9-a7c5-24fb9c08e934", new Vector3(0.1359f, 10.1587f, -0.1861f), new Quaternion(0.12701745f, 0f, 0.15124482f, 0.9803018f), new Vector3(1.6667981f, 1.6667981f, 1.6667981f)),
			("d8838f12-2e24-40c9-a7c5-24fb9c08e934", new Vector3(-0.19666f, 8.65622f, 0.33495f), new Quaternion(0.08928278f, 0.090343885f, 0.10003351f, 0.9868434f), new Vector3(1.4038998f, 1.4038998f, 1.4038998f)),
			("d8838f12-2e24-40c9-a7c5-24fb9c08e934", new Vector3(-0.0325628f, 9.13748f, -0.56835f), new Quaternion(-0.18266514f, -0.7901372f, 0.10200769f, 0.5761174f), new Vector3(1.6480715f, 1.6480715f, 1.6480715f)),
			("d8838f12-2e24-40c9-a7c5-24fb9c08e934", new Vector3(0.4571031f, 8.601074f, 0.29805f), new Quaternion(-0.23871413f, -0.96326864f, 0.054796077f, -0.110120565f), new Vector3(1.4984672f, 1.4984672f, 1.4984672f)),
			("d8838f12-2e24-40c9-a7c5-24fb9c08e934", new Vector3(0.1365f, 11.05205f, -0.06775f), new Quaternion(0.12701745f, 0f, 0.15124482f, 0.9803018f), new Vector3(0.7463167f, 0.7463167f, 0.7463167f)),
			("d8838f12-2e24-40c9-a7c5-24fb9c08e934", new Vector3(-0.6426f, 9.08032f, -0.37325f), new Quaternion(-0.10793985f, 0.26502404f, -0.23173918f, -0.9297356f), new Vector3(1.2733009f, 1.2733009f, 1.2733009f)),
			("d8838f12-2e24-40c9-a7c5-24fb9c08e934", new Vector3(0.15358f, 8.403498f, -0.76837f), new Quaternion(0.022351589f, 0.36445582f, -0.0001541654f, 0.9309524f), new Vector3(1.4253457f, 1.4253457f, 1.4253457f)),
			("d8838f12-2e24-40c9-a7c5-24fb9c08e934", new Vector3(-0.62738f, 8.561464f, -0.204406f), new Quaternion(-0.06035002f, -0.08027332f, 0.39093134f, 0.9149245f), new Vector3(1.3820297f, 1.3820297f, 1.3820297f)),
			("d8838f12-2e24-40c9-a7c5-24fb9c08e934", new Vector3(-0.4929472f, 7.694581f, -0.204406f), new Quaternion(-0.0741399f, -0.06774368f, 0.2151941f, 0.97139364f), new Vector3(1.8718204f, 1.8718204f, 1.8718204f)),
			("d8838f12-2e24-40c9-a7c5-24fb9c08e934", new Vector3(0.7282f, 7.403518f, -0.627899f), new Quaternion(-0.085622504f, -0.15429153f, -0.025383398f, 0.9839811f), new Vector3(1.8718204f, 1.8718203f, 1.8718204f)),
			("d8838f12-2e24-40c9-a7c5-24fb9c08e934", new Vector3(0.09466f, 7.264516f, 0.770203f), new Quaternion(-0.080126375f, -0.060544994f, 0.123797655f, 0.9872124f), new Vector3(1.8718204f, 1.8718203f, 1.8718204f)),
			("d8838f12-2e24-40c9-a7c5-24fb9c08e934", new Vector3(0.962768f, 7.264516f, 0.119812f), new Quaternion(-0.14161263f, -0.69201833f, 0.041133504f, 0.7066573f), new Vector3(1.8718204f, 1.8718203f, 1.8718204f)),
			("d8838f12-2e24-40c9-a7c5-24fb9c08e934", new Vector3(-0.3560148f, 9.750416f, -0.873016f), new Quaternion(0.12701745f, 0f, 0.15124482f, 0.9803018f), new Vector3(1.242807f, 1.242807f, 1.242807f)),
			("d8838f12-2e24-40c9-a7c5-24fb9c08e934", new Vector3(0.5256456f, 9.567348f, -0.315918f), new Quaternion(0.022351589f, 0.36445582f, -0.0001541654f, 0.9309524f), new Vector3(1.4253458f, 1.4253458f, 1.4253457f)),
			("d8838f12-2e24-40c9-a7c5-24fb9c08e934", new Vector3(0.70384f, 8.370066f, -0.7137f), new Quaternion(-0.21137264f, -0.24853656f, 0.026676068f, -0.94490194f), new Vector3(1.4984673f, 1.4984672f, 1.4984673f)),
			("d8838f12-2e24-40c9-a7c5-24fb9c08e934", new Vector3(0.0357126f, 9.424683f, -0.098419f), new Quaternion(0.1298263f, 0.6237174f, 0.033514924f, 0.770064f), new Vector3(1.4038999f, 1.4038998f, 1.4038999f)),
			("d8838f12-2e24-40c9-a7c5-24fb9c08e934", new Vector3(-0.12463f, 6.857836f, -0.446167f), new Quaternion(-0.020454066f, 0.25388402f, -0.008679405f, 0.9669795f), new Vector3(1f, 1f, 1f)),
			("d8838f12-2e24-40c9-a7c5-24fb9c08e934", new Vector3(0.5375f, 6.857836f, 0.31235f), new Quaternion(-0.020454066f, 0.25388402f, -0.008679405f, 0.9669795f), new Vector3(1f, 1f, 1f)),
			("d8838f12-2e24-40c9-a7c5-24fb9c08e934", new Vector3(-0.4090558f, 7.060282f, -0.09715f), new Quaternion(-0.08597036f, -0.05191368f, 0.020805042f, 0.9947267f), new Vector3(1.8718204f, 1.8718206f, 1.8718206f)),
			("d8838f12-2e24-40c9-a7c5-24fb9c08e934", new Vector3(-0.9117863f, 7.060282f, -0.243713f), new Quaternion(-0.049614422f, 0.63074946f, 0.07322679f, 0.7709289f), new Vector3(1.8718204f, 1.8718208f, 1.8718206f)),
			("d8838f12-2e24-40c9-a7c5-24fb9c08e934", new Vector3(1.02577f, 9.292601f, 0.323609f), new Quaternion(0.12701745f, 0f, 0.15124482f, 0.9803018f), new Vector3(0.74631673f, 0.7463167f, 0.7463167f)),
			("d8838f12-2e24-40c9-a7c5-24fb9c08e934", new Vector3(-0.33377f, 8.116974f, -0.86835f), new Quaternion(-0.087883644f, -0.39064327f, -0.0100108655f, 0.9162828f), new Vector3(1.4505347f, 1.4505349f, 1.4505348f))
		};
	}
}
