using UnityEngine;
using Object = UnityEngine.Object;

namespace NautilusExpander;

public class TabNode
{
	public readonly CraftTree.Type craftTree;

	public readonly string uniqueName;

	public readonly string displayName;

	public readonly Sprite sprite;

	public TabNode(CraftTree.Type craftTree, string uniqueName, string displayName, Sprite sprite)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		this.craftTree = craftTree;
		this.uniqueName = uniqueName;
		this.displayName = displayName;
		this.sprite = sprite;
	}
}
