using System.Collections.Generic;
using UnityEngine;

public class PropSpawner : MonoBehaviour {
    
    public static PropSpawner Instance { get; private set; }
    public IReadOnlyDictionary<int, List<Enemy>> EnemiesByColumns => enemiesByColumns;

    [SerializeField] LocationDataSO[] tilePropDataSOs;
    [SerializeField] List<PropSpawnPoint> enemySpawnPoints;
    [SerializeField] Transform player;
    [SerializeField] Vector2 levelXRange;
    [SerializeField] Vector2 levelYRange;
    [SerializeField] float minPropXDistanceFromNpcs;
    [SerializeField] float minPropPosYDistanceFromNpcs;
    [SerializeField] float minPropNegYDistanceFromNpcs;
    [SerializeField] int maxPositionAttempts = 30;
    [SerializeField] Transform propsParent;

    readonly Dictionary<int, List<Enemy>> enemiesByColumns = new(){{0, new()}, {1, new()}, {2, new()}};
    readonly List<GameObject> props = new();
    List<PropSpawnPoint> freeEnemySpawnPoints;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        freeEnemySpawnPoints = new List<PropSpawnPoint>(enemySpawnPoints);
    }

    void Start()
    {
        Spawn(LocationType.Default);
    }

    public void Spawn(LocationType locationType)
    {
        Clear();
        LocationDataSO spawnDataSO = null;

        foreach (var data in tilePropDataSOs)
        {
            if (data.locationType == locationType)
            {
                spawnDataSO = data;
                break;
            }
        }

        if (spawnDataSO == null)
        {
            Debug.LogWarning($"No LocationDataSO found for {locationType}");
            return;
        }
        
        foreach (var data in spawnDataSO.spawnData)
        {
            if(LevelManager.Instance.CurrentLevel == 0) break; //no enemies on first level
            int amount = Random.Range(data.minAmount, data.maxAmount + 1);
            for (int i = 0; i < amount; i++)
            {
                var prefab = data.prefabs[Random.Range(0, data.prefabs.Length)];
                if (!data.isEnemy || freeEnemySpawnPoints.Count == 0) break;

                var spawnPoint = freeEnemySpawnPoints[Random.Range(0, freeEnemySpawnPoints.Count)];
                freeEnemySpawnPoints.Remove(spawnPoint);

                var enemyObj = spawnPoint.SpawnProp(prefab, true);
                var enemy = enemyObj.GetComponent<Enemy>();
                enemiesByColumns[enemy.Column].Add(enemy);
            }
        }

        foreach (var data in spawnDataSO.spawnData)
        {
            int amount = Random.Range(data.minAmount, data.maxAmount + 1);
            for (int i = 0; i < amount; i++)
            {
                var prefab = data.prefabs[Random.Range(0, data.prefabs.Length)];
                if (data.isEnemy) continue;

                if (!TryGetRandomPropPosition(out Vector2 pos))
                {
                    Debug.LogWarning($"Couldn't find a valid position for {prefab.name}, skipping.");
                    continue;
                }

                var prop = Instantiate(prefab, pos, Quaternion.identity, propsParent);
                props.Add(prop);
            }
        }

        GameManager.Instance.StartBattle(EnemiesByColumns);
    }

    bool TryGetRandomPropPosition(out Vector2 position)
    {
        for (int attempt = 0; attempt < maxPositionAttempts; attempt++)
        {
            position = new Vector2(
                Random.Range(levelXRange.x, levelXRange.y),
                Random.Range(levelYRange.x, levelYRange.y));

            if (IsValidPropPosition(position)) return true;
        }

        position = default;
        return false;
    }

    bool IsValidPropPosition(Vector2 pos)
    {
        List<Transform> npcs = new(){ player };
        foreach (var col in enemiesByColumns)
            foreach (var enemy in col.Value)
                npcs.Add(enemy.transform);

        foreach (var npc in npcs)
        {
            if (npc == null) continue;

            float dx = Mathf.Abs(pos.x - npc.position.x);
            float dy = pos.y - npc.position.y; // > 0: prop is above the NPC, < 0: prop is below (would cover it)

            float minY = dy >= 0 ? minPropPosYDistanceFromNpcs : minPropNegYDistanceFromNpcs;

            // Too close only if within the exclusion zone on BOTH axes
            if (dx < minPropXDistanceFromNpcs && Mathf.Abs(dy) < minY)
                return false;
        }
        return true;
    }

    void Clear()
    {
        foreach(var prop in props) 
            Destroy(prop);
        props.Clear();
        foreach (var col in enemiesByColumns)
            col.Value.Clear();

        freeEnemySpawnPoints = new List<PropSpawnPoint>(enemySpawnPoints);
    }
}