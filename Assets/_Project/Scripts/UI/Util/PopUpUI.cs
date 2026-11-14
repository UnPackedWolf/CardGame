using System;
using UnityEngine;

public class PopUpUI : MonoBehaviour {
    
    public static event EventHandler OnPopUpShown, OnPopUpHidden;
    public static bool IsPopUpActive = false;

    public void Show() {
        if(IsPopUpActive || gameObject.activeSelf) return;

        gameObject.SetActive(true);
        IsPopUpActive = true;

        OnPopUpShown?.Invoke(this, EventArgs.Empty);
    }

    public void Hide() {
        if(gameObject.activeSelf == false) return;

        gameObject.SetActive(false);
        IsPopUpActive = false;

        OnPopUpHidden?.Invoke(this, EventArgs.Empty);
    }

}