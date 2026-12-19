#define DEBUG
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using FModBankParser.Enums;
using FModBankParser.Metadata;
using FModBankParser.Nodes;
using FModBankParser.Nodes.Buses;
using FModBankParser.Nodes.Effects;
using FModBankParser.Nodes.Instruments;
using FModBankParser.Nodes.Transitions;
using FModBankParser.Objects;
using FModBankParser.Utils;
using Fmod5Sharp.FmodTypes;

namespace FModBankParser;

internal class FModReader
{
	public readonly string BankName;

	public static FFormatInfo FormatInfo;

	public SoundDataInfo? SoundDataInfo;

	public byte[]? EncryptionKey;

	public StringTable? StringTable;

	public SoundTable? SoundTable;

	public FBankInfo BankInfo;

	public FModGuid? PlatformInfo;

	public FHashInfo[] HashData = Array.Empty<FHashInfo>();

	public List<FmodSoundBank> SoundBankData = new List<FmodSoundBank>();

	public readonly Dictionary<FModGuid, EventNode> EventNodes = new Dictionary<FModGuid, EventNode>();

	public readonly Dictionary<FModGuid, BaseBusNode> BusNodes = new Dictionary<FModGuid, BaseBusNode>();

	public readonly Dictionary<FModGuid, BaseEffectNode> EffectNodes = new Dictionary<FModGuid, BaseEffectNode>();

	public readonly Dictionary<FModGuid, TimelineNode> TimelineNodes = new Dictionary<FModGuid, TimelineNode>();

	public readonly Dictionary<FModGuid, BaseTransitionNode> TransitionNodes = new Dictionary<FModGuid, BaseTransitionNode>();

	public readonly Dictionary<FModGuid, BaseInstrumentNode> InstrumentNodes = new Dictionary<FModGuid, BaseInstrumentNode>();

	public readonly Dictionary<FModGuid, WaveformResourceNode> WavEntries = new Dictionary<FModGuid, WaveformResourceNode>();

	public readonly Dictionary<FModGuid, ParameterNode> ParameterNodes = new Dictionary<FModGuid, ParameterNode>();

	public readonly Dictionary<FModGuid, ModulatorNode> ModulatorNodes = new Dictionary<FModGuid, ModulatorNode>();

	public readonly Dictionary<FModGuid, CurveNode> CurveNodes = new Dictionary<FModGuid, CurveNode>();

	public readonly Dictionary<FModGuid, PropertyNode> PropertyNodes = new Dictionary<FModGuid, PropertyNode>();

	public readonly Dictionary<FModGuid, MappingNode> MappingNodes = new Dictionary<FModGuid, MappingNode>();

	public readonly Dictionary<FModGuid, ParameterLayoutNode> ParameterLayoutNodes = new Dictionary<FModGuid, ParameterLayoutNode>();

	public readonly Dictionary<FModGuid, ControllerNode> ControllerNodes = new Dictionary<FModGuid, ControllerNode>();

	public readonly Dictionary<FModGuid, SnapshotNode> SnapshotNodes = new Dictionary<FModGuid, SnapshotNode>();

	public readonly Dictionary<FModGuid, VCANode> VCANodes = new Dictionary<FModGuid, VCANode>();

	public readonly List<FModGuid> ControllerOwnerNodes = new List<FModGuid>();

	public static int Version => FormatInfo.FileVersion;

	public FModReader(BinaryReader Ar, string bankName, byte[]? encryptionKey = null)
	{
		BankName = bankName;
		if (encryptionKey != null)
		{
			EncryptionKey = encryptionKey;
		}
		ParseHeader(Ar);
		ParseNodes(Ar, Ar.BaseStream.Position, Ar.BaseStream.Length);
	}

	private static void ParseHeader(BinaryReader Ar)
	{
		if (Ar.BaseStream.Length < 12)
		{
			throw new Exception("File too small to be a valid RIFF header");
		}
		string @string = Encoding.ASCII.GetString(Ar.ReadBytes(4));
		if (@string != "RIFF")
		{
			throw new Exception("Not a valid RIFF file");
		}
		uint num = Ar.ReadUInt32();
		string string2 = Encoding.ASCII.GetString(Ar.ReadBytes(4));
		if (string2 != "FEV ")
		{
			throw new Exception("Not a valid FMOD bank");
		}
		long num2 = num + 8;
		long length = Ar.BaseStream.Length;
		if (length < num2)
		{
			throw new Exception($"Truncated file: expected {num2} bytes, got {length}");
		}
		if (length > num2)
		{
			Debug.WriteLine($"Warning: file larger than RIFF size (expected {num2}, got {length})");
		}
	}

