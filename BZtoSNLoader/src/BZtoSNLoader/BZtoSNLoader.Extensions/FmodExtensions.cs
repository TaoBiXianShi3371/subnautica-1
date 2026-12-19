using System;
using System.Runtime.InteropServices;

namespace BZtoSNLoader.Extensions;

public static class FmodExtensions
{
	public unsafe static FMOD.RESULT createSound(this FMOD.System system, ReadOnlyMemory<byte> data, FMOD.MODE mode, ref FMOD.CREATESOUNDEXINFO exinfo, out FMOD.Sound sound)
	{
		if (((Enum)mode).HasFlag((Enum)(object)(FMOD.MODE)268435456))
		{
			sound = default(FMOD.Sound);
			return (FMOD.RESULT)39;
		}
		fixed (byte* value = &MemoryMarshal.GetReference(data.Span))
		{
			return system.createSound(new IntPtr(value), mode, ref exinfo, out sound);
		}
	}
}
