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

    void OnGamePhaseChanged(object sender, OnGamePhaseChangedArgs e)
    {
        if(e.newPhase == GamePhase.BattleOver) Show();
    }

    void Show()
    {
        var unlockOptions = CardManager.Instance.GetRandomLockedRecies(RecipeOptionsUI.Count);
        if(unlockOptions.Count == 0) return;

        foreach (var button in RecipeOptionsUI)
            button.gameObject.SetActive(false);

        for (int i = 0; i < unlockOptions.Count; i++)
        {
            int captureIndex = i;
            RecipeOptionsUI[i].gameObject.SetActive(true);
            RecipeOptionsUI[i].Init(unlockOptions[i]);
            RecipeOptionsUI[i].GetComponentInChildren<Button>().onClick.AddListener(() => UnlockRecipe(unlockOptions[captureIndex]));
        }

        parent.Show();
    }

    void UnlockRecipe(CardSO recipe)
    {
        CardManager.Instance.UnlockRecipe(recipe);
        parent.Hide();
    }

}