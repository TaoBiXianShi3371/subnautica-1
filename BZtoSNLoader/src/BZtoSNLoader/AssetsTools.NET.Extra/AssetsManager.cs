using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AssetsTools.NET.Extra;

internal class AssetsManager
{
	private IMonoBehaviourTemplateGenerator monoTempGenerator;

	private readonly ConcurrentDictionary<int, AssetTypeTemplateField> templateFieldCache = new ConcurrentDictionary<int, AssetTypeTemplateField>();

	private readonly ConcurrentDictionary<AssetTypeReference, AssetTypeTemplateField> monoTemplateFieldCache = new ConcurrentDictionary<AssetTypeReference, AssetTypeTemplateField>();

	private readonly ConcurrentDictionary<AssetsFileInstance, ConcurrentDictionary<ushort, AssetTypeTemplateField>> monoTypeTreeTemplateFieldCache = new ConcurrentDictionary<AssetsFileInstance, ConcurrentDictionary<ushort, AssetTypeTemplateField>>();

	private readonly ConcurrentDictionary<AssetsFileInstance, ConcurrentDictionary<long, AssetTypeTemplateField>> monoCldbTemplateFieldCache = new ConcurrentDictionary<AssetsFileInstance, ConcurrentDictionary<long, AssetTypeTemplateField>>();

	private readonly ConcurrentDictionary<AssetsFileInstance, RefTypeManager> refTypeManagerCache = new ConcurrentDictionary<AssetsFileInstance, RefTypeManager>();

	private readonly ConcurrentDictionary<Hash128, TypeTreeBlob> typeTreeBlobs = new ConcurrentDictionary<Hash128, TypeTreeBlob>();

	private readonly ConcurrentDictionary<BundleFileInstance, HashSet<Hash128>> typeTreeBlobOwners = new ConcurrentDictionary<BundleFileInstance, HashSet<Hash128>>();

	public bool UseTemplateFieldCache { get; set; }

	public bool UseMonoTemplateFieldCache { get; set; }

	public bool UseRefTypeManagerCache { get; set; }

	public bool UseQuickLookup { get; set; }

	public ClassDatabaseFile ClassDatabase { get; private set; }

	public ClassPackageFile ClassPackage { get; private set; }

	public List<AssetsFileInstance> Files { get; private set; } = new List<AssetsFileInstance>();


	public Dictionary<string, AssetsFileInstance> FileLookup { get; private set; } = new Dictionary<string, AssetsFileInstance>();


	public List<BundleFileInstance> Bundles { get; private set; } = new List<BundleFileInstance>();


	public Dictionary<string, BundleFileInstance> BundleLookup { get; private set; } = new Dictionary<string, BundleFileInstance>();


	public IMonoBehaviourTemplateGenerator MonoTempGenerator
	{
		get
		{
			return monoTempGenerator;
		}
		set
		{
			monoTempGenerator = value;
			foreach (KeyValuePair<AssetsFileInstance, RefTypeManager> item in refTypeManagerCache)
			{
				AssetsFileInstance key = item.Key;
				item.Value.WithMonoTemplateGenerator(key.file.Metadata, monoTempGenerator, UseMonoTemplateFieldCache ? monoTemplateFieldCache : null);
			}
		}
	}

	public static string GetFileLookupKey(string path)
	{
		return Path.GetFileName(path).ToLower();
	}

	private void LoadAssetsFileDependencies(AssetsFileInstance fileInst, string path, BundleFileInstance bunInst)
	{
		if (bunInst == null)
		{
			LoadDependencies(fileInst);
		}
		else
		{
			LoadBundleDependencies(fileInst, bunInst, Path.GetDirectoryName(path));
		}
	}

	private AssetsFileInstance LoadAssetsFileCacheless(AssetsFile file, string path, bool loadDeps, BundleFileInstance bunInst = null)
	{
		AssetsFileInstance assetsFileInstance = new AssetsFileInstance(file, path);
		assetsFileInstance.parentBundle = bunInst;
		return LoadAssetsFileCacheless(assetsFileInstance, path, loadDeps, bunInst);
	}

