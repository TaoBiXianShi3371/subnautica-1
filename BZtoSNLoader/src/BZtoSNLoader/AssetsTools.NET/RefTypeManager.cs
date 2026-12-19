using System.Collections.Generic;
using AssetsTools.NET.Extra;

namespace AssetsTools.NET;

internal class RefTypeManager
{
	private Dictionary<AssetTypeReference, AssetTypeTemplateField> typeTreeLookup;

	private Dictionary<AssetTypeReference, AssetTypeTemplateField> monoTemplateLookup;

	private IMonoBehaviourTemplateGenerator monoTemplateGenerator;

	private UnityVersion unityVersion;

	public RefTypeManager()
	{
		typeTreeLookup = new Dictionary<AssetTypeReference, AssetTypeTemplateField>();
		monoTemplateLookup = new Dictionary<AssetTypeReference, AssetTypeTemplateField>();
	}

	public void Clear()
	{
		typeTreeLookup.Clear();
		monoTemplateLookup.Clear();
	}

	public void FromTypeTree(AssetsFileMetadata metadata, IDictionary<Hash128, TypeTreeBlob> typeBlobLookup = null)
	{
		if (!metadata.TypeTreeEnabled || metadata.RefTypes == null)
		{
			return;
		}
		foreach (TypeTreeType refType in metadata.RefTypes)
		{
			if (!refType.IsRefType)
			{
				continue;
			}
			AssetTypeTemplateField assetTypeTemplateField;
			if (refType.TypeBlobIsDefinition)
			{
				assetTypeTemplateField = new AssetTypeTemplateField();
				assetTypeTemplateField.FromTypeTree(refType);
				RemoveRedundantRegistry(assetTypeTemplateField);
			}
			else
			{
				if (typeBlobLookup == null || !typeBlobLookup.TryGetValue(refType.ExtTypeHash, out var value))
				{
					continue;
				}
				assetTypeTemplateField = new AssetTypeTemplateField();
				assetTypeTemplateField.FromTypeBlob(value);
				RemoveRedundantRegistry(assetTypeTemplateField);
			}
			typeTreeLookup[refType.TypeReference] = assetTypeTemplateField;
		}
	}

	public void WithMonoTemplateGenerator(AssetsFileMetadata metadata, IMonoBehaviourTemplateGenerator monoTemplateGenerator, IDictionary<AssetTypeReference, AssetTypeTemplateField> monoTemplateFieldCache = null)
	{
		this.monoTemplateGenerator = monoTemplateGenerator;
		unityVersion = new UnityVersion(metadata.UnityVersion);
		monoTemplateLookup = ((monoTemplateFieldCache != null) ? new Dictionary<AssetTypeReference, AssetTypeTemplateField>(monoTemplateFieldCache) : new Dictionary<AssetTypeReference, AssetTypeTemplateField>());
	}

	public AssetTypeTemplateField GetTemplateField(AssetTypeReference type)
	{
		if (type == null || (string.IsNullOrEmpty(type.ClassName) && string.IsNullOrEmpty(type.Namespace) && string.IsNullOrEmpty(type.AsmName)) || type.Equals(AssetTypeReference.TERMINUS))
		{
			return null;
		}
		if (typeTreeLookup.TryGetValue(type, out var value))
		{
			return value;
		}
		if (monoTemplateGenerator != null)
		{
			if (monoTemplateLookup.TryGetValue(type, out value))
			{
				return value;
			}
			value = new AssetTypeTemplateField
			{
				Name = "Base",
				Type = type.ClassName,
				ValueType = AssetValueType.None,
				IsArray = false,
				IsAligned = false,
				HasValue = false,
				Children = new List<AssetTypeTemplateField>(0)
			};
			value = monoTemplateGenerator.GetTemplateField(value, type.AsmName, type.Namespace, type.ClassName, unityVersion);
			if (value != null)
			{
				RemoveRedundantRegistry(value);
				monoTemplateLookup[type] = value;
				return value;
			}
		}
		return null;
	}

	private void RemoveRedundantRegistry(AssetTypeTemplateField templateField)
	{
		if (templateField.Children.Count != 0)
		{
			int index = templateField.Children.Count - 1;
			if (templateField[index].ValueType == AssetValueType.ManagedReferencesRegistry)
			{
				templateField.Children.RemoveAt(index);
			}
		}
	}
}
