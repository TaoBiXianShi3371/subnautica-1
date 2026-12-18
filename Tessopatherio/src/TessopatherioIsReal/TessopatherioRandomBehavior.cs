using UnityEngine;
using Object = UnityEngine.Object;

namespace TessopatherioIsReal;

public class TessopatherioRandomBehavior : MonoBehaviour
{
    public Creature creature;

    public Player player;

    public TessopatherioSpawnManager spawn;

    public SwimBehaviour swimBehaviour;

    public float maxDistanceToPlayer = 150f;

    public float DespawnDistance = 400f;

    public float behaviorUpdateInterval = 2f;

    public float minLeaveTime = 200f;

    public float maxLeaveTime = 300f;

    private bool isLeaving = false;

    private bool runComponentsEnabled = false;

    private AttackLastTarget ALT;

    private AvoidTerrain AT;

    private LastTarget LT;

    private AggressiveWhenSeeTarget[] aggressives;

    public void Awake()
    {
        player = Player.main;
        spawn = TessopatherioSpawnManager.main;
        swimBehaviour = gameObject.GetComponent<SwimBehaviour>();
        ALT = gameObject.GetComponent<AttackLastTarget>();
        AT = gameObject.GetComponent<AvoidTerrain>();
        LT = gameObject.GetComponent<LastTarget>();
        aggressives = gameObject.GetAllComponentsInChildren<AggressiveWhenSeeTarget>();
        StayAtLeashPosition component = gameObject.GetComponent<StayAtLeashPosition>();
        if (component != null)
        {
            component.enabled = false;
        }
        LargeWorldEntity component2 = gameObject.GetComponent<LargeWorldEntity>();
        if (component2 != null)
        {
            component2.cellLevel = LargeWorldEntity.CellLevel.Global;
        }
        float num = Random.Range(minLeaveTime, maxLeaveTime);
        Invoke("StartLeave", num);
        InvokeRepeating("UpdateRandomBehavior", 0f, behaviorUpdateInterval);
    }

    public void UpdateRandomBehavior()
    {
        if (player == null)
        {
            return;
        }
        float num = Vector3.Distance(player.transform.position, transform.position);
        if (num > DespawnDistance)
        {
            Object.Destroy(gameObject);
            return;
        }
        if (swimBehaviour == null)
        {
            return;
        }
        if (!isLeaving)
        {
            if (!IsSpawnableBiome(player.GetBiomeString()))
            {
                Retreat();
            }
            else if (num >= maxDistanceToPlayer)
            {
                Follow();
            }
        }
        else
        {
            Retreat();
        }
    }

    private bool IsSpawnableBiome(string biomeName)
    {
        if (spawn == null)
        {
            spawn = TessopatherioSpawnManager.main;
            if (spawn == null)
            {
                return false;
            }
        }
        return spawn.BiomeSpawnChances.ContainsKey(biomeName);
    }

    public void Follow()
    {
        if (!runComponentsEnabled)
        {
            setRunComponentsEnabled(true);
        }
        Vector3 val = transform.position - player.transform.position;
        Vector3 normalized = val.normalized;
        Vector3 val2 = player.transform.position + normalized * maxDistanceToPlayer;
        val2.y = Mathf.Min(val2.y, -30f);
        swimBehaviour.SwimTo(val2, 16f);
    }

    public void Retreat()
    {
        if (runComponentsEnabled)
        {
            setRunComponentsEnabled(false);
        }
        float num = 2000f;
        float num2 = 1000f;
        Vector3 position = transform.position;
        float num3 = Mathf.Abs(num - position.x);
        float num4 = Mathf.Abs(0f - num - position.x);
        float num5 = Mathf.Abs(num - position.z);
        float num6 = Mathf.Abs(0f - num - position.z);
        float num7 = Mathf.Min(new float[4] { num3, num4, num5, num6 });
        Vector3 val = position;
        if (num7 == num3)
        {
            val.x = num;
        }
        else if (num7 == num4)
        {
            val.x = 0f - num;
        }
        else if (num7 == num5)
        {
            val.z = num;
        }
        else
        {
            val.z = 0f - num - num2;
        }
        swimBehaviour.SwimTo(val, 25f);
    }

    private void setRunComponentsEnabled(bool enabled)
    {
        runComponentsEnabled = enabled;
        if (ALT != null)
        {
            ALT.enabled = enabled;
        }
        if (LT != null)
        {
            LT.enabled = enabled;
        }
        if (AT != null)
        {
            AT.enabled = enabled;
        }
        if (aggressives == null)
        {
            return;
        }
        foreach (AggressiveWhenSeeTarget val in aggressives)
        {
            if (val != null)
            {
                val.enabled = enabled;
            }
        }
    }

    public void StartLeave()
    {
        isLeaving = true;
    }

    public void OnDestroy()
    {
        TessopatherioSpawnManager main = TessopatherioSpawnManager.main;
        if (main != null)
        {
            main.OnRemoveTesso();
        }
    }
}
