using System.IO;

namespace SubstreamSharp;

internal static class StreamExtensions
{
	public static Substream Substream(this Stream stream, long offset, long length)
	{
		return new Substream(stream, offset, length);
	}
}
