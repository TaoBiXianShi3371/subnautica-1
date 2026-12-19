namespace NAudio.Wave;

internal interface ISampleProvider
{
	WaveFormat WaveFormat { get; }

	int Read(float[] buffer, int offset, int count);
}
