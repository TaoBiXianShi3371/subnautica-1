using System.IO;

namespace FModBankParser.Metadata;

internal class SoundDataInfo
{
	public readonly struct FSoundDataHeader
	{
		public readonly uint FSBOffset;

		public readonly uint Length;

		public FSoundDataHeader(BinaryReader Ar)
		{
			FSBOffset = Ar.ReadUInt32();
			Length = Ar.ReadUInt32();
		}
	}

	public readonly FSoundDataHeader[] Header;

	public SoundDataInfo(BinaryReader Ar)
	{
		Header = FModReader.ReadElemListImp<FSoundDataHeader>(Ar);
	}
}
