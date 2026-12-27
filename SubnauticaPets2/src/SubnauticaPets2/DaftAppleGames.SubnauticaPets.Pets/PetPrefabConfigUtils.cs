using System;
using System.Collections.Generic;
using DaftAppleGames.ModTools;
using DaftAppleGames.ModTools.Extensions;
using DaftAppleGames.SubnauticaPets.Utils;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Crafting;
using Nautilus.Handlers;
using Nautilus.Utility;
using Nautilus.Utility.MaterialModifiers;
using UnityEngine;
using CellLevel = LargeWorldEntity.CellLevel;
using Object = UnityEngine.Object;

namespace DaftAppleGames.SubnauticaPets.Pets;

internal static class PetPrefabConfigUtils
{
	internal static void AddCustomPetComponents(GameObject targetGameObject, string audioClipName, string busPath, float audioVolume)
	{
		Radical.EnsureComponent<PetStateController>(targetGameObject);
		Radical.EnsureComponent<SimpleMovement>(targetGameObject);
		Radical.EnsureComponent<IdleAction>(targetGameObject);
		Radical.EnsureComponent<WanderAction>(targetGameObject);
		Radical.EnsureComponent<MoveToAction>(targetGameObject);
		Radical.EnsureComponent<KilledAction>(targetGameObject);
		Radical.EnsureComponent<SleepAction>(targetGameObject);
		LiveMixin val = Radical.EnsureComponent<LiveMixin>(targetGameObject);
		val.data = ScriptableObject.CreateInstance<LiveMixinData>();
		val.data.maxHealth = 50f;
		val.health = 50f;
		CustomPet customPet = Radical.EnsureComponent<CustomPet>(targetGameObject);
		customPet.babyScaleSize = 1f;
		customPet.liveMixin = val;
		// Creature is normally deserialized from a vanilla creature prefab, which supplies these
		// serialized objects and curves. Adding CustomPet at runtime leaves them null, and the
		// scheduled Creature.UpdateBehaviour then throws every frame (or crashes the game).
		customPet.Curiosity = new CreatureTrait(1f, 0f);
		customPet.Friendliness = new CreatureTrait(1f, 0f);
		customPet.Hunger = new CreatureTrait(1f, 0f);
		customPet.Aggression = new CreatureTrait(0f, 0f);
		customPet.Scared = new CreatureTrait(0f, 0f);
		customPet.Tired = new CreatureTrait(0f, 0f);
		customPet.Happy = new CreatureTrait(1f, 0f);
		customPet.activity = AnimationCurve.Constant(0f, 1f, 1f);
		Radical.EnsureComponent<PetAnimator>(targetGameObject);
		CreatureDeath obj = Radical.EnsureComponent<CreatureDeath>(targetGameObject);
		obj.liveMixin = val;
		obj.respawn = false;
		obj.useRigidbody = targetGameObject.GetComponent<Rigidbody>();
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("Setting up FMOD Emitter");
		FMOD_CustomEmitter emitter = Radical.EnsureComponent<FMOD_CustomEmitter>(targetGameObject);
		ModAudioUtils.RegisterSound(audioClipName, busPath, SubnauticaPetsPlugin.ModAssetUtils, SubnauticaPetsPlugin.ModDebugLog, 0.1f, 8f);
		FMODAsset fmodAsset = AudioUtils.GetFmodAsset(audioClipName, (string)null);
		ModAudioUtils.ConfigureEmitter(emitter, fmodAsset, SubnauticaPetsPlugin.ModDebugLog);
		targetGameObject.GetComponent<CharacterController>();
	}

	internal static void AddPetComponent(GameObject targetGameObject)
	{
		Radical.EnsureComponent<Pet>(targetGameObject);
	}

	internal static void ConfigureLargeWorldEntity(GameObject targetGameObject, bool state)
	{
		LargeWorldEntity component = targetGameObject.GetComponent<LargeWorldEntity>();
		if ((component) != null)
		{
			component.cellLevel = CellLevel.Global;
		}
	}

	internal static void AddPrefabIdentifier(GameObject targetGameObject, string classId, TechType techType)
	{
		((UniqueIdentifier)Radical.EnsureComponent<PrefabIdentifier>(targetGameObject)).ClassId = classId;
		if ((int)techType != 0)
		{
			Radical.EnsureComponent<TechTag>(targetGameObject).type = techType;
		}
	}

