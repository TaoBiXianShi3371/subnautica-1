using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
namespace System.Runtime.CompilerServices;

[EditorBrowsable(EditorBrowsableState.Never)]
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface | AttributeTargets.Delegate, Inherited = false)]
[ExcludeFromCodeCoverage]
internal sealed class ExtensionMarkerAttribute : Attribute
{
	public string Name { get; }

	public ExtensionMarkerAttribute(string name)
	{
		Name = name;
	}
}
