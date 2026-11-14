using System;

public class Card {
    
    public event EventHandler OnCardRemoved;
    public event EventHandler OnUsesLeftChanged;

    public CardSO CardSO => cardSO;
    public bool IsDepleted => usesLeft <= 0 && cardSO.useLimit > 0;
    public int UsesLeft => usesLeft;

    readonly CardSO cardSO;
    int usesLeft;

    public Card(CardSO cardSO)
    {
        this.cardSO = cardSO;
        usesLeft = cardSO.useLimit;
    }

    public bool TryUseCard(IInteractCardTarget target)
    {
        var player = PlayerController.Instance;
        var phase = GameManager.Instance.CurrentPhase;

        if(player.CurrentStamina < cardSO.staminaCost)
        {
            SfxManager.Instance.PlayInvalidActionSfx();
            PopUpMessageUI.Instance.ShowMessage("Not enough stamina");
            return false;
        }
        if(phase == GamePhase.EnemyTurn)
        {
            SfxManager.Instance.PlayInvalidActionSfx();
            PopUpMessageUI.Instance.ShowMessage("It's not your turn");
            return false;
        }

        player.ReduceStamina(cardSO.staminaCost);

        if (!target.TryPlayCard(this)) {
            player.AddStamina(cardSO.staminaCost);
            return false;
        }

        usesLeft--;
        OnUsesLeftChanged?.Invoke(this, EventArgs.Empty);
        if(IsDepleted) CardManager.Instance.RemoveCard(this);
        
        return true;
    }

    public void InvokeRemoveCard() => OnCardRemoved?.Invoke(this, EventArgs.Empty);
}