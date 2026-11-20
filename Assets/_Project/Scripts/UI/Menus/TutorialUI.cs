using UnityEngine;
using UnityEngine.UI;

public class TutorialUI : MonoBehaviour {
    
    [SerializeField] GameObject[] pages;
    [SerializeField] PopUpUI parent;
    [SerializeField] Button nextButton;
    [SerializeField] Button prevButton;
    [SerializeField] Button tutorialButton;
    [SerializeField] Button closeButton;

    int currentPage = 0;

    void Start() {
        nextButton.onClick.AddListener(() => NextPage());
        prevButton.onClick.AddListener(() => PrevPage());
        closeButton.onClick.AddListener(() => parent.Hide());
        tutorialButton.onClick.AddListener(() => parent.Show());
    }

    void NextPage() {
        pages[currentPage].SetActive(false);
        currentPage = (currentPage + 1) % pages.Length;
        pages[currentPage].SetActive(true);
    }

    void PrevPage() {
        pages[currentPage].SetActive(false);
        currentPage = (currentPage - 1 + pages.Length) % pages.Length;
        pages[currentPage].SetActive(true);
    }

}