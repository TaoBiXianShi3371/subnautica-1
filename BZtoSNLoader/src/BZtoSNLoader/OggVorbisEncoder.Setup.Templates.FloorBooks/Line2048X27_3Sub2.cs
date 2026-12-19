namespace OggVorbisEncoder.Setup.Templates.FloorBooks;

internal class Line2048X27_3Sub2 : IStaticCodeBook
{
	public int Dimensions { get; } = 1;


	public byte[] LengthList { get; } = new byte[50]
	{
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 3, 3,
		3, 4, 4, 4, 4, 4, 4, 5, 5, 5,
		5, 6, 6, 7, 6, 7, 6, 8, 6, 9,
		7, 9, 7, 9, 9, 11, 9, 12, 10, 12
	};


	public CodeBookMapType MapType { get; }

	public int QuantMin { get; }

	public int QuantDelta { get; }

	public int Quant { get; }

	public int QuantSequenceP { get; }

	public int[] QuantList { get; }
}