	public static void AddDnaCapsuleCollider(GameObject targetGameObject)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("AddDnaCapsuleCollider started...");
		Collider componentInChildren = targetGameObject.GetComponentInChildren<Collider>(true);
		if ((componentInChildren) != null)
		{
			Object.Destroy(componentInChildren);
			CapsuleCollider obj = ((Component)componentInChildren).gameObject.AddComponent<CapsuleCollider>();
			obj.center = new Vector3(0f, 0f, 0f);
			obj.radius = 0.18f;
			obj.height = 0.73f;
			obj.direction = 1;
		}
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("AddDnaCapsuleCollider done.");
	}

	internal static void ConfigureAnimator(GameObject targetGameObject, bool isEnabled)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("ConfigureAnimator started...");
		((Behaviour)targetGameObject.GetComponent<Creature>().GetAnimator()).enabled = isEnabled;
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("ConfigureAnimator done.");
	}

	internal static void AddScaleOnStart(GameObject targetGameObject, float scaleFactor)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("AddScaleOnStart started...");
		targetGameObject.AddComponent<ScaleOnStart>().Scale = new Vector3(scaleFactor, scaleFactor, scaleFactor);
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("AddScaleOnStart done.");
	}

	internal static void AddVFXFabricating(GameObject targetGameObject, string pathToModel, float minY, float maxY, Vector3 posOffset, float scaleFactor, Vector3 eulerOffset)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("AddVFXFabricating started...");
		GameObject gameObject = ((Component)targetGameObject.GetComponentInChildren<Animator>()).gameObject;
		if ((Object)(object)gameObject != (Object)null)
		{
			PrefabUtils.AddVFXFabricating(gameObject, pathToModel, minY, maxY, posOffset, scaleFactor, eulerOffset);
		}
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("AddVFXFabricating done.");
	}

	internal static void AddPrefabIdentifier(GameObject targetGameObject)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("AddPrefabIdentifier started...");
		if ((targetGameObject.GetComponent<PrefabIdentifier>()) == null)
		{
			targetGameObject.AddComponent<PrefabIdentifier>();
		}
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("AddPrefabIdentifier done.");
	}

	internal static void SetMeshRenderersColor(GameObject targetGameObject, string modelGameObjectName, Color color)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("SetMeshRenderersColor started...");
		((Renderer)Radical.FindChild(targetGameObject, modelGameObjectName).GetComponent<MeshRenderer>()).material.color = color;
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("SetMeshRenderersColor done.");
	}

	internal static void AddRotateModel(GameObject targetGameObject, string modelGameObjectName)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("AddRotateModel started...");
		((Component)targetGameObject.transform.Find(modelGameObjectName)).gameObject.AddComponent<RotateModel>().RotationSpeed = 0.1f;
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("AddRotateModel done.");
	}

	internal static void AddTechTag(GameObject targetGameObject, TechType techType)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("AddTechTag started...");
		TechTag val = targetGameObject.GetComponent<TechTag>();
		if ((Object)(object)val == (Object)null)
		{
			val = targetGameObject.AddComponent<TechTag>();
		}
		val.type = techType;
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("AddTechTag done");
	}

	internal static void UpdatePickupable(GameObject targetGameObject, bool isPickupable)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("UpdatePickupable started...");
		Pickupable component = targetGameObject.GetComponent<Pickupable>();
		if ((component) != null)
		{
			component.isPickupable = isPickupable;
		}
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("UpdatePickupable done.");
	}

	internal static void AddSimpleMovement(GameObject targetGameObject)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("AddSimpleMovement started...");
		if ((Object)(object)targetGameObject.GetComponent<SimpleMovement>() == (Object)null)
		{
			targetGameObject.AddComponent<SimpleMovement>().SetMoveSpeed(1f);
		}
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("AddSimpleMovement done.");
	}

	internal static void AddWorldForces(GameObject targetGameObject)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("AddWorldForces started...");
		if ((Object)(object)targetGameObject.GetComponent<WorldForces>() == (Object)null)
		{
			targetGameObject.AddComponent<WorldForces>();
		}
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("AddWorldForces done.");
	}

	internal static void AddPetHandTarget(GameObject targetGameObject)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("AddPetHandTarget started...");
		targetGameObject.AddComponent<PetHandTarget>();
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("AddPetHandTarget done.");
	}

	internal static void SetScale(GameObject targetGameObject, Vector3 scaleFactor)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("SetScale started...");
		targetGameObject.transform.localScale = scaleFactor;
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("SetScale done.");
	}

	internal static void ConfigurePetTraits(GameObject targetGameObject)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("ConfigurePetTraits started...");
		Creature component = targetGameObject.GetComponent<Creature>();
		if ((component) != null)
		{
			component.Friendliness.Value = 1f;
			component.Happy.Value = 1f;
			component.Aggression.Value = 0f;
			component.Scared.Value = 0f;
			component.Curiosity.Value = 1f;
			component.Hunger.Value = 1f;
			component.Tired.Value = 0f;
		}
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("ConfigurePetTraits done.");
	}

	internal static void AddRigidBody(GameObject targetGameObject)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("AddRigidBody started...");
		if ((Object)(object)targetGameObject.GetComponent<Rigidbody>() == (Object)null)
		{
			Rigidbody obj = targetGameObject.AddComponent<Rigidbody>();
			obj.mass = 0.5f;
			obj.useGravity = true;
			obj.constraints = (RigidbodyConstraints)112;
			obj.isKinematic = false;
		}
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("AddRigidBody done.");
	}

	internal static void SetRigidBodyKinematic(GameObject targetGameObject, bool isKinematic)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("SetRigidBodyKinematic started...");
		Rigidbody component = targetGameObject.GetComponent<Rigidbody>();
		if ((Object)(object)component != (Object)null)
		{
			component.collisionDetectionMode = (CollisionDetectionMode)3;
			component.isKinematic = isKinematic;
		}
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("SetRigidBodyKinematic done.");
	}

	internal static void AddFreezeOnSettle(GameObject targetGameObject)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("AddFreezeOnSettle started...");
		if ((Object)(object)targetGameObject.GetComponent<FreezeOnSettle>() == (Object)null)
		{
			FreezeOnSettle freezeOnSettle = targetGameObject.AddComponent<FreezeOnSettle>();
			freezeOnSettle.CheckType = FreezeCheckType.Velocity;
			freezeOnSettle.VelocityThreshold = 0.025f;
			freezeOnSettle.RayCastDistance = 5f;
			freezeOnSettle.StartDelay = 2f;
		}
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("AddFreezeOnSettle done.");
	}

	internal static void AddAlignToFloor(GameObject targetGameObject)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("AddAlignToFloor started...");
		if ((Object)(object)targetGameObject.GetComponent<AlignToFloorOnStart>() == (Object)null)
		{
			targetGameObject.AddComponent<AlignToFloorOnStart>();
		}
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("AddAlignToFloor done.");
	}

	internal static void ResizeCollider(GameObject targetGameObject, Vector3 colliderCenter, Vector3 colliderSize)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("ResizeCollider started...");
		BoxCollider componentInChildren = targetGameObject.GetComponentInChildren<BoxCollider>(true);
		if ((componentInChildren) != null)
		{
			componentInChildren.center = colliderCenter;
			componentInChildren.size = colliderSize;
		}
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("ResizeCollider done.");
	}

	internal static void RemoveOldModel(GameObject targetGameObject, string modelNameHint)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("RemoveOldModel started...");
		GameObject val = Radical.FindChild(targetGameObject, modelNameHint);
		if ((Object)(object)val != (Object)null)
		{
			Object.Destroy(val);
		}
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("RemoveOldModel done.");
	}

	internal static void ConfigureSkyApplier(GameObject targetGameObject)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("ConfigureSkyApplier started...");
		targetGameObject.GetComponent<Pet>();
		SkyApplier val = Radical.EnsureComponent<SkyApplier>(targetGameObject);
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("Pet: ConfigureSkyApplier added SkyApplier component.");
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("Pet: ConfigureSkyApplier setting SkyApplier Sky.");
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("Pet: ConfigureSkyApplier updating renderers...");
		Renderer[] componentsInChildren = targetGameObject.GetComponentsInChildren<Renderer>(true);
		SubnauticaPetsPlugin.ModDebugLog.LogDebug($"Pet: ConfigureSkyApplier found {componentsInChildren.Length} renderers...");
		val.dynamic = false;
		if (componentsInChildren.Length != 0)
		{
			val.renderers = componentsInChildren;
		}
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("ConfigureSkyApplier done.");
	}

	internal static void PreventFloatingOnDeath(GameObject targetGameObject)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("PreventFloatingOnDeath started...");
		targetGameObject.DestroyComponentsInChildren<CreatureDeath>();
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("PreventFloatingOnDeath done.");
	}

	private static Behaviour[] RemoveBehaviourItem(Behaviour[] array, Type typeToRemove)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("RemoveBehaviourItem started...");
		List<Behaviour> list = new List<Behaviour>(array);
		Behaviour item = list.Find((Behaviour x) => ((object)x).GetType() == typeToRemove);
		list.Remove(item);
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("RemoveBehaviourItem done.");
		return list.ToArray();
	}

	internal static void ConfigureDatabankEntry(string encyKey, string encyPath, string mainImageTextureName, string popupImageTextureName)
	{
		Object objectFromAssetBundle = SubnauticaPetsPlugin.ModAssetUtils.GetObjectFromAssetBundle<Texture2D>(mainImageTextureName, activeState: true);
		Texture2D val = (Texture2D)(object)((objectFromAssetBundle is Texture2D) ? objectFromAssetBundle : null);
		Object objectFromAssetBundle2 = SubnauticaPetsPlugin.ModAssetUtils.GetObjectFromAssetBundle<Sprite>(popupImageTextureName, activeState: true);
		Sprite val2 = (Sprite)(object)((objectFromAssetBundle2 is Sprite) ? objectFromAssetBundle2 : null);
		if ((val2) == null)
		{
			Object objectFromAssetBundle3 = SubnauticaPetsPlugin.ModAssetUtils.GetObjectFromAssetBundle<Texture2D>(popupImageTextureName, activeState: true);
			Texture2D texture = (Texture2D)(object)((objectFromAssetBundle3 is Texture2D) ? objectFromAssetBundle3 : null);
			val2 = SubnauticaPetsPlugin.ModAssetUtils.GetSpriteFromTexture(texture);
		}
		PDAHandler.AddEncyclopediaEntry(encyKey, encyPath, (string)null, (string)null, val, val2, (FMODAsset)null, (FMODAsset)null);
	}

	public static void RegisterCustomPet(PrefabInfo prefabInfo, string classId, string bundlePrefabName, string audioClipName, TechType techType, TechType dnaTechType)
	{
		CustomPrefab val = new CustomPrefab(prefabInfo);
		Object objectFromAssetBundle = SubnauticaPetsPlugin.ModAssetUtils.GetObjectFromAssetBundle<GameObject>(bundlePrefabName, activeState: false);
		GameObject val2 = (GameObject)((objectFromAssetBundle is GameObject) ? objectFromAssetBundle : null);
		if ((object)val2 == null)
		{
			SubnauticaPetsPlugin.ModDebugLog.LogError("RegisterCustomPet: prefab not found in bundle: " + bundlePrefabName);
			return;
		}
		GameObject gameObject = ((Component)val2.transform.Find("model")).gameObject;
		val2.transform.Find("Eyes");
		PrefabUtils.AddBasicComponents(val2, classId, prefabInfo.TechType, CellLevel.Medium);
		PrefabUtils.AddConstructable(val2, prefabInfo.TechType, (ConstructableFlags)8, gameObject);
		PrefabUtils.AddVFXFabricating(val2, "model", -0.2f, 0.9f, new Vector3(0f, 0f, 0f), 0.7f, new Vector3(0f, 0f, 0f));
		((Behaviour)val2.GetComponent<LargeWorldEntity>()).enabled = false;
		MaterialUtils.ApplySNShaders(val2, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
		AddPetComponent(val2);
		AddCustomPetComponents(val2, audioClipName, "bus:/master/SFX_for_pause/PDA_pause/all/SFX/creatures surface", 10f);
		AddPetHandTarget(val2);
		val.SetGameObject(val2);
		val2.SetActive(false);
		RecipeData val3 = null;
		val3 = ((SubnauticaPetsPlugin.ConfigFile.ModMode != 0) ? new RecipeData((Ingredient[])(object)new Ingredient[1]
		{
			new Ingredient(TechType.Titanium, 1)
		}) : (((int)dnaTechType == 0) ? new RecipeData((Ingredient[])(object)new Ingredient[3]
		{
			new Ingredient(TechType.Gold, 1),
			new Ingredient(TechType.Titanium, 1),
			new Ingredient(TechType.Salt, 1)
		}) : new RecipeData((Ingredient[])(object)new Ingredient[4]
		{
			new Ingredient(TechType.Gold, 1),
			new Ingredient(TechType.Titanium, 1),
			new Ingredient(TechType.Salt, 1),
			new Ingredient(dnaTechType, 2)
		})));
		GadgetExtensions.SetRecipe((ICustomPrefab)(object)val, val3);
		val.Register();
	}

	internal static void ConfigureCreature(GameObject targetGameObject)
	{
		Creature component = targetGameObject.GetComponent<Creature>();
		Pet component2 = targetGameObject.GetComponent<Pet>();
		if ((component2) != null)
		{
			if ((component) != null)
			{
				SubnauticaPetsPlugin.ModDebugLog.LogDebug($"ConfigureCreature: Creature.SetScale set to {component2.ScaleFactor}.");
				component.SetScale(component2.ScaleFactor);
			}
			else
			{
				SubnauticaPetsPlugin.ModDebugLog.LogDebug($"ConfigureCreature: Transform scale set to {component2.ScaleFactor}.");
				targetGameObject.transform.localScale = Vector3.one * component2.ScaleFactor;
			}
		}
	}

	internal static void DestroyEmpAttack(GameObject targetGameObject)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("DestroyEmpAttack started...");
		targetGameObject.DestroyComponentsInChildren<EMPAttack>();
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("DestroyEmpAttack done.");
	}

	internal static void DestroyAttackLastTarget(GameObject targetGameObject)
	{
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("DestroyAttackLastTarget started...");
		targetGameObject.DestroyComponentsInChildren<AttackLastTarget>();
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("DestroyAttackLastTarget done.");
	}
}
