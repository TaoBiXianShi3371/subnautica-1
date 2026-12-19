using System;

namespace NAudio.Codecs;

[Flags]
internal enum G722Flags
{
	None = 0,
	SampleRate8000 = 1,
	Packed = 2
}
