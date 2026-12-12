using UnityEngine;
using Object = UnityEngine.Object;

/// <summary>
/// Minimal replacements for Utils methods that the Living Large update removed. The Seamoth arms code
/// calls them as `Utils.X`; the call sites are switched to these with the same behaviour, not a rewrite.
/// Lives in the global namespace so every file can see it without a using.
/// </summary>
internal static class ApiShims
{
    // Utils.InstantiateDeactivated (removed): instantiate and leave inactive.
    public static GameObject InstantiateDeactivated(GameObject prefab, Transform parent, Vector3 position, Quaternion rotation)
    {
        GameObject go = Object.Instantiate(prefab, position, rotation, parent);
        go.SetActive(false);
        return go;
    }

    public static GameObject InstantiateDeactivated(GameObject prefab)
    {
        GameObject go = Object.Instantiate(prefab);
        go.SetActive(false);
        return go;
    }

    // Utils.GetEntityRoot (removed): the root object carrying the entity identifier.
    public static GameObject GetEntityRoot(GameObject go)
    {
        if (go == null)
        {
            return null;
        }

        PrefabIdentifier id = go.GetComponentInParent<PrefabIdentifier>();
        return id != null ? id.gameObject : go;
    }

    // Utils.SetIsKinematicAndUpdateInterpolation (removed).
    public static void SetIsKinematicAndUpdateInterpolation(Rigidbody rb, bool isKinematic, bool updateInterpolation)
    {
        if (rb == null)
        {
            return;
        }

        rb.isKinematic = isKinematic;
        if (updateInterpolation)
        {
            rb.interpolation = isKinematic ? RigidbodyInterpolation.None : RigidbodyInterpolation.Interpolate;
        }
    }

    // Utils.GetEncapsulatedAABB (removed): combined bounds of every renderer.
    public static Bounds GetEncapsulatedAABB(GameObject go, int layer = -1)
    {
        Renderer[] renderers = go.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
        {
            return new Bounds(go.transform.position, Vector3.zero);
        }

        Bounds b = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
        {
            b.Encapsulate(renderers[i].bounds);
        }

        return b;
    }

    // Utils.RaycastIntoSharedBuffer + Utils.sharedHitBuffer (removed).
    public static readonly RaycastHit[] sharedHitBuffer = new RaycastHit[64];

    public static int RaycastIntoSharedBuffer(Ray ray, float distance, int layerMask, QueryTriggerInteraction triggerInteraction)
    {
        return Physics.RaycastNonAlloc(ray, sharedHitBuffer, distance, layerMask, triggerInteraction);
    }

    // Utils.TraceFPSTargetPosition (removed): trace what the player is aiming at.
    //
    // The original always excluded the source vehicle so a Seamoth's arms could never hit the
    // Seamoth itself. Targeting.GetTarget's own ignore list cannot be trusted for that here (its
    // IsAncestorOf check reads inverted in the current build and it always fires from the main
    // camera), so raycast directly and drop every hit that belongs to the source.
    public static void TraceFPSTargetPosition(GameObject source, float maxDistance, ref GameObject hitGo, ref Vector3 hitPosition, bool useCamera)
    {
        GameObject result = null;
        float distance = maxDistance;
        bool hit = false;

        Transform cam = MainCamera.camera != null ? MainCamera.camera.transform : null;
        Ray ray = useCamera && cam != null
            ? new Ray(cam.position, cam.forward)
            : new Ray(source.transform.position, source.transform.forward);

        // Same mask as Targeting.GetTarget: skip triggers and the vehicle-only layer.
        int layerMask = ~((1 << LayerID.Trigger) | (1 << LayerID.OnlyVehicle));
        int numHits = Physics.RaycastNonAlloc(ray, sharedHitBuffer, maxDistance, layerMask, QueryTriggerInteraction.Collide);

        float best = float.MaxValue;
        for (int i = 0; i < numHits; i++)
        {
            RaycastHit raycastHit = sharedHitBuffer[i];
            Collider collider = raycastHit.collider;
            if (collider == null)
            {
                continue;
            }

            if (IsPartOf(source, collider))
            {
                continue;
            }

            int layer = collider.gameObject.layer;
            if (collider.isTrigger)
            {
                if (layer != LayerID.Useable)
                {
                    continue;
                }
            }
            else if (layer == LayerID.NotUseable)
            {
                continue;
            }

            if (raycastHit.distance < best)
            {
                best = raycastHit.distance;
                result = collider.gameObject;
                distance = raycastHit.distance;
                hit = true;
            }
        }

        Transform aim = Player.main.camRoot.GetAimingTransform();
        hitGo = hit ? result : null;
        hitPosition = aim.position + aim.forward * distance;
    }

    private static bool IsPartOf(GameObject source, Collider collider)
    {
        if (source == null)
        {
            return false;
        }

        Transform sourceTransform = source.transform;
        Transform hitTransform = collider.transform;
        // The game's Transform.IsAncestorOf(this child, ancestor) returns true when the *argument* is an
        // ancestor of the receiver, i.e. `X.IsAncestorOf(Y)` == "Y is an ancestor of X". We want "hit is
        // the source or a descendant of it", so the argument order is hitTransform.IsAncestorOf(source).
        return hitTransform == sourceTransform || hitTransform.IsAncestorOf(sourceTransform);
    }

    // Utils.LerpVector (removed).
    public static Vector3 LerpVector(Vector3 a, Vector3 b, float t)
    {
        return Vector3.Lerp(a, b, t);
    }
}
