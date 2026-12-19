using UnityEngine;

namespace Cyclone;

public class StormEffects : MonoBehaviour
{
	public static StormEffects Instance;

	private void Awake()
	{
		if (Instance != (Object)null)
		{
			Object.Destroy(this);
			return;
		}
		Instance = this;
		Object.DontDestroyOnLoad(((Component)this).gameObject);
	}

	private void OnDestroy()
	{
		if (Instance == (Object)(object)this)
		{
			Instance = null;
		}
	}
}
