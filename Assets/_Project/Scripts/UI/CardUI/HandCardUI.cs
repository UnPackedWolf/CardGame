using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HandCardUI : MonoBehaviour, IPointerDownHandler, IPointerEnterHandler, IPointerExitHandler {

    static Vector2 PointerPosition => Input.mousePosition;
    static bool LeftPressed        => Input.GetMouseButtonDown(0);
    static bool LeftReleased       => Input.GetMouseButtonUp(0);
    static bool RightPressed       => Input.GetMouseButtonDown(1);

    public Card Card => card;
    public bool IsMaterial => MaterialIndex >= 0;
    public Vector2 TargetPos { get; set; }
    public float TargetRot { get; set; }
    public int MaterialIndex { get; set; } = -1;

    [SerializeField] SoundEffect cardHoverSound;
    [SerializeField] CardUI cardUI;
    [SerializeField] Image cardBody;
    [SerializeField] float moveSpeed = 15f;
    [SerializeField] float dragThreshold = 10f; // pixels moved before a press counts as a drag
    [SerializeField] float hoverLift = 60f; 
    [SerializeField] float hoverScale = 1.15f; 
    [SerializeField] float centerSpeed = 20f;        // how fast the card's center snaps to the pointer
    [SerializeField] float shrinkStartY = 0.3f;      // normalized screen height where shrinking begins
    [SerializeField] float shrinkEndY = 0.8f;        // normalized screen height where it reaches min scale
    [SerializeField] float minCarriedScale = 0.6f;   // smallest scale while carried
    [SerializeField] float scaleSpeed = 15f;
    [SerializeField] float materialScale = 0.66f;
    
    readonly Collider2D[] colBuffer = new Collider2D[32];
    readonly List<IInteractCardTarget> seenTargets = new(32);
    readonly List<SpriteRenderer> hoveredRenderers = new();
    CardHandUI handUI;
    RectTransform rt;
    Vector3 grabOffset;
    Camera cam;
    Camera uiCam;
    Card card;
    Vector2 pressPos;
    bool isCarried;
    bool clickHold;
    bool moved;
    bool isHovered;

    void Awake() {
        rt = (RectTransform)transform;
    }
    
    void OnDisable() {
        if (isCarried) EndCarry(false);

        isHovered = false;
        if(handUI.HoveredCard == this) handUI.HoveredCard = null;

        ClearHighlight();
    }

    void OnEnable() {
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

        if(IsMaterial) {
            targetScale = materialScale;
        }

        float k = 1f - Mathf.Exp(-moveSpeed * Time.unscaledDeltaTime);
        rt.anchoredPosition = Vector2.Lerp(rt.anchoredPosition, targetPos, k);
        rt.localRotation = Quaternion.Lerp(rt.localRotation, Quaternion.Euler(0, 0, targetRot), k);
        rt.localScale = Vector3.Lerp(rt.localScale, Vector3.one * targetScale, k);
    }

    // ---------- Hover ----------
    public void OnPointerEnter(PointerEventData e) {
        if(handUI.HoveredCard != null && handUI.HoveredCard != this) return;
        if(IsMaterial) return;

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
        if(!isCarried && e.button == PointerEventData.InputButton.Right) {
            if(!IsMaterial) {
                handUI.AddMaterial(this);
            } else {
                handUI.RemoveMaterial(this);
            }
                
            return;
        }

        if(isCarried || e.button != PointerEventData.InputButton.Left) return;

        if(IsMaterial) handUI.RemoveMaterial(this);
        isCarried = true;
        clickHold = false;
        moved = false;
        pressPos = e.position;
        uiCam = e.pressEventCamera;

        transform.SetAsLastSibling();
        rt.localRotation = Quaternion.identity;
        //rt.localScale = Vector3.one;

        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(handUI.Rt, e.position, uiCam, out var world))
            grabOffset = rt.TransformPoint(rt.rect.center) - world;
    }

    // ---------- Carry ----------
    void UpdateCarried() {
        Vector2 pos = PointerPosition;
        float dt = Time.unscaledDeltaTime;

        grabOffset = Vector3.Lerp(grabOffset, Vector3.zero, 1f - Mathf.Exp(-centerSpeed * dt));

        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(handUI.Rt, pos, uiCam, out var world)) {
            Vector3 pivotToCenter = rt.TransformPoint(rt.rect.center) - rt.position;
            rt.position = world + grabOffset - pivotToCenter;
        }

        // Smaller the higher the card is on screen, down to minCarriedScale
        float t = Mathf.InverseLerp(shrinkStartY, shrinkEndY, pos.y / Screen.height);
        float targetScale = Mathf.Lerp(1f, minCarriedScale, t);
        rt.localScale = Vector3.Lerp(rt.localScale, Vector3.one * targetScale, 1f - Mathf.Exp(-scaleSpeed * dt));

        if(!moved && (pos - pressPos).sqrMagnitude > dragThreshold * dragThreshold)
            moved = true;

        UpdateHighlight(pos);

        if (clickHold) {
            if(RightPressed)
                EndCarry(false);
            else if (LeftPressed)
                EndCarry(true);  
        } else if (LeftReleased) {
            if (moved) EndCarry(true);
            else clickHold = true;
        }
    }

    void EndCarry(bool tryUse) {
        isCarried = false;
        clickHold = false;
        StartCoroutine(DisableRaycastTargetFor(0.25f));

        if (tryUse && TryGetTarget(Input.mousePosition, out var target))
            card.TryUseCard(target);

        ClearHighlight();
        handUI.RefreshSiblingOrder();
    }
 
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

        int count = Physics2D.OverlapBox(worldPos, boxSize, cam.transform.eulerAngles.z, filter, colBuffer);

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