	private AssetsFileInstance LoadAssetsFileCacheless(Stream stream, string path, bool loadDeps, BundleFileInstance bunInst = null)
	{
		AssetsFileInstance assetsFileInstance = new AssetsFileInstance(stream, path);
		assetsFileInstance.parentBundle = bunInst;
		return LoadAssetsFileCacheless(assetsFileInstance, path, loadDeps, bunInst);
	}

	private AssetsFileInstance LoadAssetsFileCacheless(AssetsFileInstance fileInst, string path, bool loadDeps, BundleFileInstance bunInst = null)
	{
		string fileLookupKey = GetFileLookupKey(path);
		lock (FileLookup)
		{
			lock (Files)
			{
				FileLookup[fileLookupKey] = fileInst;
				Files.Add(fileInst);
			}
		}
		if (loadDeps)
		{
			LoadAssetsFileDependencies(fileInst, path, bunInst);
		}
		if (UseQuickLookup)
		{
			fileInst.file.GenerateQuickLookup();
		}
		return fileInst;
	}

	public AssetsFileInstance LoadAssetsFile(Stream stream, string path, bool loadDeps = false, BundleFileInstance bunInst = null)
	{
		string fileLookupKey = GetFileLookupKey(path);
		if (FileLookup.TryGetValue(fileLookupKey, out var value))
		{
			if (loadDeps)
			{
				LoadAssetsFileDependencies(value, path, bunInst);
			}
			return value;
		}
		if (stream != null)
		{
			return LoadAssetsFileCacheless(stream, path, loadDeps, bunInst);
		}
		return null;
	}

	public AssetsFileInstance LoadAssetsFile(FileStream stream, bool loadDeps = false)
	{
		return LoadAssetsFile(stream, stream.Name, loadDeps);
	}

	public AssetsFileInstance LoadAssetsFile(string path, bool loadDeps = false)
	{
		string fileLookupKey = GetFileLookupKey(path);
		if (FileLookup.TryGetValue(fileLookupKey, out var value))
		{
			if (loadDeps)
			{
				LoadAssetsFileDependencies(value, path, null);
			}
			return value;
		}
		FileStream fileStream = File.OpenRead(path);
		return LoadAssetsFileCacheless(fileStream, fileStream.Name, loadDeps);
	}

	public AssetsFileInstance AddAssetsFile(AssetsFile file, string path, bool loadDeps = false)
	{
		string fileLookupKey = GetFileLookupKey(path);
		if (FileLookup.TryGetValue(fileLookupKey, out var value))
		{
			return value;
		}
		return LoadAssetsFileCacheless(file, path, loadDeps);
	}

	public bool UnloadAssetsFile(string path)
	{
		string fileLookupKey = GetFileLookupKey(path);
		if (FileLookup.TryGetValue(fileLookupKey, out var value))
		{
			monoTypeTreeTemplateFieldCache.TryRemove(value, out var _);
			monoCldbTemplateFieldCache.TryRemove(value, out var _);
			refTypeManagerCache.TryRemove(value, out var _);
			lock (FileLookup)
			{
				lock (Files)
				{
					Files.Remove(value);
					FileLookup.Remove(fileLookupKey);
				}
			}
			value.file.Close();
			return true;
		}
		return false;
	}

	public bool UnloadAssetsFile(AssetsFileInstance fileInst)
	{
		fileInst.file.Close();
		if (Files.Contains(fileInst))
		{
			monoTypeTreeTemplateFieldCache.TryRemove(fileInst, out var _);
			monoCldbTemplateFieldCache.TryRemove(fileInst, out var _);
			refTypeManagerCache.TryRemove(fileInst, out var _);
			string fileLookupKey = GetFileLookupKey(fileInst.path);
			lock (FileLookup)
			{
				lock (Files)
				{
					FileLookup.Remove(fileLookupKey);
					Files.Remove(fileInst);
				}
			}
			return true;
		}
		return false;
	}

	public bool UnloadAllAssetsFiles(bool clearCache = false)
	{
		if (clearCache)
		{
			templateFieldCache.Clear();
			monoTemplateFieldCache.Clear();
		}
		monoTypeTreeTemplateFieldCache.Clear();
		monoCldbTemplateFieldCache.Clear();
		refTypeManagerCache.Clear();
		if (Files.Count != 0)
		{
			foreach (AssetsFileInstance file in Files)
			{
				file.file.Close();
			}
			lock (FileLookup)
			{
				lock (Files)
				{
					Files.Clear();
					FileLookup.Clear();
				}
			}
			return true;
		}
		return false;
	}

