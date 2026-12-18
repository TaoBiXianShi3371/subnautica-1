using UnityEngine;

namespace KallieʼsPropPack.Prefabs.Kelp;

public static class KelpLights
{
	private const float Dim = 0.7f;

	private const float Normal = 1.8f;

	private const float Small = 4f;

	private const float Medium = 10f;

	private const float Far = 17f;

	private const float VeryFar = 24f;

	private const string FolderPath = "KallieʼsPropPack/Kelp";

	private static readonly Color LightColor = new Color(1f, 0.8f, 0f);

	private static readonly Color BrineLightColor = new Color(0.6f, 0.8f, 1f);

	private static readonly LightPrefab[] Lights = new LightPrefab[10]
	{
		new LightPrefab("KelpLight_Small_Dim", "KallieʼsPropPack/Kelp", LightColor, 0.7f, 4f),
		new LightPrefab("KelpLight_Medium_Dim", "KallieʼsPropPack/Kelp", LightColor, 0.7f, 10f),
		new LightPrefab("KelpLight_Far_Dim", "KallieʼsPropPack/Kelp", LightColor, 0.7f, 17f),
		new LightPrefab("KelpLight_VeryFar_Dim", "KallieʼsPropPack/Kelp", LightColor, 0.7f, 24f),
		new LightPrefab("KelpLight_Small_Normal", "KallieʼsPropPack/Kelp", LightColor, 1.8f, 4f),
		new LightPrefab("KelpLight_Medium_Normal", "KallieʼsPropPack/Kelp", LightColor, 1.8f, 10f),
		new LightPrefab("KelpLight_Far_Normal", "KallieʼsPropPack/Kelp", LightColor, 1.8f, 17f),
		new LightPrefab("KelpLight_VeryFar_Normal", "KallieʼsPropPack/Kelp", LightColor, 1.8f, 24f),
		new LightPrefab("LushBrineLight_Far_Dim", "KallieʼsPropPack/Kelp", BrineLightColor, 0.7f, 17f),
		new LightPrefab("LushBrineLight_VeryFar_Dim", "KallieʼsPropPack/Kelp", BrineLightColor, 0.7f, 24f)
	};

	public static void Register()
	{
		LightPrefab[] lights = Lights;
		foreach (LightPrefab lightPrefab in lights)
		{
			lightPrefab.Register();
		}
	}
}
