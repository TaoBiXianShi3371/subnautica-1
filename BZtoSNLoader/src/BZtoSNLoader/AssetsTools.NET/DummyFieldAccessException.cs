using System;

namespace AssetsTools.NET;

internal class DummyFieldAccessException : Exception
{
	public DummyFieldAccessException(string message)
		: base(message)
	{
	}
}
