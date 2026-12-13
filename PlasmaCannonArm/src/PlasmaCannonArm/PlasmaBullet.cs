using UnityEngine;
using UnityEngine.Rendering;

namespace PlasmaCannonArm;

public class PlasmaBullet : Bullet
{
    public float lifeTime = 2f;

    public float speed = 50f;

    private readonly float plasmaDamage = 100f;

    private TrailRenderer trailR;

    protected override bool speedDependsOnEnergy => false;

    protected override float shellRadius => base.shellRadius;

    protected override void Awake()
    {
        base.Awake();
        base.hitLayers = ~LayerMask.GetMask("Terrain");

        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        obj.transform.SetParent(transform, false);
        Utils.ZeroTransform(obj.transform);
        MeshRenderer renderer = obj.GetComponent<MeshRenderer>();
        renderer.material = Object.Instantiate(Main.plasma_Material);
        renderer.material.color = Color.green;
        obj.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        obj.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);

        trailR = gameObject.AddComponent<TrailRenderer>();
        trailR.shadowCastingMode = ShadowCastingMode.On;
        trailR.material = Object.Instantiate(Main.plasma_Material);
        trailR.alignment = LineAlignment.View;
        trailR.material.color = Color.green;
        trailR.startWidth = 0.18f;
        trailR.endWidth = 0f;
        trailR.time = 0.3f;
    }

    protected override void Update()
    {
        base.Update();
    }

    public override void Shoot(Vector3 position, Quaternion rotation, float speed, float lifeTime)
    {
        base.Shoot(position, rotation, this.speed + speed, this.lifeTime);
    }

    protected override void OnHit(RaycastHit hitInfo)
    {
        AddDamageToTarget(hitInfo.transform.gameObject);
        AddForceToTarget(gameObject, hitInfo.transform.gameObject);
        Object.Destroy(base.go);
    }

    protected override void OnEnergyDepleted()
    {
        Object.Destroy(base.go);
    }

    private void AddDamageToTarget(GameObject targetObject)
    {
        Vector3 position = targetObject.transform.position;
        if (targetObject == null)
        {
            return;
        }
        LiveMixin liveMixin = targetObject.GetComponent<LiveMixin>();
        if (!liveMixin)
        {
            liveMixin = Utils.FindEnabledAncestorWithComponent<LiveMixin>(targetObject);
        }
        if (liveMixin)
        {
            if (liveMixin.IsAlive())
            {
                liveMixin.TakeDamage(plasmaDamage, position, DamageType.Normal, null);
            }
        }
        else if (targetObject.GetComponent<BreakableResource>() != null)
        {
            targetObject.SendMessage("BreakIntoResources", null, SendMessageOptions.DontRequireReceiver);
        }
    }

    private void AddForceToTarget(GameObject sourceObject, GameObject targetObject)
    {
        Rigidbody rigidbody = targetObject.GetComponent<Rigidbody>();
        Vector3 forward = sourceObject.transform.forward;
        if (rigidbody != null)
        {
            rigidbody.AddForce(forward * 20f, ForceMode.Acceleration);
            return;
        }
        rigidbody = targetObject.GetComponentInChildren<Rigidbody>();
        if (rigidbody != null)
        {
            rigidbody.AddForce(forward * 20f, ForceMode.Acceleration);
        }
    }
}
