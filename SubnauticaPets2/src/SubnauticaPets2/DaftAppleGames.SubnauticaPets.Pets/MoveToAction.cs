using UnityEngine;
using UnityEngine.Events;

namespace DaftAppleGames.SubnauticaPets.Pets;

internal class MoveToAction : PetAction
{
	[Header("Action Settings")]
	public Vector3 movePosition;

	private SimpleMovement _simpleMovement;

	internal override void Init()
	{
		_simpleMovement = ((Component)this).GetComponent<SimpleMovement>();
	}

	internal override void StartAction()
	{
		_simpleMovement.onArrived.AddListener(new UnityAction(ArrivedAtTarget));
		((UnityEvent<Vector3>)_simpleMovement.OnHitObstacle).AddListener((UnityAction<Vector3>)HitObstacle);
		_simpleMovement.MoveToNewTarget(movePosition);
	}

	internal override void EndAction()
	{
		_simpleMovement.onArrived.RemoveListener(new UnityAction(ArrivedAtTarget));
		((UnityEvent<Vector3>)_simpleMovement.OnHitObstacle).RemoveListener((UnityAction<Vector3>)HitObstacle);
	}

	private void ArrivedAtTarget()
	{
		ActionCompleted();
	}

	private void HitObstacle(Vector3 hit)
	{
		ActionCompleted();
	}

	internal override void UpdateAction()
	{
	}
}
