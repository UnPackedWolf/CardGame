using System;
using TMPro;
using UnityEngine;

public class LevelUI : MonoBehaviour {
    
    [SerializeField] TextMeshProUGUI levelText;

    void Start() {
        levelText.gameObject.SetActive(false);
        LevelManager.Instance.OnLocationChosen += OnLocationChosen;
    }

    void OnLocationChosen(object sender, EventArgs e) {
        levelText.gameObject.SetActive(true);
        levelText.text = $"Stage {LevelManager.Instance.CurrentLevel}";
    }
}