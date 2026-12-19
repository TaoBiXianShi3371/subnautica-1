namespace NAudio.Wave;

internal interface IWavePosition
{
	WaveFormat OutputWaveFormat { get; }

	long GetPosition();
}
