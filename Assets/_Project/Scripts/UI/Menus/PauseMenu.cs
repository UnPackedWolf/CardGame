using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour {
    
    [SerializeField] Button pauseButton;
    [SerializeField] Button playButton;
    [SerializeField] Button quitButton;
    [SerializeField] Slider volumeSlider;
    [SerializeField] GameObject parent;
    [SerializeField] GameObject[] gameHud;

    bool isPauseMenu = false;

    void Start() {
        Show();

        pauseButton.onClick.AddListener(() => Show());
        playButton.onClick.AddListener(() => StartGame());
        quitButton.onClick.AddListener(() => Application.Quit());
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
        quitButton.GetComponentInChildren<TextMeshProUGUI>().text = "Back to menu";
        quitButton.onClick.RemoveAllListeners();
        quitButton.onClick.AddListener(() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex));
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