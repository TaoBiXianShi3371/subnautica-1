using UnityEngine;
using Object = UnityEngine.Object;

namespace VanillaExpandedLoreFriendly;

public class DisplayOreDrillingStation : MonoBehaviour
{
	public bool shake = false;

	public Vector3 offset;

	private float time;

	private float maxOffset = 0.01f;

	public Vector3 originalPos;

	private void Update()
	{
		if (shake)
		{
			offset += Random.insideUnitSphere * 10f * Time.deltaTime;
			offset.x = Mathf.Clamp(offset.x, 0f - maxOffset, maxOffset);
			offset.y = Mathf.Clamp(offset.y, 0f - maxOffset, maxOffset);
			offset.z = Mathf.Clamp(offset.z, 0f - maxOffset, maxOffset);
		}
		offset.x = Mathf.Lerp(offset.x, 0f, 35f * Time.deltaTime);
		offset.y = Mathf.Lerp(offset.y, 0f, 35f * Time.deltaTime);
		offset.z = Mathf.Lerp(offset.z, 0f, 35f * Time.deltaTime);
		this.transform.localPosition = Vector3.Lerp(this.transform.localPosition, originalPos + offset, 100f * Time.deltaTime);
	}
}
