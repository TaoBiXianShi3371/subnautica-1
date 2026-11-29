using UnityEngine;

namespace HabitatPlatform
{
	// keeps the underwater (dive) hatch model active on the platform
	public class UnderwaterHatchFix: MonoBehaviour
	{
		BaseSurfaceModel model;

		void Awake() => model = GetComponent<BaseSurfaceModel>();

		void LateUpdate()
		{
			if (!model)
				return;

			if (model.aboveWaterModel && model.aboveWaterModel.activeSelf)
				model.aboveWaterModel.SetActive(false);

			if (model.underWaterModel && !model.underWaterModel.activeSelf)
				model.underWaterModel.SetActive(true);
		}
	}
}
