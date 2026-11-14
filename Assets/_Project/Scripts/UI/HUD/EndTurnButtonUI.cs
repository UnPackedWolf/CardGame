using UnityEngine;
using UnityEngine.UI;

public class EndTurnButtonUI : MonoBehaviour {
    
    [SerializeField] Button button;

    public void Start()
    {
        GameManager.Instance.OnGamePhaseChanged += OnGamePhaseChanged;
        button.onClick.AddListener(() => PlayerController.Instance.EndTurn());

        gameObject.SetActive(false);
    }

    void OnGamePhaseChanged(object sender, OnGamePhaseChangedArgs e)
    {
        if(e.newPhase == GamePhase.PlayerTurn) gameObject.SetActive(true);
        else gameObject.SetActive(false);
    }
}