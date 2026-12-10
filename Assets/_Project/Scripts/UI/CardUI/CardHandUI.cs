using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardHandUI : MonoBehaviour {

    public RectTransform Rt => rt;

    public HandCardUI HoveredCard { get; set; }

    [SerializeField] HandCardUI cardPrefab;
    [SerializeField] GridLayoutGroup craftingUILayout;
    [SerializeField] Button confirmCraft;
    [SerializeField] float cardSpacing = 140f;
    [SerializeField] float maxHandWidth = 1000f;
    [SerializeField] float maxArcAngle = 20f;
    [SerializeField] float arcHeight = 50f;
    [SerializeField] float holdDurationToCraft = 0.5f;

    readonly Dictionary<Card, HandCardUI> cardUIByCard = new();
    readonly List<HandCardUI> cardUIs = new();
    readonly List<HandCardUI> pendingMaterials = new();
    RectTransform rt;
    Image craftingUIBackground;
    float holdDurationToCraftTimer;
    bool rightClickHeld = false;

    void Awake() {
        rt = (RectTransform)transform;
    }

    void Start()
    {
        craftingUIBackground = craftingUILayout.GetComponent<Image>();

        CardManager.Instance.OnCardAdded += OnCardAdded;
        CardManager.Instance.OnCardRemoved += OnCardRemoved;

        if(cardUIs.Count == 0 && CardManager.Instance.Cards.Count > 0)
            foreach(var card in CardManager.Instance.Cards) AddCard(card);

        confirmCraft.onClick.AddListener(() => ConfirmCraft());
    }

    void Update() {
        if(pendingMaterials.Count == 0) return;

        if(Input.GetMouseButtonDown(1)) rightClickHeld = true;
        if (Input.GetMouseButtonUp(1)) {
            rightClickHeld = false;
            holdDurationToCraftTimer = 0f;
        }

        if (rightClickHeld) {
            holdDurationToCraftTimer += Time.deltaTime;
            if(holdDurationToCraftTimer > holdDurationToCraft) {
                holdDurationToCraftTimer = 0f;
                rightClickHeld = false;
                ConfirmCraft();
            }
        }
    }

    void OnCardAdded(object sender, OnCardAddedArgs e)
    {
        AddCard(e.card);
    }

    void OnCardRemoved(object sender, OnCardRemovedArgs e) {
        RemoveCard(cardUIByCard[e.card]);
    }

    HandCardUI AddCard(Card card) {
        var cardUI = Instantiate(cardPrefab, transform);
        cardUI.Init(card, this);
        cardUIs.Add(cardUI);
        cardUIByCard[card] = cardUI;
        Layout();

        return cardUI;
    }

    void RemoveCard(HandCardUI card) {
        if (card.MaterialIndex >= 0) RemoveMaterial(card);
        cardUIs.Remove(card);
        Destroy(card.gameObject);
        
        Layout();
    }

    void Layout() {
        int n = cardUIs.Count;
        if (n == 0) return;

        float width = Mathf.Min(cardSpacing * (n - 1), maxHandWidth);
        float angleRange = maxArcAngle * Mathf.Min(1f, n / 5f);

        for (int i = 0; i < n; i++) {
            var card = cardUIs[i];

            if(card.IsMaterial) {
                var slot = (RectTransform)craftingUILayout.transform.GetChild(card.MaterialIndex);
                Vector3 world = slot.TransformPoint(slot.rect.center);
                Vector3 local = rt.InverseTransformPoint(world);
                card.TargetPos = local;
                card.TargetRot = 0f;
                continue;
            }

            float t = n == 1 ? 0f : (i / (float)(n - 1)) * 2f - 1f; // -1 .. 1
            card.TargetPos = new Vector2(t * width * 0.5f, -arcHeight * t * t);
            card.TargetRot = -t * angleRange;
        }
        RefreshSiblingOrder();
    }

    void ConfirmCraft()
    {
        List<Card> materials = new();
        foreach(var card in pendingMaterials) 
            materials.Add(card.Card);

        if (CardManager.Instance.TryCraftCard(materials)) {
            craftingUIBackground.enabled = false;
            confirmCraft.gameObject.SetActive(false);
        } else {
            PopUpMessageUI.Instance.ShowMessage("Invalid Blueprint");
        }
    }

    public void RefreshSiblingOrder() {
        for (int i = 0; i < cardUIs.Count; i++)
            cardUIs[i].transform.SetSiblingIndex(i);
    }

    public void AddMaterial(HandCardUI cardUI) {
        pendingMaterials.Add(cardUI);
        cardUI.MaterialIndex = pendingMaterials.Count - 1;

        craftingUIBackground.enabled = true;
        confirmCraft.gameObject.SetActive(true);

        Layout();
    }

    public void RemoveMaterial(HandCardUI cardUI) {
        pendingMaterials.Remove(cardUI);
        cardUI.MaterialIndex = -1;

        for(int i = 0; i < pendingMaterials.Count; i++) 
            pendingMaterials[i].MaterialIndex = i;

        if(pendingMaterials.Count <= 0) {
            craftingUIBackground.enabled = false;
            confirmCraft.gameObject.SetActive(false);
        }

        Layout();
    }

}