using System;
using System.Collections.Generic;
using System.Linq;
using AssetsTools.NET.Extra;

namespace AssetsTools.NET;

internal class AssetTypeTemplateField
{
	public string Name { get; set; }

	public string Type { get; set; }

	public AssetValueType ValueType { get; set; }

	public bool IsArray { get; set; }

	public bool IsAligned { get; set; }

	public bool HasValue { get; set; }

	public ushort Version { get; set; }

	public List<AssetTypeTemplateField> Children { get; set; }

	public AssetTypeTemplateField this[string name]
	{
		get
		{
			if (name.Contains("."))
			{
				string[] array = name.Split('.');
				AssetTypeTemplateField assetTypeTemplateField = this;
				string[] array2 = array;
				foreach (string text in array2)
				{
					bool flag = false;
					foreach (AssetTypeTemplateField child in assetTypeTemplateField.Children)
					{
						if (child.Name == text)
						{
							flag = true;
							assetTypeTemplateField = child;
							break;
						}
					}
					if (!flag)
					{
						return null;
					}
				}
				return assetTypeTemplateField;
			}
			foreach (AssetTypeTemplateField child2 in Children)
			{
				if (child2.Name == name)
				{
					return child2;
				}
			}
			return null;
		}
	}

	public AssetTypeTemplateField this[int index] => Children[index];

	public void FromTypeTree(TypeTreeType typeTreeType)
	{
		TypeTreeBlob typeBlob = typeTreeType.TypeBlob;
		if (typeBlob == null || typeTreeType.TypeBlobIsDefinition)
		{
			int fieldIndex = 0;
			FromTypeTree(typeBlob, ref fieldIndex);
		}
	}

	public void FromTypeBlob(TypeTreeBlob typeTreeBlob)
	{
		int fieldIndex = 0;
		FromTypeTree(typeTreeBlob, ref fieldIndex);
	}

	private void FromTypeTree(TypeTreeBlob typeTreeBlob, ref int fieldIndex)
	{
		TypeTreeNode typeTreeNode = typeTreeBlob.Nodes[fieldIndex];
		Name = typeTreeNode.GetNameString(typeTreeBlob.StringBufferBytes);
		Type = typeTreeNode.GetTypeString(typeTreeBlob.StringBufferBytes);
		ValueType = AssetTypeValueField.GetValueTypeByTypeName(Type);
		IsArray = Net35Polyfill.HasFlag(typeTreeNode.TypeFlags, TypeTreeNodeFlags.Array);
		IsAligned = (typeTreeNode.MetaFlags & 0x4000) != 0;
		HasValue = ValueType != AssetValueType.None;
		Version = typeTreeNode.Version;
		Children = new List<AssetTypeTemplateField>();
		fieldIndex++;
		while (fieldIndex < typeTreeBlob.Nodes.Count)
		{
			if (typeTreeBlob.Nodes[fieldIndex].Level <= typeTreeNode.Level)
			{
				fieldIndex--;
				break;
			}
			AssetTypeTemplateField assetTypeTemplateField = new AssetTypeTemplateField();
			assetTypeTemplateField.FromTypeTree(typeTreeBlob, ref fieldIndex);
			Children.Add(assetTypeTemplateField);
			fieldIndex++;
		}
		if (ValueType == AssetValueType.String && !Children[0].IsArray && Children[0].ValueType != 0)
		{
			Type = "_string";
			ValueType = AssetValueType.None;
		}
		if (IsArray)
		{
			ValueType = ((Children[1].ValueType == AssetValueType.UInt8) ? AssetValueType.ByteArray : AssetValueType.Array);
		}
		Children.TrimExcess();
	}

	public void FromClassDatabase(ClassDatabaseFile cldbFile, ClassDatabaseType cldbType, bool preferEditor = false)
	{
		if (cldbType.EditorRootNode == null && cldbType.ReleaseRootNode == null)
		{
			throw new Exception("No root nodes were found!");
		}
		ClassDatabaseTypeNode preferredNode = cldbType.GetPreferredNode(preferEditor);
		FromClassDatabase(cldbFile.StringTable, preferredNode);
	}

