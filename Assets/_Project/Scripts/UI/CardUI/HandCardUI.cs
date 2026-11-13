using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HandCardUI : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler {

    public Card Card => card;
    public Vector2 TargetPos { get; set; }
    public float TargetRot { get; set; }

    [SerializeField] SoundEffect cardHoverSound;
    [SerializeField] SoundEffect cardDropSound;
    [SerializeField] CardUI cardUI;
    [SerializeField] Image cardBody;
    [SerializeField] float moveSpeed = 15f;
    [SerializeField] float dragThreshold = 10f; // pixels moved before a press counts as a drag
    [SerializeField] float hoverLift = 60f; 
    [SerializeField] float hoverScale = 1.15f; 

    bool isCarried;
    bool clickHold;
    bool moved;
    bool isHovered;
    Vector2 pressPos;

    readonly Collider2D[] colBuffer = new Collider2D[32];
    readonly List<IInteractCardTarget> seenTargets = new(32);
    readonly List<SpriteRenderer> hoveredRenderers = new();
    CardHandUI handUI;
    RectTransform rt;
    Vector3 grabOffset;
    Camera cam;
    Camera uiCam;
    Card card;

    void Awake() {
        rt = (RectTransform)transform;
    }

    void OnDisable() {
        if (isCarried) EndCarry(false);

        isHovered = false;
        if(handUI.HoveredCard == this) handUI.HoveredCard = null;

        ClearHighlight();
    }

    void OnEnable()
    {
        if(!isCarried) cardBody.raycastTarget = true;
    }

    public void Init(Card card, CardHandUI handUI) {
        this.card = card;
        this.handUI = handUI;
        var cardSO = card.CardSO;

        cardUI.Init(cardSO);
        cam = Camera.main;

        card.OnUsesLeftChanged += (_,_) => cardUI.UseCountText.text = cardSO.useLimit > 0 ? card.UsesLeft.ToString() + " DR" : "";
    }

    void Update() {
        if (isCarried) {
            UpdateCarried();
            return;
        }

        Vector2 targetPos = TargetPos;
        float targetRot = TargetRot;
        float targetScale = 1f;

        if (isHovered) {
            targetPos += Vector2.up * hoverLift;
            targetRot = 0f;
            targetScale = hoverScale;
        }

        float k = 1f - Mathf.Exp(-moveSpeed * Time.unscaledDeltaTime);
        rt.anchoredPosition = Vector2.Lerp(rt.anchoredPosition, targetPos, k);
        rt.localRotation = Quaternion.Lerp(rt.localRotation, Quaternion.Euler(0, 0, targetRot), k);
        rt.localScale = Vector3.Lerp(rt.localScale, Vector3.one * targetScale, k);
    }

    // ---------- Hover ----------
    public void OnPointerEnter(PointerEventData e) {
        isHovered = true;
        handUI.HoveredCard = this;
        if (!isCarried) transform.SetAsLastSibling();

        SfxManager.Instance.Play(cardHoverSound);        
    }

    public void OnPointerExit(PointerEventData e) {
        isHovered = false;
        if(handUI.HoveredCard == this) handUI.HoveredCard = null;
        if (!isCarried && handUI != null) handUI.RefreshSiblingOrder();

        StartCoroutine(DisableRaycastTargetFor(0.25f));
    }

    // ---------- Pick up ----------
    public void OnPointerDown(PointerEventData e) {
        if(e.button != PointerEventData.InputButton.Left) return;

        isCarried = true;
        clickHold = false;
        moved = false;
        pressPos = e.position;
        uiCam = e.pressEventCamera;
        cardBody.raycastTarget = false;

        transform.SetAsLastSibling();
        rt.localRotation = Quaternion.identity;
        rt.localScale = Vector3.one;

        handUI.AddCarriedCard(this);

        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(handUI.Rt, e.position, uiCam, out var world))
            grabOffset = rt.position - world;
    }

    // ---------- Carry ----------
    void UpdateCarried() {
        Vector2 pos = PointerPosition;

        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(handUI.Rt, pos, uiCam, out var world))
            rt.position = world + grabOffset;

        if (!moved && (pos - pressPos).sqrMagnitude > dragThreshold * dragThreshold)
            moved = true;

        bool isOneCardCarried = handUI.CarriedCards.Count == 1;
        if(isOneCardCarried) UpdateHighlight(pos);

        if (CancelPressed) {
            EndCarry(false);
        } else if (CraftPressed) {  
            handUI.ConfirmCraft();
        } else if (clickHold) {
            if (LeftPressed && handUI.HoveredCard == null) // second click drops if not hovering another card
                EndCarry(isOneCardCarried);  
        } else if (LeftReleased) {
            if (moved) EndCarry(isOneCardCarried);
            else clickHold = true;
        }
    }

    void EndCarry(bool tryUse) {
        isCarried = false;
        clickHold = false;
        StartCoroutine(DisableRaycastTargetFor(0.25f));
        
        handUI.RemoveCarriedCard(this);

        if (tryUse && TryGetTarget(PointerPosition, out var target))
            card.TryUseCard(target);

        ClearHighlight();
        handUI.RefreshSiblingOrder();
    }

    static Vector2 PointerPosition => Input.mousePosition;
    static bool LeftPressed        => Input.GetMouseButtonDown(0);
    static bool LeftReleased       => Input.GetMouseButtonUp(0);
    static bool CancelPressed      => Input.GetKeyDown(KeyCode.Escape);
    static bool CraftPressed       => Input.GetMouseButtonDown(1);
 
    // ---------- Targeting ----------
    void UpdateHighlight(Vector2 screenPos) {
        ClearHighlight();

        if (!TryGetTarget(screenPos, out var target)) return;

        foreach (SpriteRenderer renderer in target.GetTransform().GetComponentsInChildren<SpriteRenderer>()) {
            renderer.color = Color.gray;
            hoveredRenderers.Add(renderer);
        }
    }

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

    IEnumerator DisableRaycastTargetFor(float duration) {
        cardBody.raycastTarget = false;
        yield return new WaitForSeconds(duration);
        if(!isCarried) cardBody.raycastTarget = true;
    }
}