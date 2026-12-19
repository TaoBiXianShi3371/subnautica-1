using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace FModBankParser.Utils;

internal static class JenkinsHash
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static uint Rot(uint x, int k)
	{
		return (x << k) | (x >> 32 - k);
	}

	public static ulong Hash64(string input, uint pc = 0u, uint pb = 0u)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(input);
		HashLittle2((System.ReadOnlySpan<byte>)(bytes), ref pc, ref pb);
		return ((ulong)pb << 32) | pc;
	}

	public unsafe static void HashLittle2(System.ReadOnlySpan<byte> key, ref uint pc, ref uint pb)
	{
		uint length = (uint)key.Length;
		uint num2;
		uint num;
		uint num3 = (num2 = (num = (uint)(-559038737 + (int)length) + pc));
		num += pb;
		int num4 = 0;
		int num5;
		for (num5 = (int)length; num5 > 12; num5 -= 12)
		{
			num3 += BackportFixes.ToUInt32(key.Slice(num4, 4));
			num2 += BackportFixes.ToUInt32(key.Slice(num4 + 4, 4));
			num += BackportFixes.ToUInt32(key.Slice(num4 + 8, 4));
			num3 -= num;
			num3 ^= Rot(num, 4);
			num += num2;
			num2 -= num3;
			num2 ^= Rot(num3, 6);
			num3 += num;
			num -= num2;
			num ^= Rot(num2, 8);
			num2 += num3;
			num3 -= num;
			num3 ^= Rot(num, 16);
			num += num2;
			num2 -= num3;
			num2 ^= Rot(num3, 19);
			num3 += num;
			num -= num2;
			num ^= Rot(num2, 4);
			num2 += num3;
			num4 += 12;
		}
		switch (num5)
		{
		case 12:
			num += (uint)(*(byte*)key[num4 + 11] << 24);
			goto case 11;
		case 11:
			num += (uint)(*(byte*)key[num4 + 10] << 16);
			goto case 10;
		case 10:
			num += (uint)(*(byte*)key[num4 + 9] << 8);
			goto case 9;
		case 9:
			num += *(byte*)key[num4 + 8];
			goto case 8;
		case 8:
			num2 += (uint)(*(byte*)key[num4 + 7] << 24);
			goto case 7;
		case 7:
			num2 += (uint)(*(byte*)key[num4 + 6] << 16);
			goto case 6;
		case 6:
			num2 += (uint)(*(byte*)key[num4 + 5] << 8);
			goto case 5;
		case 5:
			num2 += *(byte*)key[num4 + 4];
			goto case 4;
		case 4:
			num3 += (uint)(*(byte*)key[num4 + 3] << 24);
			goto case 3;
		case 3:
			num3 += (uint)(*(byte*)key[num4 + 2] << 16);
			goto case 2;
		case 2:
			num3 += (uint)(*(byte*)key[num4 + 1] << 8);
			goto case 1;
		case 1:
			num3 += *(byte*)key[num4];
			break;
		case 0:
			pc = num;
			pb = num2;
			return;
		}
		num ^= num2;
		num -= Rot(num2, 14);
		num3 ^= num;
		num3 -= Rot(num, 11);
		num2 ^= num3;
		num2 -= Rot(num3, 25);
		num ^= num2;
		num -= Rot(num2, 16);
		num3 ^= num;
		num3 -= Rot(num, 4);
		num2 ^= num3;
		num2 -= Rot(num3, 14);
		num ^= num2;
		num -= Rot(num2, 24);
		pc = num;
		pb = num2;
	}
}
