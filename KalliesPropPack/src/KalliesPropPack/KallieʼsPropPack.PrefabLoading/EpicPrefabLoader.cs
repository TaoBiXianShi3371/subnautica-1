using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using Nautilus.Assets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Handlers;
using Nautilus.Utility;
using UnityEngine;

using Object = UnityEngine.Object;

namespace KallieʼsPropPack.PrefabLoading;

public class EpicPrefabLoader
{
	private class EpicPrefabTemplate : PrefabTemplate
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass16_0
		{
			public AssetBundleRequest request;

			internal bool _003CGetPrefabAsync_003Eb__0()
			{
				return ((AsyncOperation)request).isDone;
			}
		}

		[CompilerGenerated]
		private sealed class _003CGetPrefabAsync_003Ed__16 : IEnumerator<object>, IDisposable, IEnumerator
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TaskResult<GameObject> gameObject;

			public EpicPrefabTemplate _003C_003E4__this;

			private _003C_003Ec__DisplayClass16_0 _003C_003E8__1;

			private GameObject _003CprefabAsset_003E5__2;

			private GameObject _003Cprefab_003E5__3;

			private Collider[] _003Ccolliders_003E5__4;

			private LoadedPrefabRegistrationData.Parameter[] _003CvariantParameters_003E5__5;

			private Collider[] _003C_003Es__6;

			private int _003C_003Es__7;

			private Collider _003Ccollider_003E5__8;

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
			public _003CGetPrefabAsync_003Ed__16(int _003C_003E1__state)
			{
				this._003C_003E1__state = _003C_003E1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				_003C_003E8__1 = null;
				_003CprefabAsset_003E5__2 = null;
				_003Cprefab_003E5__3 = null;
				_003Ccolliders_003E5__4 = null;
				_003CvariantParameters_003E5__5 = null;
				_003C_003Es__6 = null;
				_003Ccollider_003E5__8 = null;
				_003C_003E1__state = -2;
			}

			private bool MoveNext()
			{
				//IL_007a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0084: Expected O, but got Unknown
				//IL_012b: Unknown result type (might be due to invalid IL or missing references)
				//IL_013b: Unknown result type (might be due to invalid IL or missing references)
				//IL_019d: Unknown result type (might be due to invalid IL or missing references)
				//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
				switch (_003C_003E1__state)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E8__1 = new _003C_003Ec__DisplayClass16_0();
					_003C_003E8__1.request = _003C_003E4__this.Bundle.LoadAssetAsync<GameObject>(_003C_003E4__this.PrefabName);
					_003C_003E2__current = (object)new WaitUntil((Func<bool>)(() => ((AsyncOperation)_003C_003E8__1.request).isDone));
					_003C_003E1__state = 1;
					return true;
				case 1:
				{
					_003C_003E1__state = -1;
					ref GameObject reference = ref _003CprefabAsset_003E5__2;
					Object asset = _003C_003E8__1.request.asset;
					reference = (GameObject)(object)((asset is GameObject) ? asset : null);
					if ((Object)(object)_003CprefabAsset_003E5__2 == (Object)null)
					{
						Plugin.Logger.LogError((object)$"Failed to load prefab '{_003C_003E4__this.PrefabName}' from Bundle '{_003C_003E4__this.Bundle}'");
						gameObject.Set((GameObject)null);
						return false;
					}
					_003Cprefab_003E5__3 = Object.Instantiate<GameObject>(_003CprefabAsset_003E5__2);
					_003Cprefab_003E5__3.SetActive(false);
					PrefabUtils.AddBasicComponents(_003Cprefab_003E5__3, (_003C_003E4__this.Info).ClassID, (_003C_003E4__this.Info).TechType, _003C_003E4__this.Family.cellLevel);
					_003Ccolliders_003E5__4 = _003Cprefab_003E5__3.GetComponentsInChildren<Collider>(true);
					_003C_003Es__6 = _003Ccolliders_003E5__4;
					for (_003C_003Es__7 = 0; _003C_003Es__7 < _003C_003Es__6.Length; _003C_003Es__7++)
					{
						_003Ccollider_003E5__8 = _003C_003Es__6[_003C_003Es__7];
						Radical.EnsureComponent<VFXSurface>(((Component)_003Ccollider_003E5__8).gameObject).surfaceType = _003C_003E4__this.Family.surfaceType;
						_003Ccollider_003E5__8 = null;
					}
					_003C_003Es__6 = null;
					if (!_003C_003E4__this.Family.materialSettings.ignore)
					{
						MaterialUtils.ApplySNShaders(_003Cprefab_003E5__3, _003C_003E4__this.Family.materialSettings.shininess, _003C_003E4__this.Family.materialSettings.specularIntensity, _003C_003E4__this.Family.materialSettings.glowStrength, _003C_003E4__this.Factory.MaterialModifiers);
					}
					if (_003C_003E4__this.Family.constructionObstacle)
					{
						_003Cprefab_003E5__3.AddComponent<ConstructionObstacle>();
					}
					if (_003C_003E4__this.Variant != null && !string.IsNullOrEmpty(_003C_003E4__this.Variant.childModelPath))
					{
						((Component)_003Cprefab_003E5__3.transform.Find(_003C_003E4__this.Variant.childModelPath)).gameObject.SetActive(true);
					}
					_003CvariantParameters_003E5__5 = _003C_003E4__this.Variant?.parameters ?? Array.Empty<LoadedPrefabRegistrationData.Parameter>();
					_003C_003E2__current = _003C_003E4__this.Factory.BuildVariant(_003Cprefab_003E5__3, _003CvariantParameters_003E5__5);
					_003C_003E1__state = 2;
					return true;
				}
				case 2:
					_003C_003E1__state = -1;
					_003C_003E2__current = null;
					_003C_003E1__state = 3;
					return true;
				case 3:
					_003C_003E1__state = -1;
					gameObject.Set(_003Cprefab_003E5__3);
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

		public AssetBundle Bundle { get; }

		public string PrefabName { get; }

		public LoadedPrefabRegistrationData.PrefabFamily Family { get; }

		public IEpicPrefabFactory Factory { get; }

		internal PrefabInfo Info => info;

		public LoadedPrefabRegistrationData.PrefabVariant Variant { get; }

		public EpicPrefabTemplate(PrefabInfo info, AssetBundle bundle, string prefabName, LoadedPrefabRegistrationData.PrefabFamily family, LoadedPrefabRegistrationData.PrefabVariant variant, IEpicPrefabFactory factory)
			: base(info)
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			Bundle = bundle;
			PrefabName = prefabName;
			Family = family;
			Variant = variant;
			Factory = factory;
		}

