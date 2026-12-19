namespace ComponentPortFramework;

public class PrefabComponentSerializerSettings
{
	public bool EnableCreatureFixes { get; init; }

	public bool EnableAllComponents { get; init; } = true;


	public bool SkipFmodComponents { get; init; } = true;


	public int RecursionDepthLimit { get; init; } = 100;


	public bool TryPreventCrashes { get; init; } = true;

}