	private void ParseNodes(BinaryReader Ar, long start, long end)
	{
		Ar.BaseStream.Position = start;
		Stack<FParentContext> parentStack = new Stack<FParentContext>();
		bool flag = false;
		int num = 0;
		while (Ar.BaseStream.Position + 8 <= end)
		{
			long num2 = Ar.BaseStream.Position;
			int num3 = Ar.ReadInt32();
			if ((num3 & 0xFF) == 0)
			{
				num2 = Ar.BaseStream.Position - 3;
				Ar.BaseStream.Position -= 3L;
				num3 = Ar.ReadInt32();
			}
			ERIFFID eRIFFID = (ERIFFID)num3;
			uint num4 = Ar.ReadUInt32();
			long num5 = num2 + 8 + num4;
			if (num4 == 0)
			{
				Ar.BaseStream.Position = num5;
				continue;
			}
			switch (eRIFFID)
			{
			case ERIFFID.CHUNKID_FORMATINFO:
				FormatInfo = new FFormatInfo(Ar);
				break;
			case ERIFFID.CHUNKID_BANKINFO:
				BankInfo = new FBankInfo(Ar);
				break;
			case ERIFFID.CHUNKID_STRINGDATA:
				StringTable = new StringTable(Ar);
				break;
			case ERIFFID.CHUNKID_SOUNDTABLE:
				SoundTable = new SoundTable(Ar);
				break;
			case ERIFFID.CHUNKID_HASHDATA:
				HashData = new HashData(Ar);
				break;
			case ERIFFID.CHUNKID_PLATFORM_INFO:
				PlatformInfo = new FModGuid(Ar);
				break;
			case ERIFFID.CHUNKID_LIST:
			{
				ERIFFID eRIFFID2 = (ERIFFID)Ar.ReadInt32();
				ParseNodes(Ar, Ar.BaseStream.Position, num5);
				break;
			}
			case ERIFFID.CHUNKID_LISTCOUNT:
			{
				uint num6 = Ar.ReadUInt32();
				break;
			}
			case ERIFFID.CHUNKID_BUS:
			case ERIFFID.CHUNKID_GROUPBUSBODY:
			case ERIFFID.CHUNKID_INPUTBUSBODY:
			case ERIFFID.CHUNKID_MASTERBUSBODY:
			case ERIFFID.CHUNKID_RETURNBUSBODY:
			case ERIFFID.CHUNKID_OUTPUTPORTBODY:
				ParseBusNodes(Ar, eRIFFID, parentStack);
				break;
			case ERIFFID.CHUNKID_BUILTINEFFECTBODY:
			case ERIFFID.CHUNKID_PLUGINEFFECTBODY:
			case ERIFFID.CHUNKID_SENDEFFECTBODY:
			case ERIFFID.CHUNKID_EFFECTBODY:
			case ERIFFID.CHUNKID_SIDECHAINEFFECT:
			case ERIFFID.CHUNKID_PARAMETERIZEDEFFECT:
			case ERIFFID.CHUNKID_SPECTRALSIDECHAINEFFECT:
				ParseEffectNodes(Ar, eRIFFID, parentStack);
				break;
			case ERIFFID.CHUNKID_COMMANDINSTRUMENTBODY:
			case ERIFFID.CHUNKID_WAVEFORMINSTRUMENTBODY:
			case ERIFFID.CHUNKID_EFFECTINSTRUMENTBODY:
			case ERIFFID.CHUNKID_SCATTERERINSTRUMENTBODY:
			case ERIFFID.CHUNKID_PROGRAMMERINSTRUMENTBODY:
			case ERIFFID.CHUNKID_MULTIINSTRUMENTBODY:
			case ERIFFID.CHUNKID_EVENTINSTRUMENTBODY:
			case ERIFFID.CHUNKID_SILENCEINSTRUMENTBODY:
			case ERIFFID.CHUNKID_PLAYLIST:
			case ERIFFID.CHUNKID_INSTRUMENT:
				ParseInstrumentNodes(Ar, eRIFFID, parentStack);
				break;
			case ERIFFID.CHUNKID_TRANSITIONREGIONBODY:
			case ERIFFID.CHUNKID_TRANSITIONTIMELINE:
				ParseTransitionNodes(Ar, eRIFFID, parentStack);
				break;
			case ERIFFID.CHUNKID_PROPERTY:
			{
				PropertyNode propertyNode = new PropertyNode(Ar);
				PropertyNodes[propertyNode.MappingGuid] = propertyNode;
				break;
			}
			case ERIFFID.CHUNKID_EVENTBODY:
			{
				EventNode eventNode = new EventNode(Ar);
				EventNodes[eventNode.BaseGuid] = eventNode;
				break;
			}
			case ERIFFID.CHUNKID_MODULATORBODY:
			case ERIFFID.LISTID_MODULATOR:
			{
				ModulatorNode modulatorNode = new ModulatorNode(Ar);
				ModulatorNodes[modulatorNode.BaseGuid] = modulatorNode;
				break;
			}
			case ERIFFID.CHUNKID_PARAMETERBODY:
			{
				ParameterNode parameterNode = new ParameterNode(Ar);
				ParameterNodes[parameterNode.BaseGuid] = parameterNode;
				break;
			}
			case ERIFFID.CHUNKID_PARAMETERLAYOUTBODY:
			{
				ParameterLayoutNode parameterLayoutNode = new ParameterLayoutNode(Ar);
				ParameterLayoutNodes[parameterLayoutNode.BaseGuid] = parameterLayoutNode;
				break;
			}
			case ERIFFID.CHUNKID_WAVEFORMRESOURCE:
			{
				WaveformResourceNode waveformResourceNode = new WaveformResourceNode(Ar);
				WavEntries[waveformResourceNode.BaseGuid] = waveformResourceNode;
				break;
			}
			case ERIFFID.CHUNKID_TIMELINEBODY:
			{
				TimelineNode timelineNode = new TimelineNode(Ar);
				TimelineNodes[timelineNode.BaseGuid] = timelineNode;
				break;
			}
			case ERIFFID.CHUNKID_SNAPSHOTBODY:
			{
				SnapshotNode snapshotNode = new SnapshotNode(Ar);
				SnapshotNodes[snapshotNode.BaseGuid] = snapshotNode;
				break;
			}
			case ERIFFID.LISTID_VCA:
			case ERIFFID.CHUNKID_VCABODY:
			{
				VCANode vCANode = new VCANode(Ar);
				VCANodes[vCANode.BaseGuid] = vCANode;
				break;
			}
			case ERIFFID.CHUNKID_CURVE:
			{
				CurveNode curveNode = new CurveNode(Ar);
				CurveNodes[curveNode.BaseGuid] = curveNode;
				break;
			}
			case ERIFFID.CHUNKID_CONTROLLEROWNER:
			{
				ControllerOwnerNode controllerOwnerNode = new ControllerOwnerNode(Ar);
				ControllerOwnerNodes.AddRange(controllerOwnerNode.Controllers);
				break;
			}
			case ERIFFID.CHUNKID_CONTROLLER:
			{
				ControllerNode controllerNode = new ControllerNode(Ar);
				ControllerNodes[controllerNode.BaseGuid] = controllerNode;
				break;
			}
			case ERIFFID.CHUNKID_MAPPING:
			{
				MappingNode mappingNode = new MappingNode(Ar);
				MappingNodes[mappingNode.BaseGuid] = mappingNode;
				break;
			}
			case ERIFFID.CHUNKID_SOUNDDATAHEADER:
				SoundDataInfo = new SoundDataInfo(Ar);
				break;
			case ERIFFID.CHUNKID_SOUNDDATA:
			{
				SoundDataNode soundDataNode = new SoundDataNode(Ar, num2, num4, num, SoundDataInfo);
				flag = true;
				num++;
				if (soundDataNode.SoundBank != null)
				{
					SoundBankData.Add(soundDataNode.SoundBank);
				}
				break;
			}
			default:
				Debug.WriteLine($"Unknown chunk {eRIFFID} at {num2}, size={num4}, skipped");
				break;
			}
			if (flag && eRIFFID != ERIFFID.CHUNKID_SOUNDDATA)
			{
				break;
			}
			if (Ar.BaseStream.Position != num5)
			{
				if (eRIFFID != ERIFFID.CHUNKID_LIST)
				{
					Debug.WriteLine($"Warning: chunk {eRIFFID} did not parse fully (at {Ar.BaseStream.Position}, should be {num5})");
				}
				Ar.BaseStream.Position = num5;
			}
		}
	}

