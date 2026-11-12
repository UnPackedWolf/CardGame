using TMPro;
using UnityEngine;

public class EnemyInfoUI : MonoBehaviour {
    
    [SerializeField] Enemy enemy;
    [SerializeField] TextMeshPro hpText;
    [SerializeField] TextMeshPro actionText;

    void Start() {
        hpText.text = $"{enemy.Health} / {enemy.MaxHealth}";
        actionText.text = enemy.Damage.ToString() + " ATK";
    }

    void Update()
    {
        hpText.text = $"{enemy.Health} / {enemy.MaxHealth}";
    }
}