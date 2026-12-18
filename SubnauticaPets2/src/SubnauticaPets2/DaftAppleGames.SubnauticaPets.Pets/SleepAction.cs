using UnityEngine;

namespace DaftAppleGames.SubnauticaPets.Pets;

internal class SleepAction : PetAction
{
	[SerializeField]
	private float morningWakeUpTime = 0.15f;

	[SerializeField]
	private float eveningFallAsleepTime = 0.85f;

	[SerializeField]
	private float dayNightSleepRandomRange = 0.05f;

	private SimpleMovement _simpleMovement;

	private PetAnimator _petAnimator;

	private float _fallAsleepTime;

	private float _wakeUpTime;

	internal override void Init()
	{
		_simpleMovement = ((Component)this).GetComponent<SimpleMovement>();
		_petAnimator = ((Component)this).GetComponent<PetAnimator>();
		_wakeUpTime = morningWakeUpTime + Random.Range(0f - dayNightSleepRandomRange, dayNightSleepRandomRange);
		_fallAsleepTime = eveningFallAsleepTime + Random.Range(0f - dayNightSleepRandomRange, dayNightSleepRandomRange);
	}

	internal override void StartAction()
	{
		_simpleMovement.Stop();
		_petAnimator.SetSleeping(isSleeping: true);
	}

	internal override void EndAction()
	{
		_petAnimator.SetSleeping(isSleeping: false);
	}

	internal override void UpdateAction()
	{
		if (!ShouldBeSleeping())
		{
			ActionCompleted();
		}
	}

	internal bool ShouldBeSleeping()
	{
		float dayScalar = DayNightUtils.dayScalar;
		if (!(dayScalar > _fallAsleepTime))
		{
			return dayScalar < _wakeUpTime;
		}
		return true;
	}
}