	private void FromClassDatabase(ClassDatabaseStringTable strTable, ClassDatabaseTypeNode node)
	{
		Name = strTable.GetString(node.FieldName);
		Type = strTable.GetString(node.TypeName);
		if (Type == "SInt32")
		{
			Type = "int";
		}
		else if (Type == "UInt32")
		{
			Type = "unsigned int";
		}
		ValueType = AssetTypeValueField.GetValueTypeByTypeName(Type);
		IsArray = node.TypeFlags == 1;
		IsAligned = (node.MetaFlag & 0x4000) != 0;
		HasValue = ValueType != AssetValueType.None;
		Version = node.Version;
		Children = new List<AssetTypeTemplateField>(node.Children.Count);
		foreach (ClassDatabaseTypeNode child in node.Children)
		{
			AssetTypeTemplateField assetTypeTemplateField = new AssetTypeTemplateField();
			assetTypeTemplateField.FromClassDatabase(strTable, child);
			Children.Add(assetTypeTemplateField);
		}
		if (ValueType == AssetValueType.String && !Children[0].IsArray && Children[0].ValueType != 0)
		{
			Type = "_string";
			ValueType = AssetValueType.None;
		}
		if (IsArray)
		{
			ValueType = ((Children[1].ValueType == AssetValueType.UInt8) ? AssetValueType.ByteArray : AssetValueType.Array);
		}
	}

	public AssetTypeValueField MakeValue(AssetsFileReader reader, RefTypeManager refMan = null)
	{
		AssetTypeValueField valueField = new AssetTypeValueField
		{
			TemplateField = this
		};
		return ReadType(reader, valueField, refMan);
	}

	public AssetTypeValueField MakeValue(AssetsFileReader reader, long position, RefTypeManager refMan = null)
	{
		reader.Position = position;
		return MakeValue(reader, refMan);
	}

	public AssetTypeValueField ReadType(AssetsFileReader reader, AssetTypeValueField valueField, RefTypeManager refMan)
	{
		if (valueField.TemplateField.IsArray)
		{
			int count = valueField.TemplateField.Children.Count;
			if (count != 2)
			{
				throw new Exception($"Expected array to have two children, found {count} instead!");
			}
			AssetValueType valueType = valueField.TemplateField.Children[0].ValueType;
			if (valueType != AssetValueType.Int32 && valueType != AssetValueType.UInt32)
			{
				throw new Exception($"Expected int array size type, found {valueType} instead!");
			}
			if (valueField.TemplateField.ValueType == AssetValueType.ByteArray)
			{
				valueField.Children = new List<AssetTypeValueField>(0);
				int count2 = reader.ReadInt32();
				byte[] value = reader.ReadBytes(count2);
				if (valueField.TemplateField.IsAligned)
				{
					reader.Align();
				}
				valueField.Value = new AssetTypeValue(AssetValueType.ByteArray, value);
			}
			else
			{
				int num = reader.ReadInt32();
				valueField.Children = new List<AssetTypeValueField>(num);
				for (int i = 0; i < num; i++)
				{
					AssetTypeValueField assetTypeValueField = new AssetTypeValueField();
					assetTypeValueField.TemplateField = valueField.TemplateField.Children[1];
					valueField.Children.Add(ReadType(reader, assetTypeValueField, refMan));
				}
				valueField.Children.TrimExcess();
				if (valueField.TemplateField.IsAligned)
				{
					reader.Align();
				}
				AssetTypeArrayInfo assetTypeArrayInfo = default(AssetTypeArrayInfo);
				assetTypeArrayInfo.size = num;
				AssetTypeArrayInfo assetTypeArrayInfo2 = assetTypeArrayInfo;
				valueField.Value = new AssetTypeValue(AssetValueType.Array, assetTypeArrayInfo2);
			}
		}
		else
		{
			AssetValueType valueType2 = valueField.TemplateField.ValueType;
			if (valueType2 == AssetValueType.None)
			{
				int count3 = valueField.TemplateField.Children.Count;
				valueField.Children = new List<AssetTypeValueField>(count3);
				for (int j = 0; j < count3; j++)
				{
					AssetTypeValueField assetTypeValueField2 = new AssetTypeValueField();
					assetTypeValueField2.TemplateField = valueField.TemplateField.Children[j];
					valueField.Children.Add(ReadType(reader, assetTypeValueField2, refMan));
				}
				valueField.Children.TrimExcess();
				valueField.Value = null;
				if (valueField.TemplateField.IsAligned)
				{
					reader.Align();
				}
			}
			else
			{
				ReadPrimitiveType(reader, valueField, valueType2, refMan);
			}
		}
		return valueField;
	}

