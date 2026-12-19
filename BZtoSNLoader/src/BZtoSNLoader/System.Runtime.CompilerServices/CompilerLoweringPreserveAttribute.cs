using System.Diagnostics.CodeAnalysis;
namespace System.Runtime.CompilerServices;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
[ExcludeFromCodeCoverage]
internal sealed class CompilerLoweringPreserveAttribute : Attribute
{
}
