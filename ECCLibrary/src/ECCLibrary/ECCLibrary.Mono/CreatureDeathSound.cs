using UnityEngine;
using Object = UnityEngine.Object;

namespace ECCLibrary.Mono;

/// <summary>
/// This component automatically plays its associated death sound when the creature is killed.
/// </summary>
public class CreatureDeathSound : MonoBehaviour
{
	/// <summary>
	/// The <see cref="T:FMOD_CustomEmitter" /> component that is played when the creature dies.
	/// </summary>
	public FMOD_CustomEmitter deathSoundEmitter;

	private bool _playedSound;

	private void OnKill()
	{
		if (!_playedSound)
		{
			_playedSound = true;
			PlayDeathSound();
		}
	}

	private void PlayDeathSound()
	{
		if ((Object)(object)deathSoundEmitter == (Object)null)
		{
			ECCPlugin.logger.LogError((object)("No emitter assigned to " + (object)this));
		}
		else
		{
			deathSoundEmitter.Play();
		}
	}
}
