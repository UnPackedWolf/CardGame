using System;
using System.Collections.Generic;
using UnityEngine;

public class OnRecipeUnlockedArgs : EventArgs { public CardSO recipe; }
public class OnCardAddedArgs : EventArgs { public Card card; }
public class OnCardRemovedArgs : EventArgs { public Card card; }
public class CardManager : MonoBehaviour {
    
    public event EventHandler<OnRecipeUnlockedArgs> OnRecipeUnlocked;
    public event EventHandler<OnCardAddedArgs> OnCardAdded;
    public event EventHandler<OnCardRemovedArgs> OnCardRemoved;

    public static CardManager Instance { get; private set; }
    public IReadOnlyList<CardSO> UnlockedRecipes => unlockedRecipes;
    public IReadOnlyList<Card> Cards => cards;

    [SerializeField] CardSO[] startingCards;
    [SerializeField] List<CardSO> startingRecipes;
    [SerializeField] List<CardSO> allRecipes;
    [SerializeField] int maxCards;

    readonly List<CardSO> unlockedRecipes = new();
    readonly List<CardSO> lockedRecipes = new();
    readonly List<Card> cards = new();

    void Awake() => Instance = this;

    void Start() {
        foreach (var cardSO in startingCards) AddCard(cardSO);
        foreach (var recipe in allRecipes) lockedRecipes.Add(recipe);
        foreach (var recipe in startingRecipes) UnlockRecipe(recipe);
    }

    void AddCard(CardSO cardSO)
    {
        var card = new Card(cardSO);
        cards.Add(card);
        OnCardAdded?.Invoke(this, new OnCardAddedArgs() { card = card });
    }

    public bool TryAddCard(CardSO cardSO, int amount = 1){
        if(cards.Count + amount > maxCards) return false;

        for (int i = 0; i < amount; i++)
            AddCard(cardSO);
        return true;
    }

    public void RemoveCard(Card card)
    {
        cards.Remove(card);
        OnCardRemoved.Invoke(this, new(){card = card});
    }

    public List<CardSO> GetRandomLockedRecipes(int count)
    {
        count = Math.Min(count, lockedRecipes.Count);

        var pool = new List<CardSO>(lockedRecipes);
        var result = new List<CardSO>(count);

        for (int i = 0; i < count; i++)
        {
            int j = UnityEngine.Random.Range(i, pool.Count);
            (pool[i], pool[j]) = (pool[j], pool[i]);
            result.Add(pool[i]);
        }

        return result;
    }

    public void UnlockRecipe(CardSO recipe)
    {
        if (unlockedRecipes.Contains(recipe)) return;
        unlockedRecipes.Add(recipe);
        lockedRecipes.Remove(recipe);
        OnRecipeUnlocked?.Invoke(this, new OnRecipeUnlockedArgs() { recipe = recipe });
    }

    public bool TryCraftCard(List<Card> givenCards)
    {
        if(givenCards.Count == 0) return false;

        Dictionary<CardSO, int> givenCardAmounts = new();
        foreach (Card card in givenCards)
        {
            if (!givenCardAmounts.ContainsKey(card.CardSO)) givenCardAmounts.Add(card.CardSO, 0);
            givenCardAmounts[card.CardSO]++;
        }

        foreach (CardSO cardSO in unlockedRecipes)
        {
            if(cardSO.craftingMaterials == null || cardSO.craftingMaterials.Length == 0) continue;

            bool isRecipe = givenCardAmounts.Count == cardSO.craftingMaterials.Length;
            if (isRecipe)
            {
                foreach (var material in cardSO.craftingMaterials)
                {
                    if (!givenCardAmounts.TryGetValue(material.cardSO, out int count) || count != material.amount)
                    {
                        isRecipe = false;
                        break;
                    }
                }
            }
            if (isRecipe)
            {
                AddCard(cardSO);
                foreach (var material in givenCards) RemoveCard(material);
                return true;
            }
        }

        return false;
    }
}