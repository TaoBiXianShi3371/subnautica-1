using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using BepInEx.Logging;

namespace BepInEx.Configuration;

/// <summary>
/// A helper class to handle persistent data. All public methods are thread-safe.
/// </summary>
public class ConfigFile : IDictionary<ConfigDefinition, ConfigEntryBase>, ICollection<KeyValuePair<ConfigDefinition, ConfigEntryBase>>, IEnumerable<KeyValuePair<ConfigDefinition, ConfigEntryBase>>, IEnumerable
{
	private readonly BepInPlugin _ownerMetadata;

	private readonly object _ioLock = new object();

	internal static ConfigFile CoreConfig { get; } = new ConfigFile(Paths.BepInExConfigPath, saveOnInit: true);


	/// <summary>
	/// All config entries inside 
	/// </summary>
	protected Dictionary<ConfigDefinition, ConfigEntryBase> Entries { get; } = new Dictionary<ConfigDefinition, ConfigEntryBase>();


	private Dictionary<ConfigDefinition, string> OrphanedEntries { get; } = new Dictionary<ConfigDefinition, string>();


	/// <summary>
	/// Create a list with all config entries inside of this config file.
	/// </summary>
	[Obsolete("Use Keys instead")]
	public ReadOnlyCollection<ConfigDefinition> ConfigDefinitions
	{
		get
		{
			lock (_ioLock)
			{
				return Entries.Keys.ToList().AsReadOnly();
			}
		}
	}

	/// <summary>
	/// Full path to the config file. The file might not exist until a setting is added and changed, or <see cref="M:BepInEx.Configuration.ConfigFile.Save" /> is called.
	/// </summary>
	public string ConfigFilePath { get; }

	/// <summary>
	/// If enabled, writes the config to disk every time a value is set. 
	/// If disabled, you have to manually use <see cref="M:BepInEx.Configuration.ConfigFile.Save" /> or the changes will be lost!
	/// </summary>
	public bool SaveOnConfigSet { get; set; } = true;


	/// <inheritdoc />
	public int Count
	{
		get
		{
			lock (_ioLock)
			{
				return Entries.Count;
			}
		}
	}

	/// <inheritdoc />
	public bool IsReadOnly => false;

	/// <inheritdoc />
	ConfigEntryBase IDictionary<ConfigDefinition, ConfigEntryBase>.this[ConfigDefinition key]
	{
		get
		{
			lock (_ioLock)
			{
				return Entries[key];
			}
		}
		set
		{
			throw new InvalidOperationException("Directly setting a config entry is not supported");
		}
	}

	/// <inheritdoc />
	public ConfigEntryBase this[ConfigDefinition key]
	{
		get
		{
			lock (_ioLock)
			{
				return Entries[key];
			}
		}
	}

	/// <summary>
	///
	/// </summary>
	/// <param name="section"></param>
	/// <param name="key"></param>
	public ConfigEntryBase this[string section, string key] => this[new ConfigDefinition(section, key)];

	/// <summary>
	/// Returns the ConfigDefinitions that the ConfigFile contains.
	/// <para>Creates a new array when the property is accessed. Thread-safe.</para>
	/// </summary>
	public ICollection<ConfigDefinition> Keys
	{
		get
		{
			lock (_ioLock)
			{
				return Entries.Keys.ToArray();
			}
		}
	}

	/// <summary>
	/// Returns the ConfigEntryBase values that the ConfigFile contains.
	/// <para>Creates a new array when the property is accessed. Thread-safe.</para>
	/// </summary>
	ICollection<ConfigEntryBase> IDictionary<ConfigDefinition, ConfigEntryBase>.Values
	{
		get
		{
			lock (_ioLock)
			{
				return Entries.Values.ToArray();
			}
		}
	}

	/// <summary>
	/// An event that is fired every time the config is reloaded.
	/// </summary>
	public event EventHandler ConfigReloaded;

	/// <summary>
	/// Fired when one of the settings is changed.
	/// </summary>
	public event EventHandler<SettingChangedEventArgs> SettingChanged;

	/// <summary>
	/// Create an array with all config entries inside of this config file. Should be only used for metadata purposes.
	/// If you want to access and modify an existing setting then use <see cref="M:BepInEx.Configuration.ConfigFile.AddSetting``1(BepInEx.Configuration.ConfigDefinition,``0,BepInEx.Configuration.ConfigDescription)" /> 
	/// instead with no description.
	/// </summary>
	[Obsolete("Use Values instead")]
	public ConfigEntryBase[] GetConfigEntries()
	{
		lock (_ioLock)
		{
			return Entries.Values.ToArray();
		}
	}

