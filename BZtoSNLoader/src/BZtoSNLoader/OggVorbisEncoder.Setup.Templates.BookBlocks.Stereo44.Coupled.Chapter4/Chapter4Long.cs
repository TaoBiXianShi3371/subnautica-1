namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.Chapter4;

internal class Chapter4Long : IStaticCodeBook
{
	public int Dimensions { get; } = 2;


	public byte[] LengthList { get; } = new byte[100]
	{
		4, 7, 11, 11, 11, 11, 10, 11, 12, 11,
		5, 2, 11, 5, 6, 6, 7, 9, 11, 12,
		11, 9, 6, 10, 6, 7, 8, 9, 10, 11,
		11, 5, 11, 7, 8, 8, 9, 11, 13, 14,
		11, 6, 5, 8, 4, 5, 7, 8, 10, 11,
		10, 6, 7, 7, 5, 5, 6, 8, 9, 11,
		10, 7, 8, 9, 6, 6, 6, 7, 8, 9,
		11, 9, 9, 11, 7, 7, 6, 6, 7, 9,
		12, 12, 10, 13, 9, 8, 7, 7, 7, 8,
		11, 13, 11, 14, 11, 10, 9, 8, 7, 7
	};


	public CodeBookMapType MapType { get; }

	public int QuantMin { get; }

	public int QuantDelta { get; }

	public int Quant { get; }

	public int QuantSequenceP { get; }

	public int[] QuantList { get; }
}
