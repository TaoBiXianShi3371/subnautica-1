namespace OggVorbisEncoder.Setup.Templates.FloorBooks;

internal class Line128X17_3Sub2 : IStaticCodeBook
{
	public int Dimensions { get; } = 1;


	public byte[] LengthList { get; } = new byte[50]
	{
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 5, 3,
		6, 3, 6, 4, 7, 4, 7, 4, 7, 4,
		8, 4, 8, 4, 8, 4, 8, 4, 9, 4,
		9, 5, 10, 5, 10, 7, 10, 8, 10, 8
	};


	public CodeBookMapType MapType { get; }

	public int QuantMin { get; }

	public int QuantDelta { get; }

	public int Quant { get; }

	public int QuantSequenceP { get; }

	public int[] QuantList { get; }
}
