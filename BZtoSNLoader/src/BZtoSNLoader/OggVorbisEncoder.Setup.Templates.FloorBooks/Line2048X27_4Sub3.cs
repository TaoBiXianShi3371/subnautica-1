namespace OggVorbisEncoder.Setup.Templates.FloorBooks;

internal class Line2048X27_4Sub3 : IStaticCodeBook
{
	public int Dimensions { get; } = 1;


	public byte[] LengthList { get; } = new byte[128]
	{
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		3, 6, 5, 7, 5, 7, 7, 7, 7, 7,
		5, 7, 5, 7, 5, 7, 5, 7, 7, 7,
		7, 7, 4, 7, 7, 7, 7, 7, 7, 7,
		7, 7, 7, 7, 7, 7, 7, 7, 7, 7,
		7, 7, 7, 7, 7, 7, 7, 7, 7, 7,
		7, 7, 7, 7, 7, 7, 7, 7, 7, 7,
		7, 7, 7, 7, 7, 7, 7, 7, 7, 6,
		6, 6, 6, 6, 6, 6, 6, 6
	};


	public CodeBookMapType MapType { get; }

	public int QuantMin { get; }

	public int QuantDelta { get; }

	public int Quant { get; }

	public int QuantSequenceP { get; }

	public int[] QuantList { get; }
}
