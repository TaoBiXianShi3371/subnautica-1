using System.Reflection;
using System.Runtime.CompilerServices;

namespace CustomBatteries.API;

public class CbPowerCell : CbItem
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	public void Patch()
	{
		string name = Assembly.GetCallingAssembly().GetName().Name;
		Patch(ItemTypes.PowerCell, name);
	}
}
