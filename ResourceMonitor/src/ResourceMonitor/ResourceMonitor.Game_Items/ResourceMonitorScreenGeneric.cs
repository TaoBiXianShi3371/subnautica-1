using System.Diagnostics.CodeAnalysis;
using Nautilus.Assets;
using RamuneLib.Utils;
using ResourceMonitor.Components;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ResourceMonitor.Game_Items;

public abstract class ResourceMonitorScreenGeneric : CustomPrefab
{
	[SetsRequiredMembers]
	protected ResourceMonitorScreenGeneric(string classId, string friendlyName, string description)
		: base(classId, friendlyName, description, ImageUtils.GetSprite(classId))
	{
	}

	public GameObject GetGameObject()
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		GameObject val = Object.Instantiate<GameObject>(EntryPoint.RESOURCE_MONITOR_DISPLAY_MODEL);
		GameObject gameObject = ((Component)val.transform.GetChild(0)).gameObject;
		Shader shader = Shader.Find("MarmosetUBER");
		Renderer[] componentsInChildren = val.GetComponentsInChildren<Renderer>();
		Renderer[] array = componentsInChildren;
		foreach (Renderer val2 in array)
		{
			val2.material.shader = shader;
		}
		SkyApplier val3 = val.AddComponent<SkyApplier>();
		val3.renderers = componentsInChildren;
		val3.anchorSky = (Skies)0;
		Constructable val4 = val.AddComponent<Constructable>();
		val4.allowedOnWall = true;
		val4.allowedInSub = true;
		val4.allowedOnGround = false;
		val4.allowedOutside = false;
		val4.model = gameObject;
		DestroyPhysicsComponents(val);
		BoxCollider val5 = Radical.EnsureComponent<BoxCollider>(val);
		val5.center = new Vector3(0f, 0f, 0.14f);
		val5.size = new Vector3(0.2f, 0.2f, 0.2f);
		PrefabInfo info = ((CustomPrefab)this).Info;
		val4.techType = (info).TechType;
		val.AddComponent<ConstructableBounds>();
		TechTag obj = val.AddComponent<TechTag>();
		info = ((CustomPrefab)this).Info;
		obj.type = (info).TechType;
		PrefabIdentifier obj2 = val.AddComponent<PrefabIdentifier>();
		info = ((CustomPrefab)this).Info;
		((UniqueIdentifier)obj2).ClassId = (info).ClassID;
		val.AddComponent<VFXSurface>();
		val.AddComponent<ResourceMonitorLogic>();
		return val;
	}

	private static void DestroyPhysicsComponents(GameObject gameObject)
	{
		Rigidbody component = gameObject.GetComponent<Rigidbody>();
		WorldForces component2 = gameObject.GetComponent<WorldForces>();
		Object.DestroyImmediate(component);
		Object.DestroyImmediate(component2);
	}

	protected abstract int GetNumberOfIngredientsRequired();
}
