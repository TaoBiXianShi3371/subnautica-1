#define DEBUG
using System;
using System.Diagnostics;
using System.IO;
using FModBankParser.Metadata;
using Fmod5Sharp;
using Fmod5Sharp.FmodTypes;
using Fmod5Sharp.Util;
using SubstreamSharp;

namespace FModBankParser.Nodes;

internal class SoundDataNode
{
	public readonly FmodSoundBank? SoundBank;

	public SoundDataNode(BinaryReader Ar, long nodeStart, uint size, int soundDataIndex, SoundDataInfo soundDataInfo)
	{
		uint fSBOffset = soundDataInfo.Header[soundDataIndex].FSBOffset;
		long num = fSBOffset - nodeStart - 8;
		Stream stream = Ar.BaseStream.Substream(fSBOffset, size);
		try
		{
			if (FsbLoader.TryLoadFsbFromStream(stream, out FmodSoundBank bank) && bank != null)
			{
				SoundBank = bank;
				Ar.BaseStream.Position = fSBOffset - num + size;
				FmodAudioType audioType = bank.Header.AudioType;
				if (!audioType.IsSupported())
				{
					Debug.WriteLine($"Soundbank uses unsupported audio format: {audioType}");
				}
			}
			else
			{
				Debug.WriteLine($"Failed to parse FSB5 at {fSBOffset}");
			}
		}
		catch (Exception ex)
		{
			Debug.WriteLine($"Exception thrown while parsing FSB5 at {fSBOffset}: {ex.Message}");
		}
	}
}
