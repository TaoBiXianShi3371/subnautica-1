using System.Collections.Generic;
using System.IO;

namespace CustomInventoryColors;

internal static class CustomColorChoiceManager
{
	private static CustomBackground[] _loadedBackgrounds = new CustomBackground[0];

	private static readonly string[] ValidFileExtensions = new string[1] { ".png" };

	private static readonly bool IncludeFileExtension = true;

	public static IReadOnlyList<CustomBackground> LoadedBackgrounds => _loadedBackgrounds;

	private static string GetCustomFolderPath()
	{
		return Plugin.GetPathInAssetsFolder("Custom");
	}

	private static bool GetFileExtensionValid(string extensionWithPeriod)
	{
		string[] validFileExtensions = ValidFileExtensions;
		foreach (string value in validFileExtensions)
		{
			if (extensionWithPeriod.Equals(value))
			{
				return true;
			}
		}
		return false;
	}

	public static void LoadCustomFiles()
	{
		string customFolder = GetCustomFolderPath();
		if (!Directory.Exists(customFolder))
		{
			_loadedBackgrounds = new CustomBackground[0];
			return;
		}
		string[] files = Directory.GetFiles(customFolder);
		List<CustomBackground> list = new List<CustomBackground>();
		string[] array = files;
		foreach (string text in array)
		{
			string extension = Path.GetExtension(text);
			if (GetFileExtensionValid(extension))
			{
				list.Add(new CustomBackground(IncludeFileExtension ? Path.GetFileName(text) : Path.GetFileNameWithoutExtension(text), BackgroundIconGenerator.LoadTextureFromFile(text)));
			}
		}
		_loadedBackgrounds = list.ToArray();
	}
}
