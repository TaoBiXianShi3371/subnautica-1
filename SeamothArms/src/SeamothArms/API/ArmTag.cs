using UnityEngine;
using Object = UnityEngine.Object;

namespace ModdedArmsHelper.API;

/// <summary>
/// The basic elements of the modded arm.<br />Initialized internally.
/// </summary>
[DisallowMultipleComponent]
public class ArmTag : MonoBehaviour
{
	/// <summary>
	/// The <see cref="T:ModdedArmsHelper.API.ArmType" /> of the modded arm.
	/// </summary>
	public ArmType armType { get; internal set; }

	/// <summary>
	/// The <see cref="T:ModdedArmsHelper.API.ArmTemplate" /> of the modded arm.
	/// </summary>
	public ArmTemplate armTemplate { get; internal set; }

	/// <summary>
	/// The <see cref="T:TechType" /> of the modded arm.
	/// </summary>
	public TechType techType { get; internal set; }
}
