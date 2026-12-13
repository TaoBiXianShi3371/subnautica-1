using FMOD.Studio;
using ModdedArmsHelper.API;
using ModdedArmsHelper.API.ArmHandlers;
using UnityEngine;

namespace PlasmaCannonArm;

public class PlasmaCannonArmHandler : ArmHandler, IExosuitArm
{
    public GameObject cannon_tube_right;

    public GameObject cannon_tube_left;

    public GameObject glowLeft;

    public GameObject glowRight;

    private float timeFirstShot = float.NegativeInfinity;

    private float timeSecondShot = float.NegativeInfinity;

    private const float coolDown = 0.5f;

    private const float energyCosumption = 0.5f;

    public FMODAsset shootSound;

    private FMOD_CustomEmitter loopingEmitter;

    public override void Awake()
    {
        GameObject val = ArmServices.main.objectHelper.FindDeepChild(gameObject, "plasmaCannon");
        shootSound = ScriptableObject.CreateInstance<FMODAsset>();
        shootSound.name = "repulse";
        shootSound.id = "fire";
        shootSound.path = "event:/tools/gravcannon/fire";
        loopingEmitter = gameObject.AddComponent<FMOD_CustomEmitter>();
        loopingEmitter.asset = shootSound;
        cannon_tube_left = val.transform.Find("PlasmaTubeLeft").gameObject;
        cannon_tube_right = val.transform.Find("PlasmaTubeRight").gameObject;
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
        if (arm == Exosuit.Arm.Right)
        {
            transform.localScale = new Vector3(-1f, 1f, 1f);
        }
        else
        {
            transform.localScale = new Vector3(1f, 1f, 1f);
        }
    }

    bool IExosuitArm.OnUseDown(out float cooldownDuration)
    {
        return TryShoot(out cooldownDuration, verbose: true);
    }

    bool IExosuitArm.OnUseHeld(out float cooldownDuration)
    {
        return TryShoot(out cooldownDuration, verbose: false);
    }

    bool IExosuitArm.OnUseUp(out float cooldownDuration)
    {
        animator.SetBool("use_tool", false);
        cooldownDuration = 0f;
        return true;
    }

    void IExosuitArm.Update(ref Quaternion aimDirection)
    {
    }

    void IExosuitArm.ResetArm()
    {
        animator.SetBool("use_tool", false);
    }

    public bool OnAltDown()
    {
        return false;
    }

    private GameObject CreatePlasmaBullet(Transform siloTransform)
    {
        GameObject val = new GameObject("PlasmaBullet");
        val.transform.position = siloTransform.position;
        val.AddComponent<PlasmaBullet>();
        return val;
    }

    public bool PlasmaShoot(GameObject bullet, Transform siloTransform)
    {
        PlasmaBullet component = bullet.GetComponent<PlasmaBullet>();
        Transform aimingTransform = Player.main.camRoot.GetAimingTransform();
        Rigidbody rigidbody = gameObject.GetComponentInParent<Rigidbody>();
        Vector3 velocity = (rigidbody != null) ? rigidbody.velocity : Vector3.zero;
        float speed = Vector3.Dot(aimingTransform.forward, velocity);
        component.Shoot(siloTransform.position, aimingTransform.rotation, speed, -1f);
        loopingEmitter.Stop(STOP_MODE.ALLOWFADEOUT);
        loopingEmitter.Play();
        animator.SetBool("use_tool", true);
        exosuit.GetComponent<EnergyInterface>().ConsumeEnergy(0.5f);
        return true;
    }

    private bool TryShoot(out float cooldownDuration, bool verbose)
    {
        float firstElapsed = Mathf.Clamp(Time.time - timeFirstShot, 0f, 0.5f);
        float secondElapsed = Mathf.Clamp(Time.time - timeSecondShot, 0f, 0.5f);
        float firstRemaining = 0.5f - firstElapsed;
        float secondRemaining = 0.5f - secondElapsed;
        if (Mathf.Min(firstElapsed, secondElapsed) < 0.5f)
        {
            cooldownDuration = 0f;
            return false;
        }
        if (firstElapsed >= 0.5f)
        {
            GameObject bullet = CreatePlasmaBullet(cannon_tube_left.transform);
            if (PlasmaShoot(bullet, cannon_tube_left.transform))
            {
                timeFirstShot = Time.time;
                cooldownDuration = Mathf.Max(0.5f, secondRemaining);
                return true;
            }
        }
        else
        {
            if (secondElapsed < 0.5f)
            {
                cooldownDuration = 0f;
                return false;
            }
            GameObject bullet2 = CreatePlasmaBullet(cannon_tube_right.transform);
            if (PlasmaShoot(bullet2, cannon_tube_right.transform))
            {
                timeSecondShot = Time.time;
                cooldownDuration = Mathf.Max(0.5f, firstRemaining);
                return true;
            }
        }
        animator.SetBool("use_tool", false);
        cooldownDuration = 0f;
        return false;
    }

    public void ResetColors()
    {
        MeshRenderer glowLeftRenderer = glowLeft.GetComponent<MeshRenderer>();
        MeshRenderer glowRightRenderer = glowRight.GetComponent<MeshRenderer>();
        glowLeftRenderer.materials[1].color = new Color(0.113f, 0.721f, 0.203f, 1f);
        glowRightRenderer.materials[1].color = new Color(0.113f, 0.721f, 0.203f, 1f);
    }
}
