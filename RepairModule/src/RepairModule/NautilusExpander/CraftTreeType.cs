namespace NautilusExpander;

public class CraftTreeType
{
	public CraftTree.Type TreeType { get; }

	public string[] StepsToTab { get; }

	public CraftTreeType(CraftTree.Type craftTreeType, string[] stepsToTab)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		TreeType = craftTreeType;
		StepsToTab = stepsToTab;
	}

	public CraftTreeType(CraftTree.Type craftTreeType)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		TreeType = craftTreeType;
		StepsToTab = null;
	}
}
