using System.Collections;
using TMPro;
using UnityEngine;

public class PopUpMessageUI : MonoBehaviour {
    
    public static PopUpMessageUI Instance { get; private set; }

    [SerializeField] TextMeshProUGUI messageText;
    [SerializeField] float duration;

    Coroutine currentRoutine;

    void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(this);
        } else {
            Instance = this;
        }
    }

    public void ShowMessage(string message)
    {
        if(currentRoutine != null) StopCoroutine(currentRoutine);
        currentRoutine = StartCoroutine(ShowMessageRoutine(message));
    }

    IEnumerator ShowMessageRoutine(string message)
    {
        messageText.text = message;
        yield return new WaitForSeconds(duration);
        messageText.text = "";
        currentRoutine = null;
    }

}