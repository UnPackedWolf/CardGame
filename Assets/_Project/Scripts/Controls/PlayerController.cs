using System;
using UnityEngine;

public class PlayerController : MonoBehaviour {

    public event Action OnPlayerEndTurn;
    public event Action OnPlayerKilled;

    public static PlayerController Instance { get; private set; }
    public int Health => health;
    public int Stamina => stamina;
    public int CurrentHealth => currentHealth;
    public int CurrentStamina => currentStamina;

    [SerializeField] int health;
    [SerializeField] int stamina;
    [SerializeField] SoundEffect attackSound;
    
    Animator animator;
    static readonly int attackHash = Animator.StringToHash("Attack");
    int currentHealth;
    int currentStamina;

    void Awake() {
        Instance = this;
        currentHealth = health;
        currentStamina = stamina;

        animator = GetComponentInChildren<Animator>();
    }

    void Start()
    {
        GameManager.Instance.OnGamePhaseChanged += OnGamePhaseChanged;
    }

    void OnGamePhaseChanged(object sender, OnGamePhaseChangedArgs e)
    {
        currentStamina = stamina;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)){
            EndTurn();
        } 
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

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0) {
            Destroy(gameObject);
            OnPlayerKilled?.Invoke();
        }
    }

    public void EndTurn()
    {
        OnPlayerEndTurn?.Invoke();
    }

}