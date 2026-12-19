using System.Collections.Generic;

namespace Fmod5Sharp.FmodTypes;

internal class FmodSoundBank
{
	public FmodAudioHeader Header;

	public List<FmodSample> Samples;

	internal FmodSoundBank(FmodAudioHeader header, List<FmodSample> samples)
	{
		Header = header;
		Samples = samples;
		Samples.ForEach(delegate(FmodSample s)
		{
			s.MyBank = this;
		});
	}
}
