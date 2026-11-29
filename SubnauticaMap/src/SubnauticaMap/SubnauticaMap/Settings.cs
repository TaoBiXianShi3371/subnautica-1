using System;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace SubnauticaMap;

public class Settings
{
	public FogStyle fogStyle;

	public float mapTransparency = 0.8f;

	public float fogTransparency;

	public int revealingDistance = 100;

	public float iconsScale = 1f;

	public bool showCoordinates = true;

	public uint showMapIcons = 7u;

	public uint showPingIcons = 511u;

	public KeyCode scanningKeybinding = (KeyCode)325;

	public KeyCode mapKeybinding = (KeyCode)109;

	public KeyCode pingKeybinding = (KeyCode)110;

	public KeyCode hidePingsKeybinding = (KeyCode)104;

	public bool disableArrows;

	public bool dontHideScannerRoom = true;

	public void Save()
	{
		string path = Path.Combine(Mod.Dir, "settings.json");
		string contents = JsonUtility.ToJson((object)this, true);
		File.WriteAllText(path, contents);
	}

	public void Load()
	{
		Settings settings = new Settings();
		string path = Path.Combine(Mod.Dir, "settings.json");
		if (File.Exists(path))
		{
			try
			{
				settings = JsonUtility.FromJson<Settings>(File.ReadAllText(path));
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				settings.Save();
			}
		}
		FieldInfo[] fields = typeof(Settings).GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			if (fieldInfo.IsPublic)
			{
				fieldInfo.SetValue(this, fieldInfo.GetValue(settings));
			}
		}
	}
}
