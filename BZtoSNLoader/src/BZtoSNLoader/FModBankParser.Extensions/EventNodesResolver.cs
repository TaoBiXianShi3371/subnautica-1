#define DEBUG
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using FModBankParser.Nodes;
using FModBankParser.Nodes.Instruments;
using FModBankParser.Nodes.Transitions;
using FModBankParser.Objects;
using Fmod5Sharp.FmodTypes;

namespace FModBankParser.Extensions;

internal static class EventNodesResolver
{
	internal static Dictionary<FModGuid, List<FmodSample>> ResolveAudioEvents(FModReader reader)
	{
		Dictionary<FModGuid, List<FmodSample>> dictionary = new Dictionary<FModGuid, List<FmodSample>>();
		foreach (KeyValuePair<FModGuid, EventNode> eventNode in reader.EventNodes)
		{
			eventNode.Deconstruct(out var key, out var value);
			FModGuid key2 = key;
			EventNode evNode = value;
			List<FmodSample> list = ResolveEventNodesWithAudio(reader, evNode);
			if (list.Count > 0)
			{
				dictionary[key2] = list;
			}
		}
		return dictionary;
	}

	private static List<FmodSample> ResolveEventNodesWithAudio(FModReader reader, EventNode evNode)
	{
		HashSet<FmodSample> hashSet = new HashSet<FmodSample>();
		HashSet<FModGuid> hashSet2 = new HashSet<FModGuid>();
		Stack<FModGuid> stack = new Stack<FModGuid>();
		if (reader.TimelineNodes.TryGetValue(evNode.TimelineGuid, out TimelineNode value))
		{
			FTriggerBox[] triggerBoxes = value.TriggerBoxes;
			for (int i = 0; i < triggerBoxes.Length; i++)
			{
				FTriggerBox fTriggerBox = triggerBoxes[i];
				stack.Push(fTriggerBox.Guid);
			}
			FTriggerBox[] timeLockedTriggerBoxes = value.TimeLockedTriggerBoxes;
			for (int j = 0; j < timeLockedTriggerBoxes.Length; j++)
			{
				FTriggerBox fTriggerBox2 = timeLockedTriggerBoxes[j];
				stack.Push(fTriggerBox2.Guid);
			}
			FTimelineNamedMarker[] timelineNamedMarkers = value.TimelineNamedMarkers;
			for (int k = 0; k < timelineNamedMarkers.Length; k++)
			{
				FTimelineNamedMarker fTimelineNamedMarker = timelineNamedMarkers[k];
				stack.Push(fTimelineNamedMarker.BaseGuid);
			}
			FTimelineTempoMarker[] timelineTempoMarkers = value.TimelineTempoMarkers;
			for (int l = 0; l < timelineTempoMarkers.Length; l++)
			{
				FTimelineTempoMarker fTimelineTempoMarker = timelineTempoMarkers[l];
				stack.Push(fTimelineTempoMarker.BaseGuid);
			}
		}
		else
		{
			stack.Push(evNode.TimelineGuid);
		}
		FModGuid[] parameterLayouts = evNode.ParameterLayouts;
		foreach (FModGuid fModGuid in parameterLayouts)
		{
			stack.Push(fModGuid);
			if (reader.ParameterLayoutNodes.TryGetValue(fModGuid, out ParameterLayoutNode value2))
			{
				FModGuid[] instruments = value2.Instruments;
				foreach (FModGuid item in instruments)
				{
					stack.Push(item);
				}
				FTriggerBoxParameterLayout[] triggerBoxes2 = value2.TriggerBoxes;
				for (int num2 = 0; num2 < triggerBoxes2.Length; num2++)
				{
					FTriggerBoxParameterLayout fTriggerBoxParameterLayout = triggerBoxes2[num2];
					stack.Push(fTriggerBoxParameterLayout.InstrumentGuid);
				}
			}
		}
		FModGuid[] eventTriggeredInstruments = evNode.EventTriggeredInstruments;
		foreach (FModGuid item2 in eventTriggeredInstruments)
		{
			stack.Push(item2);
		}
		ILookup<FModGuid, TransitionRegionNode> lookup = reader.TransitionNodes.Values.OfType<TransitionRegionNode>().ToLookup((TransitionRegionNode n) => n.DestinationGuid);
		while (stack.Count > 0)
		{
			FModGuid fModGuid2 = stack.Pop();
			if (!hashSet2.Add(fModGuid2))
			{
				continue;
			}
			if (reader.TimelineNodes.TryGetValue(fModGuid2, out TimelineNode value3))
			{
				FTriggerBox[] triggerBoxes3 = value3.TriggerBoxes;
				for (int num4 = 0; num4 < triggerBoxes3.Length; num4++)
				{
					FTriggerBox fTriggerBox3 = triggerBoxes3[num4];
					stack.Push(fTriggerBox3.Guid);
				}
				FTriggerBox[] timeLockedTriggerBoxes2 = value3.TimeLockedTriggerBoxes;
				for (int num5 = 0; num5 < timeLockedTriggerBoxes2.Length; num5++)
				{
					FTriggerBox fTriggerBox4 = timeLockedTriggerBoxes2[num5];
					stack.Push(fTriggerBox4.Guid);
				}
				FTimelineNamedMarker[] timelineNamedMarkers2 = value3.TimelineNamedMarkers;
				for (int num6 = 0; num6 < timelineNamedMarkers2.Length; num6++)
				{
					FTimelineNamedMarker fTimelineNamedMarker2 = timelineNamedMarkers2[num6];
					stack.Push(fTimelineNamedMarker2.BaseGuid);
				}
				FTimelineTempoMarker[] timelineTempoMarkers2 = value3.TimelineTempoMarkers;
				for (int num7 = 0; num7 < timelineTempoMarkers2.Length; num7++)
				{
					FTimelineTempoMarker fTimelineTempoMarker2 = timelineTempoMarkers2[num7];
					stack.Push(fTimelineTempoMarker2.BaseGuid);
				}
			}
			foreach (TransitionRegionNode item3 in lookup[fModGuid2])
			{
				if (item3.TransitionBody != null)
				{
					FControllerOverride[] fadeOverrides = item3.TransitionBody.FadeOverrides;
					for (int num8 = 0; num8 < fadeOverrides.Length; num8++)
					{
						FControllerOverride fControllerOverride = fadeOverrides[num8];
						stack.Push(fControllerOverride.CurveGuid);
						stack.Push(fControllerOverride.ControllerGuid);
					}
					FTriggerBox[] triggeredTriggerBoxes = item3.TransitionBody.TriggeredTriggerBoxes;
					for (int num9 = 0; num9 < triggeredTriggerBoxes.Length; num9++)
					{
						FTriggerBox fTriggerBox5 = triggeredTriggerBoxes[num9];
						stack.Push(fTriggerBox5.Guid);
					}
					FTriggerBox[] timeLockedTriggerBoxes3 = item3.TransitionBody.TimeLockedTriggerBoxes;
					for (int num10 = 0; num10 < timeLockedTriggerBoxes3.Length; num10++)
					{
						FTriggerBox fTriggerBox6 = timeLockedTriggerBoxes3[num10];
						stack.Push(fTriggerBox6.Guid);
					}
				}
			}
			if (!reader.InstrumentNodes.TryGetValue(fModGuid2, out BaseInstrumentNode value4))
			{
				continue;
			}
			if (value4.InstrumentBody != null)
			{
				stack.Push(value4.InstrumentBody.TimelineGuid);
			}
			if (value4 is WaveformInstrumentNode waveformInstrumentNode && reader.WavEntries.TryGetValue(waveformInstrumentNode.WaveformResourceGuid, out WaveformResourceNode value5) && reader.SoundBankData.Count > 0 && value5.SoundBankIndex < reader.SoundBankData.Count && value5.SubsoundIndex < reader.SoundBankData[value5.SoundBankIndex].Samples.Count)
			{
				hashSet.Add(reader.SoundBankData[value5.SoundBankIndex].Samples[value5.SubsoundIndex]);
			}
			if (value4 is MultiInstrumentNode { PlaylistBody: not null } multiInstrumentNode)
			{
				FPlaylistEntry[] entries = multiInstrumentNode.PlaylistBody.Entries;
				for (int num11 = 0; num11 < entries.Length; num11++)
				{
					FPlaylistEntry fPlaylistEntry = entries[num11];
					stack.Push(fPlaylistEntry.Guid);
				}
			}
			else if (value4 is ScattererInstrumentNode { PlaylistBody: not null } scattererInstrumentNode)
			{
				FPlaylistEntry[] entries2 = scattererInstrumentNode.PlaylistBody.Entries;
				for (int num12 = 0; num12 < entries2.Length; num12++)
				{
					FPlaylistEntry fPlaylistEntry2 = entries2[num12];
					stack.Push(fPlaylistEntry2.Guid);
				}
			}
		}
		return hashSet.ToList();
	}

