using System.Runtime.CompilerServices;

namespace OggVorbisEncoder;

internal static class FloatExtensions
{
	public static float ToDecibel(this float x)
	{
		return (float)(System.Runtime.CompilerServices.Unsafe.As<float, uint>(ref x) & 0x7FFFFFFFu) * 7.1771143E-07f - 764.6162f;
	}
}
