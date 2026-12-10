using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlayerController : MonoBehaviour, IInteractCardTarget {

    public event Action OnPlayerEndTurn;
    public event Action OnPlayerKilled;

    static readonly int attackHash = Animator.StringToHash("Attack");

    public static PlayerController Instance { get; private set; }
    public int Health => health;
    public int Stamina => stamina;
    public int CurrentHealth => currentHealth;
    public int CurrentStamina => currentStamina;

    [SerializeField] int health;
    [SerializeField] int stamina;
    [SerializeField] SoundEffect attackSound;
    
    Animator animator;
    Dictionary<EquipmentType, Card> equippedCardByType;
    
    int currentHealth;
    int currentStamina;

    void Awake() {
        Instance = this;
        currentHealth = health;
        currentStamina = stamina;

        animator = GetComponentInChildren<Animator>();

        equippedCardByType = new();
        foreach(EquipmentType equipmentType in (EquipmentType[])Enum.GetValues(typeof(EquipmentType)))
        {
            equippedCardByType[equipmentType] = null;
        }
    }

    void Start()
    {
        GameManager.Instance.OnGamePhaseChanged += OnGamePhaseChanged;
    }

    void OnGamePhaseChanged(object sender, OnGamePhaseChangedArgs e)
    {
        currentStamina = stamina;
    }

    public void Attack()
    {
        animator.SetTrigger(attackHash);
        SfxManager.Instance.Play(attackSound);
    }

    public void ReduceStamina(int amount)
    {
        currentStamina -= amount;
    }

    public void AddStamina(int amount)
    {
        currentStamina += amount;
    }

    public void TakeDamage(int damage)
    {
        var damageBlock = 0;
        foreach(var type in equippedCardByType.Keys.ToList()) {
            if(equippedCardByType[type] == null) continue;
            var equippedCard = equippedCardByType[type];

            damageBlock += equippedCard.CardSO.blockValue;
            equippedCard.UsesLeft -= 1;
            if(equippedCard.UsesLeft < 0)
                equippedCardByType[type] = null;
        }

        currentHealth -= Math.Max(damage - damageBlock, 0);
        if (currentHealth <= 0) {
            Destroy(gameObject);
            OnPlayerKilled?.Invoke();
        }
    }

    public void EndTurn()
    {
        OnPlayerEndTurn?.Invoke();
    }

    public bool IsValidTarget(Card card) {
        if(card.CardSO.blockValue > 0) return true;
        
        return false;
    }

    public bool TryPlayCard(Card card) {
        if(equippedCardByType[card.CardSO.equipmentType] != null) return false;

        equippedCardByType[card.CardSO.equipmentType] = card;
        CardManager.Instance.RemoveCard(card);

        return true;
    }

    public Transform GetTransform() {
        return transform;
    }
}