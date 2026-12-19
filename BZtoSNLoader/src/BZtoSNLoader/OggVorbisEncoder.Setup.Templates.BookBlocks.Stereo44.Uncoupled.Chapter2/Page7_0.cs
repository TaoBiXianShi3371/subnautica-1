namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Uncoupled.Chapter2;

internal class Page7_0 : IStaticCodeBook
{
	public int Dimensions { get; } = 2;


	public byte[] LengthList { get; } = new byte[81]
	{
		1, 3, 2, 12, 12, 12, 12, 12, 12, 4,
		12, 12, 12, 12, 12, 12, 12, 12, 5, 12,
		12, 12, 12, 12, 12, 12, 12, 12, 12, 11,
		11, 11, 11, 11, 11, 11, 11, 11, 11, 11,
		11, 11, 11, 11, 11, 11, 11, 11, 11, 11,
		11, 11, 11, 11, 11, 11, 11, 11, 11, 11,
		11, 11, 11, 11, 11, 11, 11, 11, 11, 11,
		11, 11, 11, 11, 11, 11, 11, 11, 11, 11,
		11
	};


	public CodeBookMapType MapType { get; } = CodeBookMapType.Implicit;


	public int QuantMin { get; } = -516612096;


	public int QuantDelta { get; } = 1626677248;


	public int Quant { get; } = 4;


	public int QuantSequenceP { get; }

	public int[] QuantList { get; } = new int[9] { 4, 3, 5, 2, 6, 1, 7, 0, 8 };

}
