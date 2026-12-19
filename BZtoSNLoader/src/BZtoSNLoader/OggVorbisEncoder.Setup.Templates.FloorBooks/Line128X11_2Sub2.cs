namespace OggVorbisEncoder.Setup.Templates.FloorBooks;

internal class Line128X11_2Sub2 : IStaticCodeBook
{
	public int Dimensions { get; } = 1;


	public byte[] LengthList { get; } = new byte[50]
	{
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 3, 3,
		3, 4, 4, 4, 4, 5, 4, 5, 4, 6,
		5, 7, 5, 7, 6, 8, 6, 8, 6, 9,
		7, 9, 7, 10, 7, 9, 8, 11, 8, 11
	};


	public CodeBookMapType MapType { get; }

	public int QuantMin { get; }

	public int QuantDelta { get; }

	public int Quant { get; }

	public int QuantSequenceP { get; }

	public int[] QuantList { get; }
}
