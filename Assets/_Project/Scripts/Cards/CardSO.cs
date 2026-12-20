using UnityEngine;

public enum EquipmentType {Shield, Helmet, Chestplate, Pants}

[CreateAssetMenu(menuName = "ScriptableObjects/Cards/BasicCard")]
public class CardSO : ScriptableObject {

    [Header("General Info")]
    public Sprite sprite;
    public string cardName;
    [TextArea] public string description;

    [Header("Usage")]
    public int useLimit;
    public int staminaCost;

    [Header("Damage")]
    public int damage;
    public bool targetAllInColumn;

    [Header("equipment")]
    public int blockValue;
    public EquipmentType equipmentType;

    [Header("Gathering")]
    public int woodGathering;
    public int stoneGathering;
    public int fiberGathering;

    [Header("Building")]
    public GameObject buildingPrefab;

    [Header("Crafting")]
    public CardCraftingMaterial[] craftingMaterials;
}

[System.Serializable]
public struct CardCraftingMaterial {
    public CardSO cardSO;
    public int amount;
}