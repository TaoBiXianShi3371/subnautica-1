using Common.Helpers;
using FMOD.Studio;
using UnityEngine;

namespace SeamothEnergyShield;

public class SeamothShieldControl : MonoBehaviour
{
	private SeaMoth thisSeamoth;

	private LiveMixin liveMixin;

	private EnergyMixin energyMixin;

	private MeshRenderer shieldFX;

	private float shieldIntensity;

	private float shieldImpactIntensity;

	private float shieldGoToIntensity;

	private readonly float shieldPowerCost = 10f;

	private readonly float shieldRunningIteration = 5f;

	private FMODAsset shield_on_loop;

	private FMOD_CustomEmitter sfx;

	public ObjectHelper objectHelper { get; private set; }

	private void Start()
	{
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected O, but got Unknown
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected O, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Expected O, but got Unknown
		objectHelper = new ObjectHelper();
		thisSeamoth = ((Component)this).GetComponent<SeaMoth>();
		liveMixin = ((Component)this).GetComponent<LiveMixin>();
		energyMixin = ((Component)this).GetComponent<EnergyMixin>();
		shield_on_loop = ScriptableObject.CreateInstance<FMODAsset>();
		((Object)shield_on_loop).name = "shield_on_loop";
		shield_on_loop.path = "event:/sub/cyclops/shield_on_loop";
		sfx = ((Component)this).gameObject.AddComponent<FMOD_CustomEmitter>();
		sfx.asset = shield_on_loop;
		sfx.followParent = true;
		SubRoot component = objectHelper.GetRootGameObject("Cyclops", "Cyclops-MainPrefab").GetComponent<SubRoot>();
		shieldFX = Object.Instantiate<MeshRenderer>(component.shieldFX, ((Component)this).transform);
		((Component)shieldFX).gameObject.SetActive(false);
		Utils.ZeroTransform(((Component)shieldFX).transform);
		((Component)shieldFX).transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
		((Vehicle)thisSeamoth).onToggle += new QuickSlots.OnToggle(OnToggle);
		((Vehicle)thisSeamoth).modules.onAddItem += new OnAddItem(OnAddItem);
		((Vehicle)thisSeamoth).modules.onRemoveItem += new OnRemoveItem(OnRemoveItem);
	}

	public void StartSeamothShielded()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		liveMixin.shielded = true;
		((Component)shieldFX).gameObject.SetActive(true);
		shieldGoToIntensity = 1f;
		LavaLarva[] componentsInChildren = ((Component)this).gameObject.GetComponentsInChildren<LavaLarva>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			((Component)componentsInChildren[i]).GetComponent<LiveMixin>().TakeDamage(1f, default(Vector3), (DamageType)8, (GameObject)null);
		}
	}

	public void EndSeamothShielded()
	{
		liveMixin.shielded = false;
		shieldGoToIntensity = 0f;
	}

	public void OnRemoveItem(InventoryItem item)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (item.item.GetTechType() == SeamothShieldPrefab.TechTypeID)
		{
			((Behaviour)this).enabled = false;
		}
	}

	public void OnAddItem(InventoryItem item)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (item.item.GetTechType() == SeamothShieldPrefab.TechTypeID)
		{
			((Behaviour)this).enabled = true;
		}
	}

	public void OnDestroy()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		((Vehicle)thisSeamoth).onToggle -= new QuickSlots.OnToggle(OnToggle);
		((Vehicle)thisSeamoth).modules.onAddItem -= new OnAddItem(OnAddItem);
		((Vehicle)thisSeamoth).modules.onRemoveItem -= new OnRemoveItem(OnRemoveItem);
		Object.Destroy((Object)(object)this);
	}

	private void OnToggle(int slotID, bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (((Vehicle)thisSeamoth).GetSlotBinding(slotID) == SeamothShieldPrefab.TechTypeID)
		{
			if (state)
			{
				StartShield();
			}
			else
			{
				StopShield();
			}
		}
	}

	private void Update()
	{
		if ((Object)(object)shieldFX != (Object)null && ((Component)shieldFX).gameObject.activeSelf)
		{
			shieldImpactIntensity = Mathf.MoveTowards(shieldImpactIntensity, 0f, Time.deltaTime / 4f);
			shieldIntensity = Mathf.MoveTowards(shieldIntensity, shieldGoToIntensity, Time.deltaTime / 2f);
			((Renderer)shieldFX).material.SetFloat(ShaderPropertyID._Intensity, shieldIntensity);
			((Renderer)shieldFX).material.SetFloat(ShaderPropertyID._ImpactIntensity, shieldImpactIntensity);
			if (Mathf.Approximately(shieldIntensity, 0f) && shieldGoToIntensity == 0f)
			{
				((Component)shieldFX).gameObject.SetActive(false);
			}
		}
	}

	private void ShieldIteration()
	{
		if (energyMixin.charge < energyMixin.capacity * 0.2f)
		{
			ErrorMessage.AddDebug("Warning!\nLow Power!\nEnergy Shield Disabled!");
			StopShield();
			((Vehicle)thisSeamoth).SlotKeyDown(GetShieldSlot());
		}
		else if (!energyMixin.ConsumeEnergy(shieldPowerCost))
		{
			StopShield();
		}
	}

	private void StartShield()
	{
		sfx.Play();
		if (GameModeUtils.RequiresPower())
		{
			((MonoBehaviour)this).InvokeRepeating("ShieldIteration", 0f, shieldRunningIteration);
		}
		StartSeamothShielded();
	}

	private void StopShield()
	{
		sfx.Stop((STOP_MODE)0);
		((MonoBehaviour)this).CancelInvoke("ShieldIteration");
		EndSeamothShielded();
	}

	private int GetShieldSlot()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between I4 and Unknown
		TechType[] slotBinding = ((Vehicle)thisSeamoth).GetSlotBinding();
		for (int i = 0; i < slotBinding.Length; i++)
		{
			if ((int)slotBinding[i] == (int)SeamothShieldPrefab.TechTypeID)
			{
				return i;
			}
		}
		return -1;
	}
}
