using System;
using System.Collections.Generic;
using AssetsTools.NET.Extra;

namespace AssetsTools.NET;

internal class ClassPackageTypeTree
{
	public DateTime CreationTime { get; set; }

	public List<UnityVersion> Versions { get; set; }

	public List<ClassPackageClassInfo> ClassInformation { get; set; }

	public ClassPackageCommonString CommonString { get; set; }

	public List<ClassPackageTypeNode> Nodes { get; set; }

	public ClassDatabaseStringTable StringTable { get; set; }

	public void Read(AssetsFileReader reader, byte fileVersion)
	{
		CreationTime = DateTime.FromBinary(reader.ReadInt64());
		int num = reader.ReadInt32();
		Versions = new List<UnityVersion>(num);
		for (int i = 0; i < num; i++)
		{
			Versions.Add(UnityVersion.FromUInt64(reader.ReadUInt64()));
		}
		int num2 = reader.ReadInt32();
		ClassInformation = new List<ClassPackageClassInfo>();
		for (int j = 0; j < num2; j++)
		{
			ClassPackageClassInfo classPackageClassInfo = new ClassPackageClassInfo();
			classPackageClassInfo.Read(reader);
			ClassInformation.Add(classPackageClassInfo);
		}
		long position = reader.Position;
		CommonString = new ClassPackageCommonString();
		ClassPackageCommonString.Skip(reader, fileVersion);
		int num3 = reader.ReadInt32();
		Nodes = new List<ClassPackageTypeNode>(num3);
		for (int k = 0; k < num3; k++)
		{
			ClassPackageTypeNode classPackageTypeNode = new ClassPackageTypeNode();
			classPackageTypeNode.Read(reader);
			Nodes.Add(classPackageTypeNode);
		}
		StringTable = new ClassDatabaseStringTable();
		StringTable.Read(reader);
		reader.Position = position;
		CommonString.Read(reader, fileVersion, StringTable);
	}

	public void Write(AssetsFileWriter writer, byte fileVersion)
	{
		writer.Write(CreationTime.ToBinary());
		writer.Write(Versions.Count);
		for (int i = 0; i < Versions.Count; i++)
		{
			writer.Write(Versions[i].ToUInt64());
		}
		writer.Write(ClassInformation.Count);
		for (int j = 0; j < ClassInformation.Count; j++)
		{
			ClassInformation[j].Write(writer);
		}
		CommonString.Write(writer, fileVersion, StringTable);
		writer.Write(Nodes.Count);
		for (int k = 0; k < Nodes.Count; k++)
		{
			Nodes[k].Write(writer);
		}
		StringTable.Write(writer);
	}
}