	public static string GetBundleLookupKey(string path)
	{
		return Path.GetFullPath(path);
	}

	public BundleFileInstance LoadBundleFile(Stream stream, string path, bool unpackIfPacked = true)
	{
		string bundleLookupKey = GetBundleLookupKey(path);
		if (BundleLookup.TryGetValue(bundleLookupKey, out var value))
		{
			return value;
		}
		value = new BundleFileInstance(stream, path, unpackIfPacked);
		lock (BundleLookup)
		{
			lock (Bundles)
			{
				BundleLookup[bundleLookupKey] = value;
				Bundles.Add(value);
			}
		}
		LoadTypeTreeBlobsFromBundle(value);
		return value;
	}

	public BundleFileInstance LoadBundleFile(FileStream stream, bool unpackIfPacked = true)
	{
		return LoadBundleFile(stream, Path.GetFullPath(stream.Name), unpackIfPacked);
	}

	public BundleFileInstance LoadBundleFile(string path, bool unpackIfPacked = true)
	{
		return LoadBundleFile(File.OpenRead(path), unpackIfPacked);
	}

	public bool UnloadBundleFile(string path)
	{
		string bundleLookupKey = GetBundleLookupKey(path);
		if (BundleLookup.TryGetValue(bundleLookupKey, out var value))
		{
			value.file.Close();
			foreach (AssetsFileInstance loadedAssetsFile in value.loadedAssetsFiles)
			{
				loadedAssetsFile.file.Close();
			}
			lock (BundleLookup)
			{
				lock (Bundles)
				{
					Bundles.Remove(value);
					BundleLookup.Remove(bundleLookupKey);
				}
			}
			if (typeTreeBlobOwners.TryGetValue(value, out var value2))
			{
				foreach (Hash128 item in value2)
				{
					value2.Remove(item);
				}
				typeTreeBlobOwners.Remove(value);
			}
			return true;
		}
		return false;
	}

	public bool UnloadBundleFile(BundleFileInstance bunInst)
	{
		bunInst.file.Close();
		foreach (AssetsFileInstance loadedAssetsFile in bunInst.loadedAssetsFiles)
		{
			UnloadAssetsFile(loadedAssetsFile);
		}
		bunInst.loadedAssetsFiles.Clear();
		if (Bundles.Contains(bunInst))
		{
			string bundleLookupKey = GetBundleLookupKey(bunInst.path);
			lock (BundleLookup)
			{
				lock (Bundles)
				{
					Bundles.Remove(bunInst);
					BundleLookup.Remove(bundleLookupKey);
				}
			}
			if (typeTreeBlobOwners.TryGetValue(bunInst, out var value))
			{
				foreach (Hash128 item in value)
				{
					typeTreeBlobs.Remove(item);
				}
				typeTreeBlobOwners.Remove(bunInst);
			}
			return true;
		}
		return false;
	}

	public bool UnloadAllBundleFiles()
	{
		if (Bundles.Count != 0)
		{
			foreach (BundleFileInstance bundle in Bundles)
			{
				bundle.file.Close();
				foreach (AssetsFileInstance loadedAssetsFile in bundle.loadedAssetsFiles)
				{
					UnloadAssetsFile(loadedAssetsFile);
				}
				bundle.loadedAssetsFiles.Clear();
			}
			lock (BundleLookup)
			{
				lock (Bundles)
				{
					Bundles.Clear();
					BundleLookup.Clear();
				}
			}
			typeTreeBlobs.Clear();
			typeTreeBlobOwners.Clear();
			return true;
		}
		return false;
	}

	private bool IsAssetsFilePreviewSafe(BundleFileInstance bunInst, int index)
	{
		AssetBundleDirectoryInfo dirInfo = BundleHelper.GetDirInfo(bunInst.file, index);
		if (dirInfo.IsReplacerPreviewable)
		{
			Stream previewStream = dirInfo.Replacer.GetPreviewStream();
			lock (previewStream)
			{
				return AssetsFile.IsAssetsFile(new AssetsFileReader(previewStream), 0L, previewStream.Length);
			}
		}
		return bunInst.file.IsAssetsFile(index);
	}

