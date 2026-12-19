using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using BZtoSNLoader;
using BelowZeroCreatures.CreatureModifiers.System;
using BelowZeroCreatures.StructureLoading;
using ComponentPortFramework;
using Nautilus.Assets;
using Nautilus.Handlers;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.U2D;
using Object = UnityEngine.Object;
using AssetKey = BZtoSNLoader.BZAssetLoader.AssetKey;
using WaitScreenTask = Nautilus.Handlers.WaitScreenHandler.WaitScreenTask;

namespace BelowZeroCreatures;

public static class BzCreatureRegistration
{
	[CompilerGenerated]
	private sealed class _003CLoadMod_003Ed__5 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public WaitScreenTask task;

		private List<TechType> _003CcreatureTechTypes_003E5__1;

		private HashSet<string> _003CclassIds_003E5__2;

		private List<PrefabInfo> _003Cinfos_003E5__3;

		private List<TechType> _003CallModTechTypes_003E5__4;

		private TaskResult<SpriteAtlas> _003CatlasResult_003E5__5;

		private SpriteAtlas _003Catlas_003E5__6;

		private Dictionary<string, JsonPrefab>.Enumerator _003C_003Es__7;

		private KeyValuePair<string, JsonPrefab> _003Casset_003E5__8;

		private string _003CclassId_003E5__9;

		private PrefabInfo _003Cinfo_003E5__10;

		private TechType[] _003C_003Es__11;

		private int _003C_003Es__12;

		private TechType _003CtechType_003E5__13;

		private string _003CtechTypeName_003E5__14;

		private string _003CdatabankName_003E5__15;

		private List<TechType>.Enumerator _003C_003Es__16;

		private TechType _003CtechType_003E5__17;

		private string _003CspriteName_003E5__18;

		private Sprite _003Csprite_003E5__19;

		private List<TechType>.Enumerator _003C_003Es__20;

