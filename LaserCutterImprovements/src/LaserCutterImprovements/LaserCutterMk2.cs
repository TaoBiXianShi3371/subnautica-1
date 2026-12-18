using System.Reflection;
using HarmonyLib;
using UWE;
using UnityEngine;

namespace LaserCutterImprovements;

[RequireComponent(typeof(EnergyMixin))]
public class LaserCutterMk2 : LaserCutter
{
	[HarmonyPatch(typeof(LaserCutter), "RandomizeIntensity")]
	internal class RandomizeIntensityTweak
	{
		[HarmonyPostfix]
		public static void Postfix(LaserCutter __instance)
		{
			if (__instance is LaserCutterMk2)
			{
				GameAccess.LightIntensity(__instance) = Random.Range(0f, 1.8f);
			}
		}
	}

	public VFXEventTypes vfxEventType;

	public GameObject laserCutStreak;

	public VFXController fxcontrol;

	public Light fxlight;

	public GameObject laserCutFX;

	public float LaserRange = 2.5f;

	private float timeCanUseAgain;

	private const float kCooldownDuration = 0.5f;

	public float healthPerWeld = 28f;

	public override string animToolName => TechTypeExtensions.AsString(TechType.Welder, true);

	public override void Awake()
	{
		base.Awake();
	}

	public override void OnToolUseAnim(GUIHand hand)
	{
		float num = 1f * Time.deltaTime / 2f;
		float num2 = 120f * Time.deltaTime;
		energyMixin.ConsumeEnergy(num);
		Vector3 position = default(Vector3);
		GameObject target = null;
		UWE.Utils.TraceFPSTargetPosition(Player.main.gameObject, LaserRange, ref target, ref position, true);
		float num3 = Vector3.Distance(position, Player.main.transform.position);
		if ((object)target == null)
		{
			InteractionVolumeUser component = Player.main.gameObject.GetComponent<InteractionVolumeUser>();
			if ((object)component != null && (object)component.GetMostRecent() != null)
			{
				target = component.GetMostRecent().gameObject;
			}
		}
		if ((object)target != null)
		{
			LiveMixin componentInParent = target.GetComponentInParent<LiveMixin>();
			TechType techType = CraftData.GetTechType(target);
			HarvestType harvestTypeFromTech = TechData.GetHarvestType(techType);
			if ((object)componentInParent != null)
			{
				bool wasAlive = componentInParent.IsAlive();
				componentInParent.TakeDamage(num2, position, DamageType.Heat, null);
				GiveResourceOnDamage(target, componentInParent.IsAlive(), wasAlive);
				if (harvestTypeFromTech != HarvestType.None)
				{
					componentInParent.TakeDamage(15f * Time.deltaTime, position, DamageType.Heat, null);
					GiveResourceOnDamage(target, componentInParent.IsAlive(), wasAlive);
				}
			}
			else
			{
				GameAccess.LaserCut?.Invoke(this);
			}
			BreakableResource componentInChildren = target.GetComponentInChildren<BreakableResource>();
			if (componentInChildren != null)
			{
				componentInChildren.HitResource();
			}
			VFXSurface component2 = target.GetComponent<VFXSurface>();
			Vector3 euler = MainCameraControl.main.transform.eulerAngles + new Vector3(100f, 90f, 0f);
			VFXSurfaceTypeManager.main.Play(component2, VFXEventTypes.heatBlade, position, Quaternion.Euler(euler), Player.main.transform);
		}
		if (num3 <= LaserRange)
		{
			GameAccess.StartLaserCuttingFX?.Invoke(this);
			if (laserCutStreak != null)
			{
				Object.Instantiate(laserCutStreak, position, Quaternion.identity);
			}
			if (laserCutFX != null)
			{
				Object.Instantiate(laserCutFX, position, Quaternion.identity);
			}
		}
		if (num3 > LaserRange)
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
		if ((object)laserCutFX != null)
		{
			ParticleSystem component3 = laserCutFX.GetComponent<ParticleSystem>();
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

	private void GiveResourceOnDamage(GameObject target, bool isAlive, bool wasAlive)
	{
		if (!(Time.time >= timeCanUseAgain))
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
		timeCanUseAgain = Time.time + kCooldownDuration;
	}
}
