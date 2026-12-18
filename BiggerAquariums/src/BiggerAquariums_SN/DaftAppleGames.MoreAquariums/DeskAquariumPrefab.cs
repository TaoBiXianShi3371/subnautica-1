using System.Collections.Generic;
using Nautilus.Assets;
using Nautilus.Crafting;
using UnityEngine;
using MinMaxCurve = UnityEngine.ParticleSystem.MinMaxCurve;
using MainModule = UnityEngine.ParticleSystem.MainModule;
using ShapeModule = UnityEngine.ParticleSystem.ShapeModule;
using SizeOverLifetimeModule = UnityEngine.ParticleSystem.SizeOverLifetimeModule;
using VelocityOverLifetimeModule = UnityEngine.ParticleSystem.VelocityOverLifetimeModule;

namespace DaftAppleGames.MoreAquariums;

public class DeskAquariumPrefab : AquariumPrefab
{
	private const string ClassId = "DeskAquarium";

	private const string DisplayName = "Desk Aquarium";

	private const string Description = "A miniature aquarium to place on a desk, table or shelf.";

	private const string IconAssetName = "DeskAquariumIcon.png";

	private const string PrefabAssetName = "DeskAquariumPrefab.prefab";

	private static readonly RecipeData Recipe = new RecipeData((Ingredient[])new Ingredient[2]
	{
		new Ingredient(TechType.Titanium, 1),
		new Ingredient(TechType.Glass, 1)
	});

	public static PrefabInfo PrefabInfo { get; private set; }

	public static void Register()
	{
		PrefabInfo = AquariumPrefab.RegisterInternal("DeskAquarium", "Desk Aquarium", "A miniature aquarium to place on a desk, table or shelf.", "DeskAquariumIcon.png", "DeskAquariumPrefab.prefab", Recipe, ResizeBubbleParticles);
	}

	private static void ResizeBubbleParticles(GameObject newPrefabGo)
	{
		Transform val = newPrefabGo.transform.Find("Bubbles/xBubbles");
		if (!(val != null))
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("Bubbles transform not found!");
			return;
		}
		ParticleSystem component = val.GetComponent<ParticleSystem>();
		List<ParticleSystem> list = new List<ParticleSystem>();
		Transform[] componentsInChildren = component.GetComponentsInChildren<Transform>();
		foreach (Transform val2 in componentsInChildren)
		{
			if (val2.gameObject.name == "xLateralBubbles")
			{
				list.Add(val2.gameObject.GetComponent<ParticleSystem>());
			}
		}
		if (list.Count == 0)
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("xLateralBubbles transforms not found!");
			return;
		}
		Transform val3 = val.Find("xDots");
		if (!(val3 != null))
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("xDots transform not found!");
			return;
		}
		ParticleSystem component2 = val3.gameObject.GetComponent<ParticleSystem>();
		ConfigureMainBubbles(component);
		foreach (ParticleSystem item in list)
		{
			ConfigureLateralBubbles(item);
		}
		ConfigureDotsBubbles(component2);
	}

	private static void ConfigureMainBubbles(ParticleSystem mainParticleSystem)
	{
		MainModule main = mainParticleSystem.main;
		MainModule mainModule = main;
		MinMaxCurve startSpeed = main.startSpeed;
		float constantMin = startSpeed.constantMin;
		startSpeed = main.startSpeed;
		ConfigureMain(mainModule, 0.7f, 0.9f, 0.02f, 0.06f, constantMin, startSpeed.constantMax);
		ConfigureShape(mainParticleSystem.shape, 0.2f, 0.04f, 0f);
		ConfigureVelocityOverLifetime(mainParticleSystem.velocityOverLifetime, 0f, 0f, 0f, 0f, 0f, 0.3f);
		ConfigureSizeOverLifetime(mainParticleSystem.sizeOverLifetime, 0.1f, 0.2f);
	}

	private static void ConfigureLateralBubbles(ParticleSystem lateralBubbles)
	{
		ConfigureMain(lateralBubbles.main, 0.7f, 0.9f, 0.02f, 0.06f, 0.2f, 0.3f);
		_ = lateralBubbles.shape;
		ConfigureSizeOverLifetime(lateralBubbles.sizeOverLifetime, 0.25f, 0.25f);
	}

	private static void ConfigureDotsBubbles(ParticleSystem dotsBubbles)
	{
		MainModule main = dotsBubbles.main;
		MainModule mainModule = main;
		MinMaxCurve startSpeed = main.startSpeed;
		float constantMin = startSpeed.constantMin;
		startSpeed = main.startSpeed;
		ConfigureMain(mainModule, 0.7f, 0.9f, 0.02f, 0.06f, constantMin, startSpeed.constantMax);
		ConfigureShape(dotsBubbles.shape, 0.2f, 0.04f, 0f);
		ConfigureVelocityOverLifetime(dotsBubbles.velocityOverLifetime, 0f, 0f, 0f, 0f, 0f, 0.3f);
		ConfigureSizeOverLifetime(dotsBubbles.sizeOverLifetime, 0.05f, 0.1f);
	}

	private static void ConfigureMain(MainModule mainModule, float lifeTimeSizeStart, float lifeTimeSizeEnd, float startSizeStart, float startSizeEnd, float startSpeedStart, float startSpeedEnd)
	{
		MinMaxCurve startLifetime = default(MinMaxCurve);
		startLifetime = new MinMaxCurve(lifeTimeSizeStart, lifeTimeSizeEnd);
		MinMaxCurve startSize = default(MinMaxCurve);
		startSize = new MinMaxCurve(startSizeStart, startSizeEnd);
		MinMaxCurve startSpeed = default(MinMaxCurve);
		startSpeed = new MinMaxCurve(startSpeedStart, startSpeedEnd);
		mainModule.startLifetime = startLifetime;
		mainModule.startSize = startSize;
		mainModule.startSpeed = startSpeed;
	}

	private static void ConfigureShape(ShapeModule shapeModule, float scaleX, float scaleY, float scaleZ)
	{
		Vector3 scale = default(Vector3);
		scale = new Vector3(scaleX, scaleY, scaleZ);
		shapeModule.scale = scale;
	}

	private static void ConfigureSizeOverLifetime(SizeOverLifetimeModule sizeOverLifetimeModule, float sizeMin, float sizeMax)
	{
		MinMaxCurve val = default(MinMaxCurve);
		val.mode = ParticleSystemCurveMode.TwoConstants;
		val.constantMin = sizeMin;
		val.constantMax = sizeMax;
		MinMaxCurve size = val;
		sizeOverLifetimeModule.size = size;
	}

	private static void ConfigureVelocityOverLifetime(VelocityOverLifetimeModule velocityOverLifetimeModule, float xLow, float xHigh, float yLow, float yHigh, float zLow, float zHigh)
	{
		MinMaxCurve val = default(MinMaxCurve);
		val.mode = ParticleSystemCurveMode.TwoConstants;
		val.constantMin = xLow;
		val.constantMax = xHigh;
		MinMaxCurve x = val;
		val = default(MinMaxCurve);
		val.mode = ParticleSystemCurveMode.TwoConstants;
		val.constantMin = yLow;
		val.constantMax = yHigh;
		MinMaxCurve y = val;
		val = default(MinMaxCurve);
		val.mode = ParticleSystemCurveMode.TwoConstants;
		val.constantMin = zLow;
		val.constantMax = zHigh;
		MinMaxCurve z = val;
		velocityOverLifetimeModule.x = x;
		velocityOverLifetimeModule.y = y;
		velocityOverLifetimeModule.z = z;
	}
}
