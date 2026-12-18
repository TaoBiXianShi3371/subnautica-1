using System.Collections.Generic;

namespace NautilusExpander;

public class CrafTreeTypesData
{
	public List<CraftTreeType> TreeTypes;

	public CrafTreeTypesData()
	{
	}

	public CrafTreeTypesData(List<CraftTreeType> treeTypes)
	{
		TreeTypes = treeTypes;
	}
}
