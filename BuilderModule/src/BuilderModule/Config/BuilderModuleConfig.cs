using Nautilus.Json;
using Nautilus.Options.Attributes;

namespace BuilderModule.Config;

[Menu("Builder Module")]
public class BuilderModuleConfig : ConfigFile
{
	[Slider(Label = "Energy per second", Min = 0f, Max = 50f, Step = 1f, DefaultValue = 3f, Tooltip = "How much energy will be consumed per second")]
	public float EnergyPerSecond = 3f;
}
