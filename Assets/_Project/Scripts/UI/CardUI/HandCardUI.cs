using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class HandCardUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler {

    public Card Card => card;
    public Vector2 TargetPos { get; set; }
    public float TargetRot { get; set; }

    [SerializeField] CardUI cardUI;
    [SerializeField] float moveSpeed = 15f;

    bool isDragging;
    readonly Collider2D[] colBuffer = new Collider2D[32];
    readonly List<IInteractCardTarget> seenTargets = new(32);
    readonly List<SpriteRenderer> hoveredRenderers = new();
    RectTransform rt;
    RectTransform parentRect;
    Vector3 grabOffset;
    Camera cam;
    Card card;

    void Awake() {
        rt = (RectTransform)transform;
    }

    void OnDisable() {
        ClearHighlight();
    }

    public void Init(Card card) {
        this.card = card;
        var cardSO = card.CardSO;
        cardUI.Init(cardSO);

        card.OnUsesLeftChanged += (_,_) => cardUI.UseCountText.text = cardSO.useLimit > 0 ? card.UsesLeft.ToString() + " DR" : "";
        cam = Camera.main;
    }

    void Update() {
        if (isDragging) return;
        
        float k = 1f - Mathf.Exp(-moveSpeed * Time.unscaledDeltaTime);
        rt.anchoredPosition = Vector2.Lerp(rt.anchoredPosition, TargetPos, k);
        rt.localRotation = Quaternion.Lerp(rt.localRotation, Quaternion.Euler(0, 0, TargetRot), k);
    }

    // ---------- Drag ----------
    public void OnBeginDrag(PointerEventData e) {
        isDragging = true;
        parentRect = (RectTransform)transform.parent;
        transform.SetAsLastSibling();
        rt.localRotation = Quaternion.identity;

        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(parentRect, e.position, e.pressEventCamera, out var world))
            grabOffset = rt.position - world;
    }

    public void OnDrag(PointerEventData e) {
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(parentRect, e.position, e.pressEventCamera, out var world))
            rt.position = world + grabOffset;

        ClearHighlight();

        if (!TryGetTarget(e.position, out var target)) return;

        foreach (SpriteRenderer renderer in target.GetTransform().GetComponentsInChildren<SpriteRenderer>()) {
            renderer.color = Color.gray;
            hoveredRenderers.Add(renderer);
        }
    }

    public void OnEndDrag(PointerEventData e) {
        isDragging = false; // Update() lerps it back to its hand slot

        if (TryGetTarget(e.position, out var target))
            card.TryUseCard(target);

        ClearHighlight();
        parentRect.GetComponent<CardHandUI>()?.RefreshSiblingOrder();
    }

    // ---------- Targeting ----------
    void ClearHighlight() {
        foreach (SpriteRenderer renderer in hoveredRenderers) {
            if (renderer != null) renderer.color = Color.white;
        }
        hoveredRenderers.Clear();
    }

    bool TryGetTarget(Vector2 screenPos, out IInteractCardTarget target) {
        Vector2 boxSize = Vector2.one * 2f;

        target = null;
        if (cam == null) cam = Camera.main;

        Vector2 worldPos = cam.ScreenToWorldPoint(screenPos);

        var filter = ContactFilter2D.noFilter;

        int count = Physics2D.OverlapBox(
            worldPos,
            boxSize,
            cam.transform.eulerAngles.z,
            filter,
            colBuffer);

        seenTargets.Clear();
        float bestSqrDist = float.MaxValue;

        for (int i = 0; i < count; i++) {
            var col = colBuffer[i];
            var candidate = col.GetComponentInParent<IInteractCardTarget>();
            if (candidate == null || seenTargets.Contains(candidate) || !candidate.IsValidTarget(card)) continue;
            seenTargets.Add(candidate);

            Vector3 sp = cam.WorldToScreenPoint(col.bounds.center);
            if (sp.z < 0f) continue;

            float sqrDist = ((Vector2)sp - screenPos).sqrMagnitude;
            if (sqrDist < bestSqrDist) {
                bestSqrDist = sqrDist;
                target = candidate;
            }
        }

        return target != null;
    }
}