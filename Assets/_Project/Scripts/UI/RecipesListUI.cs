using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RecipesListUI : MonoBehaviour {
    
    [SerializeField] PopUpUI parent;
    [SerializeField] RecipeUI recipeUIPrefab;
    [SerializeField] Transform recipeUIParent;
    [SerializeField] Button showButton;
    [SerializeField] Button hideButton;

    readonly HashSet<CardSO> shownRecipes = new();

    void Awake()
    {
        showButton.onClick.AddListener(Show);
        hideButton.onClick.AddListener(Hide);
    }
    
    void Start()
    {
        CardManager.Instance.OnRecipeUnlocked += OnRecipeUnlocked;
        foreach (var recipe in CardManager.Instance.UnlockedRecipes)
            AddRecipeUI(recipe);
    }

    void OnDestroy()
    {
        if (CardManager.Instance != null)
            CardManager.Instance.OnRecipeUnlocked -= OnRecipeUnlocked;
    }

    void OnRecipeUnlocked(object sender, OnRecipeUnlockedArgs e) => AddRecipeUI(e.recipe);

    void AddRecipeUI(CardSO recipe)
    {
        if (!shownRecipes.Add(recipe)) return;
        Instantiate(recipeUIPrefab, recipeUIParent).Init(recipe);
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape)) Hide();
    }


    void Show()
    {
        parent.Show();
    }

    void Hide()
    {
        parent.Hide();
    }
}