using System;
using System.IO;
using System.Reflection;

namespace Common;

public class ConfigUtil
{
	public static void Read<T>(ref T config)
	{
		string configPath = GetConfigPath(config);
		if (File.Exists(configPath))
		{
			JsonUtil.TryFileToObject<T>(configPath, out config);
		}
	}

	public static void Write<T>(T config)
	{
		string configPath = GetConfigPath(config);
		JsonUtil.TryObjectToFile(config, configPath);
	}

	private static string GetConfigPath<T>(T config)
	{
		Type type = config.GetType();
		string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
		return Path.Combine(directoryName, "Config\\" + type.FullName + ".json");
	}
}
