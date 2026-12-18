using System.Collections.Generic;
using BepInEx.Configuration;
using UnityEngine;

namespace VanillaExpandedLoreFriendly;

/// <summary>
/// Advanced tunables. Upstream read and wrote a config.json in the plugin folder; those values
/// now live in the BepInEx config (BepInEx/config/VanillaExpandedLoreFriendly.cfg) and are read
/// once at startup. The four player-facing options stay in InGameConfig (Mods page).
/// </summary>
public class Config
{
	private const string SectionKeys = "Keys";
	private const string SectionTurrets = "Turrets";
	private const string SectionDrilling = "Drilling Station";
	private const string SectionPortable = "Portable Power Station";
	private const string SectionPools = "Object Pools";
	private const string SectionTeleporter = "Teleporter";
	private const string SectionAmmo = "Ammunition Supplier";
	private const string SectionResources = "Resources";

	public string key_save = "F2";

	public string key_turretConfig = "T";

	public string key_onlineHUD = "O";

	public bool infiniteTurretAmmo = false;

	public bool turretConsumesPower = true;

	public float turretConsumePowerAmount = 0.2f;

	public float turretPowerSearchRadius = 250f;

	public float drillStationPowerSearchRadius = 250f;

	public bool drillStationConsumesPower = true;

	public float drillStationConsumePowerAmount = 1f;

	public float portablePowerStation_powerGenDelay = 1f;

	public float portablePowerStation_powerGenUnits = 10f;

	public int poolSize_fxMuzzleSmoke = 40;

	public int poolSize_fxPlasmaHit = 18;

	public int poolSize_bullet_blastermk1 = 100;

	public int poolSize_bullet_plasma = 100;

	public int poolSize_bullet_torpedo = 100;

	public float teleporterPowerCost = 15f;

	public float ammunitionSupplierRange = 250f;

	public int ammunitionSupplierRefillAmount = 2;

	public Vector2Int resourcesDepositSizeMinMax = new Vector2Int(250, 3000);

	public Dictionary<TechType, ResourceInfo> resourcesInfo = new Dictionary<TechType, ResourceInfo>
	{
		{
			(TechType)7,
			new ResourceInfo
			{
				drillDropDuration = 60f
			}
		},
		{
			(TechType)21,
			new ResourceInfo
			{
				drillDropDuration = 60f
			}
		},
		{
			(TechType)68,
			new ResourceInfo
			{
				drillDropDuration = 120f
			}
		},
		{
			(TechType)8,
			new ResourceInfo
			{
				drillDropDuration = 120f
			}
		},
		{
			(TechType)40,
			new ResourceInfo
			{
				drillDropDuration = 120f
			}
		},
		{
			(TechType)54,
			new ResourceInfo
			{
				drillDropDuration = 120f
			}
		},
		{
			(TechType)69,
			new ResourceInfo
			{
				drillDropDuration = 120f
			}
		},
		{
			(TechType)1,
			new ResourceInfo
			{
				drillDropDuration = 60f
			}
		},
		{
			(TechType)9,
			new ResourceInfo
			{
				drillDropDuration = 30f
			}
		},
		{
			(TechType)28,
			new ResourceInfo
			{
				drillDropDuration = 60f
			}
		},
		{
			(TechType)16,
			new ResourceInfo
			{
				drillDropDuration = 60f
			}
		},
		{
			(TechType)63,
			new ResourceInfo
			{
				drillDropDuration = 120f
			}
		},
		{
			(TechType)66,
			new ResourceInfo
			{
				drillDropDuration = 120f
			}
		},
		{
			(TechType)52,
			new ResourceInfo
			{
				drillDropDuration = 120f
			}
		},
		{
			(TechType)36,
			new ResourceInfo
			{
				drillDropDuration = 120f
			}
		},
		{
			(TechType)23,
			new ResourceInfo
			{
				drillDropDuration = 60f
			}
		}
	};

