using UnityEngine;

public class PropSpawnPoint : MonoBehaviour, IInteractCardTarget {
    
    public GameObject Prop => prop;
    public bool HasProp => prop != null;

    [SerializeField] int column = -1;
    [SerializeField] Transform propsParent;

    GameObject prop;

    public GameObject SpawnProp(GameObject prefab, bool isEnemy)
    {
        prop = Instantiate(prefab, transform.position, Quaternion.identity, propsParent);
        if(isEnemy && prop.TryGetComponent(out Enemy enemy)) enemy.SetColumn(column);

        return prop;
    }

    public bool IsValidTarget(Card card)
    {
        return card.CardSO.buildingPrefab != null && !HasProp;
    }

    public bool TryPlayCard(Card card)
    {
        Instantiate(card.CardSO.buildingPrefab, transform.position, Quaternion.identity, propsParent);
        return true;
    }

    public Transform GetTransform()
    {
        return transform;
    }
}