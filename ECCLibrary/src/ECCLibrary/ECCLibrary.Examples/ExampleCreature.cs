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

internal class ExampleCreature : CreatureAsset
{
	[CompilerGenerated]
	private sealed class _003CModifyPrefab_003Ed__3 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject prefab;

		public CreatureComponents components;

		public ExampleCreature _003C_003E4__this;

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
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			if (_003C_003E1__state != 0)
			{
				return false;
			}
			_003C_003E1__state = -1;
			CreaturePrefabUtils.AddDamageModifier(prefab, (DamageType)1, 0f);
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

	public ExampleCreature(PrefabInfo prefabInfo)
		: base(prefabInfo)
	{
	}//IL_0001: Unknown result type (might be due to invalid IL or missing references)


	protected override CreatureTemplate CreateTemplate()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Expected O, but got Unknown
		CreatureTemplate creatureTemplate = new CreatureTemplate((Func<GameObject>)GetModel, (BehaviourType)2, (EcoTargetType)2010, 160f);
		CreatureTemplateUtils.SetCreatureDataEssentials(creatureTemplate, (CellLevel)1, 50f);
		CreatureTemplateUtils.SetCreatureMotionEssentials(creatureTemplate, new SwimRandomData(0.2f, 3f, new Vector3(20f, 5f, 20f)), new StayAtLeashData(0.6f, 6f, 14f));
		CreatureTemplateUtils.SetPreyEssentials(creatureTemplate, 5f, new PickupableFishData((TechType)2504, "WM", "VM"), new EdibleData(69f, 1337f, decomposes: false, 2f));
		creatureTemplate.SetCreatureComponentType<ExampleCreatureComponent>();
		creatureTemplate.AvoidObstaclesData = new AvoidObstaclesData(1f, 3f, avoidTerrainOnly: false, 5f, 5f);
		creatureTemplate.SizeDistribution = new AnimationCurve((Keyframe[])(object)new Keyframe[2]
		{
			new Keyframe(0f, 0.5f),
			new Keyframe(1f, 1f)
		});
		creatureTemplate.AnimateByVelocityData = new AnimateByVelocityData(6f);
		creatureTemplate.SetWaterParkCreatureData(new WaterParkCreatureDataStruct(0.1f, 0.5f, 1f, 1.5f, isPickupableOutside: true, canBreed: true, base.ClassID));
		creatureTemplate.SwimInSchoolData = new SwimInSchoolData(0.5f, 3f, 2f, 0.5f, 1f, 0.1f, 25f);
		return creatureTemplate;
	}

	public static GameObject GetModel()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = new GameObject("CreatureModel");
		val.SetActive(false);
		GameObject val2 = new GameObject("WM");
		GameObject val3 = GameObject.CreatePrimitive((PrimitiveType)3);
		val3.transform.parent = val2.transform;
		GameObject val4 = GameObject.CreatePrimitive((PrimitiveType)0);
		val4.transform.parent = val2.transform;
		val4.transform.localPosition = Vector3.forward * 0.5f;
		GameObject val5 = Object.Instantiate<GameObject>(val2);
		((Object)val5).name = "VM";
		val2.transform.parent = val.transform;
		val5.transform.parent = val.transform;
		val5.SetActive(false);
		val5.transform.localScale = Vector3.one * 0.2f;
		val2.AddComponent<Animator>();
		val5.AddComponent<Animator>();
		Collider[] componentsInChildren = val.GetComponentsInChildren<Collider>(true);
		foreach (Collider val6 in componentsInChildren)
		{
			Object.DestroyImmediate((Object)(object)val6);
		}
		val.gameObject.AddComponent<SphereCollider>();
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

	protected override void PostRegister()
	{
	}
}