	private static HashSet<string> GetAllResolvedSampleNames(Dictionary<FModGuid, List<FmodSample>> resolvedEvents)
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (List<FmodSample> value in resolvedEvents.Values)
		{
			foreach (FmodSample item in value)
			{
				hashSet.Add(item.Name);
			}
		}
		return hashSet;
	}

	public static Dictionary<FModGuid, FmodSample> GetUnreferencedSamplesWithGuids(FModReader reader, HashSet<string> allResolved)
	{
		Dictionary<FModGuid, FmodSample> dictionary = new Dictionary<FModGuid, FmodSample>();
		foreach (KeyValuePair<FModGuid, WaveformResourceNode> wavEntry in reader.WavEntries)
		{
			FModGuid key = wavEntry.Key;
			WaveformResourceNode value = wavEntry.Value;
			if (reader.SoundBankData.Count > 0 && value.SubsoundIndex < reader.SoundBankData[value.SoundBankIndex].Samples.Count)
			{
				FmodSample fmodSample = reader.SoundBankData[value.SoundBankIndex].Samples[value.SubsoundIndex];
				if (!allResolved.Contains(fmodSample.Name))
				{
					dictionary[key] = fmodSample;
				}
			}
		}
		return dictionary;
	}

	public static void PrintMissingSamples(FModReader reader, Dictionary<FModGuid, List<FmodSample>> resolvedEvents)
	{
		Debug.WriteLine("----------------");
		int num = resolvedEvents.Values.Sum((List<FmodSample> samples) => samples?.Count ?? 0);
		Debug.WriteLine($"+ Resolved {num} audio sample(s)");
		HashSet<string> allResolvedSampleNames = GetAllResolvedSampleNames(resolvedEvents);
		Dictionary<FModGuid, FmodSample> unreferencedSamplesWithGuids = GetUnreferencedSamplesWithGuids(reader, allResolvedSampleNames);
		if (unreferencedSamplesWithGuids.Count == 0)
		{
			Debug.WriteLine("All audio samples were resolved");
			return;
		}
		Debug.WriteLine($"- Unresolved {unreferencedSamplesWithGuids.Count} audio sample(s):");
		foreach (KeyValuePair<FModGuid, FmodSample> item in unreferencedSamplesWithGuids)
		{
			Debug.WriteLine($"'{item.Value.Name}' sample wasn't resolved (GUID: {item.Key})");
		}
	}
}
