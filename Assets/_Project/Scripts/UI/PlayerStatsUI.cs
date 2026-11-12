using TMPro;
using UnityEngine;

public class PlayerStatsUI : MonoBehaviour {
    
    [SerializeField] TextMeshPro healthText;
    [SerializeField] TextMeshPro staminaText;

    void Update()
    {
        var player = PlayerController.Instance;
        healthText.text = $"{player.CurrentHealth}/{player.Health} HP";
        staminaText.text = $"{player.CurrentStamina}/{player.Stamina} SP";
    }

}