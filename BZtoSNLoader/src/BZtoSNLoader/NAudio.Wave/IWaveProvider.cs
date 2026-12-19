namespace NAudio.Wave;

internal interface IWaveProvider
{
	WaveFormat WaveFormat { get; }

	int Read(byte[] buffer, int offset, int count);
}
