using UnityEngine;
using UnityEngine.UI;

public class RecipesListUI : MonoBehaviour {
    
    [SerializeField] PopUpUI parent;
    [SerializeField] RecipeUI recipeUIPrefab;
    [SerializeField] Transform recipeUIParent;
    [SerializeField] Button showButton;
    [SerializeField] Button hideButton;

    void Awake()
    {
        showButton.onClick.AddListener(Show);
        hideButton.onClick.AddListener(Hide);
    }
    
    void Start()
    {
        CardManager.Instance.OnRecipeUnlocked += OnRecipeUnlocked;
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape)) Hide();
    }

    void OnRecipeUnlocked(object sender, OnRecipeUnlockedArgs e)
    {
        Instantiate(recipeUIPrefab, recipeUIParent).Init(e.recipe);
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