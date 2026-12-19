using System.Collections;

namespace SevenZip.CommandLineParser;

internal class SwitchResult
{
	public bool ThereIs;

	public bool WithMinus;

	public ArrayList PostStrings = new ArrayList();

	public int PostCharIndex;

	public SwitchResult()
	{
		ThereIs = false;
	}
}
