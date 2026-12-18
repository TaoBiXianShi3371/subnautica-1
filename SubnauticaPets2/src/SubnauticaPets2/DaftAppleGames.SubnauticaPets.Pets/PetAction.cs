using UnityEngine;
using UnityEngine.Events;

namespace DaftAppleGames.SubnauticaPets.Pets;

internal abstract class PetAction : MonoBehaviour
{
	internal UnityEvent OnActionCompleted = new UnityEvent();

	internal abstract void Init();

	internal abstract void UpdateAction();

	internal abstract void StartAction();

	internal abstract void EndAction();

	internal void ActionCompleted()
	{
		OnActionCompleted.Invoke();
	}

	protected bool GetRandomBool(float chance)
	{
		return Random.Range(0f, 1f) * 100f <= chance;
	}
}
