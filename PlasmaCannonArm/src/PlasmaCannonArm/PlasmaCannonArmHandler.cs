using FMOD.Studio;
using ModdedArmsHelper.API;
using ModdedArmsHelper.API.ArmHandlers;
using UnityEngine;

namespace PlasmaCannonArm;

public class PlasmaCannonArmHandler : ArmHandler, IExosuitArm
{
    private const float Cooldown = 1f;
    private const float ChargeInterval = 1f;
    private const int MaxChargeLevel = 3;
    private const float BaseEnergyCost = 0.5f;
    private const float ChargeEnergyCost = 5f;

    private GameObject cannon_tube_right;
    private GameObject cannon_tube_left;
    private GameObject glowLeft;
    private GameObject glowRight;

    private FMOD_CustomEmitter loopingEmitter;

    private bool isCharging;
    private float chargeStartTime;
    private float nextShotTime = float.NegativeInfinity;
    private bool nextShotFromRight;

    public override void Awake()
    {
        GameObject plasmaCannon = ArmServices.main.objectHelper.FindDeepChild(gameObject, "plasmaCannon");
        FMODAsset shootSound = ScriptableObject.CreateInstance<FMODAsset>();
        shootSound.name = "repulse";
        shootSound.id = "fire";
        shootSound.path = "event:/tools/gravcannon/fire";
        loopingEmitter = gameObject.AddComponent<FMOD_CustomEmitter>();
        loopingEmitter.asset = shootSound;
        cannon_tube_left = plasmaCannon.transform.Find("PlasmaTubeLeft").gameObject;
        cannon_tube_right = plasmaCannon.transform.Find("PlasmaTubeRight").gameObject;
        glowLeft = lowerArm.transform.Find("PlasmaArm/GlowTubeLeft/glowLeft").gameObject;
        glowRight = lowerArm.transform.Find("PlasmaArm/GlowTubeRight/glowRight").gameObject;
    }

    public override void Start()
    {
    }

    GameObject IExosuitArm.GetGameObject()
    {
        return gameObject;
    }

    GameObject IExosuitArm.GetInteractableRoot(GameObject target)
    {
        return null;
    }

    void IExosuitArm.SetSide(Exosuit.Arm arm)
    {
        transform.localScale = arm == Exosuit.Arm.Right
            ? new Vector3(-1f, 1f, 1f)
            : new Vector3(1f, 1f, 1f);
    }

    bool IExosuitArm.OnUseDown(out float cooldownDuration)
    {
        cooldownDuration = 0f;
        if (isCharging || Time.time < nextShotTime)
        {
            return false;
        }
        isCharging = true;
        chargeStartTime = Time.time;
        animator.SetBool("use_tool", true);
        return true;
    }

    bool IExosuitArm.OnUseHeld(out float cooldownDuration)
    {
        cooldownDuration = 0f;
        if (isCharging && Time.time - chargeStartTime >= MaxChargeLevel * ChargeInterval)
        {
            Fire();
        }
        return false;
    }

    bool IExosuitArm.OnUseUp(out float cooldownDuration)
    {
        cooldownDuration = 0f;
        animator.SetBool("use_tool", false);
        if (!isCharging)
        {
            return false;
        }
        Fire();
        return true;
    }

    private void Fire()
    {
        isCharging = false;
        int chargeLevel = Mathf.Min(MaxChargeLevel, Mathf.FloorToInt((Time.time - chargeStartTime) / ChargeInterval));
        Shoot(chargeLevel);
    }

    void IExosuitArm.Update(ref Quaternion aimDirection)
    {
    }

    void IExosuitArm.ResetArm()
    {
        isCharging = false;
        animator.SetBool("use_tool", false);
    }

    public bool OnAltDown()
    {
        return false;
    }

    private void Shoot(int chargeLevel)
    {
        // Alternate the two tubes shot by shot.
        GameObject tube = nextShotFromRight ? cannon_tube_right : cannon_tube_left;
        nextShotFromRight = !nextShotFromRight;

        GameObject bulletObject = new GameObject("PlasmaBullet");
        bulletObject.transform.position = tube.transform.position;
        PlasmaBullet bullet = bulletObject.AddComponent<PlasmaBullet>();
        bullet.SetChargeLevel(chargeLevel);

        Transform aimingTransform = Player.main.camRoot.GetAimingTransform();
        Rigidbody rigidbody = gameObject.GetComponentInParent<Rigidbody>();
        Vector3 velocity = rigidbody != null ? rigidbody.velocity : Vector3.zero;
        float inheritSpeed = Vector3.Dot(aimingTransform.forward, velocity);
        bullet.Shoot(tube.transform.position, aimingTransform.rotation, inheritSpeed, -1f);

        loopingEmitter.Stop(STOP_MODE.ALLOWFADEOUT);
        loopingEmitter.Play();
        nextShotTime = Time.time + Cooldown;
        exosuit.GetComponent<EnergyInterface>().ConsumeEnergy(BaseEnergyCost + ChargeEnergyCost * chargeLevel);
    }

    public void ResetColors()
    {
        Color color = new Color(0.113f, 0.721f, 0.203f, 1f);
        glowLeft.GetComponent<MeshRenderer>().materials[1].color = color;
        glowRight.GetComponent<MeshRenderer>().materials[1].color = color;
    }
}