		private TechType _003CtechType_003E5__21;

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
		public _003CLoadMod_003Ed__5(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003CcreatureTechTypes_003E5__1 = null;
			_003CclassIds_003E5__2 = null;
			_003Cinfos_003E5__3 = null;
			_003CallModTechTypes_003E5__4 = null;
			_003CatlasResult_003E5__5 = null;
			_003Catlas_003E5__6 = null;
			_003C_003Es__7 = default(Dictionary<string, JsonPrefab>.Enumerator);
			_003Casset_003E5__8 = default(KeyValuePair<string, JsonPrefab>);
			_003CclassId_003E5__9 = null;
			_003Cinfo_003E5__10 = default(PrefabInfo);
			_003C_003Es__11 = null;
			_003CtechTypeName_003E5__14 = null;
			_003CdatabankName_003E5__15 = null;
			_003C_003Es__16 = default(List<TechType>.Enumerator);
			_003CspriteName_003E5__18 = null;
			_003Csprite_003E5__19 = null;
			_003C_003Es__20 = default(List<TechType>.Enumerator);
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
				if (_waitScreenTaskExecuted)
				{
					return false;
				}
				_waitScreenTaskExecuted = true;
				task.Status = "Creatures";
				LoadComponentExportData();
				CreatureModifiersManager.RegisterCreatureEdits();
				_003CcreatureTechTypes_003E5__1 = new List<TechType>();
				_003CclassIds_003E5__2 = new HashSet<string>();
				_003Cinfos_003E5__3 = new List<PrefabInfo>();
				_003C_003Es__7 = AssetPathsWithComponentData.GetEnumerator();
				try
				{
					while (_003C_003Es__7.MoveNext())
					{
						_003Casset_003E5__8 = _003C_003Es__7.Current;
						_003CclassId_003E5__9 = GetBestClassId(_003Casset_003E5__8.Key);
						if (!ShouldSkipClassId(_003CclassId_003E5__9))
						{
							_003Cinfo_003E5__10 = ModData.GetPrefabInfo(_003CclassId_003E5__9);
							_003Cinfos_003E5__3.Add(_003Cinfo_003E5__10);
							new BzCreaturePrefab(_003Cinfo_003E5__10.WithFolderPath("Below Zero Creatures"), new AssetKey(_003Casset_003E5__8.Key), _003Casset_003E5__8.Value).Register();
							if (!_003CclassId_003E5__9.EndsWith("School"))
							{
								_003CcreatureTechTypes_003E5__1.Add((_003Cinfo_003E5__10).TechType);
							}
							_003CclassIds_003E5__2.Add(_003CclassId_003E5__9);
							_003CclassId_003E5__9 = null;
							_003Cinfo_003E5__10 = default(PrefabInfo);
							_003Casset_003E5__8 = default(KeyValuePair<string, JsonPrefab>);
						}
					}
				}
				finally
				{
					((IDisposable)_003C_003Es__7).Dispose();
				}
				_003C_003Es__7 = default(Dictionary<string, JsonPrefab>.Enumerator);
				_003CallModTechTypes_003E5__4 = new List<TechType>(_003CcreatureTechTypes_003E5__1);
				CreatureModifiersManager.CheckForInvalidModifiers(_003CclassIds_003E5__2);
				task.Status = "Food";
				_003C_003E2__current = BzFoodRegistration.RegisterFoods(_003Cinfos_003E5__3, _003CallModTechTypes_003E5__4);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				task.Status = "Localization";
				RegisterLocalizationForCreatures(_003CcreatureTechTypes_003E5__1);
				LanguageHandler.SetLanguageLine("EncyPath_Lifeforms/Fauna/BelowZero", "Sector Zero", "English");
				_003C_003Es__11 = _003CcreatureTechTypes_003E5__1.ToArray();
				for (_003C_003Es__12 = 0; _003C_003Es__12 < _003C_003Es__11.Length; _003C_003Es__12++)
				{
					_003CtechType_003E5__13 = _003C_003Es__11[_003C_003Es__12];
					_003CtechTypeName_003E5__14 = _003CtechType_003E5__13.ToString();
					_003CdatabankName_003E5__15 = ModData.GetDatabankName(_003CtechTypeName_003E5__14);
					PDAHandler.AddCustomScannerEntry(_003CtechType_003E5__13, 3f, false, _003CdatabankName_003E5__15);
					PDAHandler.AddEncyclopediaEntry(_003CdatabankName_003E5__15, "Lifeforms/Fauna/BelowZero", (FMODAsset)null, (Texture2D)null, (Sprite)null, (FMODAsset)null);
					_003CtechTypeName_003E5__14 = null;
					_003CdatabankName_003E5__15 = null;
				}
				_003C_003Es__11 = null;
				task.Status = "Spawns";
				StructureRegistrationUtils.RegisterStructures(StructureRegistrationUtils.GetStructuresFolderPath(Plugin.Assembly));
				BzCreatureLootDistribution.LoadAllFromJson(_003Cinfos_003E5__3);
				task.Status = "Icons";
				_003CatlasResult_003E5__5 = new TaskResult<SpriteAtlas>();
				_003C_003E2__current = BZAssetLoader.LoadAssetAsync<SpriteAtlas>(new AssetKey("Assets/AddressableResources/Atlases/Items.spriteatlas"), (IOut<SpriteAtlas>)(object)_003CatlasResult_003E5__5);
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				_003Catlas_003E5__6 = _003CatlasResult_003E5__5.Get();
				_003C_003Es__16 = _003CallModTechTypes_003E5__4.GetEnumerator();
				try
				{
					while (_003C_003Es__16.MoveNext())
					{
						_003CtechType_003E5__17 = _003C_003Es__16.Current;
						_003CspriteName_003E5__18 = _003CtechType_003E5__17.ToString().ToLower();
						_003Csprite_003E5__19 = _003Catlas_003E5__6.GetSprite(_003CspriteName_003E5__18);
						if ((Object)(object)_003Csprite_003E5__19 != (Object)null)
						{
							SpriteHandler.RegisterSprite(_003CtechType_003E5__17, _003Csprite_003E5__19);
						}
						_003CspriteName_003E5__18 = null;
						_003Csprite_003E5__19 = null;
					}
				}
				finally
				{
					((IDisposable)_003C_003Es__16).Dispose();
				}
				_003C_003Es__16 = default(List<TechType>.Enumerator);
				task.Status = "Tech data";
				_003C_003Es__20 = _003CcreatureTechTypes_003E5__1.GetEnumerator();
				try
				{
					while (_003C_003Es__20.MoveNext())
					{
						_003CtechType_003E5__21 = _003C_003Es__20.Current;
						if (ModData.HoldableCreatures.Contains(_003CtechType_003E5__21.ToString()))
						{
							CraftDataHandler.SetEquipmentType(_003CtechType_003E5__21, EquipmentType.Hand);
						}
					}
				}
				finally
				{
					((IDisposable)_003C_003Es__20).Dispose();
				}
				_003C_003Es__20 = default(List<TechType>.Enumerator);
				task.Status = "Audio";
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

	private static bool _waitScreenTaskExecuted;

	private static Dictionary<string, JsonPrefab> AssetPathsWithComponentData { get; set; }

	[IteratorStateMachine(typeof(_003CLoadMod_003Ed__5))]
	public static IEnumerator LoadMod(WaitScreenTask task)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CLoadMod_003Ed__5(0)
		{
			task = task
		};
	}

