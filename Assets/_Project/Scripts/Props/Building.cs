using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct BuildingCraftingRecipe
{
    public CardSO input;
    public CardSO result;
    public int resultAmount;
    public int turnsToCraft;
}

public class Building : MonoBehaviour, IInteractCardTarget {
    
    [SerializeField] BuildingCraftingRecipe[] recipes;
    readonly Dictionary<CardSO, BuildingCraftingRecipe> recipesByInput = new();
    
    CardSO currentInput;
    int turnsToCraft = -1;

    void Start()
    {
        GameManager.Instance.OnGamePhaseChanged += OnGamePhaseChanged;
    }

    void OnGamePhaseChanged(object sender, OnGamePhaseChangedArgs e)
    {
        if (currentInput != null)
        {
            if(e.newPhase == GamePhase.PlayerTurn) turnsToCraft--;
            if(e.newPhase == GamePhase.BattleOver) turnsToCraft = 0;
        } 

        if (turnsToCraft <= 0)
        {
            CardManager.Instance.TryAddCard(recipesByInput[currentInput].result, recipesByInput[currentInput].resultAmount);
            currentInput = null;
        }
    }

    public bool IsValidTarget(Card card)
    {
        if (currentInput != null) return false;
        foreach (var recipe in recipes)
        {
            if (recipe.input == card.CardSO)
            {
                recipesByInput[card.CardSO] = recipe;
                
                return true;
            }
        }
        return false;
    }

    public bool TryPlayCard(Card card)
    {
        var recipe = recipesByInput[card.CardSO];
        currentInput = card.CardSO;
        turnsToCraft = recipe.turnsToCraft;

        CardManager.Instance.RemoveCard(card);

        return true;
    }

    public Transform GetTransform()
    {
        return transform;
    }
}