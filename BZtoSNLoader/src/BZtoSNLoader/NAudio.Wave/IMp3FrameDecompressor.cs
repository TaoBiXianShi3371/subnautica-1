using System;

namespace NAudio.Wave;

internal interface IMp3FrameDecompressor : IDisposable
{
	WaveFormat OutputFormat { get; }

	int DecompressFrame(Mp3Frame frame, byte[] dest, int destOffset);

	void Reset();
}
