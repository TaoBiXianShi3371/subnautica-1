using CellLevel = LargeWorldEntity.CellLevel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using ECCLibrary.Data;
using Nautilus.Assets;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ECCLibrary.Examples;

internal class ExampleLeviathan : CreatureAsset
{
	[CompilerGenerated]
	private sealed class _003CModifyPrefab_003Ed__3 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject prefab;

		public CreatureComponents components;

		public ExampleLeviathan _003C_003E4__this;

		private TrailManagerBuilder _003CtrailManagerBuilder_003E5__1;

		private GameObject _003Cmouth_003E5__2;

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
		public _003CModifyPrefab_003Ed__3(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003CtrailManagerBuilder_003E5__1 = null;
			_003Cmouth_003E5__2 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			if (_003C_003E1__state != 0)
			{
				return false;
			}
			_003C_003E1__state = -1;
			_003CtrailManagerBuilder_003E5__1 = new TrailManagerBuilder(components, prefab.transform.SearchChild("Tail"));
			_003CtrailManagerBuilder_003E5__1.SegmentSnapSpeed = 4f;
			_003CtrailManagerBuilder_003E5__1.SetTrailArrayToPhysBoneChildren();
			_003CtrailManagerBuilder_003E5__1.AllowDisableOnScreen = false;
			_003CtrailManagerBuilder_003E5__1.Apply();
			_003Cmouth_003E5__2 = prefab.SearchChild("Mouth");
			CreaturePrefabUtils.AddMeleeAttack<LeviathanMeleeAttack>(prefab, components, _003Cmouth_003E5__2, automaticallyAddOnTouchCallback: true, 40f);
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

	public ExampleLeviathan(PrefabInfo prefabInfo)
		: base(prefabInfo)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	protected override CreatureTemplate CreateTemplate()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected O, but got Unknown
		CreatureTemplate creatureTemplate = new CreatureTemplate((Func<GameObject>)GetModel, (BehaviourType)6, (EcoTargetType)2045, 600f);
		creatureTemplate.CellLevel = (CellLevel)2;
		creatureTemplate.SwimRandomData = new SwimRandomData(0.2f, 10f, new Vector3(30f, 10f, 30f), 4f, 1f, onSphere: true);
		creatureTemplate.StayAtLeashData = new StayAtLeashData(0.6f, 10f, 60f);
		creatureTemplate.AvoidTerrainData = new AvoidTerrainData(0.7f, 10f, 30f, 30f);
		creatureTemplate.AcidImmune = true;
		creatureTemplate.BioReactorCharge = 4000f;
		creatureTemplate.Mass = 2000f;
		creatureTemplate.EyeFOV = -0.75f;
		creatureTemplate.LocomotionData = new LocomotionData(15f, 0.3f);
		creatureTemplate.SizeDistribution = new AnimationCurve((Keyframe[])(object)new Keyframe[2]
		{
			new Keyframe(0f, 0.5f),
			new Keyframe(1f, 1f)
		});
		creatureTemplate.AnimateByVelocityData = new AnimateByVelocityData(15f);
		creatureTemplate.AttackLastTargetData = new AttackLastTargetData(0.8f, 12f, 0.5f, 10f);
		creatureTemplate.AttackCyclopsData = new AttackCyclopsData(1f, 15f, 100f, 0.4f, 3f, 0.01f);
		CreatureTemplate creatureTemplate2 = creatureTemplate;
		creatureTemplate2.AddAggressiveWhenSeeTargetData(new AggressiveWhenSeeTargetData((EcoTargetType)2030, 2f, 150f, 3));
		creatureTemplate2.BehaviourLODData = new BehaviourLODData(50f, 250f, 500f);
		return creatureTemplate2;
	}

	public static GameObject GetModel()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Expected O, but got Unknown
		GameObject val = new GameObject("CreatureModel");
		val.SetActive(false);
		GameObject val2 = new GameObject("Model");
		GameObject val3 = GameObject.CreatePrimitive((PrimitiveType)3);
		val3.transform.parent = val2.transform;
		GameObject val4 = GameObject.CreatePrimitive((PrimitiveType)0);
		val4.transform.parent = val2.transform;
		val4.transform.localPosition = Vector3.forward * 0.5f;
		val2.transform.parent = val.transform;
		val2.AddComponent<Animator>();
		val2.transform.localScale = Vector3.one * 10f;
		Collider[] componentsInChildren = val.GetComponentsInChildren<Collider>(true);
		foreach (Collider val5 in componentsInChildren)
		{
			Object.DestroyImmediate((Object)(object)val5);
		}
		val.gameObject.AddComponent<BoxCollider>().size = Vector3.one * 10f;
		GameObject val6 = new GameObject("Tail");
		val6.transform.parent = val2.transform;
		val6.transform.localScale = Vector3.one;
		Transform transform = val6.transform;
		for (int j = 0; j < 20; j++)
		{
			GameObject val7 = GameObject.CreatePrimitive((PrimitiveType)3);
			((Object)val7).name = "TailSegment_phys";
			Object.DestroyImmediate((Object)(object)val7.GetComponent<Collider>());
			val7.transform.parent = transform;
			val7.transform.localPosition = Vector3.forward * (-0.4f * Mathf.Log((float)(j + 2)));
			val7.transform.localScale = Vector3.one * 0.9f;
			transform = val7.transform;
		}
		GameObject val8 = new GameObject("Mouth");
		val8.transform.parent = val4.transform;
		val8.transform.ZeroTransform();
		((Collider)val8.AddComponent<SphereCollider>()).isTrigger = true;
		Object.DontDestroyOnLoad((Object)(object)val);
		return val;
	}

	[IteratorStateMachine(typeof(_003CModifyPrefab_003Ed__3))]
	protected override IEnumerator ModifyPrefab(GameObject prefab, CreatureComponents components)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CModifyPrefab_003Ed__3(0)
		{
			_003C_003E4__this = this,
			prefab = prefab,
			components = components
		};
	}
}
