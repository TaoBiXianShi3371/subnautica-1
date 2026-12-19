using System;
using System.IO;

namespace SubstreamSharp;

internal class Substream : Stream
{
	private readonly Stream stream = null;

	private readonly long offset = 0L;

	private readonly long length = 0L;

	private long position = 0L;

	public override long Length => length;

	public override bool CanRead => stream.CanRead;

	public override bool CanSeek => stream.CanSeek;

	public override bool CanWrite => stream.CanWrite;

	public override bool CanTimeout => stream.CanTimeout;

	public override int ReadTimeout
	{
		get
		{
			return stream.ReadTimeout;
		}
		set
		{
			throw new NotSupportedException("Cannot set the read timeout of a substream.");
		}
	}

	public override int WriteTimeout
	{
		get
		{
			return stream.WriteTimeout;
		}
		set
		{
			throw new NotSupportedException("Cannot set the write timeout of a substream.");
		}
	}

	public override long Position
	{
		get
		{
			return position;
		}
		set
		{
			if (value < 0)
			{
				throw new ArgumentOutOfRangeException("Position cannot be less than zero.");
			}
			if (value > length)
			{
				throw new ArgumentOutOfRangeException("Position cannot be greater than the length.");
			}
			stream.Position = offset + (position = value);
		}
	}

	public Substream(Stream stream, long offset, long length)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		if (!stream.CanSeek)
		{
			throw new NotSupportedException("Stream does not support seeking.");
		}
		this.stream = stream;
		if (offset < 0)
		{
			throw new ArgumentOutOfRangeException("offset", "Offset cannot be less than zero.");
		}
		if (length < 0)
		{
			throw new ArgumentOutOfRangeException("length", "Length cannot be less than zero.");
		}
		this.offset = offset;
		this.length = length;
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		if (!stream.CanRead)
		{
			throw new NotSupportedException("Underlying stream does not support reading.");
		}
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("count", "Count cannot be less than zero.");
		}
		stream.Seek(this.offset + position, SeekOrigin.Begin);
		stream.Read(buffer, offset, count = Convert.ToInt32(Math.Min(count, length - position)));
		position += count;
		return count;
	}

	public override void Write(byte[] buffer, int offset, int count)
	{
		if (!stream.CanWrite)
		{
			throw new NotSupportedException("Underlying stream does not support writing.");
		}
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("count", "Count cannot be less than zero.");
		}
		stream.Seek(this.offset + position, SeekOrigin.Begin);
		stream.Write(buffer, offset, count = Convert.ToInt32(Math.Min(count, length - position)));
		position += count;
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		switch (origin)
		{
		case SeekOrigin.Begin:
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset", "Offset cannot be less than zero when seeking from the beginning.");
			}
			if (offset > length)
			{
				throw new ArgumentOutOfRangeException("offset", "Offset cannot be greater than the length of the substream.");
			}
			stream.Seek(this.offset + (position = offset), SeekOrigin.Begin);
			break;
		case SeekOrigin.End:
			if (offset > 0)
			{
				throw new ArgumentOutOfRangeException("offset", "Offset cannot be greater than zero when seeking from the end.");
			}
			if (offset < -length)
			{
				throw new ArgumentOutOfRangeException("offset", "Offset cannot be less than the length of the substream.");
			}
			stream.Seek(position = length + offset, SeekOrigin.End);
			break;
		case SeekOrigin.Current:
			if (position + offset < 0)
			{
				throw new NotSupportedException("Attempted to seek before the start of the substream.");
			}
			if (position + offset > length)
			{
				throw new NotSupportedException("Attempted to seek beyond the end of the substream.");
			}
			stream.Seek(position += offset, SeekOrigin.Current);
			break;
		}
		return position;
	}

	public override void SetLength(long value)
	{
		throw new NotSupportedException("Cannot set the length of a fixed substream.");
	}

	public override void Flush()
	{
		stream.Flush();
	}
}
