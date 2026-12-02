using System.Diagnostics.CodeAnalysis;
using System.Collections;
using System.Collections.Generic;
using Common;
using NautilusExpander;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ModdedArmsHelper.API;

public abstract class SpawnableArmFragment : ModPrefab_Fragment
{
	private static readonly Dictionary<ArmTemplate, TechType> ArmFragmentTypes = new Dictionary<ArmTemplate, TechType>
	{
		{
			ArmTemplate.ClawArm,
			(TechType)2123
		},
		{
			ArmTemplate.DrillArm,
			(TechType)2123
		},
		{
			ArmTemplate.GrapplingArm,
			(TechType)2125
		},
		{
			ArmTemplate.PropulsionArm,
			(TechType)2124
		},
		{
			ArmTemplate.TorpedoArm,
			(TechType)2126
		}
	};

	public ArmTemplate ArmFragmentTemplate { get; private set; }

[SetsRequiredMembers]
	protected SpawnableArmFragment(string techTypeName, string friendlyName, ArmTemplate fragmentTemplate, string prefabFilePath, float scanTime = 3f, int totalFragments = 3)
		: base(techTypeName, friendlyName, ArmFragmentTypes[fragmentTemplate], prefabFilePath, (EntitySlot.Type)1, prefabZUp: false, (LargeWorldEntity.CellLevel)1, new Vector3(0.8f, 0.8f, 0.8f), scanTime, totalFragments)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		ArmFragmentTemplate = fragmentTemplate;
	}

	protected override IEnumerator ModifyGameObjectAsync(IOut<bool> success)
	{
		if (ArmFragmentTemplate == ArmTemplate.ClawArm)
		{
			Main.armsGraphics.ArmsTemplateCache.TryGetValue(ArmTemplate.ClawArm, out var value);
			SkinnedMeshRenderer componentInChildren = value.GetComponentInChildren<SkinnedMeshRenderer>();
			Mesh sharedMesh = componentInChildren.sharedMesh;
			base.GameObjectClone.GetComponentInChildren<MeshFilter>().sharedMesh = Object.Instantiate<Mesh>(sharedMesh);
			((Renderer)base.GameObjectClone.GetComponentInChildren<MeshRenderer>()).materials = (Material[])((Renderer)componentInChildren).materials.Clone();
		}
		base.GameObjectClone.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
		TaskResult<bool> val = new TaskResult<bool>();
		CoroutineTask<bool> modifyRequest = new CoroutineTask<bool>(PostModifyGameObjectAsync((IOut<bool>)(object)val), val);
		yield return modifyRequest;
		if (!modifyRequest.GetResult())
		{
			SNLogger.Error("PostModifyGameObjectAsync failed!");
		}
		else
		{
			success.Set(true);
		}
	}

	protected abstract IEnumerator PostModifyGameObjectAsync(IOut<bool> success);
}
