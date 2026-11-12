using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RecipeUI : MonoBehaviour {
    
    [SerializeField] CardUI outputCardUI;
    [SerializeField] GameObject ingredientPrefab;
    [SerializeField] Transform ingredientsParent;

    public void Init(CardSO cardSO)
    {
        outputCardUI.Init(cardSO);
        foreach (var ingredient in cardSO.craftingMaterials)
        {
            var ingredientUI = Instantiate(ingredientPrefab, ingredientsParent);
            var ingredientName = ingredientUI.transform.GetChild(0).GetComponentInChildren<TextMeshProUGUI>();
            var ingredientAmount = ingredientUI.transform.GetChild(1).GetComponentInChildren<TextMeshProUGUI>();
            var ingredientSprite = ingredientUI.transform.GetComponentsInChildren<Image>()[1];
            ingredientName.text = ingredient.cardSO.cardName;
            ingredientAmount.text = ingredient.amount.ToString();
            ingredientSprite.sprite = ingredient.cardSO.sprite;
        }
    }

}