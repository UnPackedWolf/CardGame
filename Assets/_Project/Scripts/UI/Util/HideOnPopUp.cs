using UnityEngine;

public class HideOnPopUp : MonoBehaviour
{
    bool wasActive;

    void Awake()
    {
        PopUpUI.OnPopUpShown += OnPopUpShown;
        PopUpUI.OnPopUpHidden += OnPopUpHidden;
    }

    void OnDestroy()
    {
        PopUpUI.OnPopUpShown -= OnPopUpShown;
        PopUpUI.OnPopUpHidden -= OnPopUpHidden;
    }

    void OnPopUpShown(object sender, System.EventArgs e)
    {
        wasActive = gameObject.activeSelf;
        gameObject.SetActive(false);
    }

    void OnPopUpHidden(object sender, System.EventArgs e)
    {
        gameObject.SetActive(wasActive);
    }
}