using System;
using System.IO;
using Fmod5Sharp.FmodTypes;
using NAudio.Wave;

namespace Fmod5Sharp.CodecRebuilders;

internal static class FmodPcmRebuilder
{
	public static byte[] Rebuild(FmodSample sample, FmodAudioType type)
	{
		if (1 == 0)
		{
		}
		int num = type switch
		{
			FmodAudioType.PCM8 => 1, 
			FmodAudioType.PCM16 => 2, 
			FmodAudioType.PCM32 => 4, 
			_ => throw new Exception($"FmodPcmRebuilder does not support encoding of type {type}"), 
		};
		if (1 == 0)
		{
		}
		int num2 = num;
		int channels = (int)sample.Metadata.Channels;
		WaveFormat format = WaveFormat.CreateCustomFormat(WaveFormatEncoding.Pcm, sample.Metadata.Frequency, channels, sample.Metadata.Frequency * channels * num2, channels * num2, num2 * 8);
		using MemoryStream memoryStream = new MemoryStream();
		using WaveFileWriter waveFileWriter = new WaveFileWriter(memoryStream, format);
		waveFileWriter.Write(sample.SampleBytes, 0, sample.SampleBytes.Length);
		return memoryStream.GetBuffer();
	}
}
