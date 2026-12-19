namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo16.Uncoupled.Chapter0;

internal class Page6_1 : IStaticCodeBook
{
	public int Dimensions { get; } = 2;


	public byte[] LengthList { get; } = new byte[25]
	{
		1, 4, 5, 6, 6, 4, 6, 6, 6, 6,
		4, 6, 6, 6, 6, 6, 6, 6, 7, 7,
		6, 6, 6, 7, 7
	};


	public CodeBookMapType MapType { get; } = CodeBookMapType.Implicit;


	public int QuantMin { get; } = -533725184;


	public int QuantDelta { get; } = 1611661312;


	public int Quant { get; } = 3;


	public int QuantSequenceP { get; }

	public int[] QuantList { get; } = new int[5] { 2, 1, 3, 0, 4 };

}
