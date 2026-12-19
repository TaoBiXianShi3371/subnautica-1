using System;
using System.Collections.Generic;

namespace BelowZeroCreatures.BzCreatureAudio;

internal static class BzSoundRequestLocator
{
	public static IEnumerable<SoundRequest> GetAllRequestedBelowZeroSounds()
	{
		List<SoundRequest> list = new List<SoundRequest>();
		Type[] types = Plugin.Assembly.GetTypes();
		foreach (Type type in types)
		{
			object[] customAttributes = type.GetCustomAttributes(typeof(RequestBzSoundsAttribute), inherit: false);
			object[] array = customAttributes;
			foreach (object obj in array)
			{
				if (obj is RequestBzSoundsAttribute requestBzSoundsAttribute)
				{
					list.AddRange(requestBzSoundsAttribute.SoundRequests);
				}
			}
		}
		return list;
	}
}
