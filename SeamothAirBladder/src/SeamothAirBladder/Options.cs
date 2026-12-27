using Nautilus.Json;
using Nautilus.Options.Attributes;

namespace SeamothAirBladder;

[Menu("海蛾号气囊")]
public class Options : ConfigFile
{
	[Slider("浮力", Tooltip = "调整海蛾号气囊激活时施加的向上力。数值越高，上浮速度越快。", DefaultValue = 3500f, Min = 2000f, Max = 5000f, Step = 10f)]
	public float BuoyancyForce = 3500f;
}
