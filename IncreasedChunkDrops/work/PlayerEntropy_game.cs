using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerEntropy : MonoBehaviour
{
	[Serializable]
	public class TechEntropy
	{
		public TechType techType;

		public FairRandomizer entropy;
	}

	public List<TechEntropy> randomizers = new List<TechEntropy>();

	public bool CheckChance(TechType techType, float percentChance)
	{
		bool result = false;
		for (int i = 0; i < randomizers.Count; i++)
		{
			if (randomizers[i].techType == techType)
			{
				result = randomizers[i].entropy.CheckChance(percentChance);
			}
		}
		return result;
	}
}
You are not using the latest version of the tool, please update.
Latest version is '11.3.0.10298' (yours is '8.2.0.7535-95108c96')
