using System.Diagnostics.CodeAnalysis;
using System.Collections;
using System.Collections.Generic;
using ModdedArmsHelper.API;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SeamothArms.ArmPrefabs;

internal class SeamothPropulsionArmFragmentPrefab : SpawnableArmFragment
{
[SetsRequiredMembers]
	internal SeamothPropulsionArmFragmentPrefab()
		: base("SeamothPropulsionArmFragment", "Seamoth propulsion arm fragment", (ArmTemplate)3, (string)null, 5f, 3)
	{
	}

	protected override List<LootDistributionData.BiomeData> GetBiomeDatas()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		return new List<LootDistributionData.BiomeData>
		{
			new LootDistributionData.BiomeData
			{
				biome = (BiomeType)1600,
				count = 1,
				probability = 0.08f
			},
			new LootDistributionData.BiomeData
			{
				biome = (BiomeType)1601,
				count = 1,
				probability = 0.08f
			},
			new LootDistributionData.BiomeData
			{
				biome = (BiomeType)512,
				count = 1,
				probability = 0.08f
			}
		};
	}

	protected override Sprite GetUnlockSprite()
	{
		return SpriteManager.Get((TechType)2120);
	}

	protected override IEnumerator PostModifyGameObjectAsync(IOut<bool> success)
	{
		success.Set(true);
		yield break;
	}
}