	public AssetsFileInstance LoadAssetsFileFromBundle(BundleFileInstance bunInst, int index, bool loadDeps = false)
	{
		string path = Path.Combine(bunInst.path, bunInst.file.GetFileName(index));
		string fileLookupKey = GetFileLookupKey(path);
		if (!FileLookup.TryGetValue(fileLookupKey, out var value))
		{
			if (IsAssetsFilePreviewSafe(bunInst, index))
			{
				bunInst.file.GetFileRange(index, out var offset, out var length);
				AssetsFileInstance assetsFileInstance;
				lock (bunInst.file.DataReader)
				{
					SegmentStream stream = new SegmentStream(bunInst.DataStream, offset, length);
					assetsFileInstance = LoadAssetsFile(stream, path, loadDeps, bunInst);
				}
				bunInst.loadedAssetsFiles.Add(assetsFileInstance);
				return assetsFileInstance;
			}
			return null;
		}
		return value;
	}

	public AssetsFileInstance LoadAssetsFileFromBundle(BundleFileInstance bunInst, string name, bool loadDeps = false)
	{
		int fileIndex = bunInst.file.GetFileIndex(name);
		if (fileIndex < 0)
		{
			return null;
		}
		return LoadAssetsFileFromBundle(bunInst, fileIndex, loadDeps);
	}

	public ClassDatabaseFile LoadClassDatabase(Stream stream)
	{
		ClassDatabase = new ClassDatabaseFile();
		ClassDatabase.Read(new AssetsFileReader(stream));
		return ClassDatabase;
	}

	public ClassDatabaseFile LoadClassDatabase(string path)
	{
		return LoadClassDatabase(File.OpenRead(path));
	}

	public ClassDatabaseFile LoadClassDatabaseFromPackage(UnityVersion version)
	{
		return ClassDatabase = ClassPackage.GetClassDatabase(version);
	}

	public ClassDatabaseFile LoadClassDatabaseFromPackage(string version)
	{
		return ClassDatabase = ClassPackage.GetClassDatabase(version);
	}

	public ClassPackageFile LoadClassPackage(Stream stream)
	{
		ClassPackage = new ClassPackageFile();
		ClassPackage.Read(new AssetsFileReader(stream));
		return ClassPackage;
	}

	public ClassPackageFile LoadClassPackage(string path)
	{
		return LoadClassPackage(File.OpenRead(path));
	}

	public void UnloadClassDatabase()
	{
		ClassDatabase = null;
	}

	public void UnloadClassPackage()
	{
		ClassPackage = null;
	}

	public void UnloadAll(bool unloadClassData = false)
	{
		UnloadAllAssetsFiles(clearCache: true);
		UnloadAllBundleFiles();
		MonoTempGenerator?.Dispose();
		if (unloadClassData)
		{
			ClassPackage = null;
			ClassDatabase = null;
		}
	}

	private bool DependencyNotLoaded(string depPath)
	{
		lock (Files)
		{
			return !Files.Any((AssetsFileInstance f) => Path.GetFileName(f.path).ToLower() == Path.GetFileName(depPath).ToLower());
		}
	}

	public void LoadDependencies(AssetsFileInstance ofFile)
	{
		string directoryName = Path.GetDirectoryName(ofFile.path);
		for (int i = 0; i < ofFile.file.Metadata.Externals.Count; i++)
		{
			string pathName = ofFile.file.Metadata.Externals[i].PathName;
			if (!(pathName == string.Empty) && DependencyNotLoaded(pathName))
			{
				string path = Path.Combine(directoryName, pathName);
				string path2 = Path.Combine(directoryName, Path.GetFileName(pathName));
				if (File.Exists(path))
				{
					LoadAssetsFile(path, loadDeps: true);
				}
				else if (File.Exists(path2))
				{
					LoadAssetsFile(path2, loadDeps: true);
				}
			}
		}
	}

