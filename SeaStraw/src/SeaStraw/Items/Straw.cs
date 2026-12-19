using UnityEngine;

namespace SeaStraw.Items;

public class Straw : MonoBehaviour
{
	private Eatable eatable;

	private Rigidbody rigidbody;

	public float waterValue;

	public float waterPercentage;

	private void Awake()
	{
		rigidbody = GetComponent<Rigidbody>();
		eatable = GetComponent<Eatable>();
		if (eatable != null)
		{
			eatable.waterValue = 0f;
		}
		waterValue = 0f;
		waterPercentage = 0f;
		if (Refiller.Main != null && Refiller.Main.Straws != null)
		{
			Refiller.Main.Straws.Add(this);
		}
	}

	private void OnEnable()
	{
		if (rigidbody != null)
		{
			rigidbody.detectCollisions = transform.parent == null;
		}
	}

	private void OnDisable()
	{
		if (rigidbody != null)
		{
			rigidbody.detectCollisions = false;
		}
	}

	public void Refresh()
	{
		waterPercentage = ((waterValue < 1f) ? 0f : (waterValue / 100f));
		if (eatable != null)
		{
			eatable.waterValue = waterValue;
		}
	}

	public void Refill()
	{
		if (Player.main != null && Player.main.IsUnderwater())
		{
			waterValue = Mathf.Clamp(waterValue + SeaStraw.Config.SeaStrawRegenerationRate * Time.deltaTime, 0f, 100f);
		}
		Refresh();
	}

	public void RefillSlow()
	{
		if (Player.main != null && Player.main.IsUnderwater())
		{
			waterValue = Mathf.Clamp(waterValue + SeaStraw.Config.RefillerChipRegenerationRate * Time.deltaTime, 0f, 100f);
		}
		Refresh();
	}

	public float GetWaterToDrink()
	{
		return (waterValue <= SeaStraw.Config.Consume) ? waterValue : SeaStraw.Config.Consume;
	}
}
