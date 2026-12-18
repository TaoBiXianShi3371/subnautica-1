using System.Linq;
using UWE;
using UnityEngine;

namespace TechPistol.Module;

internal class ExplosionBehaviour : MonoBehaviour
{
    protected void OnParticleCollision(GameObject target)
    {
        int count = UWE.Utils.OverlapSphereIntoSharedBuffer(
            target.transform.position,
            Main.SMLConfig.CannonExplosionSize,
            -1,
            QueryTriggerInteraction.UseGlobal);
        for (int i = 0; i < count; i++)
        {
            GameObject colliderObject = UWE.Utils.sharedColliderBuffer[i].gameObject;
            GameObject root = UWE.Utils.GetEntityRoot(colliderObject) ?? colliderObject;
            if (root.TryGetComponent(out LiveMixin liveMixin))
            {
                liveMixin.TakeDamage(PistolBehaviour.lastShotDamage, root.transform.position, DamageType.Explosive, null);
            }
            if (root.TryGetComponent(out BreakableResource breakable))
            {
                while (breakable.hitsToBreak > 0)
                {
                    breakable.HitResource();
                }
            }
            if (root.TryGetComponent(out Drillable drillable))
            {
                while (drillable.health.Sum() > 0f)
                {
                    drillable.OnDrill(root.transform.position, null, out GameObject hitObject);
                }
            }
        }
    }
}
