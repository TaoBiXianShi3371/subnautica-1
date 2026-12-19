using System;

namespace OggVorbisEncoder;

internal class OffsetMemory<T>
{
	private readonly System.Memory<T> _memory;

	public int Offset { get; }

	public T this[int index] => _memory.Span[index];

	public OffsetMemory(in System.Memory<T> memory, int offset)
	{
		_memory = memory;
		Offset = offset;
	}
}
