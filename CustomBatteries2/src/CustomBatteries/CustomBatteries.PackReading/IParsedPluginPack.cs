using CustomBatteries.API;

namespace CustomBatteries.PackReading;

internal interface IParsedPluginPack : ITextPluginPack, IPluginPack
{
	string PluginPackFolder { get; set; }
}
