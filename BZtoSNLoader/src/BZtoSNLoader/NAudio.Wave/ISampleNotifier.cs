using System;

namespace NAudio.Wave;

internal interface ISampleNotifier
{
	event EventHandler<SampleEventArgs> Sample;
}
