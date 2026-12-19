using UnityEngine.AddressableAssets;

namespace BelowZeroCreatures;

public class CustomGameObjectReference : AssetReferenceGameObject
{
	public CustomGameObjectReference(string classId)
		: base(classId)
	{
	}

	public override bool RuntimeKeyIsValid()
	{
		string value = ((AssetReference)this).RuntimeKey.ToString();
		return !string.IsNullOrEmpty(value);
	}
}
