using System.Collections;
using System.Collections.Generic;
using ECCLibrary;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TessopatherioIsReal;

public class TessopatherioSpawnManager : MonoBehaviour
{
    private bool graceTimerIsActive = false;

    private bool hasAttemptedSpawn = false;

    private float currentTimer = 0f;

    private float waitTime = 0f;

    public float gracePeriodMin = 15f;

    public float gracePeriodMax = 45f;

    private GameObject tessoPrefab = null;

    public GameObject spawnedTesso = null;

    public bool hasSpawnedTesso = false;

    public float spawnDistance = 300f;

    public Player player;

    public readonly Dictionary<string, float> BiomeSpawnChances = new Dictionary<string, float>
    {
        { "crashZone", 0.15f },
        { "kooshZone", 0.3f },
        { "mountains", 0.25f },
        { "underwaterIslands", 0.3f },
        { "bloodKelpTwo", 0.2f },
        { "dunes", 0.25f },
        { "seaTreaderPath", 0.4f },
        { "grandReef", 0.2f },
        { "CragField", 0.4f },
        { "sparseReef", 0.05f }
    };

    public static TessopatherioSpawnManager main { get; private set; }

    private void Start()
    {
        if (main == null)
        {
            main = this;
            player = Player.main;
            StartCoroutine(LoadTessoPrefab());
        }
        else
        {
            Destroy(this);
        }
    }

    private void Update()
    {
        if (player == null)
        {
            player = Player.main;
            if (player == null)
            {
                return;
            }
        }

        string biomeString = player.GetBiomeString();
        if (IsSpawnableBiome(biomeString))
        {
            if (hasSpawnedTesso || spawnedTesso != null || hasAttemptedSpawn)
            {
                return;
            }
            if (!graceTimerIsActive)
            {
                graceTimerIsActive = true;
                currentTimer = 0f;
                waitTime = Random.Range(gracePeriodMin, gracePeriodMax);
                return;
            }
            currentTimer += Time.deltaTime;
            if (currentTimer >= waitTime)
            {
                AttemptSpawn(biomeString);
            }
        }
        else
        {
            ResetSpawnLogic();
        }
    }

    private void AttemptSpawn(string biomeID)
    {
        if (tessoPrefab == null)
        {
            return;
        }
        hasAttemptedSpawn = true;
        graceTimerIsActive = false;
        float biomeSpawnChance = GetBiomeSpawnChance(biomeID);
        float value = Random.value;
        if (biomeSpawnChance > 0f && value <= biomeSpawnChance && TryGetSpawnPosition(player.transform.position, out Vector3 spawnPosition))
        {
            SpawnTesso(spawnPosition);
        }
    }

    public void SpawnTesso(Vector3 vector = default(Vector3))
    {
        if (tessoPrefab == null)
        {
            return;
        }
        hasSpawnedTesso = true;
        GameObject val = Object.Instantiate(tessoPrefab, vector, Quaternion.identity);
        if (val == null)
        {
            hasSpawnedTesso = false;
            return;
        }
        Radical.EnsureComponent<TessopatherioRandomBehavior>(val);
        spawnedTesso = val;
    }

    private void ResetSpawnLogic()
    {
        graceTimerIsActive = false;
        hasAttemptedSpawn = false;
        currentTimer = 0f;
    }

    private bool TryGetSpawnPosition(Vector3 playerPosition, out Vector3 spawnPosition)
    {
        spawnPosition = Vector3.zero;
        if (LargeWorld.main == null)
        {
            return false;
        }
        float num = 2000f;
        float num2 = Mathf.Abs(num - playerPosition.x);
        float num3 = Mathf.Abs(0f - num - playerPosition.x);
        float num4 = Mathf.Abs(num - playerPosition.z);
        float num5 = Mathf.Abs(0f - num - playerPosition.z);
        float num6 = Mathf.Min(new float[4] { num2, num3, num4, num5 });
        Vector3 val = ((num6 == num2) ? Vector3.right : ((num6 == num3) ? Vector3.left : ((num6 != num4) ? Vector3.back : Vector3.forward)));
        for (int i = 0; i < 10; i++)
        {
            Vector3 val2 = val * spawnDistance;
            Vector2 val3 = Random.insideUnitCircle * 50f;
            val2.x += val3.x;
            val2.z += val3.y;
            val2.y = Random.Range(-25f, 25f);
            spawnPosition = playerPosition + val2;
            string biome = LargeWorld.main.GetBiome(spawnPosition);
            if (spawnPosition.y < 0f && spawnPosition.y > -500f && IsSpawnableBiome(biome))
            {
                return true;
            }
        }
        return false;
    }

    public void OnRemoveTesso()
    {
        spawnedTesso = null;
        hasSpawnedTesso = false;
    }

    public bool IsSpawnableBiome(string biomeID)
    {
        return BiomeSpawnChances.ContainsKey(biomeID);
    }

    public float GetBiomeSpawnChance(string biomeID)
    {
        if (IsSpawnableBiome(biomeID))
        {
            BiomeSpawnChances.TryGetValue(biomeID, out float value);
            return value;
        }
        return 0f;
    }

    private IEnumerator LoadTessoPrefab()
    {
        CoroutineTask<GameObject> task = CraftData.GetPrefabForTechTypeAsync(Plugin.TessoPrefab.TechType, true);
        yield return task;
        tessoPrefab = task.GetResult();
    }
}
