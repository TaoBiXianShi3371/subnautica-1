using System;

namespace OggVorbisEncoder;

internal static class ArrayExtensions
{
	public static TElement[] ToFixedLength<TElement>(this TElement[] input, int fixedLength)
	{
		if (input == null)
		{
			throw new ArgumentNullException("input");
		}
		if (input.Length == fixedLength)
		{
			return input;
		}
		if (input.Length > fixedLength)
		{
			throw new IndexOutOfRangeException(string.Format("{0} of size [{1}] is greater than {2} of [{3}]", "input", input.Length, "fixedLength", fixedLength));
		}
		TElement[] array = new TElement[fixedLength];
		Array.Copy(input, array, input.Length);
		return array;
	}
}
