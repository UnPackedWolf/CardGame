using System;
using UnityEngine;

public enum LocationType { Default, Elite, Boss, Treasure }

[Serializable]
public class PropSpawnData
{
    public GameObject[] prefabs;
    public int minAmount;
    public int maxAmount;
    public bool isEnemy;
}

[CreateAssetMenu(menuName = "ScriptableObjects/LocationData")]
public class LocationDataSO : ScriptableObject {
    public LocationType locationType;
    public PropSpawnData[] spawnData;
    public string locationName;
    public float defaultChance;
    public float chanceIncreasePerLevel;
}