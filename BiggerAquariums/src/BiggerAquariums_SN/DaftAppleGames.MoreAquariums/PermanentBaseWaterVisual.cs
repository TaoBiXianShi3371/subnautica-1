using UnityEngine;

namespace DaftAppleGames.MoreAquariums;

public class PermanentBaseWaterVisual : MonoBehaviour
{
	private const string WaterPlaneObjectName = "x_BaseWaterPlane_RoomObs";

	private const float FullLeakAmount = 1f;

	private BaseWaterPlane waterPlane;

	private Renderer waterSurfaceRenderer;

	internal void Initialize(Transform floodVisualTransform)
	{
		waterPlane = floodVisualTransform.GetComponent<BaseWaterPlane>();
		Transform val = floodVisualTransform.Find("x_BaseWaterPlane_RoomObs");
		waterSurfaceRenderer = ((val != null) ? val.GetComponent<Renderer>() : null);
		if (!(waterPlane != null) || !(waterSurfaceRenderer != null))
		{
			MoreAquariumsPlugin.ModDebugLog.LogError("Could not initialize the Observatory Aquarium's permanent water visuals.");
			this.enabled = false;
		}
		else
		{
			ApplyFullWaterVisual();
		}
	}

	private void LateUpdate()
	{
		if ((waterPlane != null) && (waterSurfaceRenderer != null))
		{
			ApplyFullWaterVisual();
		}
	}

	private void ApplyFullWaterVisual()
	{
		waterPlane.hostTrans = this.transform;
		waterPlane.waterlevel = this.transform.position.y + Base.cellSize.y * 0.5f;
		waterPlane.leakAmount = 1f;
		waterSurfaceRenderer.enabled = true;
	}
}
