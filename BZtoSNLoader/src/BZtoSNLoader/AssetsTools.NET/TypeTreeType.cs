using System.Collections.Generic;
using System.Text;

namespace AssetsTools.NET;

internal class TypeTreeType
{
	public static readonly byte[] COMMON_STRING_TABLE = Encoding.UTF8.GetBytes("AABB\0AnimationClip\0AnimationCurve\0AnimationState\0Array\0Base\0BitField\0bitset\0bool\0char\0ColorRGBA\0Component\0data\0deque\0double\0dynamic_array\0FastPropertyName\0first\0float\0Font\0GameObject\0Generic Mono\0GradientNEW\0GUID\0GUIStyle\0int\0list\0long long\0map\0Matrix4x4f\0MdFour\0MonoBehaviour\0MonoScript\0m_ByteSize\0m_Curve\0m_EditorClassIdentifier\0m_EditorHideFlags\0m_Enabled\0m_ExtensionPtr\0m_GameObject\0m_Index\0m_IsArray\0m_IsStatic\0m_MetaFlag\0m_Name\0m_ObjectHideFlags\0m_PrefabInternal\0m_PrefabParentObject\0m_Script\0m_StaticEditorFlags\0m_Type\0m_Version\0Object\0pair\0PPtr<Component>\0PPtr<GameObject>\0PPtr<Material>\0PPtr<MonoBehaviour>\0PPtr<MonoScript>\0PPtr<Object>\0PPtr<Prefab>\0PPtr<Sprite>\0PPtr<TextAsset>\0PPtr<Texture>\0PPtr<Texture2D>\0PPtr<Transform>\0Prefab\0Quaternionf\0Rectf\0RectInt\0RectOffset\0second\0set\0short\0size\0SInt16\0SInt32\0SInt64\0SInt8\0staticvector\0string\0TextAsset\0TextMesh\0Texture\0Texture2D\0Transform\0TypelessData\0UInt16\0UInt32\0UInt64\0UInt8\0unsigned int\0unsigned long long\0unsigned short\0vector\0Vector2f\0Vector3f\0Vector4f\0m_ScriptingClassIdentifier\0Gradient\0Type*\0int2_storage\0int3_storage\0BoundsInt\0m_CorrespondingSourceObject\0m_PrefabInstance\0m_PrefabAsset\0FileSize\0Hash128\0RenderingLayerMask\0fixed_array\0EntityId\0LoadableObjectId\0LoadableSceneId\0");

	public int TypeId { get; set; }

	public bool IsStrippedType { get; set; }

	public ushort ScriptTypeIndex { get; set; }

	public Hash128 ScriptIdHash { get; set; }

	public Hash128 TypeHash { get; set; }

	public Hash128 ExtTypeHash { get; set; }

	public bool TypeBlobIsDefinition { get; set; }

	public TypeTreeBlob TypeBlob { get; set; }

	public bool IsRefType { get; set; }

	public int[] TypeDependencies { get; set; }

	public AssetTypeReference TypeReference { get; set; }

	public List<TypeTreeNode> Nodes
	{
		get
		{
			return TypeBlob.Nodes;
		}
		set
		{
			TypeBlob.Nodes = value;
		}
	}

	public byte[] StringBufferBytes
	{
		get
		{
			return TypeBlob.StringBufferBytes;
		}
		set
		{
			TypeBlob.StringBufferBytes = value;
		}
	}

	public string StringBuffer
	{
		get
		{
			if (TypeBlob.StringBufferBytes == null)
			{
				return null;
			}
			return Encoding.UTF8.GetString(TypeBlob.StringBufferBytes);
		}
		set
		{
			TypeBlob.StringBufferBytes = Encoding.UTF8.GetBytes(value);
		}
	}

