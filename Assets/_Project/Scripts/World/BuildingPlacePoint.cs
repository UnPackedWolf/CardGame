using UnityEngine;

public class BuildingPlacePoint : MonoBehaviour, IInteractCardTarget {
    
    [SerializeField] Transform propsParent;

    CardSO buildingCard = null;

    public bool IsValidTarget(Card card)
    {
        return card.CardSO.buildingPrefab != null && buildingCard == null;
    }

    public bool TryPlayCard(Card card)
    {
        Instantiate(card.CardSO.buildingPrefab, transform.position, Quaternion.identity, propsParent);
        buildingCard = card.CardSO;
        return true;
    }

    public Transform GetTransform()
    {
        return transform;
    }
}