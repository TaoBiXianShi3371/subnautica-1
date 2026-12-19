using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Task = System.Threading.Tasks.Task;
using DependencyDataFormat;
using FMOD;
using FMODSystem = FMOD.System;
using FMOD.Studio;
using FMODUnity;
using FModBankParser;
using FModBankParser.Metadata;
using Fmod5Sharp.FmodTypes;
using Nautilus.Commands;
using Nautilus.Handlers;
using Nautilus.Utility;
using Newtonsoft.Json;
using UWE;
using UnityEngine;

namespace BZtoSNLoader;

internal static class AudioCommands
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public FMODAudioLocator locator;

		public IOut<byte[]> result;

		internal void _003CLoadRawAudioAsync_003Eb__0()
		{
			FModReader fModReader = global::FModBankParser.FModBankParser.LoadSoundBank(new FileInfo(BZGameData.GetBankFilePath(locator.bankName)));
			fModReader.SoundBankData[0].Samples[locator.sampleIndex].RebuildAsStandardFileFormat(out byte[] data, out string _);
			fModReader = null;
			result.Set(data);
		}
	}

	[CompilerGenerated]
	private sealed class _003CLoadRawAudioAsync_003Ed__5 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public BZAudioLoader.FMODRaw raw;

		public IOut<byte[]> result;

		private _003C_003Ec__DisplayClass5_0 _003C_003E8__1;

		private Task _003Cdecode_003E5__2;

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
		public _003CLoadRawAudioAsync_003Ed__5(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003C_003E8__1 = null;
			_003Cdecode_003E5__2 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E8__1 = new _003C_003Ec__DisplayClass5_0();
				_003C_003E8__1.result = result;
				BZGameData.ThrowIfNotFound();
				_003C_003E8__1.locator = BZGameData.fmodFileLocatorData.fileNameToLocation[raw.name];
				_003Cdecode_003E5__2 = Task.Run(delegate
				{
					FModReader fModReader = global::FModBankParser.FModBankParser.LoadSoundBank(new FileInfo(BZGameData.GetBankFilePath(_003C_003E8__1.locator.bankName)));
					fModReader.SoundBankData[0].Samples[_003C_003E8__1.locator.sampleIndex].RebuildAsStandardFileFormat(out byte[] data, out string _);
					fModReader = null;
					_003C_003E8__1.result.Set(data);
				});
				_003C_003E2__current = AsyncUtils.WaitUntilTaskComplete(_003Cdecode_003E5__2);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _003CPlayAllAudioAsync_003Ed__4 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		private Dictionary<string, FMODAudioLocator> _003CaudioDict_003E5__1;

		private int _003Ctotal_003E5__2;

		private int _003Ccurrent_003E5__3;

		private Dictionary<string, FMODAudioLocator>.KeyCollection.Enumerator _003C_003Es__4;

		private string _003CfileName_003E5__5;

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
		public _003CPlayAllAudioAsync_003Ed__4(int _003C_003E1__state)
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
			_003CaudioDict_003E5__1 = null;
			_003C_003Es__4 = default(Dictionary<string, FMODAudioLocator>.KeyCollection.Enumerator);
			_003CfileName_003E5__5 = null;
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
					_003CaudioDict_003E5__1 = BZGameData.fmodFileLocatorData.fileNameToLocation;
					_003Ctotal_003E5__2 = _003CaudioDict_003E5__1.Count;
					_003Ccurrent_003E5__3 = 0;
					_003C_003Es__4 = _003CaudioDict_003E5__1.Keys.GetEnumerator();
					_003C_003E1__state = -3;
					break;
				case 1:
					_003C_003E1__state = -3;
					_003CfileName_003E5__5 = null;
					break;
				}
				if (_003C_003Es__4.MoveNext())
				{
					_003CfileName_003E5__5 = _003C_003Es__4.Current;
					_003C_003E2__current = PlayAudioAsync(_003CfileName_003E5__5);
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003Em__Finally1();
				_003C_003Es__4 = default(Dictionary<string, FMODAudioLocator>.KeyCollection.Enumerator);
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
			((IDisposable)_003C_003Es__4).Dispose();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class _003CPlayAudioAsync_003Ed__1 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string bzSoundName;

		private TaskResult<byte[]> _003CrequestResult_003E5__1;

		private byte[] _003Cresult_003E5__2;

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
		public _003CPlayAudioAsync_003Ed__1(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003CrequestResult_003E5__1 = null;
			_003Cresult_003E5__2 = null;
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003CrequestResult_003E5__1 = new TaskResult<byte[]>();
				_003C_003E2__current = LoadRawAudioAsync(new BZAudioLoader.FMODRaw(bzSoundName), (IOut<byte[]>)(object)_003CrequestResult_003E5__1);
				_003C_003E1__state = 1;
				return true;
			case 1:
			{
				_003C_003E1__state = -1;
				_003Cresult_003E5__2 = _003CrequestResult_003E5__1.Get();
				EnsureCreateEventMemory(_003Cresult_003E5__2, bzSoundName);
				FMOD.Studio.System studioSystem = RuntimeManager.StudioSystem;
				studioSystem.flushCommands();
				FMODUWE.PlayOneShot(AudioUtils.GetFmodAsset(bzSoundName, (string)null), ((Component)Player.main).transform.position, 1f);
				return false;
			}
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[ConsoleCommand("audiobz")]
	private static void PlayBzAudio(string bzSoundName)
	{
		CoroutineHost.StartCoroutine(PlayAudioAsync(bzSoundName));
	}

	[IteratorStateMachine(typeof(_003CPlayAudioAsync_003Ed__1))]
	private static IEnumerator PlayAudioAsync(string bzSoundName)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CPlayAudioAsync_003Ed__1(0)
		{
			bzSoundName = bzSoundName
		};
	}

	private static void EnsureCreateEventMemory(byte[] audioFile, string eventName)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		Sound val = default(Sound);
		if (!CustomSoundHandler.TryGetCustomSound(eventName, out val))
		{
			CREATESOUNDEXINFO val2 = default(CREATESOUNDEXINFO);
			val2.cbsize = Marshal.SizeOf<CREATESOUNDEXINFO>();
			val2.length = (uint)audioFile.Length;
			CREATESOUNDEXINFO val3 = val2;
			FMOD.System coreSystem = RuntimeManager.CoreSystem;
			Sound val4 = default(Sound);
			coreSystem.createSound(audioFile, (MODE)2304, ref val3, out val4);
			CustomSoundHandler.RegisterCustomSound(eventName, val4, "bus:/master");
		}
	}

	[ConsoleCommand("galaudiobz")]
	private static void PlayAllBzAudio()
	{
		CoroutineHost.StartCoroutine(PlayAllAudioAsync());
	}

	[IteratorStateMachine(typeof(_003CPlayAllAudioAsync_003Ed__4))]
	private static IEnumerator PlayAllAudioAsync()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CPlayAllAudioAsync_003Ed__4(0);
	}

	[IteratorStateMachine(typeof(_003CLoadRawAudioAsync_003Ed__5))]
	private static IEnumerator LoadRawAudioAsync(BZAudioLoader.FMODRaw raw, IOut<byte[]> result)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CLoadRawAudioAsync_003Ed__5(0)
		{
			raw = raw,
			result = result
		};
	}

}
