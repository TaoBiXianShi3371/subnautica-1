using System;
using System.Runtime.CompilerServices;

namespace Fmod5Sharp;

internal static class BackportFixes
{
	[SpecialName]
	public sealed class _003CG_003E_0024CFF5569F447ACD79F0E183612A282817
	{
		[SpecialName]
		public static class _003CM_003E_002416070CC90FB052EFEA0380800776DFC8
		{
		}

		[ExtensionMarker("<M>$16070CC90FB052EFEA0380800776DFC8")]
		internal byte[] Reverse()
		{
			throw new NotSupportedException();
		}

		[ExtensionMarker("<M>$16070CC90FB052EFEA0380800776DFC8")]
		internal byte[] ToArray()
		{
			throw new NotSupportedException();
		}
	}

	internal static byte[] Reverse(this byte[] byteArray)
	{
		MemoryExtensions.Reverse<byte>((System.Span<byte>)(byteArray));
		return byteArray;
	}

	internal static byte[] ToArray(this byte[] byteArray)
	{
		return byteArray;
	}
}