	private void ParseBusNodes(BinaryReader Ar, ERIFFID nodeId, Stack<FParentContext> parentStack)
	{
		switch (nodeId)
		{
		case ERIFFID.CHUNKID_OUTPUTPORTBODY:
		{
			OutputPortNode outputPortNode = new OutputPortNode(Ar);
			BusNodes[outputPortNode.BaseGuid] = outputPortNode;
			parentStack.Push(new FParentContext(nodeId, outputPortNode.BaseGuid));
			break;
		}
		case ERIFFID.CHUNKID_RETURNBUSBODY:
		{
			ReturnBusNode returnBusNode = new ReturnBusNode(Ar);
			BusNodes[returnBusNode.BaseGuid] = returnBusNode;
			parentStack.Push(new FParentContext(nodeId, returnBusNode.BaseGuid));
			break;
		}
		case ERIFFID.CHUNKID_INPUTBUSBODY:
		{
			InputBusNode inputBusNode = new InputBusNode(Ar);
			BusNodes[inputBusNode.BaseGuid] = inputBusNode;
			parentStack.Push(new FParentContext(nodeId, inputBusNode.BaseGuid));
			break;
		}
		case ERIFFID.CHUNKID_GROUPBUSBODY:
		{
			GroupBusNode groupBusNode = new GroupBusNode(Ar);
			BusNodes[groupBusNode.BaseGuid] = groupBusNode;
			parentStack.Push(new FParentContext(nodeId, groupBusNode.BaseGuid));
			break;
		}
		case ERIFFID.CHUNKID_MASTERBUSBODY:
		{
			MasterBusNode masterBusNode = new MasterBusNode(Ar);
			BusNodes[masterBusNode.BaseGuid] = masterBusNode;
			parentStack.Push(new FParentContext(nodeId, masterBusNode.BaseGuid));
			break;
		}
		case ERIFFID.CHUNKID_BUS:
		{
			FParentContext value;
			bool flag = parentStack.TryPeek(out value);
			bool flag2 = flag;
			if (flag2)
			{
				bool flag3;
				switch (value.NodeId)
				{
				case ERIFFID.CHUNKID_GROUPBUSBODY:
				case ERIFFID.CHUNKID_INPUTBUSBODY:
				case ERIFFID.CHUNKID_MASTERBUSBODY:
				case ERIFFID.CHUNKID_RETURNBUSBODY:
				case ERIFFID.CHUNKID_OUTPUTPORTBODY:
					flag3 = true;
					break;
				default:
					flag3 = false;
					break;
				}
				flag2 = flag3;
			}
			if (flag2)
			{
				BusNode busBody = new BusNode(Ar);
				if (BusNodes.TryGetValue(value.Guid, out BaseBusNode value2))
				{
					value2.BusBody = busBody;
				}
				parentStack.Pop();
			}
			break;
		}
		}
	}

