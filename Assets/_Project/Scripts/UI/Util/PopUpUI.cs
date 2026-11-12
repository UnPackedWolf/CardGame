using System;
using UnityEngine;

public class PopUpUI : MonoBehaviour {
    
    public static event EventHandler OnPopUpShown, OnPopUpHidden;

    public void Show() {
        gameObject.SetActive(true);
        OnPopUpShown?.Invoke(this, EventArgs.Empty);
    }

    public void Hide() {
        gameObject.SetActive(false);
        OnPopUpHidden?.Invoke(this, EventArgs.Empty);
    }

}