	public void LoadBundleDependencies(AssetsFileInstance ofFile, BundleFileInstance ofBundle, string path)
	{
		for (int i = 0; i < ofFile.file.Metadata.Externals.Count; i++)
		{
			string pathName = ofFile.file.Metadata.Externals[i].PathName;
			if (DependencyNotLoaded(pathName))
			{
				string bunPath = Path.GetFileName(pathName);
				int num = ofBundle.file.BlockAndDirInfo.DirectoryInfos.FindIndex((AssetBundleDirectoryInfo d) => Path.GetFileName(d.Name) == bunPath);
				string path2 = Path.Combine(path, "..");
				string path3 = Path.Combine(path2, pathName);
				string path4 = Path.Combine(path2, Path.GetFileName(pathName));
				string path5 = Path.Combine(path, pathName);
				string path6 = Path.Combine(path, Path.GetFileName(pathName));
				if (num != -1)
				{
					LoadAssetsFileFromBundle(ofBundle, num, loadDeps: true);
				}
				else if (File.Exists(path5))
				{
					LoadAssetsFile(path5, loadDeps: true);
				}
				else if (File.Exists(path6))
				{
					LoadAssetsFile(path6, loadDeps: true);
				}
				else if (File.Exists(path3))
				{
					LoadAssetsFile(path3, loadDeps: true);
				}
				else if (File.Exists(path4))
				{
					LoadAssetsFile(path4, loadDeps: true);
				}
			}
		}
	}

	public RefTypeManager GetRefTypeManager(AssetsFileInstance inst)
	{
		if (UseRefTypeManagerCache && refTypeManagerCache.TryGetValue(inst, out var value))
		{
			return value;
		}
		value = new RefTypeManager();
		value.FromTypeTree(inst.file.Metadata, typeTreeBlobs);
		if (MonoTempGenerator != null)
		{
			value.WithMonoTemplateGenerator(inst.file.Metadata, MonoTempGenerator, UseMonoTemplateFieldCache ? monoTemplateFieldCache : null);
		}
		if (UseRefTypeManagerCache)
		{
			refTypeManagerCache[inst] = value;
		}
		return value;
	}

	public AssetTypeTemplateField GetTemplateBaseField(AssetsFileInstance inst, AssetFileInfo info, AssetReadFlags readFlags = AssetReadFlags.None)
	{
		ushort scriptIndex = info.GetScriptIndex(inst.file);
		if (info.ReplacerType != ContentReplacerType.AddOrModify)
		{
			long absoluteByteOffset = info.GetAbsoluteByteOffset(inst.file);
			return GetTemplateBaseField(inst, inst.file.Reader, absoluteByteOffset, info.TypeId, scriptIndex, readFlags);
		}
		if (info.Replacer.HasPreview())
		{
			AssetsFileReader reader = new AssetsFileReader(info.Replacer.GetPreviewStream());
			return GetTemplateBaseField(inst, reader, 0L, info.TypeId, scriptIndex, readFlags);
		}
		return GetTemplateBaseField(inst, null, 0L, info.TypeId, scriptIndex, readFlags);
	}

