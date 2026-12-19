namespace OggVorbisEncoder.Setup.Templates.FloorBooks;

internal class Line2048X27_4Sub1 : IStaticCodeBook
{
	public int Dimensions { get; } = 1;


	public byte[] LengthList { get; } = new byte[18]
	{
		0, 3, 4, 4, 4, 4, 4, 4, 4, 4,
		5, 4, 5, 4, 5, 4, 4, 5
	};


	public CodeBookMapType MapType { get; }

	public int QuantMin { get; }

	public int QuantDelta { get; }

	public int Quant { get; }

	public int QuantSequenceP { get; }

	public int[] QuantList { get; }
}
