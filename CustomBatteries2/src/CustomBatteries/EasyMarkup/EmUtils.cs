using System;
using System.Globalization;
using System.Threading;
using Common;

namespace EasyMarkup;

public static class EmUtils
{
	public static bool Deserialize<T>(this T emProperty, string serializedData) where T : EmProperty
	{
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		bool result = false;
		try
		{
			Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			result = emProperty.FromString(serializedData);
		}
		catch (EmException arg)
		{
			result = false;
			QuickLogger.Error($"[EasyMarkup] Deserialize halted unexpectedly for {emProperty.Key}{Environment.NewLine}{arg}");
		}
		catch (Exception arg2)
		{
			result = false;
			QuickLogger.Error($"[EasyMarkup] Deserialize halted unexpectedly for {emProperty.Key}{Environment.NewLine}Error reported: {arg2}");
		}
		finally
		{
			Thread.CurrentThread.CurrentCulture = currentCulture;
		}
		return result;
	}

	public static string Serialize<T>(this T emProperty, bool prettyPrint = true) where T : EmProperty
	{
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
		string result = (prettyPrint ? emProperty.PrettyPrint() : emProperty.ToString());
		Thread.CurrentThread.CurrentCulture = currentCulture;
		return result;
	}

	public static bool DeserializeKeyOnly<T>(this T emProperty, string serializedData, out string foundKey) where T : EmProperty
	{
		try
		{
			return EmProperty.CheckKey(serializedData, out foundKey, emProperty.Key);
		}
		catch (Exception arg)
		{
			QuickLogger.Error("[EasyMarkup] DeserializeKeyOnly halted unexpectedly for " + emProperty.Key + Environment.NewLine + $"Error reported: {arg}");
			foundKey = null;
			return false;
		}
	}

	public static string CommentText(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}
		return $"{'#'} {text} {'#'}";
	}

	public static string[] CommentTextLines(string[] textArray)
	{
		string[] array = new string[textArray.Length];
		for (int i = 0; i < textArray.Length; i++)
		{
			array[i] = CommentText(textArray[i]);
		}
		return array;
	}

	public static string[] CommentTextLinesCentered(string[] textArray)
	{
		string[] array = new string[textArray.Length];
		int num = 0;
		for (int i = 0; i < textArray.Length; i++)
		{
			num = Math.Max(num, textArray[i].Length);
		}
		if (num % 2 != 0)
		{
			num++;
		}
		for (int j = 0; j < textArray.Length; j++)
		{
			int num2 = num - textArray[j].Length;
			int count2;
			int count;
			if (num2 % 2 == 0)
			{
				count2 = (count = num2 / 2);
			}
			else
			{
				count = (num2 - 1) / 2;
				count2 = (num2 - 1) / 2 + 1;
			}
			string text = new string(' ', count) + textArray[j] + new string(' ', count2);
			array[j] = CommentText(text);
		}
		return array;
	}
}
