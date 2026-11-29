using System;

namespace SubnauticaMap;

[Flags]
public enum MapIconFlags : uint
{
	Wreck = 1u,
	HeatArea = 2u,
	PrecursorSurfacePipe = 4u
}
