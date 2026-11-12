using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
[RequireComponent(typeof(LayoutElement))]
public class DraggableCardUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler {

    public RectTransform Rt => rectTransform;
    public LayoutElement LayoutElement => layoutElement;
    public CanvasGroup CanvasGroup => canvasGroup;
    public Card Card => card;

    [SerializeField] CardUI cardInfoUI;

    readonly Collider2D[] colBuffer = new Collider2D[32];
    readonly List<IInteractCardTarget> seenTargets = new(32);
    RectTransform rectTransform;
    LayoutElement layoutElement;
    Canvas canvas;
    CanvasGroup canvasGroup;

    Card card;
    Camera cam;
    List<SpriteRenderer> hoveredRenderers = new();

    public void Init(Card card) {
        this.card = card;
        cardInfoUI.Init(card.CardSO);

        cam = Camera.main;
        rectTransform = (RectTransform)transform;
        canvasGroup = GetComponent<CanvasGroup>();
        layoutElement = GetComponent<LayoutElement>();

        var cardSO = card.CardSO;
        card.OnCardRemoved += (_,_) => Destroy(gameObject);
        card.OnUsesLeftChanged += (_,_) => cardInfoUI.UseCountText.text = cardSO.useLimit > 0 ? card.UsesLeft.ToString() + " DR" : "";
    }

    public void OnBeginDrag(PointerEventData eventData) {
        if (canvas == null) canvas = GetComponentInParent<Canvas>().rootCanvas;
        canvasGroup.blocksRaycasts = false;
        layoutElement.ignoreLayout = true;
    }

    public void OnDrag(PointerEventData eventData) {
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;

        foreach(SpriteRenderer renderer in hoveredRenderers)
        {
            if(renderer != null) renderer.color = Color.white;
        }
        hoveredRenderers.Clear();

        TryGetTarget(eventData.position, out var target);
        if (target == null) return;

        foreach(SpriteRenderer renderer in target.GetTransform().GetComponentsInChildren<SpriteRenderer>())
        {
            renderer.color = Color.gray;
            hoveredRenderers.Add(renderer);
        }
    }

    public void OnEndDrag(PointerEventData eventData) {

        if (TryGetTarget(eventData.position, out var target))
        {
            card.TryUseCard(target);
        } 
        else if (TryGetCraftingUI(eventData, out var craftingUI) && card.CardSO.name != "InteractCard")
        {
            craftingUI.AddCardUI(this);
            return;
        }

        foreach(SpriteRenderer renderer in hoveredRenderers)
        {
            if(renderer != null) renderer.color = Color.white;
        }
        hoveredRenderers.Clear();

        canvasGroup.blocksRaycasts = true;
        layoutElement.ignoreLayout = false;
    }

    bool TryGetCraftingUI(PointerEventData eventData, out CardCraftingUI craftingUI) {
        craftingUI = null;
        var results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);
        foreach (var result in results) {
            if (result.gameObject.TryGetComponent(out craftingUI)) return true;
        }

        return false;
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