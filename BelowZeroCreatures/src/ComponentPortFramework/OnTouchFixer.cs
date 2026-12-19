using UnityEngine;
using UnityEngine.Events;

namespace ComponentPortFramework;

public class OnTouchFixer : MonoBehaviour
{
	public OnTouch onTouch;

	public MeleeAttack melee;

	private void OnEnable()
	{
		OnTouch.OnTouchEvent obj = onTouch.onTouch;
		MeleeAttack obj2 = melee;
		((UnityEvent<Collider>)(object)obj).AddListener((UnityAction<Collider>)obj2.OnTouch);
	}

	private void OnDisable()
	{
		OnTouch.OnTouchEvent obj = onTouch.onTouch;
		MeleeAttack obj2 = melee;
		((UnityEvent<Collider>)(object)obj).RemoveListener((UnityAction<Collider>)obj2.OnTouch);
	}
}
