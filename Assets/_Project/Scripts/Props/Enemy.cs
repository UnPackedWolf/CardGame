using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour, IInteractCardTarget {
    
    public int MaxHealth => maxHealth;
    public int Health => currentHealth;
    public int Damage => damage;
    public int Column => column;

    [SerializeField] SoundEffect attackSound;
    [SerializeField] Vector2Int healthRange;
    [SerializeField] Vector2Int damageRange;
    [SerializeField] int healthPerLevel;
    [SerializeField] int damagePerLevel;
    [SerializeField] float turnTime;

    static readonly int attackHash = Animator.StringToHash("Attack");

    Animator animator;
    int maxHealth;
    int currentHealth;
    int damage;
    int column;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        int currentLevel = LevelManager.Instance.CurrentLevel;

        damage = Random.Range(damageRange.x, damageRange.y + 1) + damagePerLevel * currentLevel;
        maxHealth = Random.Range(healthRange.x, healthRange.y + 1) + healthPerLevel * currentLevel;
        currentHealth = maxHealth;
    }

    void Attack()
    {
        if(PlayerController.Instance == null) return;

        SfxManager.Instance.Play(attackSound);
        animator.SetTrigger(attackHash);
        PlayerController.Instance.TakeDamage(damage);
    }

    void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            GameManager.Instance.KillEnemy(this);
        }
    }

    public IEnumerator GiveTurn()
    {
        Attack();
        yield return new WaitForSeconds(turnTime);
    }

    public void SetColumn(int column)
    {
        this.column = column;
    }

    public bool IsValidTarget(Card card)
    {
        return card.CardSO.damage > 0;
    }

    public bool TryPlayCard(Card card)
    {
        if(card.CardSO.targetAllInColumn)
        {
            var targetEnemies = new List<Enemy>(GameManager.Instance.CurrentBattleEnemiesByColumn[column]);
            foreach(var enemy in targetEnemies)
                enemy.TakeDamage(card.CardSO.damage);

            PlayerController.Instance.Attack();
            return true; 
        }

        TakeDamage(card.CardSO.damage);
        PlayerController.Instance.Attack();
        return true;
    }

    public Transform GetTransform()
    {
        return transform;
    }
}