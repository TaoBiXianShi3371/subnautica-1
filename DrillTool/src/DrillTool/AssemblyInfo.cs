using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[assembly: AssemblyTitle("DrillTool")]
[assembly: AssemblyDescription("Subnautica BepInEx/Nautilus plugin - handheld drill tool")]
[assembly: AssemblyConfiguration("")]
[assembly: AssemblyCompany("cammin")]
[assembly: AssemblyProduct("Drill Tool")]
[assembly: AssemblyCopyright("Copyright © cammin")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyCulture("")]
[assembly: ComVisible(false)]
[assembly: AssemblyFileVersion("1.2.4.0")]
[assembly: AssemblyVersion("1.2.4.0")]
[assembly: IgnoresAccessChecksTo("DeathrunRemade")]

namespace System.Runtime.CompilerServices
{
    [System.AttributeUsage(System.AttributeTargets.Assembly, AllowMultiple = true)]
    internal sealed class IgnoresAccessChecksToAttribute : System.Attribute
    {
        public IgnoresAccessChecksToAttribute(string assemblyName)
        {
            AssemblyName = assemblyName;
        }

        public string AssemblyName { get; }
    }
}
