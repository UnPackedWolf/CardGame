using UnityEngine;

public class Resource : MonoBehaviour, IInteractCardTarget {
    
    enum ResourceType { Wood, Stone, Fiber }

    [SerializeField] CardSO cardSO;
    [SerializeField] ResourceType resourceType;
    [SerializeField] SoundEffect gatherSound;
    [SerializeField] int gatherCount;

    public bool IsValidTarget(Card card)
    {
        return (resourceType == ResourceType.Wood && card.CardSO.woodGathering > 0) 
                || (resourceType == ResourceType.Stone && card.CardSO.stoneGathering > 0)
                || (resourceType == ResourceType.Fiber && card.CardSO.fiberGathering > 0);
    }

    public bool TryPlayCard(Card card)
    {
        int amount = 0;
        switch (resourceType)
        {
            case ResourceType.Wood:
                amount = card.CardSO.woodGathering;
                break;
            case ResourceType.Stone:
                amount = card.CardSO.stoneGathering;
                break;
            case ResourceType.Fiber:
                amount = card.CardSO.fiberGathering;
                break;
        }

        if(!CardManager.Instance.TryAddCard(cardSO, amount))
        {
            SfxManager.Instance.PlayInvalidActionSfx();
            PopUpMessageUI.Instance.ShowMessage("Can't carry more cards");
            return false;
        }
        SfxManager.Instance.Play(gatherSound);
        
        gatherCount--;
        if (gatherCount <= 0) Destroy(gameObject);

        return true;
    }

    public Transform GetTransform()
    {
        return transform;
    }
}