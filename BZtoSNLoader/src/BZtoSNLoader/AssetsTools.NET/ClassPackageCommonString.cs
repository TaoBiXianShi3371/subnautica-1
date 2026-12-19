using System;
using System.Collections.Generic;
using AssetsTools.NET.Extra;

namespace AssetsTools.NET;

internal class ClassPackageCommonString
{
	public List<KeyValuePair<UnityVersion, ClassPackageCommonStringEntry[]>> VersionInformation { get; set; }

	public void Read(AssetsFileReader reader, byte fileVersion, ClassDatabaseStringTable stringTable)
	{
		if (fileVersion >= 2)
		{
			int num = reader.ReadInt32();
			VersionInformation = new List<KeyValuePair<UnityVersion, ClassPackageCommonStringEntry[]>>(num);
			for (int i = 0; i < num; i++)
			{
				UnityVersion key = UnityVersion.FromUInt64(reader.ReadUInt64());
				int num2 = reader.ReadInt32();
				ClassPackageCommonStringEntry[] array = new ClassPackageCommonStringEntry[num2];
				for (int j = 0; j < num2; j++)
				{
					array[j] = default(ClassPackageCommonStringEntry);
					array[j].Read(reader);
				}
				KeyValuePair<UnityVersion, ClassPackageCommonStringEntry[]> item = new KeyValuePair<UnityVersion, ClassPackageCommonStringEntry[]>(key, array);
				VersionInformation.Add(item);
			}
		}
		else
		{
			if (fileVersion != 1)
			{
				return;
			}
			int num3 = reader.ReadInt32();
			VersionInformation = new List<KeyValuePair<UnityVersion, ClassPackageCommonStringEntry[]>>(num3);
			long position = reader.Position;
			reader.Position += 9 * num3;
			int num4 = reader.ReadInt32();
			List<ushort> list = new List<ushort>(num4);
			for (int k = 0; k < num4; k++)
			{
				list.Add(reader.ReadUInt16());
			}
			long position2 = reader.Position;
			reader.Position = position;
			for (int l = 0; l < num3; l++)
			{
				UnityVersion key2 = UnityVersion.FromUInt64(reader.ReadUInt64());
				byte b = reader.ReadByte();
				ClassPackageCommonStringEntry[] array2 = new ClassPackageCommonStringEntry[b];
				int num5 = 0;
				for (int m = 0; m < b; m++)
				{
					int num6 = list[m];
					int length = stringTable.Strings[num6].Length;
					array2[m] = new ClassPackageCommonStringEntry
					{
						Offset = (ushort)num5,
						StringIndex = (ushort)num6
					};
					num5 += length + 1;
				}
				KeyValuePair<UnityVersion, ClassPackageCommonStringEntry[]> item2 = new KeyValuePair<UnityVersion, ClassPackageCommonStringEntry[]>(key2, array2);
				VersionInformation.Add(item2);
			}
			reader.Position = position2;
		}
	}

	public void Write(AssetsFileWriter writer, byte fileVersion, ClassDatabaseStringTable stringTable)
	{
		if (fileVersion >= 2)
		{
			writer.Write(VersionInformation.Count);
			{
				foreach (KeyValuePair<UnityVersion, ClassPackageCommonStringEntry[]> item in VersionInformation)
				{
					writer.Write(item.Key.ToUInt64());
					ClassPackageCommonStringEntry[] value = item.Value;
					writer.Write(value.Length);
					for (int i = 0; i < value.Length; i++)
					{
						value[i].Write(writer);
					}
				}
				return;
			}
		}
		if (fileVersion != 1)
		{
			return;
		}
		List<ushort> list = new List<ushort>();
		List<int> list2 = new List<int>();
		int num = 0;
		foreach (KeyValuePair<UnityVersion, ClassPackageCommonStringEntry[]> item2 in VersionInformation)
		{
			ClassPackageCommonStringEntry[] value2 = item2.Value;
			for (int j = 0; j < value2.Length; j++)
			{
				ClassPackageCommonStringEntry classPackageCommonStringEntry = value2[j];
				if (j >= list.Count)
				{
					if (classPackageCommonStringEntry.Offset != num)
					{
						throw new ArgumentException($"Excepted string offset {num} " + $"but found conflicting offset {classPackageCommonStringEntry.Offset}.");
					}
					list.Add(classPackageCommonStringEntry.StringIndex);
					list2.Add(classPackageCommonStringEntry.Offset);
					int length = stringTable.Strings[classPackageCommonStringEntry.StringIndex].Length;
					num += length + 1;
				}
				else
				{
					if (classPackageCommonStringEntry.Offset != list2[j])
					{
						throw new ArgumentException($"Excepted string offset {num} " + $"but found conflicting offset {classPackageCommonStringEntry.Offset}.");
					}
					if (classPackageCommonStringEntry.StringIndex != list[j])
					{
						throw new ArgumentException($"Excepted string index {list[j]} " + $"but found conflicting index {classPackageCommonStringEntry.StringIndex}.");
					}
				}
			}
		}
		writer.Write(VersionInformation.Count);
		foreach (KeyValuePair<UnityVersion, ClassPackageCommonStringEntry[]> item3 in VersionInformation)
		{
			writer.Write(item3.Key.ToUInt64());
			writer.Write((byte)item3.Value.Length);
		}
		writer.Write(list.Count);
		for (int k = 0; k < list.Count; k++)
		{
			writer.Write(list[k]);
		}
	}

	public static void Skip(AssetsFileReader reader, byte fileVersion)
	{
		if (fileVersion >= 2)
		{
			int num = reader.ReadInt32();
			for (int i = 0; i < num; i++)
			{
				reader.Position += 8L;
				int num2 = reader.ReadInt32();
				reader.Position += ClassPackageCommonStringEntry.GetSize() * num2;
			}
		}
		else if (fileVersion == 1)
		{
			int num3 = reader.ReadInt32();
			reader.Position += 9 * num3;
			int num4 = reader.ReadInt32();
			reader.Position += 2 * num4;
		}
	}

	public ClassPackageCommonStringEntry[] GetStringEntriesForVersion(UnityVersion version)
	{
		if (VersionInformation.Count == 0)
		{
			return new ClassPackageCommonStringEntry[0];
		}
		ClassPackageCommonStringEntry[] value = VersionInformation[0].Value;
		for (int i = 0; i < VersionInformation.Count; i++)
		{
			if (VersionInformation[i].Key.ToUInt64() >= version.ToUInt64())
			{
				return value;
			}
			value = VersionInformation[i].Value;
		}
		return value;
	}
}
