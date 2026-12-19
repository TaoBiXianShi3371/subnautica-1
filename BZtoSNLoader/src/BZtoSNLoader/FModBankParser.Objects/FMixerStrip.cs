using System;
using System.IO;

namespace FModBankParser.Objects;

internal readonly struct FMixerStrip
{
	public readonly float Volume;

	public readonly float Pitch;

	public readonly FModGuid[] VCAs;

	public FMixerStrip(BinaryReader Ar)
	{
		VCAs = Array.Empty<FModGuid>();
		Ar.ReadUInt16();
		Volume = Ar.ReadSingle();
		Pitch = Ar.ReadSingle();
		if (FModReader.Version >= 108)
		{
			VCAs = FModReader.ReadElemListImp<FModGuid>(Ar);
		}
	}
}
