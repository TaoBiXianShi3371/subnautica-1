using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Ramune.SeaglideUpgrades.Monos;

public static class SeaglideLightControllerManager
{
	public sealed class SeaglideLightSettings
	{
		public Color color;

		public float range;

		public float intensity;

		public float conesize;
	}

	public static readonly Dictionary<TechType, HashSet<SeaglideLightController>> seaglideLightControllers = new Dictionary<TechType, HashSet<SeaglideLightController>>();

	public static readonly List<Action<SeaglideLightController, SeaglideLightSettings>> ModifyLightsCallbacks = new List<Action<SeaglideLightController, SeaglideLightSettings>>();

	public static void Add(SeaglideLightController lightController)
	{
		if (!seaglideLightControllers.TryGetValue(lightController.techType, out HashSet<SeaglideLightController> value))
		{
			value = new HashSet<SeaglideLightController>();
			seaglideLightControllers[lightController.techType] = value;
		}

		value.Add(lightController);
	}

	public static void Remove(SeaglideLightController lightController, TechType techType)
	{
		if (seaglideLightControllers.TryGetValue(techType, out HashSet<SeaglideLightController> value))
		{
			value.Remove(lightController);
			if (value.Count == 0)
			{
				seaglideLightControllers.Remove(techType);
			}
		}
	}

	public static void Apply(TechType techType, Color color, float range, float intensity, float conesize)
	{
		if (!seaglideLightControllers.TryGetValue(techType, out HashSet<SeaglideLightController> value))
		{
			return;
		}

		foreach (SeaglideLightController seaglideLightController in value.ToArray())
		{
			if (seaglideLightController == null)
			{
				continue;
			}

			SeaglideLightSettings settings = new SeaglideLightSettings
			{
				color = color,
				range = range,
				intensity = intensity,
				conesize = conesize
			};

			Action<SeaglideLightController, SeaglideLightSettings>[] callbacks = ModifyLightsCallbacks.ToArray();
			foreach (Action<SeaglideLightController, SeaglideLightSettings> action in callbacks)
			{
				try
				{
					action?.Invoke(seaglideLightController, settings);
				}
				catch (Exception ex)
				{
					SeaglideUpgrades.logger?.LogError($"Failed to invoke Seaglide light modifier:\n{ex}");
				}
			}

			seaglideLightController.Apply(settings.color, settings.range, settings.intensity, settings.conesize);
		}
	}
}