	public AssetTypeTemplateField GetTemplateBaseField(AssetsFileInstance inst, AssetsFileReader reader, long absByteStart, int typeId, ushort scriptIndex, AssetReadFlags readFlags)
	{
		AssetTypeTemplateField value = null;
		bool flag = typeId == 114 || typeId < 0;
		if (UseTemplateFieldCache && !flag && templateFieldCache.TryGetValue(typeId, out value))
		{
			return value;
		}
		AssetsFile file = inst.file;
		bool typeTreeEnabled = file.Metadata.TypeTreeEnabled;
		bool flag2 = Net35Polyfill.HasFlag(readFlags, AssetReadFlags.ForceFromCldb);
		if (typeTreeEnabled && (!flag2 || ClassDatabase == null))
		{
			if (UseMonoTemplateFieldCache && flag && monoTypeTreeTemplateFieldCache.TryGetValue(inst, out var value2) && value2.TryGetValue(scriptIndex, out value))
			{
				return value;
			}
			TypeTreeType typeTreeType = file.Metadata.FindTypeTreeTypeByID(typeId, scriptIndex);
			if (typeTreeType != null && (typeTreeType.Nodes.Count > 0 || !typeTreeType.TypeBlobIsDefinition))
			{
				value = null;
				if (typeTreeType.TypeBlobIsDefinition)
				{
					value = new AssetTypeTemplateField();
					value.FromTypeTree(typeTreeType);
				}
				else
				{
					Hash128 extTypeHash = typeTreeType.ExtTypeHash;
					TypeTreeBlob typeBlob = GetTypeBlob(extTypeHash);
					if (typeBlob != null)
					{
						value = new AssetTypeTemplateField();
						value.FromTypeBlob(typeBlob);
					}
				}
				if (value != null)
				{
					if (UseTemplateFieldCache && !flag)
					{
						templateFieldCache[typeId] = value;
					}
					else if (UseMonoTemplateFieldCache && flag)
					{
						if (!monoTypeTreeTemplateFieldCache.TryGetValue(inst, out var value3))
						{
							value3 = (monoTypeTreeTemplateFieldCache[inst] = new ConcurrentDictionary<ushort, AssetTypeTemplateField>());
						}
						value3[scriptIndex] = value;
					}
					return value;
				}
			}
		}
		if (UseTemplateFieldCache && flag && templateFieldCache.TryGetValue(114, out value))
		{
			value = value.Clone();
		}
		if (value == null)
		{
			if (ClassDatabase == null)
			{
				return null;
			}
			int num = (flag ? 114 : typeId);
			ClassDatabaseType classDatabaseType = ClassDatabase.FindAssetClassByID(num);
			if (classDatabaseType == null)
			{
				return null;
			}
			bool preferEditor = Net35Polyfill.HasFlag(readFlags, AssetReadFlags.PreferEditor);
			value = new AssetTypeTemplateField();
			value.FromClassDatabase(ClassDatabase, classDatabaseType, preferEditor);
			if (UseTemplateFieldCache)
			{
				if (num == 114)
				{
					templateFieldCache[num] = value.Clone();
				}
				else
				{
					templateFieldCache[num] = value;
				}
			}
		}
		bool flag3 = Net35Polyfill.HasFlag(readFlags, AssetReadFlags.SkipMonoBehaviourFields);
		if (flag && MonoTempGenerator != null && !flag3 && reader != null)
		{
			AssetPPtr assetPPtr = AssetPPtr.FromField(value.MakeValue(reader, absByteStart)["m_Script"]);
			if (!assetPPtr.IsNull())
			{
				AssetsFileInstance assetsFileInstance = ((assetPPtr.FileId != 0) ? inst.GetDependency(this, assetPPtr.FileId - 1) : inst);
				if (assetsFileInstance == null)
				{
					return value;
				}
				ConcurrentDictionary<long, AssetTypeTemplateField> value4 = null;
				if (UseMonoTemplateFieldCache)
				{
					AssetTypeTemplateField value5;
					if (!monoCldbTemplateFieldCache.TryGetValue(assetsFileInstance, out value4))
					{
						value4 = (monoCldbTemplateFieldCache[assetsFileInstance] = new ConcurrentDictionary<long, AssetTypeTemplateField>());
					}
					else if (value4.TryGetValue(assetPPtr.PathId, out value5))
					{
						return value5;
					}
				}
				AssetFileInfo assetInfo = assetsFileInstance.file.GetAssetInfo(assetPPtr.PathId);
				long absoluteByteOffset = assetInfo.GetAbsoluteByteOffset(assetsFileInstance.file);
				int typeId2 = assetInfo.TypeId;
				ushort scriptIndex2 = assetInfo.GetScriptIndex(assetsFileInstance.file);
				string assemblyName;
				string nameSpace;
				string className;
				bool monoScriptInfo = GetMonoScriptInfo(assetsFileInstance, absoluteByteOffset, typeId2, scriptIndex2, out assemblyName, out nameSpace, out className, readFlags);
				if (assemblyName.EndsWith(".dll"))
				{
					assemblyName = assemblyName.Substring(0, assemblyName.Length - 4);
				}
				if (monoScriptInfo)
				{
					AssetTypeReference key = new AssetTypeReference(className, nameSpace, assemblyName);
					if (UseMonoTemplateFieldCache && monoTemplateFieldCache.TryGetValue(key, out var value6))
					{
						value4[assetPPtr.PathId] = value6;
						return value6;
					}
					AssetTypeTemplateField templateField = MonoTempGenerator.GetTemplateField(value, assemblyName, nameSpace, className, new UnityVersion(file.Metadata.UnityVersion));
					if (templateField != null)
					{
						value = templateField;
						if (UseMonoTemplateFieldCache)
						{
							ConcurrentDictionary<long, AssetTypeTemplateField> concurrentDictionary3 = value4;
							long pathId = assetPPtr.PathId;
							AssetTypeTemplateField value7 = (monoTemplateFieldCache[key] = value);
							concurrentDictionary3[pathId] = value7;
							return value;
						}
					}
				}
			}
		}
		return value;
	}

