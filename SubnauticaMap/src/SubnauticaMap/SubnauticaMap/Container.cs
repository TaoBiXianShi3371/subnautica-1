using UnityEngine;
using Object = UnityEngine.Object;

namespace SubnauticaMap;

public class Container : MonoBehaviour
{
	public Controller controller;

	public static bool IsDirty { get; set; }

	private void OnEnable()
	{
		IsDirty = true;
	}

	private void Update()
	{
		if (IsDirty && (((Object)(object)controller) != null))
		{
			IsDirty = false;
			controller.UpdateOnVisible();
		}
	}
}
