namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Uncoupled.Chapter1;

internal class Chapter1Long : IStaticCodeBook
{
	public int Dimensions { get; } = 2;


	public byte[] LengthList { get; } = new byte[64]
	{
		5, 8, 13, 10, 17, 11, 11, 15, 7, 2,
		4, 5, 8, 7, 9, 16, 13, 4, 3, 5,
		6, 8, 11, 20, 10, 4, 5, 5, 7, 6,
		8, 18, 15, 7, 6, 7, 8, 10, 14, 20,
		10, 6, 7, 6, 9, 7, 8, 17, 9, 8,
		10, 8, 10, 5, 4, 11, 12, 17, 19, 14,
		16, 10, 7, 12
	};


	public CodeBookMapType MapType { get; }

	public int QuantMin { get; }

	public int QuantDelta { get; }

	public int Quant { get; }

	public int QuantSequenceP { get; }

	public int[] QuantList { get; }
}
