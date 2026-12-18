using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Nautilus.Json;
using Nautilus.Json.Converters;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using UnityEngine;
using Object = UnityEngine.Object;
using VanillaExpandedLoreFriendly.Buildables;

namespace VanillaExpandedLoreFriendly;

internal class VESaveData : SaveDataCache
{
	[CompilerGenerated]
	private sealed class _003CILoadTeleporter_003Ed__10 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string id;

		public string teleporterName;

		public VESaveData _003C_003E4__this;

		private UniqueIdentifier _003CuniqueIdentifier_003E5__1;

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
		public _003CILoadTeleporter_003Ed__10(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003CuniqueIdentifier_003E5__1 = null;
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
				break;
			case 1:
				_003C_003E1__state = -1;
				_003CuniqueIdentifier_003E5__1 = null;
				break;
			}
			if (UniqueIdentifier.TryGetIdentifier(id, out _003CuniqueIdentifier_003E5__1))
			{
				_003CuniqueIdentifier_003E5__1.GetComponent<Telepad>().teleporterName = teleporterName;
				return false;
			}
			_003C_003E2__current = _delay_load;
			_003C_003E1__state = 1;
			return true;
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
	private sealed class _003CILoadTeleporters_003Ed__9 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public VESaveData _003C_003E4__this;

		private Dictionary<string, string>.Enumerator _003C_003Es__1;

