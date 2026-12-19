namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.Chapter0;

internal class Page6_1 : IStaticCodeBook
{
	public int Dimensions { get; } = 2;


	public byte[] LengthList { get; } = new byte[121]
	{
		2, 3, 3, 6, 6, 7, 7, 7, 7, 7,
		8, 10, 10, 10, 6, 6, 7, 7, 8, 8,
		8, 8, 10, 10, 10, 6, 6, 7, 7, 8,
		8, 8, 8, 10, 10, 10, 7, 7, 7, 7,
		8, 8, 8, 8, 10, 10, 10, 7, 7, 7,
		7, 8, 8, 8, 8, 10, 10, 10, 8, 7,
		8, 8, 8, 8, 8, 8, 10, 10, 10, 7,
		7, 8, 8, 8, 8, 8, 8, 10, 10, 10,
		8, 8, 8, 8, 8, 8, 8, 8, 10, 10,
		10, 10, 10, 8, 8, 8, 8, 8, 8, 10,
		10, 10, 10, 10, 9, 9, 8, 8, 8, 8,
		10, 10, 10, 10, 10, 8, 8, 8, 8, 8,
		8
	};


	public CodeBookMapType MapType { get; } = CodeBookMapType.Implicit;


	public int QuantMin { get; } = -531365888;


	public int QuantDelta { get; } = 1611661312;


	public int Quant { get; } = 4;


	public int QuantSequenceP { get; }

	public int[] QuantList { get; } = new int[11]
	{
		5, 4, 6, 3, 7, 2, 8, 1, 9, 0,
		10
	};

}
