using UnityEngine;

namespace Common.Helpers;

public class Indestructible : MonoBehaviour
{
	public void Awake()
	{
		((Component)this).gameObject.AddComponent<SceneCleanerPreserve>();
		Object.DontDestroyOnLoad((Object)(object)((Component)this).gameObject);
		SNLogger.Log("Indestructible component added.");
	}
}
