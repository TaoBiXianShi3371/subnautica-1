using UnityEngine;

namespace DaftAppleGames.SubnauticaPets.Pets;

internal class IdleAction : PetAction
{
	[Header("Action Settings")]
	public float minIdleTime = 3f;

	public float maxIdleTime = 10f;

	public float chanceToPlayAnim = 10f;

	[Header("Debug")]
	[SerializeField]
	private float idleCounter;

	private SimpleMovement _simpleMovement;

	private PetAnimator _petAnimator;

	internal override void Init()
	{
		_simpleMovement = ((Component)this).GetComponent<SimpleMovement>();
		_petAnimator = ((Component)this).GetComponent<PetAnimator>();
	}

	internal override void StartAction()
	{
		idleCounter = Random.Range(minIdleTime, maxIdleTime);
		if (GetRandomBool(chanceToPlayAnim))
		{
			_petAnimator.PlayRandomBodyAnim(playSound: true);
		}
	}

	internal override void EndAction()
	{
	}

	internal override void UpdateAction()
	{
		idleCounter -= Time.deltaTime;
		if (idleCounter < 0f)
		{
			ActionCompleted();
		}
	}
}
