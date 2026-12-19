using UnityEngine;

namespace Cyclone;

public static class ShelterHelper
{
	private const float CEILING_RAY_LENGTH = 300f;

	private static int _mask = -1;

	private static bool _maskReady;

	private static int _cachedFrame = -1;

	private static float _cachedCeiling = -1f;

	private static readonly RaycastHit[] _hits = new RaycastHit[64];

	private static int GetMask()
	{
		if (_maskReady)
		{
			return _mask;
		}
		_mask = -1;
		int num = LayerMask.NameToLayer("Player");
		int num2 = LayerMask.NameToLayer("Water");
		if (num >= 0)
		{
			_mask &= ~(1 << num);
		}
		if (num2 >= 0)
		{
			_mask &= ~(1 << num2);
		}
		_maskReady = true;
		return _mask;
	}

	public static float GetCeilingDistance()
	{
		if (Player.main == (Object)null)
		{
			return -1f;
		}
		if (_cachedFrame == Time.frameCount)
		{
			return _cachedCeiling;
		}
		_cachedFrame = Time.frameCount;
		Camera main = Camera.main;
		Vector3 val = ((main != (Object)null) ? ((Component)main).transform.position : ((Component)Player.main).transform.position);
		if (val.y < -0.3f)
		{
			_cachedCeiling = -1f;
			return -1f;
		}
		float num = -1f;
		int hitCount = Physics.RaycastNonAlloc(val, Vector3.up, _hits, 300f, GetMask(), (QueryTriggerInteraction)1);
		for (int i = 0; i < hitCount; i++)
		{
			Collider collider = _hits[i].collider;
			if (!(collider == (Object)null) && !(((Component)collider).GetComponentInParent<Player>() != (Object)null) && (num < 0f || _hits[i].distance < num))
			{
				num = _hits[i].distance;
			}
		}
		_cachedCeiling = num;
		return num;
	}

	public static bool IsPlayerSheltered()
	{
		if (Player.main == (Object)null)
		{
			return false;
		}
		if (((Component)Player.main).transform.position.y < -50f)
		{
			return true;
		}
		try
		{
			if (Player.main.currentSub != (Object)null)
			{
				return true;
			}
			if (Player.main.isPiloting)
			{
				return true;
			}
			if (Player.main.currentEscapePod != (Object)null)
			{
				return true;
			}
			if (((Component)Player.main).GetComponentInParent<Vehicle>() != (Object)null)
			{
				return true;
			}
		}
		catch
		{
		}
		return GetCeilingDistance() > 0f;
	}
}
