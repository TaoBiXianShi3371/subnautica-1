using UnityEngine;

namespace Cyclone;

public class WeatherScannerDisplay : MonoBehaviour
{
	private TextMesh screenText;

	private float updateTimer;

	private void Start()
	{
		screenText = ((Component)this).GetComponentInChildren<TextMesh>();
	}

	private void Update()
	{
		if (screenText == (Object)null)
		{
			return;
		}
		updateTimer -= Time.deltaTime;
		if (updateTimer > 0f)
		{
			return;
		}
		updateTimer = 0.5f;
		WeatherManager instance = WeatherManager.Instance;
		if (instance == (Object)null)
		{
			screenText.text = Localization.Translate("OFFLINE");
			return;
		}
		string arg = "?";
		switch (instance.TodayWeather)
		{
		case WeatherState.Clear:
			arg = Localization.Translate("SUN");
			break;
		case WeatherState.Rain:
			arg = Localization.Translate("RAIN");
			break;
		case WeatherState.Storm:
			arg = Localization.Translate("STORM");
			break;
		}
		screenText.text = $"{arg}\n{instance.CurrentWindSpeedMs:F1} m/s";
	}
}
