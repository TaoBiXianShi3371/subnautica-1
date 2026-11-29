using System;

namespace SubnauticaMap;

[Flags]
public enum PingTypeFlags : uint
{
	Lifepod = 1u,
	Seamoth = 2u,
	Cyclops = 4u,
	Exosuit = 8u,
	Rocket = 0x10u,
	Beacon = 0x20u,
	Signal = 0x40u,
	MapRoomCamera = 0x80u,
	Sunbeam = 0x100u
}
