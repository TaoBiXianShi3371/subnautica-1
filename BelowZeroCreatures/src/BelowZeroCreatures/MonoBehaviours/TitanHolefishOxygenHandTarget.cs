using UnityEngine;

namespace BelowZeroCreatures.MonoBehaviours;

public class TitanHolefishOxygenHandTarget : HandTarget, IHandTarget
{
	public LiveMixin liveMixin;

	public float capacity = 15f;

	public float useDelay = 20f;

	public FMODAsset sound;

	private float _timeCanUseAgain;

	public void OnHandHover(GUIHand hand)
	{
		if (hand.IsFreeToInteract() && CanInteract())
		{
			HandReticle main = HandReticle.main;
			main.SetText(HandReticle.TextType.Hand, "TitanHolefishOxygenUse", true, GameInput.Button.LeftHand);
			main.SetIcon(HandReticle.IconType.Hand, 1f);
		}
	}

	public void OnHandClick(GUIHand hand)
	{
		if (hand.IsFreeToInteract() && CanInteract())
		{
			Player player = hand.player;
			OxygenManager oxygenMgr = player.oxygenMgr;
			float num = Mathf.Min(capacity, oxygenMgr.GetOxygenCapacity() - oxygenMgr.GetOxygenAvailable());
			if (num > 0f)
			{
				_timeCanUseAgain = Time.time + useDelay;
				oxygenMgr.AddOxygen(num);
				Utils.PlayFMODAsset(sound, ((Component)player).transform.position, 20f);
			}
		}
	}

	private bool CanInteract()
	{
		return liveMixin.IsAlive() && Time.time > _timeCanUseAgain;
	}
}