	public void Bind(ConfigFile file)
	{
		if (file == null)
		{
			return;
		}

		key_save = file.Bind(SectionKeys, "SaveKey", key_save,
			"KeyCode name used to save the game (default F2).").Value;
		key_turretConfig = file.Bind(SectionKeys, "TurretConfigKey", key_turretConfig,
			"KeyCode name used to open the turret configuration panel (default T).").Value;
		key_onlineHUD = file.Bind(SectionKeys, "OnlineHudKey", key_onlineHUD,
			"KeyCode name used to open the mod info panel (default O).").Value;

		infiniteTurretAmmo = file.Bind(SectionTurrets, "InfiniteTurretAmmo", infiniteTurretAmmo,
			"When enabled, turrets never consume ammunition.").Value;
		turretConsumesPower = file.Bind(SectionTurrets, "TurretConsumesPower", turretConsumesPower,
			"When enabled, powered turrets consume energy while active.").Value;
		turretConsumePowerAmount = file.Bind(SectionTurrets, "TurretConsumePowerAmount", turretConsumePowerAmount,
			new ConfigDescription("Energy consumed by a turret every second.", new AcceptableValueRange<float>(0f, 100f))).Value;
		turretPowerSearchRadius = file.Bind(SectionTurrets, "TurretPowerSearchRadius", turretPowerSearchRadius,
			new ConfigDescription("Radius (m) used to find a nearby base power relay for a turret.", new AcceptableValueRange<float>(0f, 1000f))).Value;

		drillStationConsumesPower = file.Bind(SectionDrilling, "DrillStationConsumesPower", drillStationConsumesPower,
			"When enabled, drilling stations consume energy while powered.").Value;
		drillStationConsumePowerAmount = file.Bind(SectionDrilling, "DrillStationConsumePowerAmount", drillStationConsumePowerAmount,
			new ConfigDescription("Energy consumed by a drilling station every second.", new AcceptableValueRange<float>(0f, 100f))).Value;
		drillStationPowerSearchRadius = file.Bind(SectionDrilling, "DrillStationPowerSearchRadius", drillStationPowerSearchRadius,
			new ConfigDescription("Radius (m) used to find a nearby base power relay for a drilling station.", new AcceptableValueRange<float>(0f, 1000f))).Value;

		portablePowerStation_powerGenDelay = file.Bind(SectionPortable, "PowerGenDelay", portablePowerStation_powerGenDelay,
			new ConfigDescription("Seconds between portable power station generation ticks.", new AcceptableValueRange<float>(0.1f, 60f))).Value;
		portablePowerStation_powerGenUnits = file.Bind(SectionPortable, "PowerGenUnits", portablePowerStation_powerGenUnits,
			new ConfigDescription("Power generated per tick from each inserted power cell.", new AcceptableValueRange<float>(0f, 1000f))).Value;

		poolSize_fxMuzzleSmoke = file.Bind(SectionPools, "PoolSizeFxMuzzleSmoke", poolSize_fxMuzzleSmoke,
			new ConfigDescription("Pool size for muzzle smoke effects.", new AcceptableValueRange<int>(1, 1000))).Value;
		poolSize_fxPlasmaHit = file.Bind(SectionPools, "PoolSizeFxPlasmaHit", poolSize_fxPlasmaHit,
			new ConfigDescription("Pool size for plasma hit effects.", new AcceptableValueRange<int>(1, 1000))).Value;
		poolSize_bullet_blastermk1 = file.Bind(SectionPools, "PoolSizeBulletBlasterMK1", poolSize_bullet_blastermk1,
			new ConfigDescription("Pool size for Blaster MK1 projectiles.", new AcceptableValueRange<int>(1, 1000))).Value;
		poolSize_bullet_plasma = file.Bind(SectionPools, "PoolSizeBulletPlasma", poolSize_bullet_plasma,
			new ConfigDescription("Pool size for plasma turret projectiles.", new AcceptableValueRange<int>(1, 1000))).Value;
		poolSize_bullet_torpedo = file.Bind(SectionPools, "PoolSizeBulletTorpedo", poolSize_bullet_torpedo,
			new ConfigDescription("Pool size for torpedo projectiles.", new AcceptableValueRange<int>(1, 1000))).Value;

		teleporterPowerCost = file.Bind(SectionTeleporter, "TeleporterPowerCost", teleporterPowerCost,
			new ConfigDescription("Energy consumed by one teleport.", new AcceptableValueRange<float>(0f, 1000f))).Value;

		ammunitionSupplierRange = file.Bind(SectionAmmo, "AmmunitionSupplierRange", ammunitionSupplierRange,
			new ConfigDescription("Radius (m) in which an ammunition supplier refills turrets.", new AcceptableValueRange<float>(0f, 1000f))).Value;
		ammunitionSupplierRefillAmount = file.Bind(SectionAmmo, "AmmunitionSupplierRefillAmount", ammunitionSupplierRefillAmount,
			new ConfigDescription("Ammunition count each turret is refilled to.", new AcceptableValueRange<int>(0, 100))).Value;

		int min = file.Bind(SectionResources, "DepositSizeMin", resourcesDepositSizeMinMax.x,
			new ConfigDescription("Minimum resource units in a drillable deposit.", new AcceptableValueRange<int>(1, 100000))).Value;
		int max = file.Bind(SectionResources, "DepositSizeMax", resourcesDepositSizeMinMax.y,
			new ConfigDescription("Maximum resource units in a drillable deposit.", new AcceptableValueRange<int>(1, 100000))).Value;
		resourcesDepositSizeMinMax = new Vector2Int(min, max);
	}
}
