using System;
using System.IO;
using BepInEx.Logging;
using Newtonsoft.Json;

namespace Common;

public static class JsonUtil
{
	private static JsonSerializerSettings SerializerSettings { get; } = new JsonSerializerSettings
	{
		Formatting = (Formatting)1,
		NullValueHandling = (NullValueHandling)1,
		ReferenceLoopHandling = (ReferenceLoopHandling)1
	};


	public static bool TryFileToObject<T>(string fileName, out T obj)
	{
		obj = default(T);
		try
		{
			using StreamReader streamReader = new StreamReader(fileName);
			obj = JsonConvert.DeserializeObject<T>(streamReader.ReadToEnd(), SerializerSettings);
			return true;
		}
		catch (Exception ex)
		{
			Logging.Logger.Log((LogLevel)2, (object)("File:'" + fileName + "'.\n" + ex));
			return false;
		}
	}

	public static bool TryObjectToFile<T>(T obj, string fileName)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(fileName);
			Directory.CreateDirectory(directoryName);
			using StreamWriter streamWriter = new StreamWriter(fileName);
			streamWriter.Write(JsonConvert.SerializeObject((object)obj, SerializerSettings));
			return true;
		}
		catch (Exception ex)
		{
			Logging.Logger.Log((LogLevel)2, (object)("File:'" + fileName + "'.\n" + ex));
			return false;
		}
	}
}
