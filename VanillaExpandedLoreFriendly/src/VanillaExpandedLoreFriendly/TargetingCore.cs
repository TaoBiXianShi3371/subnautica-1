using UnityEngine;
using Object = UnityEngine.Object;

namespace VanillaExpandedLoreFriendly;

public class TargetingCore : MonoBehaviour
{
	public GameObject visionObject;

	public float visionRadius;

	public Constructable constructable;

	private LiveMixin _target;

	public string[] targetNames = new string[0];

	public Coroutine coroutine_targetSearching;

	public LiveMixin Target
	{
		get
		{
			return _target;
		}
		set
		{
			_target = value;
		}
	}

	private void Awake()
	{
		constructable = this.GetComponent<Constructable>();
	}
}
