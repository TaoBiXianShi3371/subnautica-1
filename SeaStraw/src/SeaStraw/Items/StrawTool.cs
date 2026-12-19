using UnityEngine;

namespace SeaStraw.Items;

public class StrawTool : PlayerTool
{
	private Straw straw;

	private Survival survival;

	public override string animToolName => TechType.Knife.ToString().ToLower();

	public override void Awake()
	{
		base.Awake();
		straw = GetComponent<Straw>();
		if (Player.main != null)
		{
			survival = Player.main.GetComponent<Survival>();
		}
	}

	public override bool OnRightHandHeld()
	{
		if (straw != null)
		{
			straw.Refill();
		}
		return false;
	}

	public override bool OnRightHandDown()
	{
		if (survival == null && Player.main != null)
		{
			survival = Player.main.GetComponent<Survival>();
		}
		if (straw != null && survival != null && Player.main != null && !Player.main.IsUnderwater())
		{
			survival.Eat(straw.gameObject);
		}
		return false;
	}
}
