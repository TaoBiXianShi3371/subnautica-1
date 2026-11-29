using System.Collections.Generic;
using ECCLibrary.Data;
using Nautilus.Handlers;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ECCLibrary;

/// <summary>
/// Utility methods related to assigning patch-time data.
/// </summary>
public static class CreatureDataUtils
{
	/// <summary>
	/// Creates an instance of the <see cref="T:LiveMixinData" /> ScriptableObject.
	/// </summary>
	/// <param name="maxHealth"></param>
	/// <param name="weldable"></param>
	/// <param name="knifeable"></param>
	/// <param name="destroyOnDeath"></param>
	/// <returns></returns>
	public static LiveMixinData CreateLiveMixinData(float maxHealth, bool weldable = false, bool knifeable = true, bool destroyOnDeath = false)
	{
		LiveMixinData val = ScriptableObject.CreateInstance<LiveMixinData>();
		val.maxHealth = maxHealth;
		val.weldable = weldable;
		val.knifeable = knifeable;
		val.destroyOnDeath = destroyOnDeath;
		return val;
	}

	/// <summary>
	/// Makes a given TechType immune to acid, such as brine.
	/// </summary>
	/// <param name="techType"></param>
	public static void SetAcidImmune(TechType techType)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		List<TechType> list = new List<TechType>(DamageSystem.acidImmune);
		list.Add(techType);
		DamageSystem.acidImmune = list.ToArray();
	}

	/// <summary>
	/// Set the BehaviourType of a TechType. Used for certain creature interactions.
	/// </summary>
	/// <param name="techType"></param>
	/// <param name="behaviourType"></param>
	public static void SetBehaviorType(TechType techType, BehaviourType behaviourType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		PrivateAccess.CreatureBehaviourTypeList.Add(techType, behaviourType);
	}

	/// <summary>
	/// Patch the inventory sounds of a TechType.
	/// </summary>
	/// <param name="techType"></param>
	/// <param name="soundType"></param>
	public static void SetItemSounds(TechType techType, ItemSoundsType soundType)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		CraftDataHandler.SetPickupSound(techType, SoundEvents.GetPickupSoundEvent(soundType));
		CraftDataHandler.SetDropSound(techType, SoundEvents.GetDropSoundEvent(soundType));
		CraftDataHandler.SetEatingSound(techType, SoundEvents.GetEatSoundEvent(soundType));
	}

	/// <summary>
	/// Sets the Bioreactor charge of <paramref name="techType" /> to <paramref name="charge" />.
	/// </summary>
	/// <param name="techType"></param>
	/// <param name="charge"></param>
	public static void SetBioreactorCharge(TechType techType, float charge)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<TechType, float> charge2 = PrivateAccess.BaseBioReactorCharge;
		if (charge2.ContainsKey(techType))
		{
			charge2[techType] = charge;
		}
		else
		{
			charge2.Add(techType, charge);
		}
	}

	/// <summary>
	/// Registers a single PDA encylopedia entry into the game for a given creature asset.
	/// </summary>
	/// <param name="creature">Relevant CreatureAsset.</param>
	/// <param name="path"><para>Path to this entry in the databank.</para>
	/// <para>To find examples of this string, open "...Subnautica\Subnautica_Data\StreamingAssets\SNUnmanagedData\LanguageFiles\English.json" and search for "EncyPath".</para>
	/// <para>Examples:</para>
	/// <list type="bullet">
	/// <item>Lifeforms/Fauna/Herbivores</item>
	/// <item>Lifeforms/Fauna/Carnivores</item>
	/// <item>Lifeforms/Fauna/Rays</item>
	/// <item>Lifeforms/Fauna/Sharks</item>
	/// <item>Lifeforms/Fauna/Leviathans</item>
	/// <item>Lifeforms/Fauna/Other</item>
	/// <item>Lifeforms/Fauna/SmallHerbivores</item>
	/// <item>Lifeforms/Fauna/LargeHerbivores</item>
	/// </list>
	/// </param>
	/// <param name="title">Displayed title of the PDA entry in English. If set to null, you can implement your own language system.</param>
	/// <param name="desc">Displayed description of the PDA entry in English. If set to null, you can implement your own language system.</param>
	/// <param name="scanTime">Duration of scanning in seconds.</param>
	/// <param name="image">Databank entry image. Can be null.</param>
	/// <param name="popupImage">Small popup image. Can be null.</param>
	public static void AddCreaturePDAEncyclopediaEntry(CreatureAsset creature, string path, string title, string desc, float scanTime, Texture2D image, Sprite popupImage)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		PDAHandler.AddEncyclopediaEntry(creature.ClassID, path, title, desc, image, popupImage, PDAHandler.UnlockBasic, (FMODAsset)null);
		PDAHandler.AddCustomScannerEntry(creature.TechType, scanTime, false, creature.ClassID);
	}
}
