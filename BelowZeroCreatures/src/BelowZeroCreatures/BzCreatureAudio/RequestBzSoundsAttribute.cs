using System;

namespace BelowZeroCreatures.BzCreatureAudio;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public class RequestBzSoundsAttribute : Attribute
{
	internal SoundRequest[] SoundRequests { get; }

	public RequestBzSoundsAttribute(float minDistance, float maxDistance, params string[] soundNames)
	{
		SoundRequests = new SoundRequest[soundNames.Length];
		for (int i = 0; i < soundNames.Length; i++)
		{
			SoundRequests[i] = new SoundRequest
			{
				EventName = soundNames[i],
				MinDistance = minDistance,
				MaxDistance = maxDistance,
				BzSounds = new string[1] { soundNames[i] }
			};
		}
	}

	public RequestBzSoundsAttribute(string multiEventName, float minDistance, float maxDistance, params string[] soundNames)
	{
		SoundRequests = new SoundRequest[1]
		{
			new SoundRequest
			{
				EventName = multiEventName,
				MinDistance = minDistance,
				MaxDistance = maxDistance,
				BzSounds = soundNames
			}
		};
	}
}
