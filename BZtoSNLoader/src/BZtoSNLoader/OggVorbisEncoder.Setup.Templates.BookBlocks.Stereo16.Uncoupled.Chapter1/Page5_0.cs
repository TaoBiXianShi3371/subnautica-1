namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo16.Uncoupled.Chapter1;

internal class Page5_0 : IStaticCodeBook
{
	public int Dimensions { get; } = 2;


	public byte[] LengthList { get; } = new byte[81]
	{
		1, 4, 4, 7, 7, 7, 7, 9, 9, 4,
		6, 6, 8, 8, 8, 8, 10, 10, 4, 5,
		6, 8, 8, 8, 8, 10, 10, 7, 8, 8,
		9, 9, 9, 9, 11, 11, 7, 8, 8, 9,
		9, 9, 9, 11, 11, 7, 8, 8, 10, 9,
		11, 11, 12, 11, 7, 8, 8, 9, 9, 11,
		11, 12, 12, 9, 10, 10, 11, 11, 12, 12,
		13, 12, 9, 10, 10, 11, 11, 12, 12, 12,
		13
	};


	public CodeBookMapType MapType { get; } = CodeBookMapType.Implicit;


	public int QuantMin { get; } = -531628032;


	public int QuantDelta { get; } = 1611661312;


	public int Quant { get; } = 4;


	public int QuantSequenceP { get; }

	public int[] QuantList { get; } = new int[9] { 4, 3, 5, 2, 6, 1, 7, 0, 8 };

}
