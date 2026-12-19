namespace NAudio.Wave.SampleProviders;

internal interface IPanStrategy
{
	StereoSamplePair GetMultipliers(float pan);
}
