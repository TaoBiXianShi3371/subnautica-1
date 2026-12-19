using UnityEngine;

namespace SubnauticaFadeSlots;

public class SlotActivityMonitor : MonoBehaviour
{
	private void Update()
	{
		uGUI_QuickSlots_Patch.CheckFadeStatus();
	}
}
