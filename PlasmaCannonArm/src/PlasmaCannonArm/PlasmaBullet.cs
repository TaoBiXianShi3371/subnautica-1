using UnityEngine;
using UnityEngine.Rendering;

namespace PlasmaCannonArm;

public class PlasmaBullet : Bullet
{
    private const float BaseDamage = 100f;
    private const float ChargeDamageBonus = 200f;
    private const float BaseSpeed = 50f;
    private const float ChargeSpeedBonus = 50f;
    private const float BaseLifeTime = 2f;
    private const float ChargeLifeTimeBonus = 1f;

    private int chargeLevel;

    protected override bool speedDependsOnEnergy => false;

    /// <summary>Applied before Shoot: each charge level adds +200 damage, +50 m/s, +1 s lifetime.</summary>
    public void SetChargeLevel(int level)
    {
        chargeLevel = level;
    }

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

        TrailRenderer trail = gameObject.AddComponent<TrailRenderer>();
        trail.shadowCastingMode = ShadowCastingMode.On;
        trail.material = Object.Instantiate(Main.plasma_Material);
        trail.alignment = LineAlignment.View;
        trail.material.color = Color.green;
        trail.startWidth = 0.18f;
        trail.endWidth = 0f;
        trail.time = 0.3f;
    }

    public override void Shoot(Vector3 position, Quaternion rotation, float speed, float lifeTime)
    {
        base.Shoot(position, rotation,
            BaseSpeed + ChargeSpeedBonus * chargeLevel + speed,
            BaseLifeTime + ChargeLifeTimeBonus * chargeLevel);
    }

    protected override void OnHit(RaycastHit hitInfo)
    {
        AddDamageToTarget(hitInfo.transform.gameObject);
        AddForceToTarget(hitInfo.transform.gameObject);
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
                liveMixin.TakeDamage(BaseDamage + ChargeDamageBonus * chargeLevel, position, DamageType.Normal, null);
            }
        }
        else if (targetObject.GetComponent<BreakableResource>() != null)
        {
            targetObject.SendMessage("BreakIntoResources", null, SendMessageOptions.DontRequireReceiver);
        }
    }

    private void AddForceToTarget(GameObject targetObject)
    {
        Rigidbody rigidbody = targetObject.GetComponent<Rigidbody>();
        Vector3 force = transform.forward * 20f;
        if (rigidbody == null)
        {
            rigidbody = targetObject.GetComponentInChildren<Rigidbody>();
        }
        if (rigidbody != null)
        {
            rigidbody.AddForce(force, ForceMode.Acceleration);
        }
    }
}
