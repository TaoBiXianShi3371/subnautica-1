using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Nautilus.Commands;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ShadowStalkerLeviathanMod;

public static class ShadowStalkerConsoleCommands
{
	[CompilerGenerated]
	private sealed class _003CSpawnLeviathanCoroutine_003Ed__27 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public bool isVoid;

		public int count;

		public float distance;

		private TechType _003CtechType_003E5__2;

		private CoroutineTask<GameObject> _003Ctask_003E5__3;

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
		public _003CSpawnLeviathanCoroutine_003Ed__27(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003Ctask_003E5__3 = null;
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
				_003CtechType_003E5__2 = ShadowStalkerPrefab.TechType;
				if ((int)_003CtechType_003E5__2 == 0)
				{
					ErrorMessage.AddDebug("[Shadow Stalker] Error: TechType not registered!");
					return false;
				}
				_003Ctask_003E5__3 = CraftData.GetPrefabForTechTypeAsync(_003CtechType_003E5__2, false);
				_003C_003E2__current = _003Ctask_003E5__3;
				_003C_003E1__state = 1;
				return true;
			case 1:
			{
				_003C_003E1__state = -1;
				GameObject result = _003Ctask_003E5__3.GetResult();
				if ((Object)(object)result == (Object)null)
				{
					ErrorMessage.AddDebug("[Shadow Stalker] Error: Prefab could not be loaded for " + _003CtechType_003E5__2.ToString());
					return false;
				}
				if (isVoid)
				{
					ErrorMessage.AddDebug("<color=#9400d3>[VOID TITAN LEVIATHAN]</color> Summoning " + count + " Colossal 240-meter Apex Predator(s)...");
				}
				else
				{
					ErrorMessage.AddDebug("<color=#ff4500>[Shadow Stalker Leviathan]</color> Summoning " + count + " apex predator(s)...");
				}
				Transform val = (((Object)(object)MainCamera.camera != (Object)null) ? ((Component)MainCamera.camera).transform : (((Object)(object)Player.main != (Object)null) ? ((Component)Player.main).transform : null));
				if ((Object)(object)val == (Object)null)
				{
					ErrorMessage.AddDebug("[Shadow Stalker] Error: Player or Camera not found!");
					return false;
				}
				for (int i = 0; i < count; i++)
				{
					Vector3 forward = val.forward;
					Vector3 val2 = val.position + forward * (distance + (float)i * (isVoid ? 36f : 18f));
					if (i > 0)
					{
						val2 += val.right * ((float)((i % 2 == 0) ? 1 : (-1)) * ((isVoid ? 30f : 15f) * (float)i));
					}
					if (val2.y > (isVoid ? (-12f) : (-2f)))
					{
						val2.y = (isVoid ? (-14f) : (-6f));
					}
					Vector3 val3 = (isVoid ? (val.position - val2) : forward);
					val3.y = Mathf.Clamp(val3.y, -0.35f * Mathf.Max(1f, (val3).magnitude), 0.35f * Mathf.Max(1f, (val3).magnitude));
					Quaternion val4 = (((val3).sqrMagnitude > 0.01f) ? Quaternion.LookRotation((val3).normalized, Vector3.up) : Quaternion.LookRotation(forward, Vector3.up));
					GameObject val5 = null;
					bool activeSelf = result.activeSelf;
					try
					{
						if (isVoid && activeSelf)
						{
							result.SetActive(false);
						}
						val5 = Object.Instantiate<GameObject>(result, val2, val4);
					}
					finally
					{
						if (isVoid && activeSelf && (Object)(object)result != (Object)null)
						{
							result.SetActive(true);
						}
					}
					if (!((Object)(object)val5 != (Object)null))
					{
						continue;
					}
					if (isVoid)
					{
						LargeWorldEntity component = val5.GetComponent<LargeWorldEntity>();
						if ((Object)(object)component != (Object)null)
						{
							Object.DestroyImmediate((Object)(object)component);
						}
						ShadowStalkerAI component2 = val5.GetComponent<ShadowStalkerAI>();
						if ((Object)(object)component2 != (Object)null)
						{
							component2.isNaturalSpawn = false;
							component2.assignedBiomeCategory = "Void";
							component2.ApplyVoidTitanProperties();
						}
					}
					val5.SetActive(true);
					if (!isVoid)
					{
						LargeWorldEntity.Register(val5);
					}
					CrafterLogic.NotifyCraftEnd(val5, _003CtechType_003E5__2);
					val5.SendMessage("StartConstruction", (SendMessageOptions)1);
					ShadowStalkerAudioController component3 = val5.GetComponent<ShadowStalkerAudioController>();
					if ((Object)(object)component3 != (Object)null)
					{
						if (isVoid)
						{
							component3.ApplyVoidTitanAudioProfile();
						}
						else
						{
							component3.PlayCloseRoar();
						}
					}
					if (isVoid)
					{
						ShadowStalkerAI component4 = val5.GetComponent<ShadowStalkerAI>();
						if ((Object)(object)component4 != (Object)null)
						{
							component4.BeginVoidAbyssalStare();
						}
					}
				}
				if (isVoid)
				{
					ErrorMessage.AddDebug("<color=#ba55d3>[VOID TITAN LEVIATHAN]</color> Successfully spawned " + count + " Colossal Void Titan(s)!");
				}
				else
				{
					ErrorMessage.AddDebug("<color=#00ff7f>[Shadow Stalker Leviathan]</color> Successfully spawned " + count + " creature(s)!");
				}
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

	[ConsoleCommand("shadowstalker")]
	public static string CommandSpawnShadowStalker(int count = 1)
	{
		if (count < 1)
		{
			count = 1;
		}
		SpawnLeviathan(count, 28f);
		return "Spawning " + count + " Shadow Stalker Leviathan(s)...";
	}

	[ConsoleCommand("shadowstalkerleviathan")]
	public static string CommandSpawnShadowStalkerLeviathan(int count = 1)
	{
		if (count < 1)
		{
			count = 1;
		}
		SpawnLeviathan(count, 28f);
		return "Spawning " + count + " Shadow Stalker Leviathan(s)...";
	}

	[ConsoleCommand("shadow_stalker")]
	public static string CommandSpawnShadowStalkerUnderscore(int count = 1)
	{
		if (count < 1)
		{
			count = 1;
		}
		SpawnLeviathan(count, 28f);
		return "Spawning " + count + " Shadow Stalker Leviathan(s)...";
	}

	[ConsoleCommand("shadow_stalker_leviathan")]
	public static string CommandSpawnShadowStalkerLeviathanUnderscore(int count = 1)
	{
		if (count < 1)
		{
			count = 1;
		}
		SpawnLeviathan(count, 28f);
		return "Spawning " + count + " Shadow Stalker Leviathan(s)...";
	}

	[ConsoleCommand("spawn_shadowstalker")]
	public static string CommandSpawnShadowStalkerExplicit(int count = 1)
	{
		if (count < 1)
		{
			count = 1;
		}
		SpawnLeviathan(count, 28f);
		return "Spawning " + count + " Shadow Stalker Leviathan(s)...";
	}

	[ConsoleCommand("spawn_shadowstalker_leviathan")]
	public static string CommandSpawnShadowStalkerLeviathanExplicit(int count = 1)
	{
		if (count < 1)
		{
			count = 1;
		}
		SpawnLeviathan(count, 28f);
		return "Spawning " + count + " Shadow Stalker Leviathan(s)...";
	}

	[ConsoleCommand("voidstalker")]
	public static string CommandSpawnVoidStalker(int count = 1)
	{
		if (count < 1)
		{
			count = 1;
		}
		SpawnLeviathan(count, 140f, isVoid: true);
		return "Spawning " + count + " Colossal Void Titan Leviathan(s) in the distance...";
	}

	[ConsoleCommand("spawnvoidstalker")]
	public static string CommandSpawnVoidStalkerExplicit(int count = 1)
	{
		if (count < 1)
		{
			count = 1;
		}
		SpawnLeviathan(count, 140f, isVoid: true);
		return "Spawning " + count + " Colossal Void Titan Leviathan(s) in the distance...";
	}

	[ConsoleCommand("voidtitan")]
	public static string CommandSpawnVoidTitan(int count = 1)
	{
		if (count < 1)
		{
			count = 1;
		}
		SpawnLeviathan(count, 140f, isVoid: true);
		return "Spawning " + count + " Colossal Void Titan Leviathan(s) in the distance...";
	}

	[ConsoleCommand("stalkerstatus")]
	public static string CommandStalkerStatus()
	{
		string text = WorldLeviathanSpawner.BuildDiagnosticStatusReport();
		if (Plugin.ModLogger != null)
		{
			Plugin.ModLogger.LogInfo((object)("[StalkerStatus] " + text));
		}
		ErrorMessage.AddDebug("<color=#00e5ff>[StalkerStatus]</color> " + text);
		return text;
	}

	[ConsoleCommand("testpda")]
	public static string CommandTestPda()
	{
		return TriggerTestPdaLog();
	}

	[ConsoleCommand("test_pda")]
	public static string CommandTestPdaUnderscore()
	{
		return TriggerTestPdaLog();
	}

	[ConsoleCommand("pda_test")]
	public static string CommandPdaTest()
	{
		return TriggerTestPdaLog();
	}

	[ConsoleCommand("testpda_sighting")]
	public static string CommandTestFirstSightingPda()
	{
		Plugin.TriggerFirstSightingPdaWarning(forceReplay: true);
		ErrorMessage.AddDebug("<color=#00bfff>[PDA]</color> Playing Shadow Stalker first-sighting warning...");
		return "Playing Shadow Stalker first-sighting PDA warning.";
	}

	[ConsoleCommand("resetpda_sighting")]
	public static string CommandResetFirstSightingPda()
	{
		if (PDALog.Contains("ShadowStalker_FirstSighting_Warning"))
		{
			PDALog.Remove("ShadowStalker_FirstSighting_Warning");
		}
		ErrorMessage.AddDebug("<color=#00bfff>[PDA]</color> Reset first-sighting PDA warning flag.");
		return "Reset first-sighting PDA warning flag.";
	}

	[ConsoleCommand("gotopod18")]
	public static string CommandGotoLifepod18()
	{
		Lifepod18Manager lifepod18Manager = Lifepod18Manager.EnsureAttachedToPlugin();
		if ((Object)(object)lifepod18Manager != (Object)null)
		{
			lifepod18Manager.TeleportPlayerToLifepod18();
			return "Warping to Lifepod 18 in the Grand Reef (~300m)...";
		}
		return "Lifepod18Manager unavailable.";
	}

	[ConsoleCommand("lifepod18")]
	public static string CommandGotoLifepod18Alias()
	{
		return CommandGotoLifepod18();
	}

	[ConsoleCommand("testpda_pod18")]
	public static string CommandTestLifepod18Pda()
	{
		if (PDALog.Contains("ShadowStalker_Lifepod18_Distress"))
		{
			PDALog.Remove("ShadowStalker_Lifepod18_Distress");
		}
		PDAEncyclopedia.AddAndPlaySound("Lifepod18Voicelog");
		PDALog.Add("ShadowStalker_Lifepod18_Distress", true);
		ErrorMessage.AddDebug("<color=#ff6633>[Lifepod 18 PDA]</color> Playing panicked Lifepod 18 distress recording & unlocked in PDA Voice Log + Databank...");
		return "Playing Lifepod 18 distress recording.";
	}

	[ConsoleCommand("testpda_signal18")]
	public static string CommandTestLifepod18SignalPda()
	{
		Plugin.TriggerLifepod18LocalSignalWarning(forceReplay: true);
		ErrorMessage.AddDebug("<color=#00bfff>[PDA]</color> Playing Lifepod 18 local distress signal notification...");
		return "Playing Lifepod 18 local distress signal notification.";
	}

	[ConsoleCommand("resetpod18")]
	public static string CommandResetLifepod18()
	{
		Lifepod18Manager lifepod18Manager = Lifepod18Manager.EnsureAttachedToPlugin();
		if ((Object)(object)lifepod18Manager != (Object)null)
		{
			lifepod18Manager.RespawnLifepod18ItemsForTesting();
		}
		ErrorMessage.AddDebug("<color=#ff6633>[Lifepod 18]</color> Reset Lifepod 18 PDA & Stalker Scale.");
		return "Reset Lifepod 18 PDA & Stalker Scale.";
	}

	[ConsoleCommand("dropcrystal")]
	public static string CommandDropStalkerCrystal(int count = 1)
	{
		if (count < 1)
		{
			count = 1;
		}
		Transform val = (((Object)(object)MainCamera.camera != (Object)null) ? ((Component)MainCamera.camera).transform : (((Object)(object)Player.main != (Object)null) ? ((Component)Player.main).transform : null));
		if ((Object)(object)val == (Object)null)
		{
			return "Player camera not found.";
		}
		for (int i = 0; i < count; i++)
		{
			Vector3 dropPos = val.position + val.forward * (3.2f + (float)i * 0.6f) + val.right * ((float)((i % 2 == 0) ? 1 : (-1)) * 0.35f * (float)i);
			if ((Object)(object)Plugin.Instance != (Object)null)
			{
				((MonoBehaviour)Plugin.Instance).StartCoroutine(StalkerCrystalPrefab.SpawnDroppedCrystalCoroutine(dropPos, Vector3.up * 0.5f));
			}
		}
		ErrorMessage.AddDebug("<color=#ffaa00>[Stalker Crystal]</color> Spawned " + count + " Stalker Crystal(s) ahead.");
		return "Spawned " + count + " Stalker Crystal(s).";
	}

	public static string CommandSpawnAneksis(string mode = "")
	{
		return string.Empty;
	}

	public static string CommandSpawnAneksisAlias(string mode = "")
	{
		return string.Empty;
	}

	public static string CommandClearAneksis()
	{
		return string.Empty;
	}

	public static string CommandRemoveAneksis()
	{
		return string.Empty;
	}

	private static string TriggerTestPdaLog()
	{
		if (PDALog.Contains("ShadowStalker_TestPDA_Ketchup"))
		{
			PDALog.Remove("ShadowStalker_TestPDA_Ketchup");
		}
		PDALog.Add("ShadowStalker_TestPDA_Ketchup", true);
		ErrorMessage.AddDebug("<color=#00bfff>[PDA Test]</color> Playing test PDA voice log...");
		return "Playing test PDA voice log: ShadowStalker_TestPDA_Ketchup";
	}

	public static void SpawnLeviathan(int count, float distance, bool isVoid = false)
	{
		if ((Object)(object)Plugin.Instance != (Object)null)
		{
			((MonoBehaviour)Plugin.Instance).StartCoroutine(SpawnLeviathanCoroutine(count, distance, isVoid));
		}
		else if ((Object)(object)Player.main != (Object)null)
		{
			((MonoBehaviour)Player.main).StartCoroutine(SpawnLeviathanCoroutine(count, distance, isVoid));
		}
	}

	[IteratorStateMachine(typeof(_003CSpawnLeviathanCoroutine_003Ed__27))]
	public static IEnumerator SpawnLeviathanCoroutine(int count, float distance, bool isVoid = false)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CSpawnLeviathanCoroutine_003Ed__27(0)
		{
			count = count,
			distance = distance,
			isVoid = isVoid
		};
	}
}