	private void ParseEffectNodes(BinaryReader Ar, ERIFFID nodeId, Stack<FParentContext> parentStack)
	{
		switch (nodeId)
		{
		case ERIFFID.CHUNKID_BUILTINEFFECTBODY:
		{
			BuiltInEffectNode builtInEffectNode2 = new BuiltInEffectNode(Ar);
			EffectNodes[builtInEffectNode2.BaseGuid] = builtInEffectNode2;
			parentStack.Push(new FParentContext(nodeId, builtInEffectNode2.BaseGuid));
			break;
		}
		case ERIFFID.CHUNKID_PLUGINEFFECTBODY:
		{
			PluginEffectNode pluginEffectNode2 = new PluginEffectNode(Ar);
			EffectNodes[pluginEffectNode2.BaseGuid] = pluginEffectNode2;
			parentStack.Push(new FParentContext(nodeId, pluginEffectNode2.BaseGuid));
			break;
		}
		case ERIFFID.CHUNKID_PARAMETERIZEDEFFECT:
		{
			if (!parentStack.TryPeek(out var value3))
			{
				break;
			}
			ERIFFID nodeId2 = value3.NodeId;
			if (nodeId2 != ERIFFID.CHUNKID_BUILTINEFFECTBODY && nodeId2 != ERIFFID.CHUNKID_PLUGINEFFECTBODY)
			{
				break;
			}
			ParameterizedEffectNode paramEffectBody = new ParameterizedEffectNode(Ar);
			if (EffectNodes.TryGetValue(value3.Guid, out BaseEffectNode value4))
			{
				if (value4 is BuiltInEffectNode builtInEffectNode)
				{
					builtInEffectNode.ParamEffectBody = paramEffectBody;
				}
				else if (value4 is PluginEffectNode pluginEffectNode)
				{
					pluginEffectNode.ParamEffectBody = paramEffectBody;
				}
			}
			parentStack.Pop();
			parentStack.Push(new FParentContext(nodeId, value3.Guid));
			break;
		}
		case ERIFFID.CHUNKID_SPECTRALSIDECHAINEFFECT:
		{
			SpectralSideChainEffectNode spectralSideChainEffectNode = new SpectralSideChainEffectNode(Ar);
			EffectNodes[spectralSideChainEffectNode.BaseGuid] = spectralSideChainEffectNode;
			parentStack.Push(new FParentContext(nodeId, spectralSideChainEffectNode.BaseGuid));
			break;
		}
		case ERIFFID.CHUNKID_SENDEFFECTBODY:
		{
			SendEffectNode sendEffectNode = new SendEffectNode(Ar);
			EffectNodes[sendEffectNode.BaseGuid] = sendEffectNode;
			parentStack.Push(new FParentContext(nodeId, sendEffectNode.BaseGuid));
			break;
		}
		case ERIFFID.CHUNKID_SIDECHAINEFFECT:
		{
			SideChainEffectNode sideChainEffectNode = new SideChainEffectNode(Ar);
			EffectNodes[sideChainEffectNode.BaseGuid] = sideChainEffectNode;
			parentStack.Push(new FParentContext(nodeId, sideChainEffectNode.BaseGuid));
			break;
		}
		case ERIFFID.CHUNKID_EFFECTBODY:
		{
			FParentContext value;
			bool flag = parentStack.TryPeek(out value);
			bool flag2 = flag;
			if (flag2)
			{
				bool flag3;
				switch (value.NodeId)
				{
				case ERIFFID.CHUNKID_SENDEFFECTBODY:
				case ERIFFID.CHUNKID_SIDECHAINEFFECT:
				case ERIFFID.CHUNKID_PARAMETERIZEDEFFECT:
				case ERIFFID.CHUNKID_SPECTRALSIDECHAINEFFECT:
					flag3 = true;
					break;
				default:
					flag3 = false;
					break;
				}
				flag2 = flag3;
			}
			if (flag2)
			{
				EffectNode effectBody = new EffectNode(Ar);
				if (EffectNodes.TryGetValue(value.Guid, out BaseEffectNode value2))
				{
					value2.EffectBody = effectBody;
				}
				parentStack.Pop();
			}
			break;
		}
		}
	}