		[IteratorStateMachine(typeof(_003CGetPrefabAsync_003Ed__16))]
		public override IEnumerator GetPrefabAsync(TaskResult<GameObject> gameObject)
		{
			//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
			return new _003CGetPrefabAsync_003Ed__16(0)
			{
				_003C_003E4__this = this,
				gameObject = gameObject
			};
		}
	}

	private class DependencyData
	{
		private IEnumerable<Assembly> SourceAssemblies { get; }

		private Dictionary<string, IEpicPrefabFactory> PrefabFactories { get; } = new Dictionary<string, IEpicPrefabFactory>();


		public DependencyData(IEnumerable<Assembly> sourceAssemblies)
		{
			SourceAssemblies = sourceAssemblies;
		}

		public bool TryGetFactory(string factoryClass, out IEpicPrefabFactory factory)
		{
			return PrefabFactories.TryGetValue(factoryClass, out factory);
		}

		public void ResolveDependencies(IEnumerable<LoadedPrefabRegistrationData.PrefabFamily> families)
		{
			foreach (LoadedPrefabRegistrationData.PrefabFamily family in families)
			{
				string factoryClass = family.factoryClass;
				if (PrefabFactories.ContainsKey(factoryClass))
				{
					continue;
				}
				Type type = null;
				foreach (Assembly sourceAssembly in SourceAssemblies)
				{
					type = sourceAssembly.GetType(factoryClass);
					if (type != null)
					{
						break;
					}
				}
				if (type == null)
				{
					Plugin.Logger.LogError((object)("Failed to load prefab factory class '" + factoryClass + "' from Source Assemblies " + string.Join(", ", SourceAssemblies)));
					continue;
				}
				try
				{
					IEpicPrefabFactory value = Activator.CreateInstance(type) as IEpicPrefabFactory;
					PrefabFactories.Add(factoryClass, value);
				}
				catch (Exception ex)
				{
					Plugin.Logger.LogError((object)($"Exception thrown while instantiating factory class '{type}': " + ex));
				}
			}
		}
	}

	private readonly DependencyData _dependencyData;

	private AssetBundle Bundle { get; }

	public EpicPrefabLoader(IEnumerable<Assembly> assemblies, AssetBundle bundle)
	{
		_dependencyData = new DependencyData(assemblies);
		Bundle = bundle;
	}

	public void LoadPrefabs(LoadedPrefabRegistrationData data)
	{
		_dependencyData.ResolveDependencies(data.families);
		SystemExtensions.ForEach<LoadedPrefabRegistrationData.PrefabFamily>((IEnumerable<LoadedPrefabRegistrationData.PrefabFamily>)data.families, (Action<LoadedPrefabRegistrationData.PrefabFamily>)delegate(LoadedPrefabRegistrationData.PrefabFamily family)
		{
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Expected O, but got Unknown
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			int num = 1;
			if (family.variants != null && family.variants.Length != 0)
			{
				num = family.variants.Length;
			}
			if (!_dependencyData.TryGetFactory(family.factoryClass, out var factory))
			{
				Plugin.Logger.LogError((object)("Failed to find factory class '" + family.factoryClass + "' for prefab family '" + family.name + "'"));
			}
			else
			{
				string[] prefabs = family.prefabs;
				PrefabInfo val2 = default(PrefabInfo);
				foreach (string text in prefabs)
				{
					for (int j = 0; j < num; j++)
					{
						object obj;
						if (family.variants != null && family.variants.Length != 0)
						{
							LoadedPrefabRegistrationData.PrefabVariant[] variants = family.variants;
							obj = ((variants != null) ? variants[j] : null);
						}
						else
						{
							obj = null;
						}
						LoadedPrefabRegistrationData.PrefabVariant prefabVariant = (LoadedPrefabRegistrationData.PrefabVariant)obj;
						string text2 = data.prefix + family.prefix;
						string text3 = family.postfix + data.postfix;
						string text4 = text2 + text + prefabVariant?.postfix + text3;
						TechType val = (TechType)0;
						if (!data.registerWithNoTechType)
						{
							val = EnumHandler.AddEntry<TechType>(text4).Value;
						}
						string text5 = (string.IsNullOrEmpty(data.customFolderPath) ? (text4 + "Prefab") : (data.customFolderPath + "/" + text4));
						val2 = new PrefabInfo(text4, text5, val);
						CustomPrefab val3 = new CustomPrefab(val2);
						WorldEntityDatabaseHandler.AddCustomInfo((val2).ClassID, (val2).TechType, Vector3.one, family.zUp, family.cellLevel, (EntitySlot.Type)0);
						val3.SetGameObject((PrefabTemplate)(object)new EpicPrefabTemplate(val2, Bundle, text, family, prefabVariant, factory));
						val3.Register();
					}
				}
			}
		});
	}
}
