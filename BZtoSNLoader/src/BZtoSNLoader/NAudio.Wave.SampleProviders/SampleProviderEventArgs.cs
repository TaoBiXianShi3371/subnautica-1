using System;

namespace NAudio.Wave.SampleProviders;

internal class SampleProviderEventArgs : EventArgs
{
	public ISampleProvider SampleProvider { get; private set; }

	public SampleProviderEventArgs(ISampleProvider sampleProvider)
	{
		SampleProvider = sampleProvider;
	}
}
