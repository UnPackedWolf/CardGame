using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class LevelManager : MonoBehaviour {
    
    public event EventHandler OnChoicesGenerated;
    public event EventHandler OnLocationChosen;

    public static LevelManager Instance { get; private set; }
    public IReadOnlyCollection<LocationDataSO> NextChoices => nextChoices;
    public LocationDataSO CurrentLocation => currentLocation;
    public int CurrentLevel => currentLevel;

    [SerializeField] LocationDataSO[] locationTypes;
    [SerializeField] LocationDataSO defaultLocation;
    [SerializeField] int maxChoices;

    LocationDataSO currentLocation;
    readonly List<LocationDataSO> nextChoices = new();
    readonly Dictionary<LocationType, float> currentChance = new();
    int currentLevel = 0;

    void Awake()
    {
        Instance = this;

        foreach (var loc in locationTypes)
            currentChance[loc.locationType] = loc.defaultChance;
    }

    void Start()
    {
        GameManager.Instance.OnGamePhaseChanged += OnGamePhaseChanged;

        GenerateNextChoices();
    }

    void OnGamePhaseChanged(object sender, OnGamePhaseChangedArgs e)
    {
        if(e.newPhase == GamePhase.BattleOver) GenerateNextChoices();
    }

    void GenerateNextChoices()
    {
        nextChoices.Clear();

        if (currentLevel == 0)
        {
            nextChoices.Add(defaultLocation);
            OnChoicesGenerated?.Invoke(this, EventArgs.Empty);
            return;
        } 

        if(currentLevel % 10 == 0)
        {
            LocationDataSO bossLocation = null;
            foreach (var loc in locationTypes)
                if (loc.locationType == LocationType.Boss) bossLocation = loc;

            nextChoices.Add(bossLocation);
            OnChoicesGenerated?.Invoke(this, EventArgs.Empty);
            return;
        }
        
        var ShuffledLocationTypes = Shuffle(new List<LocationDataSO>(locationTypes));
        foreach (var loc in ShuffledLocationTypes)
        {
            if (nextChoices.Count >= maxChoices) break;
            if (Random.value < currentChance[loc.locationType])
            {
                nextChoices.Add(loc);
                currentChance[loc.locationType] = loc.defaultChance;
            } 
            else
            {
                currentChance[loc.locationType] += loc.chanceIncreasePerLevel;
            }
        }

        if(nextChoices.Count < maxChoices)
            nextChoices.Add(defaultLocation);
        
        OnChoicesGenerated?.Invoke(this, EventArgs.Empty);
    }

    public void ChooseLocation(LocationDataSO locationDataSO)
    {
        currentLocation = locationDataSO;
        currentLevel++;
        
        PropSpawner.Instance.Spawn(currentLocation.locationType);
        OnLocationChosen?.Invoke(this, EventArgs.Empty);
    }

    List<T> Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
        return list;
    }

}