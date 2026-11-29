using System;

namespace EasyMarkup;

internal class EmException : Exception
{
	internal StringBuffer CurrentBuffer { get; private set; }

	public EmException()
	{
	}

	public EmException(string message)
		: base(message)
	{
	}

	public EmException(string message, StringBuffer currentBuffer)
		: base(message)
	{
		CurrentBuffer = currentBuffer;
	}

	public EmException(StringBuffer currentBuffer)
	{
		CurrentBuffer = currentBuffer;
	}

	public override string ToString()
	{
		if ((object)CurrentBuffer != null && !CurrentBuffer.IsEmpty)
		{
			return "Error reported: " + Message + Environment.NewLine + "Current text in buffer: " + CurrentBuffer.ToString();
		}
		return base.ToString();
	}
}
