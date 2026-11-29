using CellLevel = LargeWorldEntity.CellLevel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using ECCLibrary.Data;
using ECCLibrary.Mono;
using Nautilus.Utility;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ECCLibrary.Examples;

internal static class ExamplePatcher
{
	[CompilerGenerated]
	private sealed class _003CModifyExampleShark_003Ed__3 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject obj;

		public CreatureComponents components;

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
		public _003CModifyExampleShark_003Ed__3(int _003C_003E1__state)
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
			CreaturePrefabUtils.AddMeleeAttack<MeleeAttack>(obj, components, ((Component)obj.transform.Find("MouthDamageTrigger")).gameObject, automaticallyAddOnTouchCallback: true, 20f, 1f, canBiteVehicle: true);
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

	private static AssetBundle _assetBundle;

	private const string AssetBundleName = "ecc_example_bundle";

	/// <summary>Class IDs of every example creature; must match the ones PatchExampleCreatures registers.</summary>
	internal static readonly string[] ExampleClassIds = { "ExampleCreature", "ExampleClonedCreature", "ExampleLeviathan", "ExampleShark" };

	/// <summary>
	/// Registers empty placeholder prefabs for the example creatures. Needed while example content
	/// is switched off so that saves made earlier still deserialize those entities (instead of
	/// logging a missing prefab each time the cell loads); the placeholder removes itself on Start.
	/// No asset bundle is loaded and no spawn point is registered.
	/// </summary>
	public static void RegisterTombstones()
	{
		foreach (string classId in ExampleClassIds)
		{
			PrefabInfo info = PrefabInfo.WithTechType(classId, classId, "Removed example creature.", "English", false, null);
			var prefab = new CustomPrefab(info);
			TechType techType = info.TechType;
			prefab.SetGameObject((IOut<GameObject> output) => GetTombstone(output, classId, techType));
			prefab.Register();
		}
	}

	private static IEnumerator GetTombstone(IOut<GameObject> output, string classId, TechType techType)
	{
		var go = new GameObject(classId);
		go.SetActive(false);
		go.AddComponent<PrefabIdentifier>().ClassId = classId;
		go.AddComponent<TechTag>().type = techType;
		go.AddComponent<LargeWorldEntity>().cellLevel = CellLevel.Medium;
		go.AddComponent<ExampleTombstone>();
		output.Set(go);
		yield break;
	}

	public static void PatchExampleCreatures()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Expected O, but got Unknown
		//IL_0395: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Expected O, but got Unknown
		ExampleCreature exampleCreature = new ExampleCreature(PrefabInfo.WithTechType("ExampleCreature", "Example Creature", "An example of a prey fish.", "English", false, (Assembly)null));
		PrefabInfo prefabInfo = exampleCreature.PrefabInfo;
		prefabInfo.WithIcon(SpriteManager.Get((TechType)2554));
		exampleCreature.Register();
		CreatureDataUtils.AddCreaturePDAEncyclopediaEntry(exampleCreature, "Lifeforms/Fauna/Herbivores", "Example", "Cool lol", 6f, null, null);
		ExampleClonedCreature exampleClonedCreature = new ExampleClonedCreature(PrefabInfo.WithTechType("ExampleClonedCreature", "Example Cloned Creature", "Example Cloned Creature that makes me go yes.", "English", false, (Assembly)null));
		exampleClonedCreature.Register();
		ExampleLeviathan exampleLeviathan = new ExampleLeviathan(PrefabInfo.WithTechType("ExampleLeviathan", "Example Leviathan", "An example of a Leviathan.", "English", false, (Assembly)null));
		exampleLeviathan.Register();
		string text = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "ecc_example_bundle");
		if (File.Exists(text))
		{
			_assetBundle = AssetBundle.LoadFromFile(text);
		}
		if (!((Object)(object)_assetBundle == (Object)null))
		{
			SealedCreatureAsset sealedCreatureAsset = new SealedCreatureAsset(PrefabInfo.WithTechType("ExampleShark", "Example Shark", "An example of a Shark.", "English", false, (Assembly)null), new CreatureTemplate(_assetBundle.LoadAsset<GameObject>("SharkPrefab"), (BehaviourType)4, (EcoTargetType)2030, 200f)
			{
				CellLevel = (CellLevel)1,
				SwimRandomData = new SwimRandomData(0.2f, 6f, new Vector3(20f, 20f, 20f)),
				StayAtLeashData = new StayAtLeashData(0.6f, 6f, 14f),
				AvoidObstaclesData = new AvoidObstaclesData(0.5f, 6f, avoidTerrainOnly: false, 5f, 5f),
				LocomotionData = new LocomotionData(10f, 0.3f),
				BioReactorCharge = 600f,
				Mass = 100f,
				SizeDistribution = new AnimationCurve((Keyframe[])(object)new Keyframe[2]
				{
					new Keyframe(0f, 0.5f),
					new Keyframe(1f, 1f)
				}),
				AnimateByVelocityData = new AnimateByVelocityData(6f),
				FleeOnDamageData = new FleeOnDamageData(0.8f, 8f),
				AggressiveWhenSeeTargetList = new List<AggressiveWhenSeeTargetData>
				{
					new AggressiveWhenSeeTargetData((EcoTargetType)2030, 1f, 20f, 1),
					new AggressiveWhenSeeTargetData((EcoTargetType)2010, 1f, 20f, 1)
				},
				AttackLastTargetData = new AttackLastTargetData(0.7f, 8f, 0.5f, 7f)
			}.SetWaterParkCreatureData(new WaterParkCreatureDataStruct(0.1f, 1f, 1f, 1f, isPickupableOutside: false, canBreed: true, "ExampleShark", "ExampleShark")), ModifyExampleShark);
			if (ECCPlugin.config.EnableExampleShark)
			{
				GadgetExtensions.SetSpawns(sealedCreatureAsset.CustomPrefab, (SpawnLocation[])(object)new SpawnLocation[1]
				{
					new SpawnLocation(new Vector3(5f, -800f, 500f), default(Vector3))
				});
			}
			sealedCreatureAsset.Register();
		}
	}

	[IteratorStateMachine(typeof(_003CModifyExampleShark_003Ed__3))]
	private static IEnumerator ModifyExampleShark(GameObject obj, CreatureComponents components)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CModifyExampleShark_003Ed__3(0)
		{
			obj = obj,
			components = components
		};
	}
}
