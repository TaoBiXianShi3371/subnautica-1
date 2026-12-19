using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
namespace System.Runtime.CompilerServices;

[EditorBrowsable(EditorBrowsableState.Never)]
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
[ExcludeFromCodeCoverage]
internal sealed class IsClosedTypeAttribute : Attribute
{
	private Type[] _derivedTypes = Type.EmptyTypes;

	public Type[] DerivedTypes
	{
		get
		{
			return _derivedTypes;
		}
		set
		{
			_derivedTypes = value ?? Type.EmptyTypes;
		}
	}
}
