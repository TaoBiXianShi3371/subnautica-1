using System.Collections.Generic;
using UnityEngine;

namespace DaftAppleGames.MoreAquariums;

public class FishManager : MonoBehaviour
{
	[SerializeField]
	private FishSettings fishSettings;

	[SerializeField]
	private List<Collider> movementColliders;

	[SerializeField]
	private List<Collider> exclusionColliders;

	[SerializeField]
	private List<AquariumFishExt> fishList = new List<AquariumFishExt>();

	private int cullingFrameOffset;

	private int cullingFrameInterval = 1;

	private bool _isCulled;

	internal List<AquariumFishExt> FishList => fishList;

	private void Awake()
	{
		UpdateCullingFrameOffset();
	}

	internal void SetFishSettings(FishSettings newFishSettings)
	{
		fishSettings = newFishSettings;
		cullingFrameInterval = ((!(fishSettings != null)) ? 1 : Mathf.Max(1, fishSettings.cullingFrameInterval));
		UpdateCullingFrameOffset();
	}

	private void UpdateCullingFrameOffset()
	{
		cullingFrameOffset = (this.GetInstanceID() & 0x7FFFFFFF) % cullingFrameInterval;
	}

	internal void SetMovementColliders(List<Collider> newMovementColliders)
	{
		movementColliders = newMovementColliders;
	}

	internal void SetExclusionColliders(List<Collider> newExclusionColliders)
	{
		exclusionColliders = newExclusionColliders;
	}

	internal void AddFish(object fishTrack)
	{
		GameObject track = AquariumAccess.GetTrack(fishTrack);
		if (track == null || track.transform.parent == null)
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("Cannot add custom fish movement because the fish track is invalid.");
			return;
		}
		GameObject gameObject = track.transform.parent.gameObject;
		AquariumFishExt aquariumFishExt = gameObject.GetComponent<AquariumFishExt>();
		if (!(aquariumFishExt != null))
		{
			aquariumFishExt = gameObject.AddComponent<AquariumFishExt>();
			aquariumFishExt.Initialize(this, fishSettings, movementColliders, exclusionColliders);
			fishList.Add(aquariumFishExt);
		}
		else if (!fishList.Contains(aquariumFishExt))
		{
			aquariumFishExt.Initialize(this, fishSettings, movementColliders, exclusionColliders);
			fishList.Add(aquariumFishExt);
		}
		aquariumFishExt.ActivateMovement();
		if (_isCulled)
		{
			gameObject.SetActive(false);
		}
	}

	internal void RemoveFish(object fishTrack)
	{
		GameObject track = AquariumAccess.GetTrack(fishTrack);
		if (track != null && track.transform.parent != null)
		{
			AquariumFishExt component = track.transform.parent.GetComponent<AquariumFishExt>();
			if ((component != null))
			{
				component.DeactivateMovement();
			}
		}
	}

	private void Update()
	{
		if ((fishSettings != null) && fishSettings.culling && (Player.main != null) && (Time.frameCount + cullingFrameOffset) % cullingFrameInterval == 0)
		{
			float num = Vector3.Distance(this.transform.position, Player.main.transform.position);
			if (num < fishSettings.cullingDistanceFromPlayer && _isCulled)
			{
				_isCulled = false;
				SetFishActiveState(state: true);
			}
			if (num >= fishSettings.cullingDistanceFromPlayer && !_isCulled)
			{
				_isCulled = true;
				SetFishActiveState(state: false);
			}
		}
	}

	private void SetFishActiveState(bool state)
	{
		foreach (AquariumFishExt fish in fishList)
		{
			if ((fish != null))
			{
				fish.gameObject.SetActive(state);
			}
		}
	}
}
