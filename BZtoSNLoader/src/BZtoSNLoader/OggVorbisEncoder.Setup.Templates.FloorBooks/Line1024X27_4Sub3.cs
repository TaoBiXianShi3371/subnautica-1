namespace OggVorbisEncoder.Setup.Templates.FloorBooks;

internal class Line1024X27_4Sub3 : IStaticCodeBook
{
	public int Dimensions { get; } = 1;


	public byte[] LengthList { get; } = new byte[128]
	{
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		2, 5, 2, 6, 3, 6, 4, 7, 4, 7,
		5, 9, 5, 11, 6, 11, 6, 11, 7, 11,
		6, 11, 6, 11, 9, 11, 8, 11, 11, 11,
		11, 11, 11, 11, 11, 11, 11, 11, 11, 11,
		11, 11, 11, 11, 11, 11, 11, 11, 11, 11,
		11, 11, 11, 11, 11, 11, 11, 11, 11, 11,
		11, 11, 11, 11, 11, 11, 11, 11, 11, 11,
		11, 11, 10, 10, 10, 10, 10, 10
	};


	public CodeBookMapType MapType { get; }

	public int QuantMin { get; }

	public int QuantDelta { get; }

	public int Quant { get; }

	public int QuantSequenceP { get; }

	public int[] QuantList { get; }
}
