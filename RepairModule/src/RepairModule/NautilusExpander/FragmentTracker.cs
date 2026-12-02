using System.Collections;
using UnityEngine;
using Object = UnityEngine.Object;

namespace NautilusExpander;

public class FragmentTracker : MonoBehaviour
{
	private PingInstance pingInstance;

	private PrefabIdentifier prefabIdentifier;

	private bool isSignalReady;

	public void Awake()
	{
		pingInstance = Radical.EnsureComponent<PingInstance>(((Component)this).gameObject);
		pingInstance.origin = ((Component)this).transform;
		prefabIdentifier = ((Component)this).gameObject.GetComponent<PrefabIdentifier>();
		if ((Object)(object)prefabIdentifier == (Object)null)
		{
			Object.DestroyImmediate(this);
		}
		isSignalReady = true;
	}

	public void OnDestroy()
	{
		if ((Object)(object)pingInstance != (Object)null)
		{
			PingManager.Unregister(pingInstance);
		}
	}

	public void OnEnable()
	{
		((MonoBehaviour)this).StartCoroutine(EnableSignalAsync());
	}

	private IEnumerator EnableSignalAsync()
	{
		while (!isSignalReady)
		{
			yield return null;
		}
		pingInstance.displayPingInManager = true;
		pingInstance.pingType = (PingType)7;
		pingInstance.visible = true;
		pingInstance.minDist = 5f;
		pingInstance.range = 10f;
		pingInstance.SetType((PingType)7);
		pingInstance.SetLabel(((UniqueIdentifier)prefabIdentifier).ClassId);
		pingInstance.SetColor(2);
	}
}
