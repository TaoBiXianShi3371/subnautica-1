#define DEBUG
using System.Diagnostics;
using System.IO;

namespace FModBankParser.Metadata;

internal readonly struct FFormatInfo
{
	public readonly int FileVersion;

	public readonly int CompatVersion;

	public FFormatInfo(BinaryReader Ar)
	{
		FileVersion = Ar.ReadInt32();
		int num = 146;
		if (FileVersion > num)
		{
			Debug.WriteLine($"FMod version 0x{FileVersion:X} is not supported, latest supported version is 0x{num:X}");
		}
		CompatVersion = Ar.ReadInt32();
	}
}
