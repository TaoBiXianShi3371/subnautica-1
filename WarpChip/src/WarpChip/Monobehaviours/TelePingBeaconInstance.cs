using UnityEngine;

namespace WarpChip.Monobehaviours;

public class TelePingBeaconInstance : TelePingInstance
{
	private const float colliderExitCooldown = 0.5f;

	private float _timeLastCollider;

	internal bool precursorOutOfWater;

	public override bool TeleportAllowed => _timeLastCollider + colliderExitCooldown <= Time.time;

	public override void Awake()
	{
		base.Awake();
		_pingInstance.SetLabel(Localization.Translate("Teleping Beacon"));
		SphereCollider sphereCollider = Radical.EnsureComponent<SphereCollider>(gameObject);
		sphereCollider.isTrigger = true;
		sphereCollider.radius = 3f;
	}

	public override void Teleport()
	{
		if (Player.main == null)
		{
			return;
		}

		Player.main.OnPlayerPositionCheat();
		Player.main.SetPosition(GetSpawnPosition());
		Player.main.SetPrecursorOutOfWater(precursorOutOfWater);
	}

	public void OnTriggerStay(Collider c)
	{
		if (Player.main == null)
		{
			return;
		}

		if (!c.isTrigger && !c.transform.IsChildOf(Player.main.transform))
		{
			_timeLastCollider = Time.time;
		}
	}

	private Vector3 GetSpawnPosition()
	{
		return transform.position + 0.5f * transform.forward;
	}
}
