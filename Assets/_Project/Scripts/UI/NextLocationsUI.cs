using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NextLocationsUI : MonoBehaviour
{
    [SerializeField] GameObject parent;
    [SerializeField] List<Button> nextLocationButtons;

    List<LocationDataSO> currentChoices;

    void Start()
    {
        LevelManager.Instance.OnChoicesGenerated += OnChoicesGenerated;
        for(int i = 0; i < nextLocationButtons.Count; i++)
        {
            int captureIndex = i;
            nextLocationButtons[i].onClick.AddListener(() => PickChoice(currentChoices[captureIndex]));
        }
        if(currentChoices == null)
        {
            currentChoices = new List<LocationDataSO>(LevelManager.Instance.NextChoices);
            Show();
        }  
    }

    void OnChoicesGenerated(object sender, System.EventArgs e)
    {
        currentChoices = new List<LocationDataSO>(LevelManager.Instance.NextChoices);
        Show();
    }

    void Show()
    {
        parent.SetActive(true);

        foreach (var button in nextLocationButtons)
            button.gameObject.SetActive(false);

        for(int i = 0; i < currentChoices.Count; i++)
        {
            nextLocationButtons[i].gameObject.SetActive(true);
            var choise = currentChoices[i];
            var text = nextLocationButtons[i].GetComponentInChildren<TextMeshProUGUI>();
            text.text = choise.locationName;
        }
    }

    void PickChoice(LocationDataSO choise)
    {
        parent.SetActive(false);
        LevelManager.Instance.ChooseLocation(choise);
    }
}