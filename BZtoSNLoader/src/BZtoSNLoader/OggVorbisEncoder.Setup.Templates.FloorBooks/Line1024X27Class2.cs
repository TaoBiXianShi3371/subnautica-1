namespace OggVorbisEncoder.Setup.Templates.FloorBooks;

internal class Line1024X27Class2 : IStaticCodeBook
{
	public int Dimensions { get; } = 1;


	public byte[] LengthList { get; } = new byte[8] { 1, 4, 2, 6, 3, 7, 5, 7 };


	public CodeBookMapType MapType { get; }

	public int QuantMin { get; }

	public int QuantDelta { get; }

	public int Quant { get; }

	public int QuantSequenceP { get; }

	public int[] QuantList { get; }
}
