using System.Collections.Generic;
using System.IO;
using Fmod5Sharp.Util;

namespace Fmod5Sharp.FmodTypes;

internal class FmodSampleMetadata : IBinaryReadable
{
	internal bool HasAnyChunks;

	internal uint FrequencyId;

	internal ulong DataOffset;

	internal List<FmodSampleChunk> Chunks = new List<FmodSampleChunk>();

	internal int NumChannels;

	public ulong SampleCount;

	public int Frequency
	{
		get
		{
			int value;
			return FsbLoader.Frequencies.TryGetValue(FrequencyId, out value) ? value : ((int)FrequencyId);
		}
	}

	public uint Channels => (uint)NumChannels;

	void IBinaryReadable.Read(BinaryReader reader)
	{
		ulong num = reader.ReadUInt64();
		HasAnyChunks = (num & 1) == 1;
		FrequencyId = (uint)num.Bits(1, 4);
		int num2 = (int)num.Bits(5, 2);
		if (1 == 0)
		{
		}
		int numChannels = num2 switch
		{
			0 => 1, 
			1 => 2, 
			2 => 6, 
			3 => 8, 
			_ => 0, 
		};
		if (1 == 0)
		{
		}
		NumChannels = numChannels;
		DataOffset = num.Bits(7, 27) * 32;
		SampleCount = num.Bits(34, 30);
	}
}
