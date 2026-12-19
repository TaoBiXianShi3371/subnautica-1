using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ShadowStalkerLeviathanMod;

public class ScaledDiveSuitController : MonoBehaviour
{
	private Player player;

	private float thermalHealTimer;

	private float outOfHeatGraceTimer;

	private float nextThermalEvalTime;

	private bool cachedNearHotSource;

	private float nextGeoScanTime;

	private bool cachedNearGeyserOrVent;

	private static readonly MethodInfo TempDamageGetTemperatureMethod = AccessTools.Method(typeof(TemperatureDamage), "GetTemperature", (Type[])null, (Type[])null);

	private static readonly Collider[] geoOverlapBuffer = new Collider[64];

	private void Awake()
	{
		player = ((Component)this).GetComponent<Player>();
	}

	private void Update()
	{
		if ((Object)(object)player == (Object)null)
		{
			player = Player.main;
		}
		if ((Object)(object)player == (Object)null || (Object)(object)player.liveMixin == (Object)null || !player.liveMixin.IsAlive())
		{
			thermalHealTimer = 0f;
			return;
		}
		if (!ScaledDiveSuitPrefab.IsWearingScaledDiveSuit(player))
		{
			thermalHealTimer = 0f;
			outOfHeatGraceTimer = 0f;
			cachedNearHotSource = false;
			return;
		}
		if (Time.time >= nextThermalEvalTime)
		{
			nextThermalEvalTime = Time.time + 0.25f;
			cachedNearHotSource = IsPlayerNearHotThermalSource(player);
		}
		if (cachedNearHotSource)
		{
			outOfHeatGraceTimer = 0f;
			thermalHealTimer += Time.deltaTime;
			if (!(thermalHealTimer >= 5f))
			{
				return;
			}
			thermalHealTimer -= 5f;
			if (player.liveMixin.health < player.liveMixin.maxHealth)
			{
				player.liveMixin.AddHealth(3f);
			}
		}
		else
		{
			outOfHeatGraceTimer += Time.deltaTime;
			if (outOfHeatGraceTimer >= 1.2f)
			{
				thermalHealTimer = 0f;
			}
		}
	}

	private bool IsPlayerNearHotThermalSource(Player p)
	{
		if ((Object)(object)p == (Object)null)
		{
			return false;
		}
		if (p.IsInside() && !p.IsUnderwater())
		{
			return false;
		}
		Vector3 position = ((Component)p).transform.position;
		if ((Object)(object)WaterTemperatureSimulation.main != (Object)null && WaterTemperatureSimulation.main.GetTemperature(position) >= 34f)
		{
			return true;
		}
		if ((Object)(object)p.temperatureDamage != (Object)null && TempDamageGetTemperatureMethod != null)
		{
			object obj = TempDamageGetTemperatureMethod.Invoke(p.temperatureDamage, null);
			if (obj is float && (float)obj >= 34f)
			{
				return true;
			}
		}
		string biomeString = p.GetBiomeString();
		if (!string.IsNullOrEmpty(biomeString) && (biomeString.IndexOf("lava", StringComparison.OrdinalIgnoreCase) >= 0 || biomeString.IndexOf("ilz", StringComparison.OrdinalIgnoreCase) >= 0 || biomeString.IndexOf("alz", StringComparison.OrdinalIgnoreCase) >= 0))
		{
			return true;
		}
		if (Time.time >= nextGeoScanTime)
		{
			nextGeoScanTime = Time.time + 1f;
			cachedNearGeyserOrVent = false;
			int num = Physics.OverlapSphereNonAlloc(position, 18f, geoOverlapBuffer, -1, (QueryTriggerInteraction)2);
			for (int i = 0; i < num; i++)
			{
				if (IsGeyserOrVent(geoOverlapBuffer[i]))
				{
					cachedNearGeyserOrVent = true;
					break;
				}
			}
			if (!cachedNearGeyserOrVent && num >= geoOverlapBuffer.Length)
			{
				Collider[] array = Physics.OverlapSphere(position, 18f, -1, (QueryTriggerInteraction)2);
				for (int j = 0; j < array.Length; j++)
				{
					if (IsGeyserOrVent(array[j]))
					{
						cachedNearGeyserOrVent = true;
						break;
					}
				}
			}
		}
		return cachedNearGeyserOrVent;
	}

	private static bool IsGeyserOrVent(Collider col)
	{
		if ((Object)(object)col == (Object)null)
		{
			return false;
		}
		if ((Object)(object)((Component)col).GetComponentInParent<Geyser>() != (Object)null)
		{
			return true;
		}
		EcoTarget componentInParent = ((Component)col).GetComponentInParent<EcoTarget>();
		return (Object)(object)componentInParent != (Object)null && (int)componentInParent.type == 4;
	}
}
