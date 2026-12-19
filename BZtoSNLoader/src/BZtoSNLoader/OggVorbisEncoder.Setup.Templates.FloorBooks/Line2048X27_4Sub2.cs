namespace OggVorbisEncoder.Setup.Templates.FloorBooks;

internal class Line2048X27_4Sub2 : IStaticCodeBook
{
	public int Dimensions { get; } = 1;


	public byte[] LengthList { get; } = new byte[50]
	{
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 3, 2,
		4, 3, 4, 4, 4, 5, 5, 6, 5, 6,
		5, 7, 6, 6, 6, 7, 7, 7, 8, 9,
		9, 9, 12, 10, 11, 10, 10, 12, 10, 10
	};


	public CodeBookMapType MapType { get; }

	public int QuantMin { get; }

	public int QuantDelta { get; }

	public int Quant { get; }

	public int QuantSequenceP { get; }

	public int[] QuantList { get; }
}