	/// <inheritdoc cref="M:BepInEx.Configuration.ConfigFile.#ctor(System.String,System.Boolean,BepInEx.BepInPlugin)" />
	public ConfigFile(string configPath, bool saveOnInit)
		: this(configPath, saveOnInit, null)
	{
	}

	/// <summary>
	/// Create a new config file at the specified config path.
	/// </summary>
	/// <param name="configPath">Full path to a file that contains settings. The file will be created as needed.</param>
	/// <param name="saveOnInit">If the config file/directory doesn't exist, create it immediately.</param>
	/// <param name="ownerMetadata">Information about the plugin that owns this setting file.</param>
	public ConfigFile(string configPath, bool saveOnInit, BepInPlugin ownerMetadata)
	{
		_ownerMetadata = ownerMetadata;
		if (configPath == null)
		{
			throw new ArgumentNullException("configPath");
		}
		configPath = Path.GetFullPath(configPath);
		ConfigFilePath = configPath;
		if (File.Exists(ConfigFilePath))
		{
			Reload();
		}
		else if (saveOnInit)
		{
			Save();
		}
	}

	/// <summary>
	/// Reloads the config from disk. Unsaved changes are lost.
	/// </summary>
	public void Reload()
	{
		lock (_ioLock)
		{
			OrphanedEntries.Clear();
			string section = string.Empty;
			string[] array = File.ReadAllLines(ConfigFilePath);
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (text.StartsWith("#"))
				{
					continue;
				}
				if (text.StartsWith("[") && text.EndsWith("]"))
				{
					section = text.Substring(1, text.Length - 2);
					continue;
				}
				string[] array2 = text.Split(new char[1] { '=' }, 2);
				if (array2.Length == 2)
				{
					string key = array2[0].Trim();
					string text2 = array2[1].Trim();
					ConfigDefinition key2 = new ConfigDefinition(section, key);
					Entries.TryGetValue(key2, out var value);
					if (value != null)
					{
						value.SetSerializedValue(text2);
					}
					else
					{
						OrphanedEntries[key2] = text2;
					}
				}
			}
		}
		OnConfigReloaded();
	}

	/// <summary>
	/// Writes the config to disk.
	/// </summary>
	public void Save()
	{
		lock (_ioLock)
		{
			string directoryName = Path.GetDirectoryName(ConfigFilePath);
			if (directoryName != null)
			{
				Directory.CreateDirectory(directoryName);
			}
			using StreamWriter streamWriter = new StreamWriter(ConfigFilePath, append: false, Utility.UTF8NoBom);
			if (_ownerMetadata != null)
			{
				streamWriter.WriteLine($"## Settings file was created by plugin {_ownerMetadata.Name} v{_ownerMetadata.Version}");
				streamWriter.WriteLine("## Plugin GUID: " + _ownerMetadata.GUID);
				streamWriter.WriteLine();
			}
			foreach (var item in from x in Entries.Select((KeyValuePair<ConfigDefinition, ConfigEntryBase> x) => new
				{
					Key = x.Key,
					entry = x.Value,
					value = x.Value.GetSerializedValue()
				}).Concat(OrphanedEntries.Select((KeyValuePair<ConfigDefinition, string> x) => new
				{
					Key = x.Key,
					entry = (ConfigEntryBase)null,
					value = x.Value
				}))
				group x by x.Key.Section into x
				orderby x.Key
				select x)
			{
				streamWriter.WriteLine("[" + item.Key + "]");
				foreach (var item2 in item)
				{
					streamWriter.WriteLine();
					item2.entry?.WriteDescription(streamWriter);
					streamWriter.WriteLine(item2.Key.Key + " = " + item2.value);
				}
				streamWriter.WriteLine();
			}
		}
	}

	/// <summary>
	/// Access one of the existing settings. If the setting has not been added yet, null is returned.
	/// If the setting exists but has a different type than T, an exception is thrown.
	/// New settings should be added with <see cref="M:BepInEx.Configuration.ConfigFile.AddSetting``1(BepInEx.Configuration.ConfigDefinition,``0,BepInEx.Configuration.ConfigDescription)" />.
	/// </summary>
	/// <typeparam name="T">Type of the value contained in this setting.</typeparam>
	/// <param name="configDefinition">Section and Key of the setting.</param>
	[Obsolete("Use ConfigFile[key] or TryGetEntry instead")]
	public ConfigEntry<T> GetSetting<T>(ConfigDefinition configDefinition)
	{
		if (!TryGetEntry(configDefinition, out ConfigEntry<T> entry))
		{
			return null;
		}
		return entry;
	}

	/// <summary>
	/// Access one of the existing settings. If the setting has not been added yet, null is returned.
	/// If the setting exists but has a different type than T, an exception is thrown.
	/// New settings should be added with <see cref="M:BepInEx.Configuration.ConfigFile.AddSetting``1(BepInEx.Configuration.ConfigDefinition,``0,BepInEx.Configuration.ConfigDescription)" />.
	/// </summary>
	/// <typeparam name="T">Type of the value contained in this setting.</typeparam>
	/// <param name="section">Section/category/group of the setting. Settings are grouped by this.</param>
	/// <param name="key">Name of the setting.</param>
	[Obsolete("Use ConfigFile[key] or TryGetEntry instead")]
	public ConfigEntry<T> GetSetting<T>(string section, string key)
	{
		if (!TryGetEntry(section, key, out ConfigEntry<T> entry))
		{
			return null;
		}
		return entry;
	}

	/// <summary>
	/// Access one of the existing settings. If the setting has not been added yet, false is returned. Otherwise, true.
	/// If the setting exists but has a different type than T, an exception is thrown.
	/// New settings should be added with <see cref="M:BepInEx.Configuration.ConfigFile.Bind``1(BepInEx.Configuration.ConfigDefinition,``0,BepInEx.Configuration.ConfigDescription)" />.
	/// </summary>
	/// <typeparam name="T">Type of the value contained in this setting.</typeparam>
	/// <param name="configDefinition">Section and Key of the setting.</param>
	/// <param name="entry">The ConfigEntry value to return.</param>
	public bool TryGetEntry<T>(ConfigDefinition configDefinition, out ConfigEntry<T> entry)
	{
		lock (_ioLock)
		{
			if (Entries.TryGetValue(configDefinition, out var value))
			{
				entry = (ConfigEntry<T>)value;
				return true;
			}
			entry = null;
			return false;
		}
	}

	/// <summary>
	/// Access one of the existing settings. If the setting has not been added yet, null is returned.
	/// If the setting exists but has a different type than T, an exception is thrown.
	/// New settings should be added with <see cref="M:BepInEx.Configuration.ConfigFile.Bind``1(BepInEx.Configuration.ConfigDefinition,``0,BepInEx.Configuration.ConfigDescription)" />.
	/// </summary>
	/// <typeparam name="T">Type of the value contained in this setting.</typeparam>
	/// <param name="section">Section/category/group of the setting. Settings are grouped by this.</param>
	/// <param name="key">Name of the setting.</param>
	/// <param name="entry">The ConfigEntry value to return.</param>
	public bool TryGetEntry<T>(string section, string key, out ConfigEntry<T> entry)
	{
		return TryGetEntry(new ConfigDefinition(section, key), out entry);
	}

	/// <summary>
	/// Create a new setting. The setting is saved to drive and loaded automatically.
	/// Each definition can be used to add only one setting, trying to add a second setting will throw an exception.
	/// </summary>
	/// <typeparam name="T">Type of the value contained in this setting.</typeparam>
	/// <param name="configDefinition">Section and Key of the setting.</param>
	/// <param name="defaultValue">Value of the setting if the setting was not created yet.</param>
	/// <param name="configDescription">Description of the setting shown to the user and other metadata.</param>
	public ConfigEntry<T> Bind<T>(ConfigDefinition configDefinition, T defaultValue, ConfigDescription configDescription = null)
	{
		if (!TomlTypeConverter.CanConvert(typeof(T)))
		{
			throw new ArgumentException(string.Format("Type {0} is not supported by the config system. Supported types: {1}", typeof(T), string.Join(", ", (from x in TomlTypeConverter.GetSupportedTypes()
				select x.Name).ToArray())));
		}
		lock (_ioLock)
		{
			if (Entries.TryGetValue(configDefinition, out var value))
			{
				return (ConfigEntry<T>)value;
			}
			ConfigEntry<T> configEntry = new ConfigEntry<T>(this, configDefinition, defaultValue, configDescription);
			Entries[configDefinition] = configEntry;
			if (OrphanedEntries.TryGetValue(configDefinition, out var value2))
			{
				configEntry.SetSerializedValue(value2);
				OrphanedEntries.Remove(configDefinition);
			}
			if (SaveOnConfigSet)
			{
				Save();
			}
			return configEntry;
		}
	}

	/// <summary>
	/// Create a new setting. The setting is saved to drive and loaded automatically.
	/// Each section and key pair can be used to add only one setting, trying to add a second setting will throw an exception.
	/// </summary>
	/// <typeparam name="T">Type of the value contained in this setting.</typeparam>
	/// <param name="section">Section/category/group of the setting. Settings are grouped by this.</param>
	/// <param name="key">Name of the setting.</param>
	/// <param name="defaultValue">Value of the setting if the setting was not created yet.</param>
	/// <param name="configDescription">Description of the setting shown to the user and other metadata.</param>
	public ConfigEntry<T> Bind<T>(string section, string key, T defaultValue, ConfigDescription configDescription = null)
	{
		return Bind(new ConfigDefinition(section, key), defaultValue, configDescription);
	}

	/// <summary>
	/// Create a new setting. The setting is saved to drive and loaded automatically.
	/// Each section and key pair can be used to add only one setting, trying to add a second setting will throw an exception.
	/// </summary>
	/// <typeparam name="T">Type of the value contained in this setting.</typeparam>
	/// <param name="section">Section/category/group of the setting. Settings are grouped by this.</param>
	/// <param name="key">Name of the setting.</param>
	/// <param name="defaultValue">Value of the setting if the setting was not created yet.</param>
	/// <param name="description">Simple description of the setting shown to the user.</param>
	public ConfigEntry<T> Bind<T>(string section, string key, T defaultValue, string description)
	{
		return Bind(new ConfigDefinition(section, key), defaultValue, new ConfigDescription(description, null));
	}

	/// <summary>
	/// Create a new setting. The setting is saved to drive and loaded automatically.
	/// Each definition can be used to add only one setting, trying to add a second setting will throw an exception.
	/// </summary>
	/// <typeparam name="T">Type of the value contained in this setting.</typeparam>
	/// <param name="configDefinition">Section and Key of the setting.</param>
	/// <param name="defaultValue">Value of the setting if the setting was not created yet.</param>
	/// <param name="configDescription">Description of the setting shown to the user and other metadata.</param>
	[Obsolete("Use Bind instead")]
	public ConfigEntry<T> AddSetting<T>(ConfigDefinition configDefinition, T defaultValue, ConfigDescription configDescription = null)
	{
		return Bind(configDefinition, defaultValue, configDescription);
	}

	/// <summary>
	/// Create a new setting. The setting is saved to drive and loaded automatically.
	/// Each section and key pair can be used to add only one setting, trying to add a second setting will throw an exception.
	/// </summary>
	/// <typeparam name="T">Type of the value contained in this setting.</typeparam>
	/// <param name="section">Section/category/group of the setting. Settings are grouped by this.</param>
	/// <param name="key">Name of the setting.</param>
	/// <param name="defaultValue">Value of the setting if the setting was not created yet.</param>
	/// <param name="configDescription">Description of the setting shown to the user and other metadata.</param>
	[Obsolete("Use Bind instead")]
	public ConfigEntry<T> AddSetting<T>(string section, string key, T defaultValue, ConfigDescription configDescription = null)
	{
		return Bind(new ConfigDefinition(section, key), defaultValue, configDescription);
	}

	/// <summary>
	/// Create a new setting. The setting is saved to drive and loaded automatically.
	/// Each section and key pair can be used to add only one setting, trying to add a second setting will throw an exception.
	/// </summary>
	/// <typeparam name="T">Type of the value contained in this setting.</typeparam>
	/// <param name="section">Section/category/group of the setting. Settings are grouped by this.</param>
	/// <param name="key">Name of the setting.</param>
	/// <param name="defaultValue">Value of the setting if the setting was not created yet.</param>
	/// <param name="description">Simple description of the setting shown to the user.</param>
	[Obsolete("Use Bind instead")]
	public ConfigEntry<T> AddSetting<T>(string section, string key, T defaultValue, string description)
	{
		return Bind(new ConfigDefinition(section, key), defaultValue, new ConfigDescription(description, null));
	}

	/// <summary>
	/// Access a setting. Use Bind instead.
	/// </summary>
	[Obsolete("Use Bind instead")]
	public ConfigWrapper<T> Wrap<T>(string section, string key, string description = null, T defaultValue = default(T))
	{
		lock (_ioLock)
		{
			ConfigDefinition configDefinition = new ConfigDefinition(section, key, description);
			return new ConfigWrapper<T>(Bind(configDefinition, defaultValue, string.IsNullOrEmpty(description) ? null : new ConfigDescription(description, null)));
		}
	}

	/// <summary>
	/// Access a setting. Use Bind instead.
	/// </summary>
	[Obsolete("Use Bind instead")]
	public ConfigWrapper<T> Wrap<T>(ConfigDefinition configDefinition, T defaultValue = default(T))
	{
		return Wrap(configDefinition.Section, configDefinition.Key, null, defaultValue);
	}

	internal void OnSettingChanged(object sender, ConfigEntryBase changedEntryBase)
	{
		if (changedEntryBase == null)
		{
			throw new ArgumentNullException("changedEntryBase");
		}
		if (SaveOnConfigSet)
		{
			Save();
		}
		EventHandler<SettingChangedEventArgs> settingChanged = this.SettingChanged;
		if (settingChanged == null)
		{
			return;
		}
		SettingChangedEventArgs e = new SettingChangedEventArgs(changedEntryBase);
		foreach (EventHandler<SettingChangedEventArgs> item in settingChanged.GetInvocationList().Cast<EventHandler<SettingChangedEventArgs>>())
		{
			try
			{
				item(sender, e);
			}
			catch (Exception data)
			{
				Logger.Log(LogLevel.Error, data);
			}
		}
	}

	private void OnConfigReloaded()
	{
		EventHandler configReloaded = this.ConfigReloaded;
		if (configReloaded == null)
		{
			return;
		}
		foreach (EventHandler item in configReloaded.GetInvocationList().Cast<EventHandler>())
		{
			try
			{
				item(this, EventArgs.Empty);
			}
			catch (Exception data)
			{
				Logger.Log(LogLevel.Error, data);
			}
		}
	}

	/// <inheritdoc />
	public IEnumerator<KeyValuePair<ConfigDefinition, ConfigEntryBase>> GetEnumerator()
	{
		return Entries.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	void ICollection<KeyValuePair<ConfigDefinition, ConfigEntryBase>>.Add(KeyValuePair<ConfigDefinition, ConfigEntryBase> item)
	{
		lock (_ioLock)
		{
			Entries.Add(item.Key, item.Value);
		}
	}

	/// <inheritdoc />
	public bool Contains(KeyValuePair<ConfigDefinition, ConfigEntryBase> item)
	{
		lock (_ioLock)
		{
			return ((ICollection<KeyValuePair<ConfigDefinition, ConfigEntryBase>>)Entries).Contains(item);
		}
	}

	void ICollection<KeyValuePair<ConfigDefinition, ConfigEntryBase>>.CopyTo(KeyValuePair<ConfigDefinition, ConfigEntryBase>[] array, int arrayIndex)
	{
		lock (_ioLock)
		{
			((ICollection<KeyValuePair<ConfigDefinition, ConfigEntryBase>>)Entries).CopyTo(array, arrayIndex);
		}
	}

	bool ICollection<KeyValuePair<ConfigDefinition, ConfigEntryBase>>.Remove(KeyValuePair<ConfigDefinition, ConfigEntryBase> item)
	{
		lock (_ioLock)
		{
			return Entries.Remove(item.Key);
		}
	}

	/// <inheritdoc />
	public bool ContainsKey(ConfigDefinition key)
	{
		lock (_ioLock)
		{
			return Entries.ContainsKey(key);
		}
	}

	/// <inheritdoc />
	public void Add(ConfigDefinition key, ConfigEntryBase value)
	{
		throw new InvalidOperationException("Directly adding a config entry is not supported");
	}

	/// <inheritdoc />
	public bool Remove(ConfigDefinition key)
	{
		lock (_ioLock)
		{
			return Entries.Remove(key);
		}
	}

	/// <inheritdoc />
	public void Clear()
	{
		lock (_ioLock)
		{
			Entries.Clear();
		}
	}

	bool IDictionary<ConfigDefinition, ConfigEntryBase>.TryGetValue(ConfigDefinition key, out ConfigEntryBase value)
	{
		lock (_ioLock)
		{
			return Entries.TryGetValue(key, out value);
		}
	}
}
