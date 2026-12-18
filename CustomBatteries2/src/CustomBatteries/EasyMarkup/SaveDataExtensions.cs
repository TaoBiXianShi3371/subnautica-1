using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;
using Common;

namespace EasyMarkup;

public static class SaveDataExtensions
{
	public static string DefaultFileLocation<T>(this T data, string executingLocation = null) where T : EmProperty
	{
		executingLocation = executingLocation ?? Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
		return Path.Combine(executingLocation, data.Key + ".txt");
	}

	public static void Save<T>(this T data, string directory, string fileLocation, string extraText = null) where T : EmProperty
	{
		if (!Directory.Exists(directory))
		{
			Directory.CreateDirectory(directory);
		}
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
		File.WriteAllText(fileLocation, (extraText ?? string.Empty) + data.PrettyPrint(), Encoding.UTF8);
		Thread.CurrentThread.CurrentCulture = currentCulture;
	}

	public static void Save<T>(this T data, string extraText = null) where T : EmProperty
	{
		string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
		data.Save(directoryName, data.DefaultFileLocation(directoryName), extraText);
	}

	public static bool Load<T>(this T data, string directory, string fileLocation) where T : EmProperty
	{
		if (!File.Exists(fileLocation))
		{
			data.Save(directory, fileLocation);
			return false;
		}
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
		bool flag = data.FromString(File.ReadAllText(fileLocation, Encoding.UTF8));
		Thread.CurrentThread.CurrentCulture = currentCulture;
		if (!flag)
		{
			data.Save(directory, fileLocation);
			return false;
		}
		return true;
	}

	public static bool Load<T>(this T data) where T : EmProperty
	{
		string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
		return data.Load(directoryName, Path.Combine(directoryName, data.Key + ".txt"));
	}

	public static bool HasData<T>(this T property) where T : EmProperty
	{
		if (!property.HasValue)
		{
			QuickLogger.Warning("Value for '" + property.Key + "' was invalid or out of range.");
			return false;
		}
		return true;
	}

	public static bool HasDataInRange<T>(this T property, int minValue, int maxValue) where T : EmProperty<int>
	{
		if (!property.HasValue || property.Value < minValue || property.Value > maxValue)
		{
			QuickLogger.Warning("Value for '" + property.Key + "' was invalid or out of range.");
			return false;
		}
		return true;
	}

	public static bool HasDataInRange<T>(this T property, float minValue, float maxValue) where T : EmProperty<float>
	{
		if (!property.HasValue || property.Value < minValue || property.Value > maxValue)
		{
			QuickLogger.Warning("Value for '" + property.Key + "' was invalid or out of range.");
			return false;
		}
		return true;
	}
}
