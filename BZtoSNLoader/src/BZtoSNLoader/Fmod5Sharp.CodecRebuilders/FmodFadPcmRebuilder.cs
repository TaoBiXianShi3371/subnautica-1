using System;
using System.Buffers.Binary;
using System.IO;
using Fmod5Sharp.FmodTypes;
using Fmod5Sharp.Util;
using NAudio.Wave;

namespace Fmod5Sharp.CodecRebuilders;

internal class FmodFadPcmRebuilder
{
	private static readonly short[,] FadpcmCoefs = new short[8, 2]
	{
		{ 0, 0 },
		{ 60, 0 },
		{ 122, 60 },
		{ 115, 52 },
		{ 98, 55 },
		{ 0, 0 },
		{ 0, 0 },
		{ 0, 0 }
	};

	public static short[] DecodeFadpcm(FmodSample sample)
	{
		System.ReadOnlySpan<byte> readOnlySpan = (System.ReadOnlySpan<byte>)(sample.SampleBytes);
		int numChannels = sample.Metadata.NumChannels;
		int num = readOnlySpan.Length / 140;
		short[] array = new short[num * 256];
		System.Span<short> span = (System.Span<short>)(array);
		int[] array2 = new int[numChannels];
		int[] array3 = new int[numChannels];
		for (int i = 0; i < num; i++)
		{
			int num2 = i % numChannels;
			int num3 = i * 140;
			System.ReadOnlySpan<byte> readOnlySpan2 = readOnlySpan.Slice(num3, 140);
			uint num4 = BinaryPrimitives.ReadUInt32LittleEndian(readOnlySpan2.Slice(0, 4));
			uint num5 = BinaryPrimitives.ReadUInt32LittleEndian(readOnlySpan2.Slice(4));
			array2[num2] = BinaryPrimitives.ReadInt16LittleEndian(readOnlySpan2.Slice(8));
			array3[num2] = BinaryPrimitives.ReadInt16LittleEndian(readOnlySpan2.Slice(10));
			int num6 = i / numChannels;
			int num7 = num6 * 256 * numChannels + num2;
			for (int j = 0; j < 8; j++)
			{
				int num8 = (int)((num4 >> j * 4) & 0xF) % 7;
				int num9 = (int)((num5 >> j * 4) & 0xF);
				int num10 = FadpcmCoefs[num8, 0];
				int num11 = FadpcmCoefs[num8, 1];
				int num12 = 22 - num9;
				for (int k = 0; k < 4; k++)
				{
					uint num13 = BinaryPrimitives.ReadUInt32LittleEndian(readOnlySpan2.Slice(12 + 16 * j + 4 * k));
					for (int l = 0; l < 8; l++)
					{
						int num14 = (int)((num13 >> l * 4) & 0xF);
						num14 = num14 << 28 >> num12;
						num14 = num14 - array3[num2] * num11 + array2[num2] * num10 >> 6;
						short num15 = Fmod5Sharp.Util.Utils.ClampToShort(num14);
						int num16 = num7 + (j * 32 + k * 8 + l) * numChannels;
						if (num16 < span.Length)
						{
							span[num16] = num15;
						}
						array3[num2] = array2[num2];
						array2[num2] = num15;
					}
				}
			}
		}
		return array;
	}

	public static byte[] Rebuild(FmodSample sample)
	{
		WaveFormat format = new WaveFormat(sample.Metadata.Frequency, 16, sample.Metadata.NumChannels);
		using MemoryStream memoryStream = new MemoryStream();
		using (WaveFileWriter waveFileWriter = new WaveFileWriter(memoryStream, format))
		{
			short[] array = DecodeFadpcm(sample);
			waveFileWriter.WriteSamples(array, 0, array.Length);
		}
		return memoryStream.ToArray();
	}
}