	private static void LoadComponentExportData()
	{
		string name = "BelowZeroCreatures.ComponentDataExport.json";
		using Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name);
		using StreamReader streamReader = new StreamReader(stream);
		string text = streamReader.ReadToEnd();
		AssetPathsWithComponentData = JsonConvert.DeserializeObject<Dictionary<string, JsonPrefab>>(text);
	}

	private static void RegisterLocalizationForCreatures(IEnumerable<TechType> creatureTechTypes)
	{
		List<string> list = new List<string>();
		foreach (TechType creatureTechType in creatureTechTypes)
		{
			TechType current = creatureTechType;
			string text = current.ToString();
			list.Add(text);
			list.Add("Tooltip_" + text);
			string databankName = ModData.GetDatabankName(text);
			list.Add("Ency_" + databankName);
			list.Add("EncyDesc_" + databankName);
			if (ModData.CookableCreatures.Contains(text))
			{
				string text2 = ModData.FixCookedCreatureTechTypeName(text);
				list.Add("Cooked" + text2);
				list.Add("Tooltip_Cooked" + text2);
				list.Add("Cured" + text2);
				list.Add("Tooltip_Cured" + text2);
			}
		}
		list.AddRange(ModLanguageData.MiscLocalizationToRequest);
		string[] array = list.ToArray();
		string[] localization = BZLocalizationLoader.GetLocalization(array, true, (string)null);
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.Equals(array[i], localization[i]))
			{
				LanguageHandler.SetLanguageLine(array[i], localization[i], "English");
			}
		}
		foreach (KeyValuePair<string, string> englishNameReplacement in ModLanguageData.EnglishNameReplacements)
		{
			LanguageHandler.SetLanguageLine(englishNameReplacement.Key, englishNameReplacement.Value, "English");
		}
		foreach (KeyValuePair<string, ModLanguageData.PdaPhraseReplacement[]> pdaEntryModification in ModLanguageData.PdaEntryModifications)
		{
			string text3 = Language.main.Get(pdaEntryModification.Key);
			ModLanguageData.PdaPhraseReplacement[] value = pdaEntryModification.Value;
			foreach (ModLanguageData.PdaPhraseReplacement pdaPhraseReplacement in value)
			{
				text3 = text3.Replace(pdaPhraseReplacement.OriginalPhrase, pdaPhraseReplacement.ReplacementPhrase);
			}
			LanguageHandler.SetLanguageLine(pdaEntryModification.Key, text3, "English");
		}
	}

	private static bool ShouldSkipClassId(string classId)
	{
		string text = classId.ToLower();
		return text.Contains("snowstalker");
	}

	private static string GetBestClassId(string assetPath)
	{
		string text = assetPath.Split('/').Last().Split('.')
			.First();
		if (ModData.NameConversions.TryGetValue(text, out var value))
		{
			text = value;
		}
		return text;
	}
}
