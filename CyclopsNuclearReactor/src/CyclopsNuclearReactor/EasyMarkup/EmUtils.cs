using System;
using System.Globalization;
using System.Threading;
using Common;

namespace EasyMarkup;

internal static class EmUtils
{
	public static bool Deserialize<T>(this T emProperty, string serializedData) where T : EmProperty
	{
		try
		{
			CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
			Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
			bool result = emProperty.FromString(serializedData);
			Thread.CurrentThread.CurrentCulture = currentCulture;
			return result;
		}
		catch (EmException ex)
		{
			CnrLogger.Error("[EasyMarkup] Deserialize halted unexpectedly for " + emProperty.Key + Environment.NewLine + ex.ToString());
			return false;
		}
		catch (Exception arg)
		{
			CnrLogger.Error($"[EasyMarkup] Deserialize halted unexpectedly for {emProperty.Key}{Environment.NewLine}Error reported: {arg}");
			return false;
		}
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
			CnrLogger.Error("[EasyMarkup] DeserializeKeyOnly halted unexpectedly for " + emProperty.Key + Environment.NewLine + $"Error reported: {arg}");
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
			int num3 = 0;
			int num4 = 0;
			if (num2 % 2 == 0)
			{
				num4 = (num3 = num2 / 2);
			}
			else
			{
				num3 = (num2 - 1) / 2;
				num4 = (num2 - 1) / 2 + 1;
			}
			string text = new string(' ', num3) + textArray[j] + new string(' ', num4);
			array[j] = CommentText(text);
		}
		return array;
	}
}
