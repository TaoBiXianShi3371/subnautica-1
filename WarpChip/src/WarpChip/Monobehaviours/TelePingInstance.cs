using System.Collections.Generic;
using UnityEngine;

namespace WarpChip.Monobehaviours;

public abstract class TelePingInstance : MonoBehaviour
{
	private static readonly List<TelePingInstance> telePings = new List<TelePingInstance>();

	private const float lookAngleDifferenceMax = 0.00025f;

	protected PingInstance _pingInstance;

	internal uGUI_Ping ping;

	public bool IsLookedAt => LookedAt();

	public abstract bool TeleportAllowed { get; }

	public virtual bool ShouldUseCinematicMode => true;

	public virtual void Awake()
	{
		_pingInstance = Radical.EnsureComponent<PingInstance>(gameObject);
	}

	public abstract void Teleport();

	private bool LookedAt()
	{
		Vector3 forward = MainCamera.camera.transform.forward;
		Vector3 position = MainCamera.camera.transform.position;
		Vector3 normalized = (transform.position - position).normalized;
		return Vector3.Dot(forward, normalized) > 0.9848f;
	}

	private float GetLookAngleDifference()
	{
		Vector3 forward = MainCamera.camera.transform.forward;
		Vector3 position = MainCamera.camera.transform.position;
		Vector3 normalized = (transform.position - position).normalized;
		return Vector3.Dot(forward, normalized);
	}

	public virtual void Update()
	{
		if (ping == null)
		{
			return;
		}

		if (TeleportAllowed)
		{
			ping.SetColor(new Color(0f, 1f, 0f));
		}
		else
		{
			ping.SetColor(new Color(1f, 0f, 0f));
		}
	}

	public void OnEnable()
	{
		telePings.Add(this);
	}

	public void OnDisable()
	{
		telePings.Remove(this);
	}

	public static TelePingInstance GetTelePing()
	{
		TelePingInstance result = null;
		float num = 0.9848f;
		float num2 = float.MaxValue;
		foreach (TelePingInstance telePing in telePings)
		{
			if (!telePing.TeleportAllowed)
			{
				continue;
			}

			float lookAngleDifference = telePing.GetLookAngleDifference();
			float num3 = Vector3.SqrMagnitude(telePing.transform.position - MainCamera.camera.transform.position);
			bool flag = Mathf.Abs(lookAngleDifference - num) < lookAngleDifferenceMax;
			if (lookAngleDifference > num)
			{
				num = lookAngleDifference;
				if (!flag)
				{
					result = telePing;
				}
			}

			if (num3 < num2)
			{
				num2 = num3;
				if (flag)
				{
					result = telePing;
				}
			}
		}

		return result;
	}
}
