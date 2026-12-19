namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets.Constructor | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Event, Inherited = false, AllowMultiple = false)]
[ExcludeFromCodeCoverage]
internal sealed class RequiresUnsafeAttribute : Attribute
{
}
