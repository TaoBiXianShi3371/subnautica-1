namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Uncoupled.Chapter1;

internal class Chapter1Short : IStaticCodeBook
{
	public int Dimensions { get; } = 2;


	public byte[] LengthList { get; } = new byte[64]
	{
		12, 13, 14, 13, 17, 12, 15, 17, 5, 5,
		6, 10, 10, 11, 15, 16, 4, 3, 3, 7,
		5, 7, 10, 16, 7, 7, 7, 10, 9, 11,
		12, 16, 6, 5, 5, 9, 5, 6, 10, 16,
		8, 7, 7, 9, 6, 7, 9, 16, 11, 7,
		3, 6, 4, 5, 8, 16, 12, 9, 4, 8,
		5, 7, 9, 16
	};


	public CodeBookMapType MapType { get; }

	public int QuantMin { get; }

	public int QuantDelta { get; }

	public int Quant { get; }

	public int QuantSequenceP { get; }

	public int[] QuantList { get; }
}
