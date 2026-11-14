using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UnlockRecipeUI : MonoBehaviour {
    
    [SerializeField] PopUpUI parent;
    [SerializeField] List<CardUI> RecipeOptionsUI;

    void Start()
    {
        GameManager.Instance.OnGamePhaseChanged += OnGamePhaseChanged;
    }

    void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnGamePhaseChanged -= OnGamePhaseChanged;
    }

    void OnGamePhaseChanged(object sender, OnGamePhaseChangedArgs e)
    {
        if(e.newPhase == GamePhase.BattleOver) Show();
    }

    void Show()
    {
        var unlockOptions = CardManager.Instance.GetRandomLockedRecipes(RecipeOptionsUI.Count);
        if(unlockOptions.Count == 0) return;

        foreach (var button in RecipeOptionsUI)
            button.gameObject.SetActive(false);

        for (int i = 0; i < unlockOptions.Count; i++)
        {
            var recipe = unlockOptions[i];
            var cardUI = RecipeOptionsUI[i];
            var button = cardUI.GetComponentInChildren<Button>();

            cardUI.gameObject.SetActive(true);
            cardUI.Init(recipe);

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => UnlockRecipe(recipe));
        }

        parent.Show();
    }

    void UnlockRecipe(CardSO recipe)
    {
        CardManager.Instance.UnlockRecipe(recipe);
        parent.Hide();
    }

}