	private void ParseInstrumentNodes(BinaryReader Ar, ERIFFID nodeId, Stack<FParentContext> parentStack)
	{
		switch (nodeId)
		{
		case ERIFFID.CHUNKID_SCATTERERINSTRUMENTBODY:
		{
			ScattererInstrumentNode scattererInstrumentNode2 = new ScattererInstrumentNode(Ar);
			InstrumentNodes[scattererInstrumentNode2.BaseGuid] = scattererInstrumentNode2;
			parentStack.Push(new FParentContext(nodeId, scattererInstrumentNode2.BaseGuid));
			break;
		}
		case ERIFFID.CHUNKID_MULTIINSTRUMENTBODY:
		{
			MultiInstrumentNode multiInstrumentNode2 = new MultiInstrumentNode(Ar);
			InstrumentNodes[multiInstrumentNode2.BaseGuid] = multiInstrumentNode2;
			parentStack.Push(new FParentContext(nodeId, multiInstrumentNode2.BaseGuid));
			break;
		}
		case ERIFFID.CHUNKID_PLAYLIST:
		{
			if (!parentStack.TryPeek(out var value3))
			{
				break;
			}
			ERIFFID nodeId2 = value3.NodeId;
			if (nodeId2 != ERIFFID.CHUNKID_SCATTERERINSTRUMENTBODY && nodeId2 != ERIFFID.CHUNKID_MULTIINSTRUMENTBODY)
			{
				break;
			}
			PlaylistNode playlistBody = new PlaylistNode(Ar);
			if (InstrumentNodes.TryGetValue(value3.Guid, out BaseInstrumentNode value4))
			{
				if (value4 is ScattererInstrumentNode scattererInstrumentNode)
				{
					scattererInstrumentNode.PlaylistBody = playlistBody;
				}
				else if (value4 is MultiInstrumentNode multiInstrumentNode)
				{
					multiInstrumentNode.PlaylistBody = playlistBody;
				}
			}
			parentStack.Pop();
			parentStack.Push(new FParentContext(nodeId, value3.Guid));
			break;
		}
		case ERIFFID.CHUNKID_PROGRAMMERINSTRUMENTBODY:
		{
			ProgrammerInstrumentNode programmerInstrumentNode = new ProgrammerInstrumentNode(Ar);
			InstrumentNodes[programmerInstrumentNode.BaseGuid] = programmerInstrumentNode;
			parentStack.Push(new FParentContext(nodeId, programmerInstrumentNode.BaseGuid));
			break;
		}
		case ERIFFID.CHUNKID_COMMANDINSTRUMENTBODY:
		{
			CommandInstrumentNode commandInstrumentNode = new CommandInstrumentNode(Ar);
			InstrumentNodes[commandInstrumentNode.BaseGuid] = commandInstrumentNode;
			parentStack.Push(new FParentContext(nodeId, commandInstrumentNode.BaseGuid));
			break;
		}
		case ERIFFID.CHUNKID_WAVEFORMINSTRUMENTBODY:
		{
			WaveformInstrumentNode waveformInstrumentNode = new WaveformInstrumentNode(Ar);
			InstrumentNodes[waveformInstrumentNode.BaseGuid] = waveformInstrumentNode;
			parentStack.Push(new FParentContext(nodeId, waveformInstrumentNode.BaseGuid));
			break;
		}
		case ERIFFID.CHUNKID_EVENTINSTRUMENTBODY:
		{
			EventInstrumentNode eventInstrumentNode = new EventInstrumentNode(Ar);
			InstrumentNodes[eventInstrumentNode.BaseGuid] = eventInstrumentNode;
			parentStack.Push(new FParentContext(nodeId, eventInstrumentNode.BaseGuid));
			break;
		}
		case ERIFFID.CHUNKID_SILENCEINSTRUMENTBODY:
		{
			SilenceInstrumentNode silenceInstrumentNode = new SilenceInstrumentNode(Ar);
			InstrumentNodes[silenceInstrumentNode.BaseGuid] = silenceInstrumentNode;
			parentStack.Push(new FParentContext(nodeId, silenceInstrumentNode.BaseGuid));
			break;
		}
		case ERIFFID.CHUNKID_EFFECTINSTRUMENTBODY:
		{
			EffectInstrumentNode effectInstrumentNode = new EffectInstrumentNode(Ar);
			InstrumentNodes[effectInstrumentNode.BaseGuid] = effectInstrumentNode;
			parentStack.Push(new FParentContext(nodeId, effectInstrumentNode.BaseGuid));
			break;
		}
		case ERIFFID.CHUNKID_INSTRUMENT:
		{
			FParentContext value;
			bool flag = parentStack.TryPeek(out value);
			bool flag2 = flag;
			if (flag2)
			{
				bool flag3;
				switch (value.NodeId)
				{
				case ERIFFID.CHUNKID_COMMANDINSTRUMENTBODY:
				case ERIFFID.CHUNKID_WAVEFORMINSTRUMENTBODY:
				case ERIFFID.CHUNKID_EFFECTINSTRUMENTBODY:
				case ERIFFID.CHUNKID_PROGRAMMERINSTRUMENTBODY:
				case ERIFFID.CHUNKID_EVENTINSTRUMENTBODY:
				case ERIFFID.CHUNKID_SILENCEINSTRUMENTBODY:
				case ERIFFID.CHUNKID_PLAYLIST:
					flag3 = true;
					break;
				default:
					flag3 = false;
					break;
				}
				flag2 = flag3;
			}
			if (flag2)
			{
				InstrumentNode instrumentBody = new InstrumentNode(Ar);
				if (InstrumentNodes.TryGetValue(value.Guid, out BaseInstrumentNode value2))
				{
					value2.InstrumentBody = instrumentBody;
				}
				parentStack.Pop();
			}
			break;
		}
		}
	}

