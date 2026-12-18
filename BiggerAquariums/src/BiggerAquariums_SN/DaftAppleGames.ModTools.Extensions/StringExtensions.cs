using System.Text.RegularExpressions;

namespace DaftAppleGames.ModTools.Extensions;

internal static class StringExtensions
{
	public static string AddSpacesInCamelCase(this string enumString)
	{
		if (!string.IsNullOrEmpty(enumString))
		{
			return Regex.Replace(enumString, "([A-Z])", " $1").Trim();
		}
		return "";
	}
}
