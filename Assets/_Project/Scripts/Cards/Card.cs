using System;

public class Card {
    public event EventHandler OnUsesLeftChanged;

    public CardSO CardSO => cardSO;
    public bool IsDepleted => UsesLeft <= 0 && cardSO.useLimit > 0;
    public int UsesLeft {get; set;}

    readonly CardSO cardSO;

    public Card(CardSO cardSO)
    {
        this.cardSO = cardSO;
        UsesLeft = cardSO.useLimit;
    }

    public bool TryUseCard(IInteractCardTarget target)
    {
        var player = PlayerController.Instance;
        var phase = GameManager.Instance.CurrentPhase;

        if(phase == GamePhase.EnemyTurn)
        {
            SfxManager.Instance.PlayInvalidActionSfx();
            PopUpMessageUI.Instance.ShowMessage("It's not your turn");
            return false;
        }

        if(player.CurrentStamina < cardSO.staminaCost)
        {
            SfxManager.Instance.PlayInvalidActionSfx();
            PopUpMessageUI.Instance.ShowMessage("Not enough stamina");
            return false;
        }

        player.ReduceStamina(cardSO.staminaCost);

        if (!target.TryPlayCard(this)) {
            player.AddStamina(cardSO.staminaCost);
            return false;
        }

        UsesLeft--;
        OnUsesLeftChanged?.Invoke(this, EventArgs.Empty);
        if(IsDepleted) CardManager.Instance.RemoveCard(this);
        
        return true;
    }
}