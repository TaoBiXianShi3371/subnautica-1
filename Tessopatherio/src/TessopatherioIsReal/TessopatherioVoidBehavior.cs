using System;
using ECCLibrary.Mono;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TessopatherioIsReal;

public class TessopatherioVoidBehavior : MonoBehaviour
{
    public Creature creature;

    public Player main;

    public SwimBehaviour swimBehaviour;

    public LastTarget lastTarget;

    public float maxDistanceToPlayer = 100f;

    public float DespawnDistance = 275f;

    public float updateInterval = 1f;

    public void Awake()
    {
        main = Player.main;
        creature = gameObject.GetComponent<Creature>();
        swimBehaviour = gameObject.GetComponent<SwimBehaviour>();
        AggressiveWhenSeeTarget[] allComponentsInChildren = gameObject.GetAllComponentsInChildren<AggressiveWhenSeeTarget>();
        foreach (AggressiveWhenSeeTarget val in allComponentsInChildren)
        {
            val.enabled = false;
        }
        AggressiveWhenSeePlayer component = gameObject.GetComponent<AggressiveWhenSeePlayer>();
        if (component != null)
        {
            component.enabled = false;
        }
        AggressiveToPilotingVehicle component2 = gameObject.GetComponent<AggressiveToPilotingVehicle>();
        if (component2 != null)
        {
            component2.enabled = false;
        }
        MeleeAttack component3 = gameObject.GetComponent<MeleeAttack>();
        if (component3 != null)
        {
            component3.enabled = false;
        }
        AttackLastTarget component4 = gameObject.GetComponent<AttackLastTarget>();
        if (component4 != null)
        {
            component4.enabled = false;
        }
        CreatureVoice component5 = gameObject.GetComponent<CreatureVoice>();
        if (component5 != null)
        {
            component5.minInterval = 35f;
            component5.maxInterval = 60f;
        }
        StayAtLeashPosition component6 = gameObject.GetComponent<StayAtLeashPosition>();
        if (component6 != null)
        {
            component6.enabled = false;
        }
        LargeWorldEntity component7 = gameObject.GetComponent<LargeWorldEntity>();
        if (component7 != null)
        {
            component7.cellLevel = LargeWorldEntity.CellLevel.Global;
        }
        InvokeRepeating("UpdateVoidBehavior", 0f, updateInterval);
    }

    public void UpdateVoidBehavior()
    {
        if (main == null)
        {
            main = Player.main;
            if (main == null)
            {
                return;
            }
        }
        float num = Vector3.Distance(main.transform.position, transform.position);
        if (num > DespawnDistance)
        {
            Object.Destroy(gameObject);
            return;
        }
        if (swimBehaviour == null)
        {
            return;
        }
        if (!IsVoidBiome(main.GetBiomeString()))
        {
            Retreat();
        }
        else if (num >= maxDistanceToPlayer)
        {
            Follow();
        }
    }

    public void Follow()
    {
        Vector3 val = transform.position - main.transform.position;
        Vector3 normalized = val.normalized;
        Vector3 val2 = main.transform.position + normalized * maxDistanceToPlayer;
        val2.y = Mathf.Min(val2.y, -30f);
        swimBehaviour.SwimTo(val2, 12f);
    }

    public void Retreat()
    {
        Vector3 val = transform.position - main.transform.position;
        Vector3 normalized = val.normalized;
        Vector3 val2 = transform.position + normalized * 50f;
        val2.y = Mathf.Min(val2.y, -20f);
        swimBehaviour.SwimTo(val2, 23f);
    }

    private bool IsVoidBiome(string biomeName)
    {
        return string.Equals(biomeName, "void", StringComparison.OrdinalIgnoreCase);
    }

    public void OnDestroy()
    {
        VoidGhostLeviathansSpawner val = VoidGhostLeviathansSpawner.main;
        if (val != null)
        {
            val.OnGhostLeviathanDestroyed(gameObject);
        }
        VoidGhostLeviathansSpawnerPatch.hasSpawnedTesso = false;
    }
}
