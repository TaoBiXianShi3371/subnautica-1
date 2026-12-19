using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using DependencyDataFormat;
using FMOD.Studio;
using FMODUnity;
using FModBankParser;
using Fmod5Sharp.FmodTypes;
using Nautilus.Handlers;
using Nautilus.Utility;
using UnityEngine.AddressableAssets;

namespace BZtoSNLoader;

public static class BZAudioLoader
{
	public readonly record struct FMODRaw(string name);

	public record RawNameResult(FMODRaw raw, ReadOnlyMemory<byte> data)
	{
		public ReadOnlyMemory<byte> data { get; set; } = data;
	}

	private record CallbackGroup(RawNameResult[] results, FMODRawNameCallback onLoaded);

	[Union]
	private struct FMODRawNameCallback : IUnion
	{
		public object? Value { get; }

		[CompilerGenerated]
		public FMODRawNameCallback(Action<RawNameResult> value)
		{
			Value = value;
		}

		[CompilerGenerated]
		public FMODRawNameCallback(Action<RawNameResult[]> value)
		{
			Value = value;
		}
	}

	private record RawLocator(FMODRaw Raw, FMODAudioLocator locator);

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public string bankName;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass14_1
	{
		public FModReader reader;

		public _003C_003Ec__DisplayClass14_0 CS_0024_003C_003E8__locals1;

		internal void _003CProcessAllAudioRequests_003Eb__1()
		{
			reader = global::FModBankParser.FModBankParser.LoadSoundBank(new FileInfo(BZGameData.GetBankFilePath(CS_0024_003C_003E8__locals1.bankName)));
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass15_0
	{
		public FmodSoundBank soundBank;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass15_1
	{
		public RawLocator request;

		public _003C_003Ec__DisplayClass15_0 CS_0024_003C_003E8__locals1;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass15_2
	{
		public byte[] data;

		public _003C_003Ec__DisplayClass15_1 CS_0024_003C_003E8__locals2;

		internal void _003CProcessBankAudioRequests_003Eb__0()
		{
			CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.soundBank.Samples[CS_0024_003C_003E8__locals2.request.locator.sampleIndex].RebuildAsStandardFileFormat(out data, out string _);
		}

		internal void _003CProcessBankAudioRequests_003Eb__1(RawNameResult result)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			result.data = (ReadOnlyMemory<byte>)(data);
		}
	}

	[CompilerGenerated]
	private sealed class _003CProcessAllAudioRequests_003Ed__14 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public WaitScreenHandler.WaitScreenTask task;

		private RawLocator[] _003CwithLocators_003E5__1;

		private Dictionary<string, List<RawLocator>> _003CrequestsByBank_003E5__2;

		private RawLocator[] _003C_003Es__3;

		private int _003C_003Es__4;

		private RawLocator _003CwithLocator_003E5__5;

		private List<RawLocator> _003Clocators_003E5__6;

		private Dictionary<string, List<RawLocator>>.Enumerator _003C_003Es__7;

		private _003C_003Ec__DisplayClass14_0 _003C_003E8__8;

		private List<RawLocator> _003CrequestsWithinBank_003E5__9;

		private _003C_003Ec__DisplayClass14_1 _003C_003E8__10;

		private Task _003CbankLoad_003E5__11;

		private FmodSoundBank _003CsoundBank_003E5__12;

		private List<CallbackGroup>.Enumerator _003C_003Es__13;

		private CallbackGroup _003Ccallback_003E5__14;

		private RawNameResult[] _003C_003Es__15;

		private int _003C_003Es__16;

		private RawNameResult _003Cresult_003E5__17;

		private Action<RawNameResult> _003ConLoaded_003E5__18;

		private Action<RawNameResult[]> _003ConLoaded_003E5__19;

		private FMODRawNameCallback _003C_003Es__20;

		private object _003C_003Es__21;

		private Exception _003Ce_003E5__22;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CProcessAllAudioRequests_003Ed__14(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || (uint)(num - 1) <= 1u)
			{
				try
				{
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			}
			_003CwithLocators_003E5__1 = null;
			_003CrequestsByBank_003E5__2 = null;
			_003C_003Es__3 = null;
			_003CwithLocator_003E5__5 = null;
			_003Clocators_003E5__6 = null;
			_003C_003Es__7 = default(Dictionary<string, List<RawLocator>>.Enumerator);
			_003C_003E8__8 = null;
			_003CrequestsWithinBank_003E5__9 = null;
			_003C_003E8__10 = null;
			_003CbankLoad_003E5__11 = null;
			_003CsoundBank_003E5__12 = null;
			_003C_003Es__13 = default(List<CallbackGroup>.Enumerator);
			_003Ccallback_003E5__14 = null;
			_003C_003Es__15 = null;
			_003Cresult_003E5__17 = null;
			_003ConLoaded_003E5__18 = null;
			_003ConLoaded_003E5__19 = null;
			_003C_003Es__20 = default(FMODRawNameCallback);
			_003C_003Es__21 = null;
			_003Ce_003E5__22 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			//IL_04bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0318: Unknown result type (might be due to invalid IL or missing references)
			//IL_031d: Unknown result type (might be due to invalid IL or missing references)
			try
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					allowNewWaitScreenAudioRequests = false;
					_003CwithLocators_003E5__1 = queuedRequests.Keys.Select((FMODRaw rN) => new RawLocator(rN, GetLocator(rN))).ToArray();
					_003CrequestsByBank_003E5__2 = new Dictionary<string, List<RawLocator>>();
					_003C_003Es__3 = _003CwithLocators_003E5__1;
					for (_003C_003Es__4 = 0; _003C_003Es__4 < _003C_003Es__3.Length; _003C_003Es__4++)
					{
						_003CwithLocator_003E5__5 = _003C_003Es__3[_003C_003Es__4];
						if (!_003CrequestsByBank_003E5__2.TryGetValue(_003CwithLocator_003E5__5.locator.bankName, out _003Clocators_003E5__6))
						{
							_003Clocators_003E5__6 = new List<RawLocator>();
							_003CrequestsByBank_003E5__2[_003CwithLocator_003E5__5.locator.bankName] = _003Clocators_003E5__6;
						}
						_003Clocators_003E5__6.Add(_003CwithLocator_003E5__5);
						_003Clocators_003E5__6 = null;
						_003CwithLocator_003E5__5 = null;
					}
					_003C_003Es__3 = null;
					_003C_003Es__7 = _003CrequestsByBank_003E5__2.GetEnumerator();
					_003C_003E1__state = -3;
					break;
				case 1:
					_003C_003E1__state = -3;
					_003CsoundBank_003E5__12 = _003C_003E8__10.reader.SoundBankData[0];
					_003C_003E2__current = ProcessBankAudioRequests(_003CsoundBank_003E5__12, _003CrequestsWithinBank_003E5__9);
					_003C_003E1__state = 2;
					return true;
				case 2:
					_003C_003E1__state = -3;
					_003C_003E8__10 = null;
					_003CbankLoad_003E5__11 = null;
					_003CsoundBank_003E5__12 = null;
					_003C_003E8__8 = null;
					_003CrequestsWithinBank_003E5__9 = null;
					break;
				}
				if (_003C_003Es__7.MoveNext())
				{
					_003C_003E8__8 = new _003C_003Ec__DisplayClass14_0();
					_003C_003Es__7.Current.Deconstruct(out var key, out var value);
					_003C_003E8__8.bankName = key;
					_003CrequestsWithinBank_003E5__9 = value;
					_003C_003E8__10 = new _003C_003Ec__DisplayClass14_1();
					_003C_003E8__10.CS_0024_003C_003E8__locals1 = _003C_003E8__8;
					_003C_003E8__10.reader = null;
					_003CbankLoad_003E5__11 = Task.Run(delegate
					{
						_003C_003E8__10.reader = global::FModBankParser.FModBankParser.LoadSoundBank(new FileInfo(BZGameData.GetBankFilePath(_003C_003E8__10.CS_0024_003C_003E8__locals1.bankName)));
					});
					_003C_003E2__current = AsyncUtils.WaitUntilTaskComplete(_003CbankLoad_003E5__11);
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003Em__Finally1();
				_003C_003Es__7 = default(Dictionary<string, List<RawLocator>>.Enumerator);
				_003C_003Es__13 = callbackGroups.GetEnumerator();
				try
				{
					while (_003C_003Es__13.MoveNext())
					{
						_003Ccallback_003E5__14 = _003C_003Es__13.Current;
						if (_003Ccallback_003E5__14 == null)
						{
							continue;
						}
						_003C_003Es__15 = _003Ccallback_003E5__14.results;
						_003C_003Es__16 = 0;
						while (true)
						{
							if (_003C_003Es__16 < _003C_003Es__15.Length)
							{
								_003Cresult_003E5__17 = _003C_003Es__15[_003C_003Es__16];
								if (_003Cresult_003E5__17.data.IsEmpty)
								{
									Plugin.Logger.LogError((object)("Failed to load data for " + _003Cresult_003E5__17.raw.name + ". Skipping callbacks..."));
									break;
								}
								_003C_003Es__16++;
								continue;
							}
							_003C_003Es__15 = null;
							try
							{
								FMODRawNameCallback onLoaded = _003Ccallback_003E5__14.onLoaded;
								_003C_003Es__20 = onLoaded;
								_003C_003Es__21 = _003C_003Es__20.Value;
								_003ConLoaded_003E5__18 = _003C_003Es__21 as Action<RawNameResult>;
								if (_003ConLoaded_003E5__18 == null)
								{
									_003ConLoaded_003E5__19 = _003C_003Es__21 as Action<RawNameResult[]>;
									if (_003ConLoaded_003E5__19 != null)
									{
										_003ConLoaded_003E5__19(_003Ccallback_003E5__14.results);
									}
								}
								else
								{
									_003ConLoaded_003E5__18(_003Ccallback_003E5__14.results[0]);
								}
								_003ConLoaded_003E5__18 = null;
								_003ConLoaded_003E5__19 = null;
								_003C_003Es__20 = default(FMODRawNameCallback);
								_003C_003Es__21 = null;
							}
							catch (Exception ex)
							{
								_003Ce_003E5__22 = ex;
								Plugin.Logger.LogError((object)$"Exception thrown while executing callback. {_003Ce_003E5__22}");
							}
							_003Ccallback_003E5__14 = null;
							break;
						}
					}
				}
				finally
				{
					((IDisposable)_003C_003Es__13).Dispose();
				}
				_003C_003Es__13 = default(List<CallbackGroup>.Enumerator);
				callbackGroups.Clear();
				queuedRequests.Clear();
				FMOD.Studio.System studioSystem = RuntimeManager.StudioSystem;
				studioSystem.flushCommands();
				return false;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003Es__7).Dispose();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _003CProcessBankAudioRequests_003Ed__15 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public FmodSoundBank soundBank;

		public List<RawLocator> requests;

		private _003C_003Ec__DisplayClass15_0 _003C_003E8__1;

		private List<RawLocator>.Enumerator _003C_003Es__2;

		private _003C_003Ec__DisplayClass15_1 _003C_003E8__3;

		private _003C_003Ec__DisplayClass15_2 _003C_003E8__4;

		private Task _003CrawFileProcess_003E5__5;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CProcessBankAudioRequests_003Ed__15(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num == -3 || num == 1)
			{
				try
				{
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			}
			_003C_003E8__1 = null;
			_003C_003Es__2 = default(List<RawLocator>.Enumerator);
			_003C_003E8__3 = null;
			_003C_003E8__4 = null;
			_003CrawFileProcess_003E5__5 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			try
			{
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E8__1 = new _003C_003Ec__DisplayClass15_0();
					_003C_003E8__1.soundBank = soundBank;
					_003C_003Es__2 = requests.GetEnumerator();
					_003C_003E1__state = -3;
					break;
				case 1:
					_003C_003E1__state = -3;
					queuedRequests[_003C_003E8__4.CS_0024_003C_003E8__locals2.request.Raw].ForEach(delegate(RawNameResult result)
					{
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						result.data = (ReadOnlyMemory<byte>)(_003C_003E8__4.data);
					});
					_003C_003E8__4 = null;
					_003CrawFileProcess_003E5__5 = null;
					_003C_003E8__3 = null;
					break;
				}
				if (_003C_003Es__2.MoveNext())
				{
					_003C_003E8__3 = new _003C_003Ec__DisplayClass15_1();
					_003C_003E8__3.CS_0024_003C_003E8__locals1 = _003C_003E8__1;
					_003C_003E8__3.request = _003C_003Es__2.Current;
					_003C_003E8__4 = new _003C_003Ec__DisplayClass15_2();
					_003C_003E8__4.CS_0024_003C_003E8__locals2 = _003C_003E8__3;
					_003C_003E8__4.data = null;
					_003CrawFileProcess_003E5__5 = Task.Run(delegate
					{
						_003C_003E8__4.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.soundBank.Samples[_003C_003E8__4.CS_0024_003C_003E8__locals2.request.locator.sampleIndex].RebuildAsStandardFileFormat(out _003C_003E8__4.data, out string _);
					});
					_003C_003E2__current = AsyncUtils.WaitUntilTaskComplete(_003CrawFileProcess_003E5__5);
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003Em__Finally1();
				_003C_003Es__2 = default(List<RawLocator>.Enumerator);
				return false;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003Es__2).Dispose();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private static bool allowNewWaitScreenAudioRequests = true;

	private static readonly Dictionary<FMODRaw, List<RawNameResult>> queuedRequests = new Dictionary<FMODRaw, List<RawNameResult>>();

	private static readonly List<CallbackGroup> callbackGroups = new List<CallbackGroup>();

	public static void RequestWaitScreenLoadAudio(FMODRaw raw, Action<RawNameResult> onLoaded)
	{
		EnqueueWaitScreenLoad(new FMODRaw[1] { raw }, new FMODRawNameCallback(onLoaded));
	}

	public static void RequestWaitScreenLoadAudio(FMODRaw[] raws, Action<RawNameResult[]> onLoaded)
	{
		EnqueueWaitScreenLoad(raws, new FMODRawNameCallback(onLoaded));
	}

	private static void EnqueueWaitScreenLoad(FMODRaw[] rawNames, FMODRawNameCallback onLoaded)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		BZGameData.ThrowIfNotFound();
		if (!allowNewWaitScreenAudioRequests)
		{
			throw new Exception("Cannot register wait screen audio this late!");
		}
		AssertValidRawNames(rawNames);
		CallbackGroup callbackGroup = new CallbackGroup(new RawNameResult[rawNames.Length], onLoaded);
		for (int i = 0; i < rawNames.Length; i++)
		{
			FMODRaw fMODRaw = rawNames[i];
			RawNameResult rawNameResult = new RawNameResult(fMODRaw, (ReadOnlyMemory<byte>)((byte[])null));
			callbackGroup.results[i] = rawNameResult;
			if (!queuedRequests.TryGetValue(fMODRaw, out var value))
			{
				value = new List<RawNameResult>();
				queuedRequests[fMODRaw] = value;
			}
			value.Add(rawNameResult);
		}
		callbackGroups.Add(callbackGroup);
	}

	private static void AssertValidRawNames(FMODRaw[] rawNames)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		foreach (FMODRaw fMODRaw in rawNames)
		{
			if (!BZGameData.fmodFileLocatorData.fileNameToLocation.TryGetValue(fMODRaw.name, out var _))
			{
				throw new InvalidKeyException($"Invalid BZ FMOD Audio Name: \"{fMODRaw.name}\"!");
			}
		}
	}

	private static FMODAudioLocator GetLocator(FMODRaw raw)
	{
		return BZGameData.fmodFileLocatorData.fileNameToLocation[raw.name];
	}

	internal static void Register()
	{
		WaitScreenHandler.RegisterAsyncLoadTask("Below Zero to Subnautica Loader", (Func<WaitScreenHandler.WaitScreenTask, IEnumerator>)ProcessAllAudioRequests, (string)null);
	}

	[IteratorStateMachine(typeof(_003CProcessAllAudioRequests_003Ed__14))]
	private static IEnumerator ProcessAllAudioRequests(WaitScreenHandler.WaitScreenTask task)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CProcessAllAudioRequests_003Ed__14(0)
		{
			task = task
		};
	}

	[IteratorStateMachine(typeof(_003CProcessBankAudioRequests_003Ed__15))]
	private static IEnumerator ProcessBankAudioRequests(FmodSoundBank soundBank, List<RawLocator> requests)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CProcessBankAudioRequests_003Ed__15(0)
		{
			soundBank = soundBank,
			requests = requests
		};
	}
}