	public void Read(AssetsFileReader reader, uint version, bool hasTypeTree, bool isRefType)
	{
		TypeId = reader.ReadInt32();
		if (version >= 16)
		{
			IsStrippedType = reader.ReadBoolean();
		}
		if (version >= 17)
		{
			ScriptTypeIndex = reader.ReadUInt16();
		}
		else
		{
			ScriptTypeIndex = ushort.MaxValue;
		}
		if ((version < 17 && TypeId < 0) || (version >= 17 && TypeId == 114) || (isRefType && ScriptTypeIndex != ushort.MaxValue))
		{
			ScriptIdHash = new Hash128(reader);
		}
		TypeHash = new Hash128(reader);
		IsRefType = isRefType;
		if (!hasTypeTree)
		{
			return;
		}
		bool flag;
		if (version >= 23)
		{
			ExtTypeHash = new Hash128(reader);
			int num = reader.ReadInt32();
			TypeBlobIsDefinition = num != 0;
			flag = TypeBlobIsDefinition;
		}
		else
		{
			ExtTypeHash = Hash128.NewBlankHash();
			TypeBlobIsDefinition = true;
			int num = 0;
			flag = true;
		}
		if (flag)
		{
			TypeBlob = new TypeTreeBlob();
			TypeBlob.Read(reader, version);
		}
		else
		{
			TypeBlob = new TypeTreeBlob
			{
				Nodes = new List<TypeTreeNode>(),
				StringBufferBytes = new byte[0]
			};
		}
		if (version < 21)
		{
			return;
		}
		if (!isRefType)
		{
			int num2 = reader.ReadInt32();
			TypeDependencies = new int[num2];
			for (int i = 0; i < num2; i++)
			{
				TypeDependencies[i] = reader.ReadInt32();
			}
		}
		else
		{
			TypeReference = new AssetTypeReference();
			TypeReference.ReadMetadata(reader);
		}
	}

	public void Write(AssetsFileWriter writer, uint version, bool hasTypeTree)
	{
		writer.Write(TypeId);
		if (version >= 16)
		{
			writer.Write(IsStrippedType);
		}
		if (version >= 17)
		{
			writer.Write(ScriptTypeIndex);
		}
		if ((version < 17 && TypeId < 0) || (version >= 17 && TypeId == 114) || (IsRefType && ScriptTypeIndex != ushort.MaxValue))
		{
			writer.Write(ScriptIdHash.data);
		}
		writer.Write(TypeHash.data);
		if (!hasTypeTree)
		{
			return;
		}
		long num = 0L;
		bool flag;
		if (version >= 23)
		{
			writer.Write(ExtTypeHash.data);
			writer.Write(0);
			num = writer.Position;
			flag = TypeBlobIsDefinition;
		}
		else
		{
			flag = true;
		}
		if (flag)
		{
			TypeBlob.Write(writer, version);
			if (version >= 23)
			{
				long position = writer.Position;
				int value = (int)(writer.Position - num);
				writer.Position = num - 4;
				writer.Write(value);
				writer.Position = position;
			}
		}
		if (version < 21)
		{
			return;
		}
		if (!IsRefType)
		{
			writer.Write(TypeDependencies.Length);
			for (int i = 0; i < TypeDependencies.Length; i++)
			{
				writer.Write(TypeDependencies[i]);
			}
		}
		else
		{
			TypeReference.WriteMetadata(writer);
		}
	}

	public long GetSize(uint version, bool hasTypeTree)
	{
		long num = 0L;
		num += 4;
		if (version >= 16)
		{
			num++;
		}
		if (version >= 17)
		{
			num += 2;
		}
		if ((version < 17 && TypeId < 0) || (version >= 17 && TypeId == 114) || (IsRefType && ScriptTypeIndex != ushort.MaxValue))
		{
			num += 16;
		}
		num += 16;
		if (hasTypeTree)
		{
			num += 4;
			num += 4;
			num += TypeTreeNode.GetSize(version) * Nodes.Count;
			num += StringBufferBytes.Length;
			if (version >= 21)
			{
				if (!IsRefType)
				{
					num += 4;
					num += TypeDependencies.Length * 4;
				}
				else
				{
					num += TypeReference.ClassName.Length + 1;
					num += TypeReference.Namespace.Length + 1;
					num += TypeReference.AsmName.Length + 1;
				}
			}
		}
		return num;
	}
}
