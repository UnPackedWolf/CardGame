using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour {
    
    [SerializeField] Button pauseButton;
    [SerializeField] Button playButton;
    [SerializeField] Button restartButton;
    [SerializeField] Slider volumeSlider;
    [SerializeField] GameObject parent;
    [SerializeField] GameObject[] gameHud;

    bool isPauseMenu = false;

    void Start() {
        Show();
        restartButton.gameObject.SetActive(false);

        pauseButton.onClick.AddListener(() => Show());
        playButton.onClick.AddListener(() => StartGame());
        restartButton.onClick.AddListener(() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex));
        volumeSlider.onValueChanged.AddListener((value) => SfxManager.Instance.GlobalVolume = value);
        volumeSlider.value = SfxManager.Instance.GlobalVolume;
    }

    void Update() {
        if(!isPauseMenu) return;

        if (Input.GetKeyDown(KeyCode.Escape) && PopUpUI.IsPopUpActive == false) {
            if(parent.activeSelf) Hide();
            else Show();
        }
    }

    void StartGame() {
        if(isPauseMenu) {
            Hide();
            return;
        }

        Hide();
        playButton.GetComponentInChildren<TextMeshProUGUI>().text = "Resume";
        restartButton.gameObject.SetActive(true);
        isPauseMenu = true;
    }

    void Show() {
        foreach(var hud in gameHud) hud.SetActive(false);
        parent.SetActive(true);
    }

    void Hide() {
        foreach(var hud in gameHud) hud.SetActive(true);
        parent.SetActive(false);
    }
}