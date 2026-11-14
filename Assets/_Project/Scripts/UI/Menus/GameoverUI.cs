using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameoverUI : MonoBehaviour {
    
    [SerializeField] Button backToMenuButton;
    [SerializeField] GameObject parent;

    void Start() {
        PlayerController.Instance.OnPlayerKilled += () => parent.SetActive(true);
        backToMenuButton.onClick.AddListener(() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex));
    }

}