		private KeyValuePair<string, string> _003C_keyValue_003E5__2;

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
		public _003CILoadTeleporters_003Ed__9(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003C_003Es__1 = default(Dictionary<string, string>.Enumerator);
			_003C_keyValue_003E5__2 = default(KeyValuePair<string, string>);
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
				_003C_003E2__current = (object)new WaitUntil((Func<bool>)(() => (Player.main) != null));
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003C_003Es__1 = _003C_003E4__this.savedVars.savedTeleporterNames.GetEnumerator();
				try
				{
					while (_003C_003Es__1.MoveNext())
					{
						_003C_keyValue_003E5__2 = _003C_003Es__1.Current;
						Plugin.Get.StartCoroutine(_003C_003E4__this.ILoadTeleporter(_003C_keyValue_003E5__2.Key, _003C_keyValue_003E5__2.Value));
						_003C_keyValue_003E5__2 = default(KeyValuePair<string, string>);
					}
				}
				finally
				{
					_003C_003Es__1.Dispose();
				}
				_003C_003Es__1 = default(Dictionary<string, string>.Enumerator);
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
	private sealed class _003CILoadTurret_003Ed__13 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string id;

		public VESavedTurretVars savedTurretVars;

		public VESaveData _003C_003E4__this;

		private UniqueIdentifier _003CuniqueIdentifier_003E5__1;

		private TurretBase _003Cturret_003E5__2;

		private TargetingCore _003CtargetingCore_003E5__3;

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
		public _003CILoadTurret_003Ed__13(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003CuniqueIdentifier_003E5__1 = null;
			_003Cturret_003E5__2 = null;
			_003CtargetingCore_003E5__3 = null;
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
				break;
			case 1:
				_003C_003E1__state = -1;
				_003CuniqueIdentifier_003E5__1 = null;
				break;
			}
			if (UniqueIdentifier.TryGetIdentifier(id, out _003CuniqueIdentifier_003E5__1))
			{
				_003Cturret_003E5__2 = _003CuniqueIdentifier_003E5__1.GetComponent<TurretBase>();
				_003CtargetingCore_003E5__3 = _003Cturret_003E5__2.targetingCore;
				_003CtargetingCore_003E5__3.targetNames = savedTurretVars.targets;
				_003CtargetingCore_003E5__3.visionRadius = savedTurretVars.visionRadius;
				return false;
			}
			_003C_003E2__current = _delay_load;
			_003C_003E1__state = 1;
			return true;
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
	private sealed class _003CILoadTurrets_003Ed__12 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public VESaveData _003C_003E4__this;

		private Dictionary<string, VESavedTurretVars>.Enumerator _003C_003Es__1;

		private KeyValuePair<string, VESavedTurretVars> _003C_keyValue_003E5__2;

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
		public _003CILoadTurrets_003Ed__12(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003C_003Es__1 = default(Dictionary<string, VESavedTurretVars>.Enumerator);
			_003C_keyValue_003E5__2 = default(KeyValuePair<string, VESavedTurretVars>);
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
				_003C_003E2__current = (object)new WaitUntil((Func<bool>)(() => (Player.main) != null));
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003C_003Es__1 = _003C_003E4__this.savedVars.savedTurrets.GetEnumerator();
				try
				{
					while (_003C_003Es__1.MoveNext())
					{
						_003C_keyValue_003E5__2 = _003C_003Es__1.Current;
						Plugin.Get.StartCoroutine(_003C_003E4__this.ILoadTurret(_003C_keyValue_003E5__2.Key, _003C_keyValue_003E5__2.Value));
						_003C_keyValue_003E5__2 = default(KeyValuePair<string, VESavedTurretVars>);
					}
				}
				finally
				{
					_003C_003Es__1.Dispose();
				}
				_003C_003Es__1 = default(Dictionary<string, VESavedTurretVars>.Enumerator);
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

	public VESavedVars savedVars = new VESavedVars();

	public static VESaveData Get;

	public static WaitForSeconds _delay_load = new WaitForSeconds(0.05f);

	public override JsonConverter[] AlwaysIncludedJsonConverters => new JsonConverter[11]
	{
		(JsonConverter)new FloatConverter(),
		(JsonConverter)new KeyCodeConverter(),
		new StringEnumConverter(),
		new VersionConverter(),
		(JsonConverter)new Vector2Converter(),
		(JsonConverter)new Vector3Converter(),
		(JsonConverter)new Vector4Converter(),
		(JsonConverter)new Vector2IntConverter(),
		(JsonConverter)new Vector3IntConverter(),
		(JsonConverter)new QuaternionConverter(),
		(JsonConverter)new ColorConverter()
	};

	public void LoadWorld()
	{
		SaveLoadTurrets(save: false);
		SaveLoadTeleporters(save: false);
		DrillingStationDefs.OnWorldLoad();
	}

	public void SaveWorld()
	{
		SaveLoadTurrets(save: true);
		SaveLoadTeleporters(save: true);
		SaveDrillingStations();
	}

	public void SaveDrillingStations()
	{
		savedVars.drillingStations.Clear();
		foreach (DrillingStation drillingStation in DrillingStationDefs.drillingStations)
		{
			if ((drillingStation) != null)
			{
				VEResourceDeposit resourceDeposit = drillingStation.resourceDeposit;
				if (resourceDeposit != null)
				{
					savedVars.drillingStations.Add(((UniqueIdentifier)drillingStation.GetComponent<PrefabIdentifier>()).Id, resourceDeposit.uid);
				}
			}
		}
	}

	public void SaveLoadTeleporters(bool save)
	{
		if (save)
		{
			savedVars.savedTeleporterNames.Clear();
			{
				foreach (Telepad telepad in Telepad.telepads)
				{
					savedVars.savedTeleporterNames.Add(((UniqueIdentifier)telepad.GetComponent<PrefabIdentifier>()).Id, telepad.teleporterName);
				}
				return;
			}
		}
		Plugin.Get.StartCoroutine(ILoadTeleporters());
	}

	[IteratorStateMachine(typeof(_003CILoadTeleporters_003Ed__9))]
	private IEnumerator ILoadTeleporters()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CILoadTeleporters_003Ed__9(0)
		{
			_003C_003E4__this = this
		};
	}

	[IteratorStateMachine(typeof(_003CILoadTeleporter_003Ed__10))]
	private IEnumerator ILoadTeleporter(string id, string teleporterName)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CILoadTeleporter_003Ed__10(0)
		{
			_003C_003E4__this = this,
			id = id,
			teleporterName = teleporterName
		};
	}

	public void SaveLoadTurrets(bool save)
	{
		if (save)
		{
			savedVars.savedTurrets.Clear();
			TurretBase[] array = Object.FindObjectsOfType<TurretBase>();
			TurretBase[] array2 = array;
			foreach (TurretBase turretBase in array2)
			{
				string id = ((UniqueIdentifier)turretBase.GetComponent<PrefabIdentifier>()).Id;
				savedVars.savedTurrets.Add(id, new VESavedTurretVars
				{
					visionRadius = turretBase.targetingCore.visionRadius,
					targets = turretBase.targetingCore.targetNames
				});
			}
		}
		else
		{
			Plugin.Get.StartCoroutine(ILoadTurrets());
		}
	}

	[IteratorStateMachine(typeof(_003CILoadTurrets_003Ed__12))]
	private IEnumerator ILoadTurrets()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CILoadTurrets_003Ed__12(0)
		{
			_003C_003E4__this = this
		};
	}

	[IteratorStateMachine(typeof(_003CILoadTurret_003Ed__13))]
	private IEnumerator ILoadTurret(string id, VESavedTurretVars savedTurretVars)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CILoadTurret_003Ed__13(0)
		{
			_003C_003E4__this = this,
			id = id,
			savedTurretVars = savedTurretVars
		};
	}
}
