namespace FModBankParser;

internal static class HashCode
{
	public static int Combine(uint h1, uint h2, uint h3, uint h4)
	{
		int num = 13;
		num = num * 7 + (int)h1;
		num = num * 7 + (int)h2;
		num = num * 7 + (int)h3;
		return num * 7 + (int)h4;
	}
}
