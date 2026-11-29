using UnityEngine;

namespace SlotExtender;

internal sealed class VehicleControl : MonoBehaviour
{
	private Vehicle _vehicle;

	private PDA _pda;

	private void Awake()
	{
		_vehicle = ((Component)this).GetComponent<Vehicle>();
	}

	private void Update()
	{
		if ((Object)(object)_vehicle == (Object)null || (Object)(object)Player.main == (Object)null || (Object)(object)Player.main.currentMountedVehicle != (Object)(object)_vehicle || DevConsoleState.Active || IsTextInputOpen())
		{
			return;
		}
		if ((Object)(object)_pda == (Object)null)
		{
			_pda = Player.main.GetPDA();
		}
		if (Input.GetKeyDown((KeyCode)116))
		{
			ToggleUpgradeConsole();
			return;
		}
		if (_vehicle is Exosuit && Input.GetKeyDown((KeyCode)114))
		{
			TogglePrawnStorage();
			return;
		}
		for (int i = 0; i < SlotConfig.ExtraSlotKeys.Length; i++)
		{
			if (Input.GetKeyDown(SlotConfig.ExtraSlotKeys[i]))
			{
				UseModuleSlot(5 + i);
				break;
			}
		}
	}

	private void ToggleUpgradeConsole()
	{
		if (!ClosePdaIfOpen() && (Object)(object)_vehicle.upgradesInput != (Object)null)
		{
			_vehicle.upgradesInput.OpenFromExternal();
		}
	}

	private void TogglePrawnStorage()
	{
		if (!ClosePdaIfOpen())
		{
			Vehicle vehicle = _vehicle;
			Exosuit val = (Exosuit)(object)((vehicle is Exosuit) ? vehicle : null);
			if ((Object)(object)val != (Object)null && (Object)(object)val.storageContainer != (Object)null)
			{
				val.storageContainer.Open();
			}
		}
	}

	private void UseModuleSlot(int module)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Invalid comparison between Unknown and I4
		if (ClosePdaIfOpen())
		{
			return;
		}
		Vehicle vehicle = _vehicle;
		SeaMoth val = (SeaMoth)(object)((vehicle is SeaMoth) ? vehicle : null);
		if ((Object)(object)val != (Object)null && (int)((Vehicle)val).GetSlotBinding(module) == 2103)
		{
			int num = module % 4;
			if (num >= 0 && num < val.storageInputs.Length)
			{
				val.storageInputs[num].OpenFromExternal();
				return;
			}
		}
		_vehicle.SlotKeyDown(module);
	}

	private bool ClosePdaIfOpen()
	{
		if ((Object)(object)_pda != (Object)null && _pda.isOpen)
		{
			_pda.Close();
			return true;
		}
		return false;
	}

	private static bool IsTextInputOpen()
	{
		if ((Object)(object)uGUI.main != (Object)null && (Object)(object)uGUI.main.userInput != (Object)null)
		{
			return ((Component)uGUI.main.userInput).gameObject.activeInHierarchy;
		}
		return false;
	}
}
