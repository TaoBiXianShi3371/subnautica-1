using System;
using System.Collections;
using System.Text;
using UnityEngine;

namespace SeamothAirBladder.Utilities;

public static class AudioHandler
{
	public static AudioClip WavToAudioClip(byte[] wavFileBytes, int offsetSamples = 0, string name = "wav")
	{
		float[] samples = ConvertWavToFloatArray(wavFileBytes, out int channels, out int sampleRate);
		AudioClip clip = AudioClip.Create(name, samples.Length / channels, channels, sampleRate, false);
		clip.SetData(samples, 0);
		return clip;
	}

	private static float[] ConvertWavToFloatArray(byte[] wav, out int channels, out int sampleRate)
	{
		if (Encoding.ASCII.GetString(wav, 0, 4) != "RIFF")
		{
			throw new Exception("Invalid WAV file: missing RIFF");
		}

		if (Encoding.ASCII.GetString(wav, 8, 4) != "WAVE")
		{
			throw new Exception("Invalid WAV file: missing WAVE");
		}

		int position = 12;
		channels = 1;
		sampleRate = 44100;
		int bitsPerSample = 16;
		int dataStart = -1;
		int dataSize = 0;
		int chunkSize = 0;

		for (; position + 8 <= wav.Length; position += 8 + chunkSize)
		{
			string chunkId = Encoding.ASCII.GetString(wav, position, 4);
			chunkSize = BitConverter.ToInt32(wav, position + 4);
			if (chunkId == "fmt ")
			{
				short audioFormat = BitConverter.ToInt16(wav, position + 8);
				channels = BitConverter.ToInt16(wav, position + 10);
				sampleRate = BitConverter.ToInt32(wav, position + 12);
				bitsPerSample = BitConverter.ToInt16(wav, position + 22);
				if (audioFormat != 1)
				{
					throw new Exception("Only PCM WAV files are supported");
				}
			}
			else if (chunkId == "data")
			{
				dataStart = position + 8;
				dataSize = chunkSize;
				break;
			}
		}

		if (dataStart < 0)
		{
			throw new Exception("WAV file missing data chunk");
		}

		int sampleCount = dataSize / (bitsPerSample / 8);
		float[] samples = new float[sampleCount];
		switch (bitsPerSample)
		{
		case 16:
			for (int i = 0; i < sampleCount; i++)
			{
				short sample = BitConverter.ToInt16(wav, dataStart + i * 2);
				samples[i] = (float)sample / 32768f;
			}
			break;
		case 8:
			for (int j = 0; j < sampleCount; j++)
			{
				samples[j] = (float)(wav[dataStart + j] - 128) / 128f;
			}
			break;
		default:
			throw new Exception($"Unsupported WAV bit depth: {bitsPerSample}");
		}

		return samples;
	}

	public static IEnumerator FadeOutAndStop(AudioSource source, float duration)
	{
		float startVolume = source.volume;
		float elapsed = 0f;
		while (elapsed < duration)
		{
			elapsed += Time.deltaTime;
			source.volume = Mathf.Lerp(startVolume, 0f, elapsed / duration);
			yield return null;
		}

		source.Stop();
		source.volume = startVolume;
	}
}