	private void ParseTransitionNodes(BinaryReader Ar, ERIFFID nodeId, Stack<FParentContext> parentStack)
	{
		switch (nodeId)
		{
		case ERIFFID.CHUNKID_TRANSITIONREGIONBODY:
		{
			TransitionRegionNode transitionRegionNode = new TransitionRegionNode(Ar);
			TransitionNodes[transitionRegionNode.BaseGuid] = transitionRegionNode;
			parentStack.Push(new FParentContext(nodeId, transitionRegionNode.BaseGuid));
			break;
		}
		case ERIFFID.CHUNKID_TRANSITIONTIMELINE:
		{
			if (parentStack.TryPeek(out var value) && value.NodeId == ERIFFID.CHUNKID_TRANSITIONREGIONBODY)
			{
				TransitionTimelineNode transitionBody = new TransitionTimelineNode(Ar);
				if (TransitionNodes.TryGetValue(value.Guid, out BaseTransitionNode value2))
				{
					value2.TransitionBody = transitionBody;
				}
				parentStack.Pop();
			}
			break;
		}
		}
	}

	public bool TryGetSoundSampleFromSoundTable(string key, out FmodSample? sample)
	{
		sample = null;
		if (SoundTable == null || SoundBankData == null)
		{
			Debug.WriteLine("Sound table or sound bank data is missing, cannot retrieve sound info");
			return false;
		}
		ulong num = JenkinsHash.Hash64(key);
		int num2 = SoundTable.Find(num);
		if (num2 == -1)
		{
			Debug.WriteLine($"Sound with key '{key}' (hash {num:X}) not found in sound table");
			return false;
		}
		if (SoundTable.SoundbankIndex < SoundBankData.Count)
		{
			FmodSoundBank fmodSoundBank = SoundBankData[SoundTable.SoundbankIndex];
			if (num2 >= 0 && num2 < fmodSoundBank.Samples.Count)
			{
				sample = fmodSoundBank.Samples[num2];
				return true;
			}
		}
		return false;
	}

