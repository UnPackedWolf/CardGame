using UnityEngine;
using UnityEngine.UI;

public class RecipesListUI : MonoBehaviour {
    
    [SerializeField] PopUpUI parent;
    [SerializeField] RecipeUI recipeUIPrefab;
    [SerializeField] Transform recipeUIParent;
    [SerializeField] Button showButton;
    [SerializeField] Button hideButton;

    public int recipeCount = 0;

    void Awake()
    {
        showButton.onClick.AddListener(Show);
        hideButton.onClick.AddListener(Hide);
    }
    
    void Start()
    {
        CardManager.Instance.OnRecipeUnlocked += OnRecipeUnlocked;
        var unlockedRecipes = CardManager.Instance.UnlockedRecipes;

        if(recipeCount != unlockedRecipes.Count) {
            foreach(var recipe in CardManager.Instance.UnlockedRecipes) {
                Instantiate(recipeUIPrefab, recipeUIParent).Init(recipe);
                recipeCount++;
            }
        }
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape)) Hide();
    }

    void OnRecipeUnlocked(object sender, OnRecipeUnlockedArgs e)
    {
        Instantiate(recipeUIPrefab, recipeUIParent).Init(e.recipe);
        recipeCount++;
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