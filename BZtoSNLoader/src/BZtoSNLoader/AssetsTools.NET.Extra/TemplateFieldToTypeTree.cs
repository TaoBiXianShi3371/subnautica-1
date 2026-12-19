using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AssetsTools.NET.Extra;

internal class TemplateFieldToTypeTree
{
	private uint stringTablePos;

	private Dictionary<string, uint> stringTableLookup;

	private Dictionary<string, uint> commonStringTableLookup;

	private List<TypeTreeNode> typeTreeNodes;

	public static TypeTreeType Convert(AssetTypeTemplateField baseField, int typeId, ushort scriptIndex = ushort.MaxValue, string[] commonStrings = null)
	{
		return new TemplateFieldToTypeTree().ConvertInternal(baseField, typeId, scriptIndex, commonStrings);
	}

	public TypeTreeType ConvertInternal(AssetTypeTemplateField baseField, int typeId, ushort scriptIndex = ushort.MaxValue, string[] commonStrings = null)
	{
		TypeTreeType typeTreeType = new TypeTreeType
		{
			TypeId = typeId,
			ScriptTypeIndex = scriptIndex,
			IsStrippedType = false,
			ScriptIdHash = Hash128.NewBlankHash(),
			TypeHash = Hash128.NewBlankHash(),
			TypeDependencies = new int[0]
		};
		stringTablePos = 0u;
		stringTableLookup = new Dictionary<string, uint>();
		commonStringTableLookup = new Dictionary<string, uint>();
		typeTreeNodes = new List<TypeTreeNode>();
		InitializeDefaultStringTableIndices(commonStrings);
		ConvertFields(baseField, 0);
		StringBuilder stringBuilder = new StringBuilder();
		foreach (KeyValuePair<string, uint> item in stringTableLookup.OrderBy((KeyValuePair<string, uint> n) => n.Value).ToList())
		{
			stringBuilder.Append(item.Key + "\0");
		}
		typeTreeType.StringBuffer = stringBuilder.ToString();
		typeTreeType.Nodes = typeTreeNodes;
		typeTreeType.TypeHash = ComputeHash(typeTreeType);
		return typeTreeType;
	}

	private void InitializeDefaultStringTableIndices(string[] commonStrings)
	{
		int num = 0;
		if (commonStrings == null || commonStrings.Length == 0)
		{
			return;
		}
		foreach (string text in commonStrings)
		{
			if (text != string.Empty)
			{
				commonStringTableLookup.Add(text, (uint)num);
				num += text.Length + 1;
			}
		}
	}

	private void ConvertFields(AssetTypeTemplateField templateField, int depth)
	{
		string name = templateField.Name;
		string type = templateField.Type;
		uint nameStrOffset;
		if (stringTableLookup.ContainsKey(name))
		{
			nameStrOffset = stringTableLookup[name];
		}
		else if (commonStringTableLookup.ContainsKey(name))
		{
			nameStrOffset = commonStringTableLookup[name] + 2147483648u;
		}
		else
		{
			nameStrOffset = stringTablePos;
			stringTableLookup.Add(name, stringTablePos);
			stringTablePos += (uint)(name.Length + 1);
		}
		uint typeStrOffset;
		if (stringTableLookup.ContainsKey(type))
		{
			typeStrOffset = stringTableLookup[type];
		}
		else if (commonStringTableLookup.ContainsKey(type))
		{
			typeStrOffset = commonStringTableLookup[type] + 2147483648u;
		}
		else
		{
			typeStrOffset = stringTablePos;
			stringTableLookup.Add(type, stringTablePos);
			stringTablePos += (uint)(type.Length + 1);
		}
		typeTreeNodes.Add(new TypeTreeNode
		{
			Level = (byte)depth,
			MetaFlags = GetMetaFlags(templateField),
			Index = (uint)typeTreeNodes.Count,
			TypeFlags = GetTypeFlags(templateField),
			NameStrOffset = nameStrOffset,
			ByteSize = GetByteSize(templateField),
			TypeStrOffset = typeStrOffset,
			Version = templateField.Version
		});
		foreach (AssetTypeTemplateField child in templateField.Children)
		{
			ConvertFields(child, depth + 1);
		}
	}

	private uint GetMetaFlags(AssetTypeTemplateField templateField)
	{
		if (!templateField.IsAligned)
		{
			return 0u;
		}
		return 16384u;
	}

	private TypeTreeNodeFlags GetTypeFlags(AssetTypeTemplateField templateField)
	{
		TypeTreeNodeFlags typeTreeNodeFlags = TypeTreeNodeFlags.None;
		if (templateField.IsArray)
		{
			typeTreeNodeFlags |= TypeTreeNodeFlags.Array;
		}
		return typeTreeNodeFlags;
	}

	private int GetByteSize(AssetTypeTemplateField templateField)
	{
		return templateField.ValueType switch
		{
			AssetValueType.Bool => 1, 
			AssetValueType.Int8 => 1, 
			AssetValueType.UInt8 => 1, 
			AssetValueType.Int16 => 2, 
			AssetValueType.UInt16 => 2, 
			AssetValueType.Int32 => 4, 
			AssetValueType.UInt32 => 4, 
			AssetValueType.Int64 => 8, 
			AssetValueType.UInt64 => 8, 
			AssetValueType.Float => 4, 
			AssetValueType.Double => 8, 
			_ => -1, 
		};
	}

	private static Hash128 ComputeHash(TypeTreeType typeTree)
	{
		MD4 mD = new MD4();
		Update(typeTree, mD);
		return new Hash128(mD.Digest());
	}

	private static void Update(TypeTreeType typeTree, MD4 md4)
	{
		List<TypeTreeNode>.Enumerator enumerator = typeTree.Nodes.GetEnumerator();
		while (enumerator.MoveNext())
		{
			TypeTreeNode current = enumerator.Current;
			md4.Update(Encoding.UTF8.GetBytes(current.GetTypeString(typeTree.StringBufferBytes)));
			md4.Update(Encoding.UTF8.GetBytes(current.GetNameString(typeTree.StringBufferBytes)));
			md4.Update(BitConverter.GetBytes(current.ByteSize));
			md4.Update(BitConverter.GetBytes(System.Convert.ToInt32(current.TypeFlags)));
			md4.Update(BitConverter.GetBytes(System.Convert.ToInt32(current.Version)));
			md4.Update(BitConverter.GetBytes(System.Convert.ToInt32(current.MetaFlags & 0x4000u)));
		}
	}
}
