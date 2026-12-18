using UnityEngine;
using Object = UnityEngine.Object;

namespace DaftAppleGames.SubnauticaPets.Utils;

internal class AlignToFloorOnStart : MonoBehaviour
{
	internal Vector3 HitOffset = new Vector3(0f, 0f, 0f);

	private void Start()
	{
		((Component)this).transform.position = GetFloorPosition();
	}

	private Vector3 GetFloorPosition()
	{
		RaycastHit val = default(RaycastHit);
		if (Physics.Raycast(((Component)this).transform.position, Vector3.down, out val, 5f))
		{
			SubnauticaPetsPlugin.ModDebugLog.LogDebug("AlignToFloorOnStart: Aligning object " + ((Object)((Component)this).gameObject).name + " to floor.");
			return val.point + HitOffset;
		}
		SubnauticaPetsPlugin.ModDebugLog.LogDebug("AlignToFloorOnStart: Raycast failed to hit while aligning object " + ((Object)((Component)this).gameObject).name + " to floor.");
		return ((Component)this).transform.position;
	}
}
