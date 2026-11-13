using UnityEngine;

public class HideOnPopUp : MonoBehaviour {

    bool cacheState = false;

    void Start()
    {
        PopUpUI.OnPopUpShown += OnPopUpShown;  
        PopUpUI.OnPopUpHidden += OnPopUpHidden;
        cacheState = gameObject.activeSelf;
    }

    void OnPopUpShown(object sender, System.EventArgs e)
    {
        cacheState = gameObject.activeSelf;
        gameObject.SetActive(false);
    }

    void OnPopUpHidden(object sender, System.EventArgs e)
    {
        gameObject.SetActive(cacheState);
    }

}