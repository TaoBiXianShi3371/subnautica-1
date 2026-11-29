using System.Collections.Generic;

namespace ResourceMonitor.Components;

public class TrackedResource
{
	public TechType TechType { get; set; }

	public int Amount { get; set; }

	public HashSet<StorageContainer> Containers { get; set; }
}
