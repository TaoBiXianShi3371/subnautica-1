namespace OggVorbisEncoder.Setup.Templates.BookBlocks.Stereo44.Coupled.ManagedChapterNeg1;

internal class Page6_0 : IStaticCodeBook
{
	public int Dimensions { get; } = 4;


	public byte[] LengthList { get; } = new byte[81]
	{
		1, 4, 4, 7, 6, 6, 7, 6, 6, 4,
		7, 6, 10, 9, 9, 11, 9, 9, 4, 6,
		7, 10, 9, 9, 11, 9, 9, 7, 10, 10,
		10, 11, 11, 11, 11, 10, 6, 9, 9, 11,
		10, 10, 11, 10, 10, 6, 9, 9, 11, 10,
		11, 11, 10, 10, 7, 11, 11, 11, 11, 11,
		12, 11, 11, 7, 9, 9, 11, 10, 10, 12,
		10, 10, 7, 9, 9, 11, 10, 10, 11, 10,
		10
	};


	public CodeBookMapType MapType { get; } = CodeBookMapType.Implicit;


	public int QuantMin { get; } = -529137664;


	public int QuantDelta { get; } = 1618345984;


	public int Quant { get; } = 2;


	public int QuantSequenceP { get; }

	public int[] QuantList { get; } = new int[3] { 1, 0, 2 };

}