	private bool GetMonoScriptInfo(AssetsFileInstance inst, long absFilePos, int typeId, ushort scriptIndex, out string assemblyName, out string nameSpace, out string className, AssetReadFlags readFlags)
	{
		assemblyName = null;
		nameSpace = null;
		className = null;
		AssetTypeTemplateField templateBaseField = GetTemplateBaseField(inst, null, absFilePos, typeId, scriptIndex, readFlags);
		if (templateBaseField == null)
		{
			return false;
		}
		AssetTypeValueField assetTypeValueField;
		lock (inst.LockReader)
		{
			inst.file.Reader.Position = absFilePos;
			assetTypeValueField = templateBaseField.MakeValue(inst.file.Reader);
		}
		assemblyName = assetTypeValueField["m_AssemblyName"].AsString;
		nameSpace = assetTypeValueField["m_Namespace"].AsString;
		className = assetTypeValueField["m_ClassName"].AsString;
		return true;
	}

	public AssetTypeTemplateField CreateTemplateBaseField(AssetsFileInstance inst, int id, ushort scriptIndex = ushort.MaxValue)
	{
		AssetsFile file = inst.file;
		AssetTypeTemplateField assetTypeTemplateField = new AssetTypeTemplateField();
		if (file.Metadata.TypeTreeEnabled)
		{
			TypeTreeType typeTreeType = file.Metadata.FindTypeTreeTypeByID(id, scriptIndex);
			assetTypeTemplateField.FromTypeTree(typeTreeType);
		}
		else if ((id != 114 && id >= 0) || scriptIndex == ushort.MaxValue)
		{
			ClassDatabaseType cldbType = ClassDatabase.FindAssetClassByID(id);
			assetTypeTemplateField.FromClassDatabase(ClassDatabase, cldbType);
		}
		else
		{
			if (MonoTempGenerator == null)
			{
				throw new Exception("MonoTempGenerator must be non-null to create a MonoBehaviour!");
			}
			AssetTypeReference assetsFileScriptInfo = AssetHelper.GetAssetsFileScriptInfo(this, inst, scriptIndex);
			AssetTypeTemplateField templateBaseField = GetTemplateBaseField(inst, file.Reader, -1L, 114, scriptIndex, AssetReadFlags.SkipMonoBehaviourFields);
			UnityVersion unityVersion = new UnityVersion(file.Metadata.UnityVersion);
			assetTypeTemplateField = MonoTempGenerator.GetTemplateField(templateBaseField, assetsFileScriptInfo.AsmName, assetsFileScriptInfo.Namespace, assetsFileScriptInfo.ClassName, unityVersion);
		}
		return assetTypeTemplateField;
	}

	public AssetTypeValueField CreateValueBaseField(AssetsFileInstance inst, int id, ushort scriptIndex = ushort.MaxValue)
	{
		return ValueBuilder.DefaultValueFieldFromTemplate(CreateTemplateBaseField(inst, id, scriptIndex));
	}

	public AssetTypeValueField GetBaseField(AssetsFileInstance inst, AssetFileInfo info, AssetReadFlags readFlags = AssetReadFlags.None)
	{
		AssetTypeTemplateField templateBaseField = GetTemplateBaseField(inst, info, readFlags);
		RefTypeManager refTypeManager = GetRefTypeManager(inst);
		if (info.IsReplacerPreviewable)
		{
			Stream previewStream = info.Replacer.GetPreviewStream();
			lock (previewStream)
			{
				return templateBaseField.MakeValue(new AssetsFileReader(previewStream), 0L, refTypeManager);
			}
		}
		using MemoryStream memoryStream = new MemoryStream((int)info.ByteSize);
		lock (inst.LockReader)
		{
			AssetsFileReader reader = inst.file.Reader;
			reader.Position = info.GetAbsoluteByteOffset(inst.file);
			reader.BaseStream.CopyToCompat(memoryStream, info.ByteSize);
		}
		memoryStream.Position = 0L;
		return templateBaseField.MakeValue(new AssetsFileReader(memoryStream), 0L, refTypeManager);
	}

