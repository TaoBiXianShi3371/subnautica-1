namespace OggVorbisEncoder.Lookups;

internal struct Delta
{
	public float Min;

	public float Max;

	public Delta(float min, float max)
	{
		Min = min;
		Max = max;
	}
}
