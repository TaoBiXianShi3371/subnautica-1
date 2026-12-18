using UnityEngine;
using Object = UnityEngine.Object;

namespace VanillaExpandedLoreFriendly;

public class DisplayTorpedo
{
	public GameObject displayTorpedo;

	public GameObject sp_smoke;

	public bool IsTorpedoActive => displayTorpedo.activeSelf;
}
