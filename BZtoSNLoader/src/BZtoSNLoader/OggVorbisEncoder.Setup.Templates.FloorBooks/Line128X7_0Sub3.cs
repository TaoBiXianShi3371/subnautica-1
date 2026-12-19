namespace OggVorbisEncoder.Setup.Templates.FloorBooks;

internal class Line128X7_0Sub3 : IStaticCodeBook
{
	public int Dimensions { get; } = 1;


	public byte[] LengthList { get; } = new byte[64]
	{
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 3, 5, 3, 5, 3,
		5, 4, 5, 4, 5, 5, 5, 5, 6, 5,
		6, 5, 6, 5, 6, 5, 6, 5, 7, 8,
		9, 11, 13, 13, 13, 13, 13, 13, 13, 13,
		13, 13, 13, 13
	};


	public CodeBookMapType MapType { get; }

	public int QuantMin { get; }

	public int QuantDelta { get; }

	public int Quant { get; }

	public int QuantSequenceP { get; }

	public int[] QuantList { get; }
}
