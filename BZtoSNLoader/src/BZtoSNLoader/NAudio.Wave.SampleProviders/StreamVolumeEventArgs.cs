using System;

namespace NAudio.Wave.SampleProviders;

internal class StreamVolumeEventArgs : EventArgs
{
	public float[] MaxSampleValues { get; set; }
}
