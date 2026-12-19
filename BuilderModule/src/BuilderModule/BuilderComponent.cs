using System.Collections;
using FMOD.Studio;
using UWE;
using UnityEngine;

namespace BuilderModule;

public class BuilderComponent : MonoBehaviour
{
	private Vehicle vehicle;

	private FMODAsset buildLoopAsset;

	private FMOD_CustomLoopingEmitter buildSound;

	private bool isConstructingSoundActive;

	private bool isDeconstructingObj;

	public void Awake()
	{
		vehicle = GetComponent<Vehicle>();
		buildLoopAsset = ScriptableObject.CreateInstance<FMODAsset>();
		buildLoopAsset.name = "build_loop";
		buildLoopAsset.path = "event:/tools/builder/loop";
		buildSound = gameObject.AddComponent<FMOD_CustomLoopingEmitter>();
		buildSound.asset = buildLoopAsset;
	}

	public void Update()
	{
		bool flag = false;
		if (Player.main == null || Player.main.GetVehicle() != vehicle)
		{
			StopBuilderSound();
			return;
		}
		int activeSlot = vehicle.GetActiveSlotID();
		if (activeSlot < 0 || activeSlot >= vehicle.GetSlotCount())
		{
			StopBuilderSound();
			return;
		}
		if (vehicle.GetSlotBinding(activeSlot) == Plugin.BuilderModuleTechType)
		{
			if (GameInput.GetButtonDown(GameInput.Button.RightHand) && !Builder.isPlacing && !uGUI_BuilderMenu.IsOpen())
			{
				uGUI_BuilderMenu.Show();
			}
			if (Builder.isPlacing)
			{
				if (FPSInputModule.current != null)
				{
					FPSInputModule.current.lockMovement = false;
				}
				if (AvatarInputHandler.main != null)
				{
					AvatarInputHandler.main.enabled = true;
				}
			}
			if (Builder.isPlacing)
			{
				if (GameInput.GetButtonDown(GameInput.Button.LeftHand) && Builder.TryPlace())
				{
					Builder.End();
				}
			}
			else if (!uGUI_BuilderMenu.IsOpen())
			{
				Transform aimTransform = MainCamera.camera.transform;
				if (Physics.Raycast(aimTransform.position, aimTransform.forward, out RaycastHit hit, 20f))
				{
					GameObject hitObject = hit.collider.gameObject;
					Constructable constructable = hitObject.GetComponentInParent<Constructable>();
					BaseDeconstructable deconstructable = null;
					if (constructable == null)
					{
						deconstructable = hitObject.GetComponentInParent<BaseDeconstructable>();
						if (deconstructable == null)
						{
							BaseExplicitFace explicitFace = hitObject.GetComponentInParent<BaseExplicitFace>();
							if (explicitFace != null)
							{
								deconstructable = explicitFace.parent;
							}
						}
					}
					if (constructable != null)
					{
						if (GameInput.GetButtonHeld(GameInput.Button.LeftHand) && !constructable.constructed)
						{
							constructable.Construct();
							GameAccess.EnergyInterface(vehicle).ConsumeEnergy(Time.deltaTime * Plugin.Config.EnergyPerSecond);
							flag = true;
						}
						else if (constructable.DeconstructionAllowed(out string reason))
						{
							if (constructable.constructed && GameInput.GetButtonDown(GameInput.Button.Deconstruct))
							{
								Builder.ResetLast();
								constructable.SetState(false, false);
								flag = true;
							}
							else if (!constructable.constructed && GameInput.GetButtonHeld(GameInput.Button.Deconstruct))
							{
								if (!isDeconstructingObj)
								{
									CoroutineHost.StartCoroutine(DeconstructRoutine(constructable));
								}
								GameAccess.EnergyInterface(vehicle).ConsumeEnergy(Time.deltaTime * Plugin.Config.EnergyPerSecond);
								flag = true;
							}
						}
					}
					else if (deconstructable != null && hit.distance <= 15f)
					{
						if (deconstructable.DeconstructionAllowed(out string reason2))
						{
							if (GameInput.GetButtonDown(GameInput.Button.Deconstruct))
							{
								Builder.ResetLast();
								deconstructable.Deconstruct();
								GameAccess.EnergyInterface(vehicle).ConsumeEnergy(Plugin.Config.EnergyPerSecond * 2f);
								flag = true;
							}
						}
						else if (GameInput.GetButtonDown(GameInput.Button.Deconstruct) && !string.IsNullOrEmpty(reason2))
						{
							ErrorMessage.AddMessage(reason2);
						}
					}
				}
			}
		}
		if (buildSound != null)
		{
			if (flag && !isConstructingSoundActive)
			{
				buildSound.Play();
				isConstructingSoundActive = true;
			}
			else if (!flag && isConstructingSoundActive)
			{
				StopBuilderSound();
			}
		}
	}

	private IEnumerator DeconstructRoutine(Constructable c)
	{
		isDeconstructingObj = true;
		try
		{
			if (c != null && !c.constructed)
			{
				TaskResult<bool> result = new TaskResult<bool>();
				TaskResult<string> reason = new TaskResult<string>();
				yield return c.DeconstructAsync(result, reason);
				if (!result.Get())
				{
					string text = reason.Get();
					if (!string.IsNullOrEmpty(text))
					{
						ErrorMessage.AddError(text);
					}
				}
			}
		}
		finally
		{
			isDeconstructingObj = false;
		}
	}

	private void StopBuilderSound()
	{
		if (buildSound != null && isConstructingSoundActive)
		{
			buildSound.Stop(STOP_MODE.ALLOWFADEOUT);
			isConstructingSoundActive = false;
		}
	}

	public void OnDisable()
	{
		StopBuilderSound();
	}

	public void OnDestroy()
	{
		StopBuilderSound();
		if (buildLoopAsset != null)
		{
			Destroy(buildLoopAsset);
		}
	}

	public static bool IsModuleActive(Vehicle vehicle)
	{
		if (vehicle == null)
		{
			return false;
		}
		int activeSlot = vehicle.GetActiveSlotID();
		if (activeSlot < 0 || activeSlot >= vehicle.GetSlotCount())
		{
			return false;
		}
		return vehicle.GetSlotBinding(activeSlot) == Plugin.BuilderModuleTechType;
	}
}
