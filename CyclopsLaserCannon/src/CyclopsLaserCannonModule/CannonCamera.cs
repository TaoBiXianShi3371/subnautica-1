using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CyclopsLaserCannonModule;

public class CannonCamera : MonoBehaviour, IInputHandler
{
	public CannonControl control_instance;

	public CannonCamera cannonCamera;

	public bool usingCamera;

	public float rotationSpeedDamper = 3f;

	private Vector3 startRot;

	private Vector3 rotAngle = new Vector3(0f, 0f, 0f);

	private Vector2 constraintsX = new Vector2(-22f, 45f);

	private RectTransform arrow;

	private Image Crosshair;

	private TextMeshProUGUI Title;

	private Transform SNCameraRoot_Parent;

	public TextMeshProUGUI PowerText;

	public TextMeshProUGUI DepthText;

	public TextMeshProUGUI LowPowerText;

	private void Awake()
	{
		cannonCamera = this;
	}

	private void Start()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		arrow = ((Component)((Component)this).gameObject.transform.Find("DirectionIndicator/Arrow")).gameObject.GetComponent<RectTransform>();
		Crosshair = Radical.FindChild(((Component)this).gameObject, "Crosshair").GetComponent<Image>();
		((Graphic)Crosshair).color = Color.red;
		Title = ((Component)((Component)this).gameObject.transform.Find("Title/TitleText")).gameObject.GetComponent<TextMeshProUGUI>();
		((TMP_Text)Title).text = Localization.Translate(Localization.ItemName);
		((TMP_Text)LowPowerText).text = Localization.Translate(Localization.LowPowerTitle) + "\n" + Localization.Translate(Localization.LowPowerMessage);
		((Graphic)LowPowerText).color = Color.red;
		((TMP_Text)LowPowerText).fontStyle = (FontStyles)1;
		((TMP_Text)LowPowerText).overflowMode = (TextOverflowModes)0;
		Quaternion localRotation = control_instance.CannonCamPosition.transform.localRotation;
		startRot = (localRotation).eulerAngles;
	}

	public void EnterCamera()
	{
		if (usingCamera)
		{
			return;
		}

		usingCamera = true;
		InputHandlerStack.main.Push(this);
		if (MainCameraControl.main != null)
		{
			MainCameraControl.main.enabled = false;
		}

		SNCameraRoot_Parent = SNCameraRoot.main.transform.parent;
		SNCameraRoot.main.transform.SetParent(control_instance.CannonCamPosition.transform, false);
		if (Player.main != null)
		{
			Player.main.SetHeadVisible(true);
		}

		VRUtil.Recenter();
		gameObject.SetActive(true);
	}

	// Public and idempotent: the cannon must be able to force the player back out when they leave
	// the helm, the sub or the save without pressing the exit key first.
	public void ExitCamera()
	{
		if (!usingCamera)
		{
			return;
		}

		usingCamera = false;
		try
		{
			gameObject.SetActive(false);
		}
		catch (MissingReferenceException)
		{
		}

		if (SNCameraRoot.main != null)
		{
			SNCameraRoot.main.transform.SetParent(SNCameraRoot_Parent, false);
			SNCameraRoot.main.transform.localPosition = Vector3.zero;
			SNCameraRoot.main.transform.localRotation = Quaternion.identity;
		}

		if (MainCameraControl.main != null)
		{
			MainCameraControl.main.enabled = true;
		}

		if (Player.main != null)
		{
			Player.main.SetHeadVisible(false);
		}
	}

	public bool HandleInput()
	{
		if (!usingCamera)
		{
			return false;
		}
		if (GameInput.GetButtonUp((GameInput.Button)3) || UnityEngine.Input.GetKeyUp((KeyCode)27))
		{
			ExitCamera();
			return false;
		}
		return true;
	}

	public bool HandleLateInput()
	{
		return true;
	}

	public void OnFocusChanged(InputFocusMode mode)
	{
	}

	private void LateUpdate()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		if (usingCamera)
		{
			Vector2 val = GameInput.GetLookDelta() / rotationSpeedDamper;
			Vector3 val2 = default(Vector3);
			val2 = new Vector3(0f - val.y, val.x, 0f);
			rotAngle += val2;
			float num = Mathf.Clamp(rotAngle.x, constraintsX.x, constraintsX.y);
			float y = rotAngle.y;
			rotAngle = new Vector3(num, y, 0f);
			control_instance.CannonCamPosition.transform.localRotation = Quaternion.Euler(startRot + rotAngle);
			SetDirection(rotAngle.y);
			SetPowerText();
			SetDepthText();
			if (control_instance.isLowPower)
			{
				((Component)LowPowerText).gameObject.SetActive(true);
			}
			else
			{
				((Component)LowPowerText).gameObject.SetActive(false);
			}
		}
	}

	public void SetDirection(float angle)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		((Transform)arrow).localRotation = Quaternion.Euler(0f, 0f, 0f - angle);
	}

	private void SetPowerText()
	{
		((TMP_Text)PowerText).text = ((TMP_Text)control_instance.PowerText.GetComponent<TextMeshProUGUI>()).text;
	}

	private void SetDepthText()
	{
		((TMP_Text)DepthText).text = ((TMP_Text)control_instance.DepthText.GetComponent<TextMeshProUGUI>()).text;
	}
}
