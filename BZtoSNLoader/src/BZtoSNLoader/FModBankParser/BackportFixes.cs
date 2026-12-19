using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace FModBankParser;

internal static class BackportFixes
{
	[SpecialName]
	public sealed class _003CG_003E_0024A47296F3FDF8EE0A5D7B65850C19E135<_0024T0>
	{
		[SpecialName]
		public static class _003CM_003E_0024F2C879A0B08C9910DDBB6E410D81F38B
		{
		}

		[ExtensionMarker("<M>$F2C879A0B08C9910DDBB6E410D81F38B")]
		public bool TryPeek(out _0024T0 value)
		{
			throw new NotSupportedException();
		}
	}

	[SpecialName]
	public sealed class _003CG_003E_0024E6188BA5B951F1F7AA9135E0EBB76F2B
	{
		[SpecialName]
		public static class _003CM_003E_002496F0261AC622664B8B003966835C0332
		{
		}

		[ExtensionMarker("<M>$96F0261AC622664B8B003966835C0332")]
		public static void ThrowIfNull(object value)
		{
			throw new NotSupportedException();
		}
	}

	[SpecialName]
	public sealed class _003CG_003E_0024F9A05F0C2727948431BAFCE09F60AA7B<_0024T0, _0024T1>
	{
		[SpecialName]
		public static class _003CM_003E_0024529D8614268EB0C0A34B0A644CCBBC6B
		{
		}

		[ExtensionMarker("<M>$529D8614268EB0C0A34B0A644CCBBC6B")]
		public void Deconstruct(out _0024T0 key, out _0024T1 value)
		{
			throw new NotSupportedException();
		}
	}

	[SpecialName]
	public sealed class _003CG_003E_0024A5D28129F600FD77FB6D3E157F75B0E3
	{
		[SpecialName]
		public static class _003CM_003E_00248855E6052E519B49369B61F87DB290E8
		{
		}

		[ExtensionMarker("<M>$8855E6052E519B49369B61F87DB290E8")]
		public string GetString(System.Span<byte> span)
		{
			throw new NotSupportedException();
		}
	}

	[SpecialName]
	public sealed class _003CG_003E_002450F26341F4F164F9281EDEBBEB746904
	{
		[SpecialName]
		public static class _003CM_003E_002405FA4CA844D6F809592CA75BE4C36206
		{
		}

		[ExtensionMarker("<M>$05FA4CA844D6F809592CA75BE4C36206")]
		public void ReadExactly(System.Span<byte> buffer)
		{
			throw new NotSupportedException();
		}
	}

	[SpecialName]
	public sealed class _003CG_003E_0024AD7B493EA5B997403D5CB15F827B81EC
	{
		[SpecialName]
		public static class _003CM_003E_002400570FC0CFFAAE2A2C5C8E9208B5BF5B
		{
		}

		[ExtensionMarker("<M>$00570FC0CFFAAE2A2C5C8E9208B5BF5B")]
		public static uint ToUInt32(System.ReadOnlySpan<byte> span)
		{
			throw new NotSupportedException();
		}

		[ExtensionMarker("<M>$00570FC0CFFAAE2A2C5C8E9208B5BF5B")]
		public static void TryWriteBytes(System.Span<byte> destination, uint value)
		{
			throw new NotSupportedException();
		}
	}

	[SpecialName]
	public sealed class _003CG_003E_002468F3962AE5697E254AA596E55C7A8792
	{
		[SpecialName]
		public static class _003CM_003E_002468F3962AE5697E254AA596E55C7A8792
		{
		}

		[ExtensionMarker("<M>$68F3962AE5697E254AA596E55C7A8792")]
		public static Guid ToGuid(System.Span<byte> span)
		{
			throw new NotSupportedException();
		}
	}

	public static bool TryPeek<T>(this Stack<T> stack, out T value)
	{
		if (stack.Count > 0)
		{
			value = stack.Peek();
			return true;
		}
		value = default(T);
		return false;
	}

	public static void ThrowIfNull(object value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
	}

	public static void Deconstruct<TKey, TValue>(this KeyValuePair<TKey, TValue> kvp, out TKey key, out TValue value)
	{
		key = kvp.Key;
		value = kvp.Value;
	}

	public static string GetString(this Encoding encoding, System.Span<byte> span)
	{
		return encoding.GetString(span.ToArray());
	}

	public static void ReadExactly(this Stream stream, System.Span<byte> buffer)
	{
		int num;
		for (int i = 0; i < buffer.Length; i += num)
		{
			byte[] array = new byte[buffer.Length - i];
			num = stream.Read(array, 0, array.Length);
			if (num == 0)
			{
				throw new EndOfStreamException();
			}
			MemoryExtensions.AsSpan<byte>(array, 0, num).CopyTo(buffer.Slice(i));
		}
	}

	public static uint ToUInt32(System.ReadOnlySpan<byte> span)
	{
		return MemoryMarshal.Read<uint>(span);
	}

	public static void TryWriteBytes(System.Span<byte> destination, uint value)
	{
		MemoryExtensions.AsSpan<byte>(BitConverter.GetBytes(value)).CopyTo(destination);
	}

	public static Guid ToGuid(System.Span<byte> span)
	{
		return new Guid(span.ToArray());
	}
}