	public AssetTypeValueField GetBaseField(AssetsFileInstance inst, long pathId, AssetReadFlags readFlags = AssetReadFlags.None)
	{
		AssetFileInfo assetInfo = inst.file.GetAssetInfo(pathId);
		return GetBaseField(inst, assetInfo, readFlags);
	}

	public AssetExternal GetExtAsset(AssetsFileInstance relativeTo, int fileId, long pathId, bool onlyGetInfo = false, AssetReadFlags readFlags = AssetReadFlags.None)
	{
		AssetExternal assetExternal = default(AssetExternal);
		assetExternal.info = null;
		assetExternal.baseField = null;
		assetExternal.file = null;
		AssetExternal result = assetExternal;
		if (fileId == 0 && pathId == 0L)
		{
			return result;
		}
		if (fileId != 0)
		{
			AssetsFileInstance dependency = relativeTo.GetDependency(this, fileId - 1);
			if (dependency == null)
			{
				return result;
			}
			result.file = dependency;
			result.info = dependency.file.GetAssetInfo(pathId);
			if (result.info == null)
			{
				return result;
			}
			if (!onlyGetInfo)
			{
				result.baseField = GetBaseField(dependency, result.info, readFlags);
			}
			else
			{
				result.baseField = null;
			}
			return result;
		}
		result.file = relativeTo;
		result.info = relativeTo.file.GetAssetInfo(pathId);
		if (result.info == null)
		{
			return result;
		}
		if (!onlyGetInfo)
		{
			result.baseField = GetBaseField(relativeTo, result.info, readFlags);
		}
		else
		{
			result.baseField = null;
		}
		return result;
	}

	public AssetExternal GetExtAsset(AssetsFileInstance relativeTo, AssetTypeValueField pptrField, bool onlyGetInfo = false, AssetReadFlags readFlags = AssetReadFlags.None)
	{
		int asInt = pptrField["m_FileID"].AsInt;
		long asLong = pptrField["m_PathID"].AsLong;
		return GetExtAsset(relativeTo, asInt, asLong, onlyGetInfo, readFlags);
	}

	private void LoadTypeTreeBlobsFromBundle(BundleFileInstance bunInst)
	{
		AssetBundleFile file = bunInst.file;
		lock (bunInst.file.DataReader)
		{
			foreach (AssetBundleDirectoryInfo directoryInfo in file.BlockAndDirInfo.DirectoryInfos)
			{
				if ((directoryInfo.Flags & 4u) != 0)
				{
					continue;
				}
				string name = directoryInfo.Name;
				if (name.Length == 32 && Hash128.TryParse(name, out var guid) && !typeTreeBlobs.ContainsKey(guid))
				{
					long offset = directoryInfo.Offset;
					long decompressedSize = directoryInfo.DecompressedSize;
					if (decompressedSize >= 8)
					{
						SegmentStream stream = new SegmentStream(bunInst.DataStream, offset, decompressedSize);
						LoadTypeTreeBlob(stream, guid, bunInst);
					}
				}
			}
		}
	}

	public bool LoadTypeTreeBlob(Stream stream, Hash128 typeBlobHash, BundleFileInstance owner = null)
	{
		AssetsFileReader reader = new AssetsFileReader(stream);
		try
		{
			TypeTreeBlob typeTreeBlob = new TypeTreeBlob();
			typeTreeBlob.Read(reader, uint.MaxValue);
			typeTreeBlobs[typeBlobHash] = typeTreeBlob;
			if (owner != null)
			{
				if (!typeTreeBlobOwners.TryGetValue(owner, out var value))
				{
					HashSet<Hash128> hashSet2 = (typeTreeBlobOwners[owner] = new HashSet<Hash128>());
					value = hashSet2;
				}
				value.Add(typeBlobHash);
			}
			return true;
		}
		catch
		{
			return false;
		}
	}

	public TypeTreeBlob GetTypeBlob(Hash128 typeBlobHash)
	{
		if (typeTreeBlobs.TryGetValue(typeBlobHash, out var value))
		{
			return value;
		}
		return null;
	}
}
