using System.IO;

namespace FModBankParser.Objects;

internal readonly struct FFadeCurve
{
	public readonly FModGuid BusGuid;

	public readonly FModGuid CurveGuid;

	public FFadeCurve(BinaryReader Ar)
	{
		BusGuid = new FModGuid(Ar);
		CurveGuid = new FModGuid(Ar);
	}
}
