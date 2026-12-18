using UnityEngine;
using UnityEngine.Events;

namespace DaftAppleGames.SubnauticaPets.Pets;

internal class PetStateController : MonoBehaviour
{
	[SerializeField]
	private PetState currState;

	private PetAction _currentAction;

	private WanderAction _wanderAction;

	private IdleAction _idleAction;

	private MoveToAction _moveToAction;

	private KilledAction _killedAction;

	private SleepAction _sleepAction;

	private void Awake()
	{
		_wanderAction = ((Component)this).GetComponent<WanderAction>();
		_idleAction = ((Component)this).GetComponent<IdleAction>();
		_moveToAction = ((Component)this).GetComponent<MoveToAction>();
		_killedAction = ((Component)this).GetComponent<KilledAction>();
		_sleepAction = ((Component)this).GetComponent<SleepAction>();
	}

	private void Start()
	{
		_idleAction.Init();
		_wanderAction.Init();
		_moveToAction.Init();
		_killedAction.Init();
		_sleepAction.Init();
		_wanderAction.OnActionCompleted.AddListener(new UnityAction(WanderActionComplete));
		_idleAction.OnActionCompleted.AddListener(new UnityAction(IdleActionComplete));
		_moveToAction.OnActionCompleted.AddListener(new UnityAction(MoveToActionComplete));
		_killedAction.OnActionCompleted.AddListener(new UnityAction(KilledActionComplete));
		_sleepAction.OnActionCompleted.AddListener(new UnityAction(SleepActionComplete));
		SetNewState(PetState.Idle);
	}

	internal void SetNewState(PetState newState)
	{
		if (currState != PetState.Dead)
		{
			currState = newState;
			switch (newState)
			{
			case PetState.Idle:
				SetNewAction(_idleAction);
				break;
			case PetState.Sleeping:
				SetNewAction(_sleepAction);
				break;
			case PetState.Wandering:
				SetNewAction(_wanderAction);
				break;
			case PetState.MovingTo:
				SetNewAction(_moveToAction);
				break;
			case PetState.Dead:
				SetNewAction(_killedAction);
				break;
			}
		}
	}

	internal void MoveToPosition(Vector3 position)
	{
		_moveToAction.movePosition = position;
		SetNewState(PetState.MovingTo);
	}

	internal void Kill()
	{
		SetNewState(PetState.Dead);
	}

	private void WanderActionComplete()
	{
		SetNewState(PetState.Idle);
	}

	private void IdleActionComplete()
	{
		SetNewState(PetState.Wandering);
	}

	private void MoveToActionComplete()
	{
		SetNewState(PetState.Idle);
	}

	private void KilledActionComplete()
	{
		_currentAction = null;
	}

	private void SleepActionComplete()
	{
		SetNewState(PetState.Idle);
	}

	private void SetNewAction(PetAction newAction)
	{
		_currentAction?.EndAction();
		_currentAction = newAction;
		_currentAction.StartAction();
	}

	private void Update()
	{
		CheckForForcedState();
		if ((_currentAction) != null)
		{
			_currentAction.UpdateAction();
		}
	}

	private void CheckForForcedState()
	{
		if (currState != PetState.Sleeping && _sleepAction.ShouldBeSleeping())
		{
			SetNewState(PetState.Sleeping);
		}
	}
}
