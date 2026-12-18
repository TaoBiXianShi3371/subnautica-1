using UnityEngine;
using UnityEngine.EventSystems;
using static GameInput;
using TextType = HandReticle.TextType;
using IconType = HandReticle.IconType;
using Object = UnityEngine.Object;

namespace DaftAppleGames.SubnauticaPets.BaseParts;

internal class PetConsoleInput : uGUI_InputGroup, IEventSystemHandler, uGUI_IButtonReceiver, IPointerHoverHandler
{
	private const string HoverTextKey = "PetConsole";

	private Player _player;

	private float _terminationSqrDistance = 4f;

	private uGUI_NavigableControlGrid _panel;

	private RectTransform _rt;

	protected override void Awake()
	{
		base.Awake();
		_terminationSqrDistance = Mathf.Pow(3f, 2f);
	}

	public void Start()
	{
		_panel = ((Component)this).GetComponent<uGUI_NavigableControlGrid>();
		_rt = ((Component)_panel).GetComponent<RectTransform>();
	}

	protected override void Update()
	{
		base.Update();
		if (((uGUI_InputGroup)this).focused && (Object)(object)_player != (Object)null)
		{
			Vector3 val = ((Component)_player).transform.position - ((Transform)_rt).position;
			if (val.sqrMagnitude >= _terminationSqrDistance)
			{
				((uGUI_InputGroup)this).Deselect();
			}
		}
	}

	public override void OnSelect(bool lockMovement)
	{
		base.OnSelect(lockMovement);
		_player = Player.main;
		GamepadInputModule.current.SetCurrentGrid(_panel);
	}

	public override void OnDeselect()
	{
		base.OnDeselect();
		_player = null;
	}

	public void OnPointerHover(PointerEventData eventData)
	{
		if (((Behaviour)this).enabled && !((uGUI_InputGroup)this).selected)
		{
			HandReticle.main.SetText(TextType.Hand, "PetConsole", true, Button.LeftHand);
			HandReticle.main.SetText(TextType.HandSubscript, string.Empty, false, Button.None);
			HandReticle.main.SetIcon(IconType.Interact, 1f);
		}
	}

	public bool OnButtonDown(Button button)
	{
		if (button == Button.RightHand)
		{
			((uGUI_InputGroup)this).Deselect();
			return true;
		}
		return false;
	}
}
