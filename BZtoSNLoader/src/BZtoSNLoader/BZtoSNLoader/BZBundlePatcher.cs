using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using AssetsTools.NET;
using AssetsTools.NET.Extra;
using Nautilus.Utility;

namespace BZtoSNLoader;

internal static class BZBundlePatcher
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass3_0
	{
		public string filePath;

		internal byte[] _003CGetPatchedBundleAsync_003Eb__0()
		{
			return GetPatchedBundle(filePath);
		}
	}

	[CompilerGenerated]
	private sealed class _003CGetPatchedBundleAsync_003Ed__3 : IEnumerator<object>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public string filePath;

		public IOut<byte[]> bundleResult;

		private _003C_003Ec__DisplayClass3_0 _003C_003E8__1;

		private Task<byte[]> _003Ct_003E5__2;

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
		public _003CGetPatchedBundleAsync_003Ed__3(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003C_003E8__1 = null;
			_003Ct_003E5__2 = null;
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
				_003C_003E8__1 = new _003C_003Ec__DisplayClass3_0();
				_003C_003E8__1.filePath = filePath;
				_003Ct_003E5__2 = Task.Run(() => GetPatchedBundle(_003C_003E8__1.filePath));
				_003C_003E2__current = AsyncUtils.WaitUntilTaskComplete((Task)_003Ct_003E5__2);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				bundleResult.Set(_003Ct_003E5__2.Result);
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

	private static readonly AssetsManager manager;

	private static readonly Dictionary<string, string> oldToNewCabId;

	private static readonly Hash128 zeroHash;

	static BZBundlePatcher()
	{
		manager = new AssetsManager();
		oldToNewCabId = new Dictionary<string, string>();
		zeroHash = new Hash128(new byte[16]);
		manager.LoadClassPackage(Plugin.Assembly.GetManifestResourceStream("BZtoSNLoader.Resources.classdata.tpk"));
		manager.LoadClassDatabaseFromPackage("2019.4.36f1");
	}

	[IteratorStateMachine(typeof(_003CGetPatchedBundleAsync_003Ed__3))]
	internal static IEnumerator GetPatchedBundleAsync(string filePath, IOut<byte[]> bundleResult)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CGetPatchedBundleAsync_003Ed__3(0)
		{
			filePath = filePath,
			bundleResult = bundleResult
		};
	}

	private static byte[] GetPatchedBundle(string filePath)
	{
		BundleFileInstance bundleFileInstance = manager.LoadBundleFile(filePath);
		List<string> allFileNames = bundleFileInstance.file.GetAllFileNames();
		for (int i = 0; i < allFileNames.Count; i++)
		{
			string[] array = allFileNames[i].Split(new char[1] { '.' }, 2);
			string oldCabID = array[0];
			string text = ((array.Length <= 1) ? string.Empty : ("." + array[1]));
			string newCabId = GetNewCabId(oldCabID);
			bundleFileInstance.file.BlockAndDirInfo.DirectoryInfos[i].Name = newCabId + text;
			if (!text.EndsWith(".resS"))
			{
				AssetsFileInstance assetsFileInstance = manager.LoadAssetsFileFromBundle(bundleFileInstance, newCabId + text);
				StripFileMonoBehaviors(assetsFileInstance);
				UpdateAssetBundleNameAndDeps(assetsFileInstance);
				ChangeInternalAssetPaths(assetsFileInstance, oldCabID, newCabId);
				UpdateBundleExternals(assetsFileInstance);
				bundleFileInstance.file.BlockAndDirInfo.DirectoryInfos[i].Replacer = new ContentReplacerFromAssets(assetsFileInstance);
			}
		}
		using MemoryStream memoryStream = new MemoryStream();
		using AssetsFileWriter writer = new AssetsFileWriter(memoryStream);
		bundleFileInstance.file.Write(writer, 0L);
		return memoryStream.ToArray();
	}

	private static string GetNewCabId(string oldCabID)
	{
		oldCabID = oldCabID.Replace("cab-", "CAB-");
		if (oldToNewCabId.TryGetValue(oldCabID, out var value))
		{
			return value;
		}
		string text = "CAB-BZ-" + Guid.NewGuid().ToString().Replace("-", "");
		oldToNewCabId.Add(oldCabID, text);
		return text;
	}

	private static void StripFileMonoBehaviors(AssetsFileInstance afileInst)
	{
		AssetsFile file = afileInst.file;
		HashSet<long> hashSet = (from a in file.GetAssetsOfType(AssetClassID.MonoBehaviour)
			select a.PathId).ToHashSet();
		foreach (AssetFileInfo item in afileInst.file.GetAssetsOfType(AssetClassID.GameObject))
		{
			AssetTypeValueField baseField = manager.GetBaseField(afileInst, item);
			AssetTypeValueField assetTypeValueField = baseField["m_Component.Array"];
			for (int num = assetTypeValueField.Children.Count - 1; num >= 0; num--)
			{
				AssetTypeValueField assetTypeValueField2 = assetTypeValueField.Children[num]["component"];
				int asInt = assetTypeValueField2["m_FileID"].AsInt;
				long asLong = assetTypeValueField2["m_PathID"].AsLong;
				if (asInt == 0 && hashSet.Contains(asLong))
				{
					assetTypeValueField.Children.RemoveAt(num);
				}
			}
			item.SetNewData(baseField);
		}
		file.GetAssetsOfType(AssetClassID.MonoBehaviour).ForEach(delegate(AssetFileInfo a)
		{
			a.SetRemoved();
		});
		file.GetAssetsOfType(AssetClassID.MonoScript).ForEach(delegate(AssetFileInfo a)
		{
			a.SetRemoved();
		});
		for (ushort num2 = 0; num2 < afileInst.file.Metadata.ScriptTypes.Count; num2++)
		{
			AssetPPtr assetPPtr = afileInst.file.Metadata.ScriptTypes[num2];
			assetPPtr.FileId = 0;
			assetPPtr.FilePath = string.Empty;
			assetPPtr.PathId = 0L;
			TypeTreeType typeTreeType = afileInst.file.Metadata.FindTypeTreeTypeByScriptIndex(num2);
			typeTreeType.TypeHash = zeroHash;
			typeTreeType.ScriptIdHash = zeroHash;
			typeTreeType.ScriptTypeIndex = 0;
		}
	}

	private static void UpdateAssetBundleNameAndDeps(AssetsFileInstance afileInst)
	{
		foreach (AssetFileInfo item in afileInst.file.GetAssetsOfType(AssetClassID.AssetBundle))
		{
			AssetTypeValueField baseField = manager.GetBaseField(afileInst, item);
			string asString = Guid.NewGuid().ToString() + ".bundle";
			AssetTypeValueField assetTypeValueField = baseField["m_AssetBundleName"];
			assetTypeValueField.AsString = asString;
			AssetTypeValueField assetTypeValueField2 = baseField["m_Name"];
			assetTypeValueField2.AsString = asString;
			UpdateM_DependenciesField(baseField);
			item.SetNewData(baseField);
		}
	}

	private static void ChangeInternalAssetPaths(AssetsFileInstance afileInst, string oldCabID, string cabID)
	{
		handleType(AssetClassID.Texture2D);
		handleType(AssetClassID.Mesh);
		foreach (AssetFileInfo item in afileInst.file.GetAssetsOfType(AssetClassID.PreloadData))
		{
			AssetTypeValueField baseField = manager.GetBaseField(afileInst, item);
			UpdateM_DependenciesField(baseField);
			item.SetNewData(baseField);
		}
		void handleType(AssetClassID typeId)
		{
			foreach (AssetFileInfo item2 in afileInst.file.GetAssetsOfType(typeId))
			{
				AssetTypeValueField baseField2 = manager.GetBaseField(afileInst, item2);
				AssetTypeValueField assetTypeValueField = baseField2["m_StreamData.path"];
				assetTypeValueField.AsString = assetTypeValueField.AsString.Replace(oldCabID, cabID);
				item2.SetNewData(baseField2);
			}
		}
	}

	private static void UpdateM_DependenciesField(AssetTypeValueField rootField)
	{
		AssetTypeValueField assetTypeValueField = rootField["m_Dependencies.Array"];
		for (int num = assetTypeValueField.Children.Count - 1; num >= 0; num--)
		{
			AssetTypeValueField assetTypeValueField2 = assetTypeValueField.Children[num];
			assetTypeValueField2.AsString = GetNewCabId(assetTypeValueField2.AsString);
		}
	}

	private static void UpdateBundleExternals(AssetsFileInstance afileInst)
	{
		foreach (AssetsFileExternal external in afileInst.file.Metadata.Externals)
		{
			if (external.PathName.StartsWith("archive:/"))
			{
				string[] array = external.PathName.Split('/');
				string text = array[1];
				external.PathName = external.PathName.Replace(text, GetNewCabId(text));
			}
		}
	}
}
