using HarmonyLib;
using UWE;
using UnityEngine;

namespace LaserCutterImprovements;

[RequireComponent(typeof(EnergyMixin))]
public class LaserCutterMk3 : LaserCutter
{
	[HarmonyPatch(typeof(LaserCutter))]
	[HarmonyPatch("RandomizeIntensity")]
	internal class RandomizeIntensityTweak
	{
		[HarmonyPostfix]
		public static void Postfix(LaserCutter __instance)
		{
			if (__instance is LaserCutterMk3)
			{
				GameAccess.LightIntensity(__instance) = Random.Range(0.7f, 1f);
			}
		}
	}

	[HarmonyPatch(typeof(LaserCutter))]
	[HarmonyPatch("UpdateLightbar")]
	internal class ChangeLight
	{
		[HarmonyPostfix]
		public static void Postfix(LaserCutter __instance)
		{
			if (__instance is LaserCutterMk3)
			{
				GameAccess.LightbarColor(__instance) = Color.blue;
			}
		}
	}

	[HarmonyPatch(typeof(LaserCutter))]
	[HarmonyPatch("OnToolUseAnim")]
	internal class ChangeCutPowerCost
	{
		[HarmonyPostfix]
		public static void Postfix(LaserCutter __instance)
		{
			if (__instance is LaserCutterMk3)
			{
				__instance.laserEnergyCost = 0f;
			}
		}
	}

	public VFXEventTypes vfxEventType;

	public static GameObject laserFX;

	public static GameObject Streak;

	public Light fxlight;

	public float LaserRange = 3.5f;

	private float timeCanHarvestAgain;

	private float timeCanMineAgain;

	private const float kCooldownDuration = 0.3f;

	private const float jCooldownDuration = 0.1f;

	public FMOD_CustomLoopingEmitter loopHit;

	public Vector3 vector = default(Vector3);

	public float healthPerWeld = 35f;

	public override string animToolName => TechTypeExtensions.AsString(TechType.Welder, true);

	public override void Awake()
	{
		base.Awake();
		// Upstream intended the LaserCutter.OnToolUseAnim postfix to zero this for Mk3, but Mk3
		// overrides that method so the postfix never ran. Mk3 pays its own energy cost below.
		laserEnergyCost = 0f;
	}

	public override void OnToolUseAnim(GUIHand hand)
	{
		float num = 1f * Time.deltaTime / 3f;
		float num2 = 1f * Time.deltaTime / 2f;
		float num3 = 1f * Time.deltaTime;
		float num4 = 200f * Time.deltaTime;
		GameObject target = null;
		UWE.Utils.TraceFPSTargetPosition(Player.main.gameObject, LaserRange, ref target, ref vector, true);
		float num5 = Vector3.Distance(vector, Player.main.transform.position);
		if ((object)target == null)
		{
			InteractionVolumeUser component = Player.main.gameObject.GetComponent<InteractionVolumeUser>();
			if ((object)component != null && (object)component.GetMostRecent() != null)
			{
				target = component.GetMostRecent().gameObject;
			}
			energyMixin.ConsumeEnergy(num);
		}
		if ((object)target != null)
		{
			LiveMixin componentInParent = target.GetComponentInParent<LiveMixin>();
			Drillable componentInParent2 = target.GetComponentInParent<Drillable>();
			TechType techType = CraftData.GetTechType(target);
			HarvestType harvestTypeFromTech = TechData.GetHarvestType(techType);
			if ((object)componentInParent2 != null)
			{
				if (Time.time >= timeCanMineAgain)
				{
					timeCanMineAgain = Time.time + jCooldownDuration;
					GameObject entityRoot = UWE.Utils.GetEntityRoot(target) ?? target;
					if ((object)entityRoot != null)
					{
						Drillable drillable = entityRoot.GetComponentInChildren<Drillable>();
						if ((object)drillable != null)
						{
							drillable.OnDrill(vector, null, out GameObject hitObject);
						}
					}
				}
				energyMixin.ConsumeEnergy(num3);
			}
			if ((object)componentInParent != null)
			{
				energyMixin.ConsumeEnergy(num2);
				bool wasAlive = componentInParent.IsAlive();
				componentInParent.TakeDamage(num4, vector, DamageType.Heat, null);
				GiveResourceOnDamage(target, componentInParent.IsAlive(), wasAlive);
				if (harvestTypeFromTech != HarvestType.None)
				{
					componentInParent.TakeDamage(20f * Time.deltaTime, vector, DamageType.Heat, null);
					GiveResourceOnDamage(target, componentInParent.IsAlive(), wasAlive);
				}
			}
			else
			{
				GameAccess.LaserCut?.Invoke(this);
				energyMixin.ConsumeEnergy(num3);
			}
			BreakableResource componentInChildren = target.GetComponentInChildren<BreakableResource>();
			if (componentInChildren != null)
			{
				componentInChildren.HitResource();
			}
			VFXSurface component2 = target.GetComponent<VFXSurface>();
			Vector3 euler = MainCameraControl.main.transform.eulerAngles + new Vector3(100f, 90f, 0f);
			VFXSurfaceTypeManager.main.Play(component2, vfxEventType, vector, Quaternion.Euler(euler), Player.main.transform);
		}
		if (num5 <= LaserRange)
		{
			GameAccess.StartLaserCuttingFX?.Invoke(this);
		}
		if (num5 > LaserRange)
		{
			AimIKTarget ikTarget = GameAccess.PlayerIKTarget(this);
			if ((object)ikTarget != null)
			{
				ikTarget.enabled = true;
			}
			if ((object)fxControl != null && GameAccess.FxIsPlaying(this))
			{
				fxControl.StopAndDestroy(0f);
				GameAccess.FxIsPlaying(this) = false;
				CancelInvoke("RandomizeIntensity");
				if ((object)fxLight != null)
				{
					fxLight.enabled = false;
				}
			}
		}
		if ((object)laserFX != null)
		{
			for (int i = 1; i < laserFX.transform.childCount; i++)
			{
				ParticleSystem component3 = laserFX.transform.GetChild(i).GetComponent<ParticleSystem>();
				if ((object)component3 != null)
				{
					ParticleSystem.EmissionModule emission = component3.emission;
					emission.enabled = true;
					if (!component3.isPlaying)
					{
						component3.Play();
					}
				}
			}
		}
	}

	private void GiveResourceOnDamage(GameObject target, bool isAlive, bool wasAlive)
	{
		if (!(Time.time >= timeCanHarvestAgain))
		{
			return;
		}
		TechType techType = CraftData.GetTechType(target);
		HarvestType harvestTypeFromTech = TechData.GetHarvestType(techType);
		if (techType == TechType.Creepvine)
		{
			GoalManager.main.OnCustomGoalEvent("Cut_Creepvine");
		}
		if ((harvestTypeFromTech == HarvestType.DamageAlive && wasAlive) || (harvestTypeFromTech == HarvestType.DamageDead && !isAlive))
		{
			int num = 1;
			if (harvestTypeFromTech == HarvestType.DamageAlive && !isAlive)
			{
				num += TechData.GetHarvestFinalCutBonus(techType);
			}
			TechType harvestOutputData = TechData.GetHarvestOutput(techType);
			if (harvestOutputData != TechType.None)
			{
				CraftData.AddToInventory(harvestOutputData, num, false, false);
			}
		}
		timeCanHarvestAgain = Time.time + kCooldownDuration;
	}
}
