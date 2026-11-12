using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class CardCraftingUI : MonoBehaviour {
    
    [SerializeField] Button craftButton;
    [SerializeField] Button cancelButton;

    readonly List<DraggableCardUI> currentCards = new();
    RectTransform rt;

    void Start() {
        craftButton.onClick.AddListener(CraftCards);
        cancelButton.onClick.AddListener(ClearCards);

        rt = (RectTransform)transform;
    }

    public void AddCardUI(DraggableCardUI cardUI)
    {
        Vector3 targetCenter  = rt.TransformPoint(rt.rect.center);
        Vector3 elementCenter = cardUI.Rt.TransformPoint(cardUI.Rt.rect.center);

        cardUI.Rt.position += targetCenter - elementCenter;
        currentCards.Add(cardUI);
    }

    public void RemoveCardUI(DraggableCardUI cardUI)
    {
        cardUI.LayoutElement.ignoreLayout = false;
        cardUI.CanvasGroup.blocksRaycasts = true;
        currentCards.Remove(cardUI);
    }

    public void ClearCards()
    {
        foreach (var cardUI in currentCards)
        {
            if(cardUI == null) continue;
            cardUI.LayoutElement.ignoreLayout = false;
            cardUI.CanvasGroup.blocksRaycasts = true;
        }
        currentCards.Clear();
    }

    public void CraftCards()
    {
        if(CardManager.Instance.TryCraftCard(new List<Card>(currentCards.Select(x => x.Card))))
            ClearCards();
    }
}