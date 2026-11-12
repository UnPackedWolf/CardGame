using UnityEngine;
using UnityEngine.EventSystems;

public class SoundOnClick : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] SoundEffect clickSound;

    public void OnPointerClick(PointerEventData eventData)
    {
        SfxManager.Instance.Play(clickSound);
    }
}