namespace ECCLibrary;

/// <summary>
/// Enum which is solely used for ECCHelper methods.
/// </summary>
public enum ECCStringComparison
{
	/// <summary>
	/// 'A' == 'a'
	/// </summary>
	Equals,
	/// <summary>
	/// 'A' != 'a'
	/// </summary>
	EqualsCaseSensitive,
	/// <summary>
	/// Whether this string starts with the other given string. Not case sensitive.
	/// </summary>
	StartsWith,
	/// <summary>
	/// Whether this string starts with the other given string. Case sensitive.
	/// </summary>
	StartsWithCaseSensitive,
	/// <summary>
	/// Whether a given string is located anywhere inside of a larger string. Not case sensitive.
	/// </summary>
	Contains,
	/// <summary>
	/// Whether a given string is located anywhere inside of a larger string. Case sensitive.
	/// </summary>
	ContainsCaseSensitive
}
