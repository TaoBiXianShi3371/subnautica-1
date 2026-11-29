using TMPro;
using UnityEngine;
using Object = UnityEngine.Object;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace SubnauticaMap;

public class SM_InputField : TMP_InputField
{
	public bool uppercase;

	private uGUI_InputGroup group;

	private bool deselecting;

	protected override void Awake()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		base.Awake();
		onValidateInput = new OnValidateInput(Validate);
	}

	protected override void Start()
	{
		base.Start();
		onEndEdit.AddListener((UnityAction<string>)delegate
		{
			EndEdit();
		});
		group = ((Component)this).GetComponentInParent<uGUI_InputGroup>();
	}

	private new char Validate(string text, int pos, char ch)
	{
		if (uppercase)
		{
			ch = char.ToUpper(ch);
		}
		return base.Validate(text, pos, ch);
	}

	public override void OnSelect(BaseEventData eventData)
	{
		base.OnSelect(eventData);
		if ((Object)(object)group != (Object)null)
		{
			group.Select(true);
		}
	}

	public override void OnDeselect(BaseEventData eventData)
	{
		deselecting = true;
		base.OnDeselect(eventData);
		deselecting = false;
	}

	public void SelectAllText()
	{
		base.SelectAll();
	}

	private void EndEdit()
	{
		if (!deselecting)
		{
			EventSystem.current.SetSelectedGameObject((GameObject)null);
			if ((Object)(object)group != (Object)null)
			{
				group.Deselect((uGUI_InputGroup)null);
			}
		}
	}
}
