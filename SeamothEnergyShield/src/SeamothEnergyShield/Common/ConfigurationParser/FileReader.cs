using System;
using System.IO;

namespace Common.ConfigurationParser;

public class FileReader
{
	public string FilePath { get; private set; }

	public string Contents { get; private set; }

	public string[] Lines { get; private set; }

	public FileReader(string filePath)
	{
		if (!File.Exists(filePath))
		{
			throw new FileNotFoundException($"File {filePath} does not exist");
		}
		FilePath = filePath;
		using (StreamReader streamReader = new StreamReader(FilePath))
		{
			Contents = streamReader.ReadToEnd().Trim();
		}
		Lines = Contents.Split(new string[1] { "\r\n" }, StringSplitOptions.None);
	}
}
