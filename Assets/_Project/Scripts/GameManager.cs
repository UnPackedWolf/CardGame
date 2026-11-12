using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum GamePhase { PlayerTurn, EnemyTurn, BattleOver } 

public class OnGamePhaseChangedArgs : EventArgs { public GamePhase newPhase; public GamePhase oldPhase; }
public class GameManager : MonoBehaviour {

    public event EventHandler<OnGamePhaseChangedArgs> OnGamePhaseChanged;
    
    public static GameManager Instance { get; private set; }
    public IReadOnlyDictionary<int, List<Enemy>> CurrentBattleEnemiesByColumn => currentBattleEnemiesByColumn;
    public IReadOnlyList<Enemy> CurrentBattleEnemies => currentBattleEnemies;
    public GamePhase CurrentPhase => currentPhase;

    readonly List<Enemy> currentBattleEnemies = new();
    Dictionary<int, List<Enemy>> currentBattleEnemiesByColumn;
    GamePhase currentPhase = GamePhase.BattleOver;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        PlayerController.Instance.OnPlayerEndTurn += OnPlayerEndTurn;
    }

    void OnPlayerEndTurn()
    {
        if (currentPhase == GamePhase.PlayerTurn)
            SetPhase(GamePhase.EnemyTurn);
    }

    void SetPhase(GamePhase newPhase)
    {
        OnGamePhaseChanged?.Invoke(this, new OnGamePhaseChangedArgs { newPhase = newPhase, oldPhase = currentPhase });
        currentPhase = newPhase;

        if(newPhase == GamePhase.EnemyTurn)
            StartCoroutine(GiveEnemyTurn());
    }

    IEnumerator GiveEnemyTurn()
    {
        foreach(var enemy in currentBattleEnemies)
            yield return StartCoroutine(enemy.GiveTurn());
            
        SetPhase(GamePhase.PlayerTurn);
    }

    public void StartBattle(IReadOnlyDictionary<int, List<Enemy>> enemiesByColumn)
    {
        foreach(var column in enemiesByColumn)
            foreach(var enemy in column.Value)
                currentBattleEnemies.Add(enemy);

        if(currentBattleEnemies == null || currentBattleEnemies.Count <= 0)
        {
            SetPhase(GamePhase.BattleOver);
            return;
        }

        currentBattleEnemiesByColumn = new(enemiesByColumn);
        SetPhase(GamePhase.PlayerTurn);
    }

    public void KillEnemy(Enemy enemy)
    {
        currentBattleEnemies.Remove(enemy);
        currentBattleEnemiesByColumn[enemy.Column].Remove(enemy);
        Destroy(enemy.gameObject);

        if (currentBattleEnemies.Count <= 0) SetPhase(GamePhase.BattleOver);
    }

    public bool IsBattleActive()
    {
        return currentBattleEnemies != null && currentBattleEnemies.Count > 0;
    }
}