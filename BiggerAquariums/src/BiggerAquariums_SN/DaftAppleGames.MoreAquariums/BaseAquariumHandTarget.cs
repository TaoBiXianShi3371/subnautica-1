using UnityEngine;

namespace DaftAppleGames.MoreAquariums;

public class BaseAquariumHandTarget : MonoBehaviour, IHandTarget
{
	private StorageContainer storageContainer;

	private bool hoverLogged;

	internal void Initialize(StorageContainer targetStorageContainer)
	{
		storageContainer = targetStorageContainer;
	}

	public void OnHandHover(GUIHand hand)
	{
		if (!(storageContainer != null))
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("Observatory Aquarium hand target on '" + this.gameObject.name + "' has no storage container.");
			return;
		}
		if (!hoverLogged)
		{
			hoverLogged = true;
		}
		storageContainer.OnHandHover(hand);
	}

	public void OnHandClick(GUIHand hand)
	{
		if (!(storageContainer != null))
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("Cannot open Observatory Aquarium '" + this.gameObject.name + "': storage is missing.");
			return;
		}
		storageContainer.OnHandClick(hand);
	}
}
