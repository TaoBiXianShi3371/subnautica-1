using UnityEngine;

namespace DaftAppleGames.MoreAquariums;

public class CalcConstructableBounds : MonoBehaviour
{
	[SerializeField]
	private GameObject renderersObject;

	private void SetConstructableBounds()
	{
		ConstructableBounds component = this.GetComponent<ConstructableBounds>();
		Vector3 val = default(Vector3);
		Vector3 val2 = default(Vector3);
		OrientedBounds.EncapsulateRenderers(renderersObject.transform, renderersObject, new Quaternion(0f, 0f, 0f, 0f), out val, out val2);
		component.bounds = new OrientedBounds(val, new Quaternion(0f, 0f, 0f, 0f), val2);
	}
}