	public List<FmodSample> ExtractTracks()
	{
		return SoundBankData.SelectMany((FmodSoundBank bank) => bank.Samples).ToList();
	}

	public List<FmodSample> ExtractSoundTableTracks()
	{
		return (SoundTable != null && SoundBankData != null) ? SoundBankData[SoundTable.SoundbankIndex].Samples.ToList() : new List<FmodSample>();
	}

	public FModGuid GetBankGuid()
	{
		return BankInfo.BaseGuid;
	}

	public void Merge(FModReader src)
	{
		BackportFixes.ThrowIfNull(src);
		if (this == src)
		{
			return;
		}
		foreach (KeyValuePair<FModGuid, EventNode> eventNode in src.EventNodes)
		{
			EventNodes[eventNode.Key] = eventNode.Value;
		}
		foreach (KeyValuePair<FModGuid, BaseBusNode> busNode in src.BusNodes)
		{
			BusNodes[busNode.Key] = busNode.Value;
		}
		foreach (KeyValuePair<FModGuid, BaseEffectNode> effectNode in src.EffectNodes)
		{
			EffectNodes[effectNode.Key] = effectNode.Value;
		}
		foreach (KeyValuePair<FModGuid, TimelineNode> timelineNode in src.TimelineNodes)
		{
			TimelineNodes[timelineNode.Key] = timelineNode.Value;
		}
		foreach (KeyValuePair<FModGuid, BaseTransitionNode> transitionNode in src.TransitionNodes)
		{
			TransitionNodes[transitionNode.Key] = transitionNode.Value;
		}
		foreach (KeyValuePair<FModGuid, BaseInstrumentNode> instrumentNode in src.InstrumentNodes)
		{
			InstrumentNodes[instrumentNode.Key] = instrumentNode.Value;
		}
		foreach (KeyValuePair<FModGuid, WaveformResourceNode> wavEntry in src.WavEntries)
		{
			WavEntries[wavEntry.Key] = wavEntry.Value;
		}
		foreach (KeyValuePair<FModGuid, ParameterNode> parameterNode in src.ParameterNodes)
		{
			ParameterNodes[parameterNode.Key] = parameterNode.Value;
		}
		foreach (KeyValuePair<FModGuid, ModulatorNode> modulatorNode in src.ModulatorNodes)
		{
			ModulatorNodes[modulatorNode.Key] = modulatorNode.Value;
		}
		foreach (KeyValuePair<FModGuid, CurveNode> curveNode in src.CurveNodes)
		{
			CurveNodes[curveNode.Key] = curveNode.Value;
		}
		foreach (KeyValuePair<FModGuid, PropertyNode> propertyNode in src.PropertyNodes)
		{
			PropertyNodes[propertyNode.Key] = propertyNode.Value;
		}
		foreach (KeyValuePair<FModGuid, MappingNode> mappingNode in src.MappingNodes)
		{
			MappingNodes[mappingNode.Key] = mappingNode.Value;
		}
		foreach (KeyValuePair<FModGuid, ParameterLayoutNode> parameterLayoutNode in src.ParameterLayoutNodes)
		{
			ParameterLayoutNodes[parameterLayoutNode.Key] = parameterLayoutNode.Value;
		}
		foreach (KeyValuePair<FModGuid, ControllerNode> controllerNode in src.ControllerNodes)
		{
			ControllerNodes[controllerNode.Key] = controllerNode.Value;
		}
		foreach (KeyValuePair<FModGuid, SnapshotNode> snapshotNode in src.SnapshotNodes)
		{
			SnapshotNodes[snapshotNode.Key] = snapshotNode.Value;
		}
		foreach (KeyValuePair<FModGuid, VCANode> vCANode in src.VCANodes)
		{
			VCANodes[vCANode.Key] = vCANode.Value;
		}
		SoundBankData.AddRange(src.SoundBankData);
		ControllerOwnerNodes.AddRange(src.ControllerOwnerNodes);
		FHashInfo[] hashData = src.HashData;
		if (hashData != null && hashData.Length > 0)
		{
			hashData = HashData;
			FHashInfo[] hashData2 = src.HashData;
			int num = 0;
			FHashInfo[] array = new FHashInfo[hashData.Length + hashData2.Length];
			System.ReadOnlySpan<FHashInfo> readOnlySpan = new System.ReadOnlySpan<FHashInfo>(hashData);
			readOnlySpan.CopyTo(new System.Span<FHashInfo>(array).Slice(num, readOnlySpan.Length));
			num += readOnlySpan.Length;
			System.ReadOnlySpan<FHashInfo> readOnlySpan2 = new System.ReadOnlySpan<FHashInfo>(hashData2);
			readOnlySpan2.CopyTo(new System.Span<FHashInfo>(array).Slice(num, readOnlySpan2.Length));
			num += readOnlySpan2.Length;
			HashData = array;
		}
	}

