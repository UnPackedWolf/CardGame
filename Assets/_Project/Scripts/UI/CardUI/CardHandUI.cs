using System.Collections.Generic;
using UnityEngine;

public class CardHandUI : MonoBehaviour {

    public IReadOnlyList<HandCardUI> CarriedCards => carriedCards;
    public RectTransform Rt => rt;

    public HandCardUI HoveredCard { get; set; }

    [SerializeField] HandCardUI cardPrefab;
    [SerializeField] float cardSpacing = 140f;
    [SerializeField] float maxHandWidth = 1000f;
    [SerializeField] float maxArcAngle = 20f;
    [SerializeField] float arcHeight = 50f;

    readonly List<HandCardUI> cards = new();
    readonly List<HandCardUI> carriedCards = new();
    RectTransform rt;

    void Awake() {
        rt = (RectTransform)transform;
    }

    void Start()
    {
        CardManager.Instance.OnCardAdded += OnCardAdded;
        if(cards.Count == 0 && CardManager.Instance.Cards.Count > 0)
            foreach(var card in CardManager.Instance.Cards) AddCard(card);
    }

    void OnCardAdded(object sender, OnCardAddedArgs e)
    {
        AddCard(e.card);
    }

    HandCardUI AddCard(Card card) {
        var cardUI = Instantiate(cardPrefab, transform);
        cardUI.Init(card, this);
        cards.Add(cardUI);
        Layout();

        card.OnCardRemoved += (_, _) => RemoveCard(cardUI);
        return cardUI;
    }

    void RemoveCard(HandCardUI card) {
        cards.Remove(card);
        Destroy(card.gameObject);
        Layout();
    }

    void Layout() {
        int n = cards.Count;
        if (n == 0) return;

        float width = Mathf.Min(cardSpacing * (n - 1), maxHandWidth);
        float angleRange = maxArcAngle * Mathf.Min(1f, n / 5f);

        for (int i = 0; i < n; i++) {
            float t = n == 1 ? 0f : (i / (float)(n - 1)) * 2f - 1f; // -1 .. 1
            cards[i].TargetPos = new Vector2(t * width * 0.5f, -arcHeight * t * t);
            cards[i].TargetRot = -t * angleRange;
        }
        RefreshSiblingOrder();
    }

    public void ConfirmCraft()
    {
        List<Card> materials = new();
        foreach(var card in carriedCards) 
            materials.Add(card.Card);
        CardManager.Instance.TryCraftCard(materials);
    }

    public void RefreshSiblingOrder() {
        for (int i = 0; i < cards.Count; i++)
            cards[i].transform.SetSiblingIndex(i);
    }

    public void AddCarriedCard(HandCardUI card) {
        carriedCards.Add(card);
    }

    public void RemoveCarriedCard(HandCardUI card) {
        carriedCards.Remove(card);
    }

}