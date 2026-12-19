using System;
using System.IO;

namespace FModBankParser;

internal class Fsb5DecryptingStream : Stream
{
	private readonly Stream BaseStream;

	private readonly byte[] Key;

	private readonly byte[] ReverseBitsTable;

	public override bool CanRead => BaseStream.CanRead;

	public override bool CanSeek => BaseStream.CanSeek;

	public override bool CanWrite => false;

	public override long Length => BaseStream.Length;

	public override long Position
	{
		get
		{
			return BaseStream.Position;
		}
		set
		{
			BaseStream.Position = value;
		}
	}

	public Fsb5DecryptingStream(Stream baseStream, byte[] key, byte[] reverseTable)
	{
		BaseStream = baseStream;
		Key = key;
		ReverseBitsTable = reverseTable;
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		long position = BaseStream.Position;
		int num = BaseStream.Read(buffer, offset, count);
		for (int i = 0; i < num; i++)
		{
			buffer[offset + i] = (byte)(ReverseBitsTable[buffer[offset + i]] ^ Key[(position + i) % Key.Length]);
		}
		return num;
	}

	public override void Flush()
	{
		BaseStream.Flush();
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		return BaseStream.Seek(offset, origin);
	}

	public override void SetLength(long value)
	{
		throw new NotSupportedException();
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		throw new NotSupportedException();
	}
}