	public static uint ReadX16(BinaryReader Ar)
	{
		short num = Ar.ReadInt16();
		ushort num2 = (ushort)num;
		uint num3 = num2;
		if ((num2 & 0x8000u) != 0)
		{
			ushort num4 = Ar.ReadUInt16();
			num3 &= 0x7FFFu;
			num3 |= (uint)(num4 << 15);
		}
		return num3;
	}

	public static string ReadString(BinaryReader Ar)
	{
		uint num = ReadX16(Ar);
		if (num == 0)
		{
			return string.Empty;
		}
		byte[] bytes = Ar.ReadBytes((int)num);
		return Encoding.UTF8.GetString(bytes);
	}

	public static T[] ReadVersionedElemListImp<T>(BinaryReader Ar, Func<BinaryReader, T>? readElem = null)
	{
		uint num = ReadX16(Ar);
		int num2 = (int)(num >> 1);
		if (num2 <= 0)
		{
			return Array.Empty<T>();
		}
		T[] array = new T[num2];
		for (int i = 0; i < num2; i++)
		{
			Ar.ReadUInt16();
			if (readElem != null)
			{
				array[i] = readElem(Ar);
				continue;
			}
			array[i] = (T)Activator.CreateInstance(typeof(T), Ar);
		}
		return array;
	}

	public static T[] ReadElemListImp<T>(BinaryReader Ar, Func<BinaryReader, T>? readElem = null)
	{
		uint num = ReadX16(Ar);
		int num2 = (int)(num >> 1);
		if (num2 <= 0)
		{
			return Array.Empty<T>();
		}
		T[] array = new T[num2];
		Ar.ReadUInt16();
		for (int i = 0; i < num2; i++)
		{
			if (readElem != null)
			{
				array[i] = readElem(Ar);
				continue;
			}
			array[i] = (T)Activator.CreateInstance(typeof(T), Ar);
		}
		return array;
	}

	public static FUInt24[] ReadSimpleArray24(BinaryReader Ar)
	{
		uint num = ReadX16(Ar);
		if (num == 0)
		{
			return Array.Empty<FUInt24>();
		}
		int num2 = checked((int)num * 3);
		byte[] array = Ar.ReadBytes(num2);
		if (array.Length != num2)
		{
			throw new EndOfStreamException($"Expected {num2} bytes, got {array.Length}");
		}
		FUInt24[] array2 = new FUInt24[num];
		int num3 = 0;
		for (int i = 0; i < num; i++)
		{
			uint v = (uint)(array[num3] | (array[num3 + 1] << 8) | (array[num3 + 2] << 16));
			num3 += 3;
			array2[i] = new FUInt24(v);
		}
		return array2;
	}
}
