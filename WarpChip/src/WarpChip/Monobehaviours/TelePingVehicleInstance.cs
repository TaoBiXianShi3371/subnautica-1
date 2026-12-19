using UnityEngine;
using WarpChip.Items;

namespace WarpChip.Monobehaviours;

public class TelePingVehicleInstance : TelePingInstance
{
	private Vehicle _vehicle;

	private bool _hadModule;

	private Color _lastColor;

	public bool HasModule
	{
		get
		{
			if (_vehicle != null && _vehicle.modules != null)
			{
				return _vehicle.modules.GetCount(TelePingVehicleModule.techType) > 0;
			}

			return false;
		}
	}

	public override bool TeleportAllowed
	{
		get
		{
			if (HasModule && _vehicle.IsPowered())
			{
				return !_vehicle.docked;
			}

			return false;
		}
	}

	public override bool ShouldUseCinematicMode => false;

	public override void Teleport()
	{
		if (_vehicle != null && Player.main != null)
		{
			_vehicle.OnHandClick(Player.main.guiHand);
		}
	}

	public override void Awake()
	{
		base.Awake();
		_vehicle = GetComponent<Vehicle>();
	}

	public override void Update()
	{
		bool hasModule = HasModule;
		if (hasModule != _hadModule)
		{
			if (ping != null)
			{
				if (hasModule)
				{
					_lastColor = GameAccess.PingIconColor(ping);
				}
				else
				{
					ping.SetColor(_lastColor);
				}
			}

			_hadModule = hasModule;
		}

		if (hasModule)
		{
			base.Update();
		}
	}
}