	public void ReadPrimitiveType(AssetsFileReader reader, AssetTypeValueField valueField, AssetValueType type, RefTypeManager refMan)
	{
		switch (type)
		{
		case AssetValueType.String:
		{
			valueField.Children = new List<AssetTypeValueField>(0);
			int count = reader.ReadInt32();
			valueField.Value = new AssetTypeValue(reader.ReadBytes(count), asString: true);
			reader.Align();
			return;
		}
		case AssetValueType.ManagedReferencesRegistry:
			ReadManagedReferencesRegistryType(reader, valueField, refMan);
			return;
		}
		if (valueField.TemplateField.Children.Count == 0)
		{
			valueField.Children = new List<AssetTypeValueField>(0);
			switch (type)
			{
			case AssetValueType.Int8:
				valueField.Value = new AssetTypeValue(reader.ReadSByte());
				break;
			case AssetValueType.UInt8:
				valueField.Value = new AssetTypeValue(reader.ReadByte());
				break;
			case AssetValueType.Bool:
				valueField.Value = new AssetTypeValue(reader.ReadBoolean());
				break;
			case AssetValueType.Int16:
				valueField.Value = new AssetTypeValue(reader.ReadInt16());
				break;
			case AssetValueType.UInt16:
				valueField.Value = new AssetTypeValue(reader.ReadUInt16());
				break;
			case AssetValueType.Int32:
				valueField.Value = new AssetTypeValue(reader.ReadInt32());
				break;
			case AssetValueType.UInt32:
				valueField.Value = new AssetTypeValue(reader.ReadUInt32());
				break;
			case AssetValueType.Int64:
				valueField.Value = new AssetTypeValue(reader.ReadInt64());
				break;
			case AssetValueType.UInt64:
				valueField.Value = new AssetTypeValue(reader.ReadUInt64());
				break;
			case AssetValueType.Float:
				valueField.Value = new AssetTypeValue(reader.ReadSingle());
				break;
			case AssetValueType.Double:
				valueField.Value = new AssetTypeValue(reader.ReadDouble());
				break;
			}
			if (valueField.TemplateField.IsAligned)
			{
				reader.Align();
			}
		}
		else if (type != 0)
		{
			throw new Exception("Cannot read value of field with children!");
		}
	}

	public void ReadManagedReferencesRegistryType(AssetsFileReader reader, AssetTypeValueField valueField, RefTypeManager refMan)
	{
		if (refMan == null)
		{
			throw new Exception("refMan must be non-null to deserialize objects with ref types.");
		}
		valueField.Children = new List<AssetTypeValueField>(0);
		ManagedReferencesRegistry managedReferencesRegistry = new ManagedReferencesRegistry();
		valueField.Value = new AssetTypeValue(managedReferencesRegistry);
		int count = valueField.TemplateField.Children.Count;
		if (count != 2)
		{
			throw new Exception($"Expected ManagedReferencesRegistry to have two children, found {count} instead!");
		}
		managedReferencesRegistry.version = reader.ReadInt32();
		managedReferencesRegistry.references = new List<AssetTypeReferencedObject>();
		if (managedReferencesRegistry.version == 1)
		{
			while (true)
			{
				AssetTypeReferencedObject assetTypeReferencedObject = MakeReferencedObject(reader, managedReferencesRegistry.version, managedReferencesRegistry.references.Count, refMan);
				if (!assetTypeReferencedObject.type.Equals(AssetTypeReference.TERMINUS))
				{
					managedReferencesRegistry.references.Add(assetTypeReferencedObject);
					continue;
				}
				break;
			}
		}
		else
		{
			int num = reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				AssetTypeReferencedObject item = MakeReferencedObject(reader, managedReferencesRegistry.version, -1, refMan);
				managedReferencesRegistry.references.Add(item);
			}
		}
	}

	public AssetTypeTemplateField Clone()
	{
		return new AssetTypeTemplateField
		{
			Name = Name,
			Type = Type,
			ValueType = ValueType,
			IsArray = IsArray,
			IsAligned = IsAligned,
			HasValue = HasValue,
			Children = Children.Select((AssetTypeTemplateField c) => c.Clone()).ToList()
		};
	}

	private AssetTypeReferencedObject MakeReferencedObject(AssetsFileReader reader, int registryVersion, int referenceIndex, RefTypeManager refMan)
	{
		AssetTypeReferencedObject assetTypeReferencedObject = new AssetTypeReferencedObject();
		if (registryVersion == 1)
		{
			assetTypeReferencedObject.rid = referenceIndex;
		}
		else
		{
			assetTypeReferencedObject.rid = reader.ReadInt64();
		}
		AssetTypeReference assetTypeReference = new AssetTypeReference();
		assetTypeReference.ReadAsset(reader);
		assetTypeReferencedObject.type = assetTypeReference;
		AssetTypeTemplateField templateField = refMan.GetTemplateField(assetTypeReference);
		if (templateField != null)
		{
			AssetTypeValueField valueField = new AssetTypeValueField
			{
				TemplateField = templateField
			};
			assetTypeReferencedObject.data = ReadType(reader, valueField, refMan);
		}
		else
		{
			assetTypeReferencedObject.data = AssetTypeValueField.DUMMY_FIELD;
		}
		return assetTypeReferencedObject;
	}

	public override string ToString()
	{
		return Type + " " + Name;
	}
}
