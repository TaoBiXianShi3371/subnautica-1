using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ShadowStalkerLeviathanMod;

public class ShadowStalkerScannerTracker : MonoBehaviour
{
	private string trackedId;

	private bool isRegistered;

	private bool hasStarted;

	private float nextUpdateTime;

	private ShadowStalkerAI ai;

	private LiveMixin liveMixin;

	private const float PositionUpdateInterval = 0.25f;

	private void Awake()
	{
		ai = ((Component)this).GetComponent<ShadowStalkerAI>();
		liveMixin = ((Component)this).GetComponent<LiveMixin>();
	}

	private void OnEnable()
	{
		if (hasStarted)
		{
			TryRegisterOrUpdate(forceImmediate: true);
		}
	}

	private void Start()
	{
		hasStarted = true;
		if ((Object)(object)ai == (Object)null)
		{
			ai = ((Component)this).GetComponent<ShadowStalkerAI>();
		}
		if ((Object)(object)liveMixin == (Object)null)
		{
			liveMixin = ((Component)this).GetComponent<LiveMixin>();
		}
		TryRegisterOrUpdate(forceImmediate: true);
	}

	private void Update()
	{
		if (!(Time.time < nextUpdateTime))
		{
			nextUpdateTime = Time.time + 0.25f;
			if (!IsAliveAndTrackable())
			{
				UnregisterFromScanner();
			}
			else
			{
				TryRegisterOrUpdate(forceImmediate: false);
			}
		}
	}

	private bool IsAliveAndTrackable()
	{
		if ((int)ShadowStalkerPrefab.TechType == 0)
		{
			return false;
		}
		if ((Object)(object)ai != (Object)null && ai.currentState == ShadowStalkerAI.AIState.DeadSinking)
		{
			return false;
		}
		if ((Object)(object)liveMixin != (Object)null && !liveMixin.IsAlive())
		{
			return false;
		}
		return true;
	}

	private string EnsureUniqueId()
	{
		if (!string.IsNullOrEmpty(trackedId))
		{
			return trackedId;
		}
		PrefabIdentifier component = ((Component)this).GetComponent<PrefabIdentifier>();
		if ((Object)(object)component != (Object)null && !string.IsNullOrEmpty(((UniqueIdentifier)component).Id))
		{
			trackedId = ((UniqueIdentifier)component).Id;
		}
		else
		{
			trackedId = "ShadowStalker_" + Guid.NewGuid().ToString("N");
		}
		return trackedId;
	}

	private void TryRegisterOrUpdate(bool forceImmediate)
	{
		if (!IsAliveAndTrackable())
		{
			return;
		}
		string text = EnsureUniqueId();
		if (!string.IsNullOrEmpty(text))
		{
			ResourceTrackerDatabase.Register(text, ((Component)this).transform.position, ShadowStalkerPrefab.TechType);
			if (!isRegistered || forceImmediate)
			{
				isRegistered = true;
			}
		}
	}

	public void UnregisterFromScanner()
	{
		if (isRegistered && !string.IsNullOrEmpty(trackedId))
		{
			isRegistered = false;
			if ((int)ShadowStalkerPrefab.TechType != 0)
			{
				ResourceTrackerDatabase.Unregister(trackedId, ShadowStalkerPrefab.TechType);
			}
		}
	}

	public void OnKill()
	{
		UnregisterFromScanner();
	}

	private void OnDisable()
	{
		UnregisterFromScanner();
	}

	private void OnDestroy()
	{
		UnregisterFromScanner();
	}
}
