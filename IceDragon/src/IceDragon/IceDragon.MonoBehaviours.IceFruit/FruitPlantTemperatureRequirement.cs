using UnityEngine;

namespace IceDragon.MonoBehaviours.IceFruit;

public class FruitPlantTemperatureRequirement : HandTarget, IHandTarget
{
	private const int maxFruitGrowthTemperature = 10;

	private bool tooHotForGrowth = false;

	private float latestCheckedTemp;

	private FruitPlant fruitPlant;

	private void Start()
	{
		fruitPlant = ((Component)this).GetComponent<FruitPlant>();
		((MonoBehaviour)this).InvokeRepeating("WaterTemperatureCheck", 0f, 10f);
	}

	public void WaterTemperatureCheck()
	{
		if ((Object)(object)fruitPlant == (Object)null)
		{
			((MonoBehaviour)this).CancelInvoke("WaterTemperatureCheck");
			return;
		}
		if (WaterTemperatureSimulation.main == null)
		{
			return;
		}
		float temperature = WaterTemperatureSimulation.main.GetTemperature(transform.position);
		bool flag = temperature < 10f;
		if (fruitPlant.fruitSpawnEnabled != flag)
		{
			fruitPlant.timeNextFruit = DayNightCycle.main.timePassedAsFloat + fruitPlant.fruitSpawnInterval;
		}
		if (!GameAccess.IsFruitPlantInitialized(fruitPlant) && flag)
		{
			GameAccess.InitializeFruitPlant(fruitPlant);
		}
		fruitPlant.fruitSpawnEnabled = flag;
		tooHotForGrowth = !flag;
		latestCheckedTemp = temperature;
	}

	public void OnHandHover(GUIHand hand)
	{
		if (tooHotForGrowth)
		{
			string text = Language.main.Get("IceFruitTreeTooHot").Replace("%temp%", latestCheckedTemp.ToString("F0"));
			HandReticle.main.SetText(HandReticle.TextType.Hand, text, false, GameInput.Button.None);
			HandReticle.main.SetIcon(HandReticle.IconType.HandDeny, 1.5f);
		}
	}

	public void OnHandClick(GUIHand hand)
	{
	}
}
