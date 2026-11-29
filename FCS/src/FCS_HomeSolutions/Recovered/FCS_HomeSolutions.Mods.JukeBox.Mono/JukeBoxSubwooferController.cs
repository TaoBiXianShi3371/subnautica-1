using FCS_AlterraHub.Helpers;
using FCS_AlterraHub.Mono;
using UnityEngine;

namespace FCS_HomeSolutions.Mods.JukeBox.Mono;

internal class JukeBoxSubwooferController : JukeBoxSpeakerController, IHandTarget
{
	public override void Awake()
	{
		FcsLegacy.Set(this, "BypassAudioVolumeSync", true);
		FcsLegacy.Set(this, "GetVolumeFromSave", true);
		((FcsDevice)this).Awake();
	}

	internal void CheckIfMuting()
	{
		if (!FcsLegacy.Get(this, "_mutedByHand"))
		{
			// base.CheckIfMuting() is not reachable via reflection
		}
	}

	public void OnHandClick(GUIHand hand)
	{
		if (FcsLegacy.Get(this, "_audio").mute)
		{
			FcsLegacy.Invoke(this, "UnMute");
		}
		else
		{
			FcsLegacy.Invoke(this, "Mute");
		}
		FcsLegacy.Set(this, "_mutedByHand", FcsLegacy.Get(this, "_audio").mute);
	}

	public override void OnHandHover(GUIHand hand)
	{
		if (!((FcsDevice)this).IsInitialized || !((FcsDevice)this).IsConstructed)
		{
			return;
		}
		((FcsDevice)this).OnHandHover(hand);
		string text = FcsLocalization.Localize(FcsLegacy.Get(this, "_audio").mute ? "Unmute" : "Mute");
		StringHelpers.HandHoverPDAHelperEx(new string[2]
		{
			FcsLocalization.LocalizeFormat("Volume Level: {0}%", Mathf.RoundToInt(FcsLegacy.Get(this, "_audio").volume * 100f)),
			FcsLocalization.LocalizeFormat("Click: {0}", text)
		}, ((FcsDevice)this).GetTechType(), HandReticle.IconType.Hand, 0f);
		if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
		{
			if (Input.GetKeyDown(KeyCode.UpArrow))
			{
				ChangeVolume(0.1f);
			}
			if (Input.GetKeyDown(KeyCode.DownArrow))
			{
				ChangeVolume(0.1f, increase: false);
			}
		}
		else
		{
			if (Input.GetKeyDown(KeyCode.UpArrow))
			{
				ChangeVolume(0.01f);
			}
			if (Input.GetKeyDown(KeyCode.DownArrow))
			{
				ChangeVolume(0.01f, increase: false);
			}
		}
	}

	private void ChangeVolume(float amount, bool increase = true)
	{
		float value = ((!increase) ? (FcsLegacy.Get(this, "_audio").volume - amount) : (FcsLegacy.Get(this, "_audio").volume + amount));
		FcsLegacy.Get(this, "_audio").volume = Mathf.Clamp(value, 0f, 1f);
	}
}
