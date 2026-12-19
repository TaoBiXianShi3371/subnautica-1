namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Uncoupled.ChapterNeg1;

internal class Page1_0 : IStaticCodeBook
{
	public int Dimensions { get; } = 4;


	public byte[] LengthList { get; } = new byte[81]
	{
		1, 4, 4, 5, 8, 7, 5, 7, 8, 5,
		8, 8, 8, 10, 11, 8, 10, 11, 5, 8,
		8, 8, 11, 10, 8, 11, 10, 4, 9, 9,
		8, 11, 11, 8, 11, 11, 8, 12, 11, 10,
		12, 14, 11, 13, 13, 7, 11, 11, 10, 13,
		11, 11, 13, 14, 4, 8, 9, 8, 11, 11,
		8, 11, 12, 7, 11, 11, 11, 14, 13, 10,
		11, 13, 8, 11, 12, 11, 13, 13, 10, 14,
		12
	};


	public CodeBookMapType MapType { get; } = CodeBookMapType.Implicit;


	public int QuantMin { get; } = -535822336;


	public int QuantDelta { get; } = 1611661312;


	public int Quant { get; } = 2;


	public int QuantSequenceP { get; }

	public int[] QuantList { get; } = new int[3] { 1, 0, 2 };

}
